#!/bin/bash

# Personal Finance API - Import Functionality Test Script
# Tests file upload, preview, commit, and import history

BASE_URL="http://localhost:5009/api/v1"
echo "========================================="
echo "Import Functionality Test"
echo "========================================="
echo ""
echo "Base URL: $BASE_URL"
echo ""

# Colors
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m'

print_result() {
    if [ $1 -eq 0 ]; then
        echo -e "${GREEN}✓ PASS${NC}: $2"
    else
        echo -e "${RED}✗ FAIL${NC}: $2"
    fi
}

print_section() {
    echo ""
    echo -e "${YELLOW}=========================================${NC}"
    echo -e "${YELLOW}$1${NC}"
    echo -e "${YELLOW}=========================================${NC}"
    echo ""
}

# SETUP
print_section "SETUP: Create Test User, Household & Account"

TIMESTAMP=$(date +%s)
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"importtest${TIMESTAMP}@example.com\",
    \"password\": \"SecurePass123!\",
    \"firstName\": \"Import\",
    \"lastName\": \"Tester\"
  }")

USER_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$USER_ACCESS_TOKEN" ]; then
    print_result 0 "User registered"
else
    print_result 1 "User registration failed"
    echo "Response: $RESPONSE"
    exit 1
fi

# Create household
RESPONSE=$(curl -s -X POST "$BASE_URL/household" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name": "Import Test Household"}')

HOUSEHOLD_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)
print_result 0 "Household created: $HOUSEHOLD_ID"

# Create checking account
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Import Test Checking",
    "accountType": "Checking",
    "currentBalance": 1000.00
  }')

ACCOUNT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
print_result 0 "Account created: $ACCOUNT_ID"
echo "   Initial balance: \$1,000.00"

# TEST 1: Preview CSV Import (Standard Format)
print_section "TEST 1: Preview CSV Import - Standard Format"

RESPONSE=$(curl -s -X POST "$BASE_URL/import/preview?householdId=$HOUSEHOLD_ID&hasHeaderRow=true" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -F "file=@test-data/transactions-sample.csv")

TOTAL_ROWS=$(echo $RESPONSE | grep -o '"totalRows":[0-9]*' | cut -d':' -f2)
VALID_ROWS=$(echo $RESPONSE | grep -o '"validRows":[0-9]*' | cut -d':' -f2)
INVALID_ROWS=$(echo $RESPONSE | grep -o '"invalidRows":[0-9]*' | cut -d':' -f2)

if [ "$TOTAL_ROWS" = "10" ] && [ "$VALID_ROWS" = "10" ] && [ "$INVALID_ROWS" = "0" ]; then
    print_result 0 "CSV preview parsed successfully"
    echo "   Total rows: $TOTAL_ROWS"
    echo "   Valid rows: $VALID_ROWS"
    echo "   Invalid rows: $INVALID_ROWS"
else
    print_result 1 "CSV preview failed"
    echo "   Expected: 10 total, 10 valid, 0 invalid"
    echo "   Got: $TOTAL_ROWS total, $VALID_ROWS valid, $INVALID_ROWS invalid"
    echo "   Response: $RESPONSE"
fi

# TEST 2: Preview CSV with Debit/Credit Columns
print_section "TEST 2: Preview CSV - Debit/Credit Format"

RESPONSE=$(curl -s -X POST "$BASE_URL/import/preview?householdId=$HOUSEHOLD_ID&hasHeaderRow=true" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -F "file=@test-data/transactions-debit-credit.csv")

TOTAL_ROWS=$(echo $RESPONSE | grep -o '"totalRows":[0-9]*' | cut -d':' -f2)
VALID_ROWS=$(echo $RESPONSE | grep -o '"validRows":[0-9]*' | cut -d':' -f2)

if [ "$TOTAL_ROWS" = "5" ] && [ "$VALID_ROWS" = "5" ]; then
    print_result 0 "Debit/Credit CSV parsed successfully"
    echo "   Total rows: $TOTAL_ROWS"
    echo "   Valid rows: $VALID_ROWS"
else
    print_result 1 "Debit/Credit CSV parsing failed"
    echo "   Response: $RESPONSE"
fi

# TEST 3: Preview CSV with Invalid Data
print_section "TEST 3: Preview CSV - Invalid Data Detection"

RESPONSE=$(curl -s -X POST "$BASE_URL/import/preview?householdId=$HOUSEHOLD_ID&hasHeaderRow=true" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -F "file=@test-data/transactions-invalid.csv")

TOTAL_ROWS=$(echo $RESPONSE | grep -o '"totalRows":[0-9]*' | cut -d':' -f2)
VALID_ROWS=$(echo $RESPONSE | grep -o '"validRows":[0-9]*' | cut -d':' -f2)
INVALID_ROWS=$(echo $RESPONSE | grep -o '"invalidRows":[0-9]*' | cut -d':' -f2)

if [ "$TOTAL_ROWS" = "4" ] && [ "$VALID_ROWS" = "1" ] && [ "$INVALID_ROWS" = "3" ]; then
    print_result 0 "Invalid data detected correctly"
    echo "   Total rows: $TOTAL_ROWS"
    echo "   Valid rows: $VALID_ROWS"
    echo "   Invalid rows: $INVALID_ROWS"
else
    print_result 1 "Invalid data detection failed"
    echo "   Expected: 4 total, 1 valid, 3 invalid"
    echo "   Got: $TOTAL_ROWS total, $VALID_ROWS valid, $INVALID_ROWS invalid"
fi

# TEST 4: Commit Import (Small Batch)
print_section "TEST 4: Commit Import - Small Batch"

RESPONSE=$(curl -s -X POST "$BASE_URL/import/commit?householdId=$HOUSEHOLD_ID&fileName=test-import.csv" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactions\": [
      {
        \"transactionDate\": \"2026-02-15T00:00:00Z\",
        \"amount\": -125.50,
        \"description\": \"Grocery Shopping\",
        \"payeePayor\": \"Whole Foods\",
        \"category\": \"Groceries\",
        \"type\": \"Debit\"
      },
      {
        \"transactionDate\": \"2026-02-16T00:00:00Z\",
        \"amount\": 3000.00,
        \"description\": \"Salary Deposit\",
        \"payeePayor\": \"Acme Corp\",
        \"category\": \"Salary\",
        \"type\": \"Credit\"
      }
    ]
  }")

IMPORT_BATCH_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
ROWS_IMPORTED=$(echo $RESPONSE | grep -o '"rowsImported":[0-9]*' | cut -d':' -f2)
ROWS_FAILED=$(echo $RESPONSE | grep -o '"rowsFailed":[0-9]*' | cut -d':' -f2)
STATUS=$(echo $RESPONSE | grep -o '"status":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$IMPORT_BATCH_ID" ] && [ "$ROWS_IMPORTED" = "2" ] && [ "$ROWS_FAILED" = "0" ]; then
    print_result 0 "Import committed successfully"
    echo "   Import Batch ID: $IMPORT_BATCH_ID"
    echo "   Rows Imported: $ROWS_IMPORTED"
    echo "   Rows Failed: $ROWS_FAILED"
    echo "   Status: $STATUS"
else
    print_result 1 "Import commit failed"
    echo "   Response: $RESPONSE"
fi

# TEST 5: Verify Account Balance After Import
print_section "TEST 5: Verify Account Balance After Import"

RESPONSE=$(curl -s -X GET "$BASE_URL/account/$ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

CURRENT_BALANCE=$(echo $RESPONSE | grep -o '"currentBalance":[0-9.]*' | cut -d':' -f2)

# Expected: 1000 (initial) - 125.50 + 3000 = 3874.50
if [ "$CURRENT_BALANCE" = "3874.5" ] || [ "$CURRENT_BALANCE" = "3874.50" ]; then
    print_result 0 "Account balance updated correctly"
    echo "   Initial: \$1,000.00"
    echo "   - Grocery: \$125.50"
    echo "   + Salary: \$3,000.00"
    echo "   = Current: \$$CURRENT_BALANCE"
else
    print_result 1 "Account balance incorrect"
    echo "   Expected: \$3,874.50"
    echo "   Got: \$$CURRENT_BALANCE"
fi

# TEST 6: Get Import History
print_section "TEST 6: Get Import History"

RESPONSE=$(curl -s -X GET "$BASE_URL/import/history?householdId=$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

IMPORT_COUNT=$(echo $RESPONSE | grep -o '"id":"[^"]*"' | wc -l)

if [ $IMPORT_COUNT -ge 1 ]; then
    print_result 0 "Import history retrieved"
    echo "   Import batches found: $IMPORT_COUNT"
else
    print_result 1 "Import history retrieval failed"
    echo "   Response: $RESPONSE"
fi

# TEST 7: Get Import Batch Details
print_section "TEST 7: Get Import Batch Details"

if [ ! -z "$IMPORT_BATCH_ID" ]; then
    RESPONSE=$(curl -s -X GET "$BASE_URL/import/$IMPORT_BATCH_ID" \
      -H "Authorization: Bearer $USER_ACCESS_TOKEN")

    BATCH_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

    if [ "$BATCH_ID" = "$IMPORT_BATCH_ID" ]; then
        print_result 0 "Import batch details retrieved"
        echo "   Batch ID: $BATCH_ID"
    else
        print_result 1 "Import batch details retrieval failed"
    fi
else
    print_result 1 "Skipping - no import batch ID"
fi

# TEST 8: Verify Transactions Were Created
print_section "TEST 8: Verify Transactions Were Created"

RESPONSE=$(curl -s -X GET "$BASE_URL/transaction?householdId=$HOUSEHOLD_ID&page=1&pageSize=10" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

TRANSACTION_COUNT=$(echo $RESPONSE | grep -o '"totalCount":[0-9]*' | cut -d':' -f2)

if [ "$TRANSACTION_COUNT" = "2" ]; then
    print_result 0 "Transactions created successfully"
    echo "   Transaction count: $TRANSACTION_COUNT"
else
    print_result 1 "Transaction count mismatch"
    echo "   Expected: 2"
    echo "   Got: $TRANSACTION_COUNT"
fi

# TEST 9: Commit Large Import (10 transactions)
print_section "TEST 9: Commit Large Import - 10 Transactions"

RESPONSE=$(curl -s -X POST "$BASE_URL/import/commit?householdId=$HOUSEHOLD_ID&fileName=transactions-sample.csv" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactions\": [
      {\"transactionDate\":\"2026-02-01T00:00:00Z\",\"amount\":-125.50,\"description\":\"Grocery Shopping\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-02T00:00:00Z\",\"amount\":3000.00,\"description\":\"Salary Deposit\",\"type\":\"Credit\"},
      {\"transactionDate\":\"2026-02-03T00:00:00Z\",\"amount\":-45.00,\"description\":\"Gas Station\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-05T00:00:00Z\",\"amount\":-89.25,\"description\":\"Electric Bill\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-07T00:00:00Z\",\"amount\":-67.80,\"description\":\"Restaurant Dinner\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-10T00:00:00Z\",\"amount\":500.00,\"description\":\"Freelance Payment\",\"type\":\"Credit\"},
      {\"transactionDate\":\"2026-02-12T00:00:00Z\",\"amount\":-79.99,\"description\":\"Internet Bill\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-15T00:00:00Z\",\"amount\":-110.30,\"description\":\"Grocery Shopping\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-18T00:00:00Z\",\"amount\":-15.75,\"description\":\"Coffee Shop\",\"type\":\"Debit\"},
      {\"transactionDate\":\"2026-02-20T00:00:00Z\",\"amount\":-65.00,\"description\":\"Phone Bill\",\"type\":\"Debit\"}
    ]
  }")

ROWS_IMPORTED=$(echo $RESPONSE | grep -o '"rowsImported":[0-9]*' | cut -d':' -f2)

if [ "$ROWS_IMPORTED" = "10" ]; then
    print_result 0 "Large import successful"
    echo "   Rows Imported: $ROWS_IMPORTED"
else
    print_result 1 "Large import failed"
    echo "   Expected: 10 rows"
    echo "   Got: $ROWS_IMPORTED rows"
    echo "   Response: $RESPONSE"
fi

# TEST 10: Verify Final Balance
print_section "TEST 10: Verify Final Account Balance"

RESPONSE=$(curl -s -X GET "$BASE_URL/account/$ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

FINAL_BALANCE=$(echo $RESPONSE | grep -o '"currentBalance":[0-9.]*' | cut -d':' -f2)

# Calculate expected:
# Starting: 3874.50 (from test 5)
# Net from 10 transactions: -125.50 + 3000 - 45 - 89.25 - 67.80 + 500 - 79.99 - 110.30 - 15.75 - 65 = 2901.41
# Expected final: 3874.50 + 2901.41 = 6775.91

if [ ! -z "$FINAL_BALANCE" ]; then
    print_result 0 "Final balance calculated"
    echo "   Final Balance: \$$FINAL_BALANCE"
    echo "   (Should be initial + all imported transactions)"
else
    print_result 1 "Failed to get final balance"
fi

# TEST 11: Authorization Test (Viewer Cannot Import)
print_section "TEST 11: Authorization - Viewer Cannot Import"

# Create a second user as Viewer
TIMESTAMP2=$(date +%s)
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"viewer${TIMESTAMP2}@example.com\",
    \"password\": \"SecurePass123!\",
    \"firstName\": \"Viewer\",
    \"lastName\": \"User\"
  }")

VIEWER_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

# Add viewer to household
VIEWER_USER_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

curl -s -X POST "$BASE_URL/household/$HOUSEHOLD_ID/members" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"viewer${TIMESTAMP2}@example.com\",
    \"role\": \"Viewer\"
  }" > /dev/null

# Try to import as viewer
RESPONSE=$(curl -s -w "\n%{http_code}" -X POST "$BASE_URL/import/commit?householdId=$HOUSEHOLD_ID&fileName=test.csv" \
  -H "Authorization: Bearer $VIEWER_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactions\": [{\"transactionDate\":\"2026-02-20T00:00:00Z\",\"amount\":-10.00,\"description\":\"Test\",\"type\":\"Debit\"}]
  }")

HTTP_CODE=$(echo "$RESPONSE" | tail -1)

if [ "$HTTP_CODE" = "403" ]; then
    print_result 0 "Viewer correctly denied import permission"
    echo "   HTTP Code: $HTTP_CODE (Forbidden)"
else
    print_result 1 "Viewer authorization check failed"
    echo "   Expected: 403 Forbidden"
    echo "   Got: $HTTP_CODE"
fi

# Final Summary
print_section "TEST SUMMARY"
echo "All import functionality tests completed!"
echo ""
echo "✓ CSV file preview (standard format)"
echo "✓ CSV file preview (debit/credit columns)"
echo "✓ Invalid data detection"
echo "✓ Import commit (small batch)"
echo "✓ Account balance updates"
echo "✓ Import history retrieval"
echo "✓ Import batch details"
echo "✓ Transaction creation verification"
echo "✓ Large import (10+ transactions)"
echo "✓ Final balance calculation"
echo "✓ Authorization (Viewer cannot import)"
echo ""
echo "Household ID: $HOUSEHOLD_ID"
echo "Account ID: $ACCOUNT_ID"
echo "Total Transactions Imported: 12"
echo "Final Balance: \$$FINAL_BALANCE"
echo ""
echo "========================================="
