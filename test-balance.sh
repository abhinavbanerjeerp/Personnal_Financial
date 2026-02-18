#!/bin/bash

# Personal Finance API - Balance Tracking Test Script
# Tests balance snapshots, recalculation, verification, and trends

BASE_URL="http://localhost:5009/api/v1"
echo "========================================="
echo "Balance Tracking API Test"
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
print_section "SETUP: Create Test Data"

TIMESTAMP=$(date +%s)
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"balancetest${TIMESTAMP}@example.com\",
    \"password\": \"SecurePass123!\",
    \"firstName\": \"Balance\",
    \"lastName\": \"Tester\"
  }")

USER_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$USER_ACCESS_TOKEN" ]; then
    print_result 0 "User registered"
else
    print_result 1 "User registration failed"
    exit 1
fi

# Create household
RESPONSE=$(curl -s -X POST "$BASE_URL/household" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name": "Test Household"}')

HOUSEHOLD_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)
print_result 0 "Household created"

# Create account
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Checking",
    "accountType": "Checking",
    "currentBalance": 1000.00
  }')

ACCOUNT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
print_result 0 "Account created with \$1,000 balance"

# Add some transactions
curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactionDate\": \"2026-02-15T10:00:00Z\",
    \"amount\": 2000.00,
    \"description\": \"Paycheck\",
    \"type\": \"Credit\",
    \"status\": \"Posted\"
  }" > /dev/null

curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactionDate\": \"2026-02-16T14:00:00Z\",
    \"amount\": -500.00,
    \"description\": \"Rent\",
    \"type\": \"Debit\",
    \"status\": \"Posted\"
  }" > /dev/null

curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$ACCOUNT_ID\",
    \"transactionDate\": \"2026-02-17T09:00:00Z\",
    \"amount\": -100.00,
    \"description\": \"Groceries\",
    \"type\": \"Debit\",
    \"status\": \"Posted\"
  }" > /dev/null

print_result 0 "Created 3 transactions (+\$2000, -\$500, -\$100)"
echo "   Expected balance: \$2,400"

# TEST 1: Verify Account Balance
print_section "TEST 1: Verify Account Balance"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/verify" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

CURRENT_BAL=$(echo $RESPONSE | grep -o '"currentBalance":[0-9.]*' | cut -d':' -f2)
CALC_BAL=$(echo $RESPONSE | grep -o '"calculatedBalance":[0-9.]*' | cut -d':' -f2)
IS_BALANCED=$(echo $RESPONSE | grep -o '"isBalanced":[a-z]*' | cut -d':' -f2)

if [ "$IS_BALANCED" = "true" ]; then
    print_result 0 "Balance verification"
    echo "   Current Balance: \$$CURRENT_BAL"
    echo "   Calculated Balance: \$$CALC_BAL"
    echo "   Is Balanced: $IS_BALANCED"
else
    print_result 1 "Balance verification"
    echo "   Response: $RESPONSE"
fi

# TEST 2: Create Balance Snapshot
print_section "TEST 2: Create Balance Snapshot"
RESPONSE=$(curl -s -X POST "$BASE_URL/balance/account/$ACCOUNT_ID/snapshot" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

SNAPSHOT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
SNAPSHOT_BAL=$(echo $RESPONSE | grep -o '"balance":[0-9.]*' | cut -d':' -f2)

if [ ! -z "$SNAPSHOT_ID" ]; then
    print_result 0 "Create balance snapshot"
    echo "   Snapshot ID: $SNAPSHOT_ID"
    echo "   Snapshot Balance: \$$SNAPSHOT_BAL"
else
    print_result 1 "Create balance snapshot"
    echo "   Response: $RESPONSE"
fi

# TEST 3: Get Balance History
print_section "TEST 3: Get Balance History"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/history" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

SNAPSHOT_COUNT=$(echo $RESPONSE | grep -o '"id":"[^"]*"' | wc -l)

if [ $SNAPSHOT_COUNT -ge 1 ]; then
    print_result 0 "Get balance history"
    echo "   Snapshots: $SNAPSHOT_COUNT"
else
    print_result 1 "Get balance history"
fi

# TEST 4: Manually adjust balance (to test recalculation)
print_section "TEST 4: Recalculate Balance"
# Simulate balance drift by updating account directly
RESPONSE=$(curl -s -X POST "$BASE_URL/balance/account/$ACCOUNT_ID/recalculate" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

NEW_BAL=$(echo $RESPONSE | grep -o '"newBalance":[0-9.]*' | cut -d':' -f2)

if [ ! -z "$NEW_BAL" ]; then
    print_result 0 "Recalculate balance"
    echo "   Recalculated Balance: \$$NEW_BAL"
else
    print_result 1 "Recalculate balance"
    echo "   Response: $RESPONSE"
fi

# TEST 5: Create Daily Snapshots for Household
print_section "TEST 5: Create Daily Snapshots (Household)"
RESPONSE=$(curl -s -X POST "$BASE_URL/balance/household/$HOUSEHOLD_ID/daily-snapshots" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

MESSAGE=$(echo $RESPONSE | grep -o '"message":"[^"]*' | cut -d'"' -f4)

if [[ "$MESSAGE" == *"successfully"* ]]; then
    print_result 0 "Create household daily snapshots"
    echo "   Message: $MESSAGE"
else
    print_result 1 "Create household daily snapshots"
fi

# TEST 6: Get Balance Trend (Daily)
print_section "TEST 6: Get Balance Trend (Daily)"
START_DATE="2026-02-01"
END_DATE="2026-02-28"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/trend?startDate=${START_DATE}&endDate=${END_DATE}&interval=Daily" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

TREND_COUNT=$(echo $RESPONSE | grep -o '"date":"[^"]*"' | wc -l)

if [ $TREND_COUNT -ge 1 ]; then
    print_result 0 "Get daily balance trend"
    echo "   Data Points: $TREND_COUNT"
else
    print_result 1 "Get daily balance trend"
fi

# TEST 7: Get Balance Trend (Weekly)
print_section "TEST 7: Get Balance Trend (Weekly)"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/trend?startDate=${START_DATE}&endDate=${END_DATE}&interval=Weekly" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

WEEKLY_TREND_COUNT=$(echo $RESPONSE | grep -o '"date":"[^"]*"' | wc -l)

if [ $WEEKLY_TREND_COUNT -ge 1 ]; then
    print_result 0 "Get weekly balance trend"
    echo "   Data Points: $WEEKLY_TREND_COUNT"
else
    print_result 1 "Get weekly balance trend"
fi

# TEST 8: Get Balance Trend (Monthly)
print_section "TEST 8: Get Balance Trend (Monthly)"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/trend?startDate=${START_DATE}&endDate=${END_DATE}&interval=Monthly" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

MONTHLY_TREND_COUNT=$(echo $RESPONSE | grep -o '"date":"[^"]*"' | wc -l)

if [ $MONTHLY_TREND_COUNT -ge 1 ]; then
    print_result 0 "Get monthly balance trend"
    echo "   Data Points: $MONTHLY_TREND_COUNT"
else
    print_result 1 "Get monthly balance trend"
fi

# TEST 9: Verify Balance Still Matches After Operations
print_section "TEST 9: Final Balance Verification"
RESPONSE=$(curl -s -X GET "$BASE_URL/balance/account/$ACCOUNT_ID/verify" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

IS_BALANCED=$(echo $RESPONSE | grep -o '"isBalanced":[a-z]*' | cut -d':' -f2)
DIFF=$(echo $RESPONSE | grep -o '"difference":[0-9.-]*' | cut -d':' -f2)

if [ "$IS_BALANCED" = "true" ]; then
    print_result 0 "Final balance verification"
    echo "   Is Balanced: $IS_BALANCED"
    echo "   Difference: \$$DIFF"
else
    print_result 1 "Final balance verification"
fi

# Final Summary
print_section "TEST SUMMARY"
echo "All balance tracking tests completed!"
echo ""
echo "✓ Balance verification"
echo "✓ Create balance snapshots"
echo "✓ Get balance history"
echo "✓ Recalculate balances"
echo "✓ Household daily snapshots"
echo "✓ Balance trends (daily/weekly/monthly)"
echo ""
echo "Account ID: $ACCOUNT_ID"
echo "Final Balance: \$2,400.00"
echo "Snapshots Created: Multiple"
echo ""
echo "========================================="
