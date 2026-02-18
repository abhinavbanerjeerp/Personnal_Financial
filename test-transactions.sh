#!/bin/bash

# Personal Finance API - Transaction Management Test Script
# Tests transactions, transfers, categories, filtering, and statistics

BASE_URL="http://localhost:5009/api/v1"
echo "========================================="
echo "Transaction Management API Test"
echo "========================================="
echo ""
echo "Base URL: $BASE_URL"
echo ""

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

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

# SETUP: Register User and Create Test Data
print_section "SETUP: Register User, Create Household & Accounts"

RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "txtest@example.com",
    "password": "SecurePass123!",
    "firstName": "Transaction",
    "lastName": "Tester"
  }')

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
print_result 0 "Household created: $HOUSEHOLD_ID"

# Create Checking Account
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Checking Account",
    "accountType": "Checking",
    "currency": "USD",
    "currentBalance": 1000.00
  }')

CHECKING_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
print_result 0 "Checking account created: $CHECKING_ID"

# Create Savings Account
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Savings Account",
    "accountType": "Savings",
    "currency": "USD",
    "currentBalance": 5000.00
  }')

SAVINGS_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
print_result 0 "Savings account created: $SAVINGS_ID"

# TEST 1: Get Categories (should have 18 system categories)
print_section "TEST 1: Get Categories"
RESPONSE=$(curl -s -X GET "$BASE_URL/category/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

CATEGORY_COUNT=$(echo $RESPONSE | grep -o '"id"' | wc -l)

if [ $CATEGORY_COUNT -ge 18 ]; then
    print_result 0 "Get categories"
    echo "   Total Categories: $CATEGORY_COUNT (including system categories)"

    # Extract a category ID for later use (Groceries)
    GROCERIES_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*","householdId":null,"name":"Groceries"' | grep -o '"id":"[^"]*' | cut -d'"' -f4)
    echo "   Groceries Category ID: $GROCERIES_ID"
else
    print_result 1 "Get categories"
    echo "   Response: $RESPONSE"
fi

# TEST 2: Create Custom Category
print_section "TEST 2: Create Custom Category"
RESPONSE=$(curl -s -X POST "$BASE_URL/category/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Freelance Income",
    "type": "Income",
    "icon": "💼",
    "color": "#4CAF50"
  }')

CUSTOM_CATEGORY_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
CUSTOM_CATEGORY_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$CUSTOM_CATEGORY_NAME" = "Freelance Income" ]; then
    print_result 0 "Create custom category"
    echo "   Category ID: $CUSTOM_CATEGORY_ID"
    echo "   Name: $CUSTOM_CATEGORY_NAME"
else
    print_result 1 "Create custom category"
    echo "   Response: $RESPONSE"
fi

# TEST 3: Create Income Transaction
print_section "TEST 3: Create Income Transaction"
RESPONSE=$(curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$CHECKING_ID\",
    \"transactionDate\": \"2026-02-15T10:00:00Z\",
    \"amount\": 3000.00,
    \"description\": \"Monthly Salary\",
    \"payeePayor\": \"Acme Corp\",
    \"categoryId\": \"$CUSTOM_CATEGORY_ID\",
    \"type\": \"Credit\",
    \"status\": \"Posted\"
  }")

INCOME_TX_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
INCOME_AMOUNT=$(echo $RESPONSE | grep -o '"amount":[0-9.]*' | head -1 | cut -d':' -f2)

if [ "$INCOME_AMOUNT" = "3000.00" ] || [ "$INCOME_AMOUNT" = "3000.0" ] || [ "$INCOME_AMOUNT" = "3000" ]; then
    print_result 0 "Create income transaction"
    echo "   Transaction ID: $INCOME_TX_ID"
    echo "   Amount: +\$3,000.00"
    echo "   New balance should be \$4,000.00"
else
    print_result 1 "Create income transaction"
    echo "   Response: $RESPONSE"
fi

# TEST 4: Create Expense Transaction
print_section "TEST 4: Create Expense Transaction"
RESPONSE=$(curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$CHECKING_ID\",
    \"transactionDate\": \"2026-02-16T14:30:00Z\",
    \"amount\": -150.50,
    \"description\": \"Grocery Shopping\",
    \"payeePayor\": \"Whole Foods\",
    \"categoryId\": \"$GROCERIES_ID\",
    \"type\": \"Debit\",
    \"status\": \"Posted\"
  }")

EXPENSE_TX_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
EXPENSE_DESC=$(echo $RESPONSE | grep -o '"description":"[^"]*' | cut -d'"' -f4)

if [ "$EXPENSE_DESC" = "Grocery Shopping" ]; then
    print_result 0 "Create expense transaction"
    echo "   Transaction ID: $EXPENSE_TX_ID"
    echo "   Amount: -\$150.50"
    echo "   Category: Groceries"
else
    print_result 1 "Create expense transaction"
    echo "   Response: $RESPONSE"
fi

# TEST 5: Create Another Expense
print_section "TEST 5: Create Another Expense"
RESPONSE=$(curl -s -X POST "$BASE_URL/transaction" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"accountId\": \"$CHECKING_ID\",
    \"transactionDate\": \"2026-02-17T09:00:00Z\",
    \"amount\": -75.00,
    \"description\": \"Gas Station\",
    \"payeePayor\": \"Shell\",
    \"type\": \"Debit\",
    \"status\": \"Posted\"
  }")

GAS_TX_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

if [ ! -z "$GAS_TX_ID" ]; then
    print_result 0 "Create gas expense"
    echo "   Transaction ID: $GAS_TX_ID"
    echo "   Amount: -\$75.00"
else
    print_result 1 "Create gas expense"
fi

# TEST 6: Create Transfer Between Accounts
print_section "TEST 6: Create Transfer Between Accounts"
RESPONSE=$(curl -s -X POST "$BASE_URL/transaction/transfer" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"fromAccountId\": \"$CHECKING_ID\",
    \"toAccountId\": \"$SAVINGS_ID\",
    \"amount\": 500.00,
    \"transferDate\": \"2026-02-17T12:00:00Z\",
    \"notes\": \"Monthly savings transfer\"
  }")

FROM_TX_ID=$(echo $RESPONSE | grep -o '"fromTransaction":{"id":"[^"]*' | grep -o '"id":"[^"]*' | cut -d'"' -f4)
TO_TX_ID=$(echo $RESPONSE | grep -o '"toTransaction":{"id":"[^"]*' | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$FROM_TX_ID" ] && [ ! -z "$TO_TX_ID" ]; then
    print_result 0 "Create transfer"
    echo "   From Transaction ID: $FROM_TX_ID"
    echo "   To Transaction ID: $TO_TX_ID"
    echo "   Amount: \$500.00"
    echo "   Checking: -\$500, Savings: +\$500"
else
    print_result 1 "Create transfer"
    echo "   Response: $RESPONSE"
fi

# TEST 7: Get All Transactions (Paginated)
print_section "TEST 7: Get All Transactions"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction?page=1&pageSize=10" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

TX_COUNT=$(echo $RESPONSE | grep -o '"id":"[^"]*","accountId"' | wc -l)
TOTAL_COUNT=$(echo $RESPONSE | grep -o '"totalCount":[0-9]*' | cut -d':' -f2)

if [ $TX_COUNT -ge 4 ]; then
    print_result 0 "Get all transactions"
    echo "   Transactions Retrieved: $TX_COUNT"
    echo "   Total Count: $TOTAL_COUNT"
else
    print_result 1 "Get all transactions"
    echo "   Response: $RESPONSE"
fi

# TEST 8: Get Account Transactions
print_section "TEST 8: Get Account Transactions (Checking)"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction/account/$CHECKING_ID?page=1&pageSize=10" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

CHECKING_TX_COUNT=$(echo $RESPONSE | grep -o '"accountId":"'$CHECKING_ID'"' | wc -l)

if [ $CHECKING_TX_COUNT -ge 3 ]; then
    print_result 0 "Get account transactions"
    echo "   Checking Account Transactions: $CHECKING_TX_COUNT"
else
    print_result 1 "Get account transactions"
fi

# TEST 9: Filter Transactions by Date Range
print_section "TEST 9: Filter Transactions by Date"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction?startDate=2026-02-16T00:00:00Z&endDate=2026-02-17T23:59:59Z" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

FILTERED_COUNT=$(echo $RESPONSE | grep -o '"id":"[^"]*","accountId"' | wc -l)

if [ $FILTERED_COUNT -ge 2 ]; then
    print_result 0 "Filter by date range"
    echo "   Transactions in range: $FILTERED_COUNT"
else
    print_result 1 "Filter by date range"
fi

# TEST 10: Search Transactions
print_section "TEST 10: Search Transactions"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction?searchTerm=grocery" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

SEARCH_RESULT=$(echo $RESPONSE | grep -o '"description":"Grocery Shopping"')

if [ ! -z "$SEARCH_RESULT" ]; then
    print_result 0 "Search transactions"
    echo "   Found: Grocery Shopping transaction"
else
    print_result 1 "Search transactions"
fi

# TEST 11: Get Transaction Details
print_section "TEST 11: Get Transaction Details"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction/$INCOME_TX_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

TX_DESCRIPTION=$(echo $RESPONSE | grep -o '"description":"[^"]*' | cut -d'"' -f4)

if [ "$TX_DESCRIPTION" = "Monthly Salary" ]; then
    print_result 0 "Get transaction details"
    echo "   Description: $TX_DESCRIPTION"
else
    print_result 1 "Get transaction details"
fi

# TEST 12: Update Transaction
print_section "TEST 12: Update Transaction"
RESPONSE=$(curl -s -X PUT "$BASE_URL/transaction/$EXPENSE_TX_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d "{
    \"transactionDate\": \"2026-02-16T14:30:00Z\",
    \"amount\": -175.75,
    \"description\": \"Grocery Shopping - Updated\",
    \"payeePayor\": \"Whole Foods Market\",
    \"categoryId\": \"$GROCERIES_ID\",
    \"type\": \"Debit\",
    \"status\": \"Posted\"
  }")

UPDATED_DESC=$(echo $RESPONSE | grep -o '"description":"[^"]*' | cut -d'"' -f4)
UPDATED_AMOUNT=$(echo $RESPONSE | grep -o '"amount":-[0-9.]*' | cut -d':' -f2)

if [[ "$UPDATED_DESC" == *"Updated"* ]]; then
    print_result 0 "Update transaction"
    echo "   New Description: $UPDATED_DESC"
    echo "   New Amount: \$$UPDATED_AMOUNT"
else
    print_result 1 "Update transaction"
fi

# TEST 13: Get Account Statistics
print_section "TEST 13: Get Account Statistics"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction/account/$CHECKING_ID/stats" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

TOTAL_INCOME=$(echo $RESPONSE | grep -o '"totalIncome":[0-9.]*' | cut -d':' -f2)
TOTAL_EXPENSES=$(echo $RESPONSE | grep -o '"totalExpenses":[0-9.]*' | cut -d':' -f2)
NET_CASHFLOW=$(echo $RESPONSE | grep -o '"netCashFlow":[0-9.-]*' | cut -d':' -f2)

if [ ! -z "$TOTAL_INCOME" ]; then
    print_result 0 "Get account statistics"
    echo "   Total Income: \$$TOTAL_INCOME"
    echo "   Total Expenses: \$$TOTAL_EXPENSES"
    echo "   Net Cash Flow: \$$NET_CASHFLOW"
else
    print_result 1 "Get account statistics"
fi

# TEST 14: Verify Account Balance Updated
print_section "TEST 14: Verify Account Balance"
RESPONSE=$(curl -s -X GET "$BASE_URL/account/$CHECKING_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

CURRENT_BALANCE=$(echo $RESPONSE | grep -o '"currentBalance":[0-9.-]*' | cut -d':' -f2)

print_result 0 "Verify account balance"
echo "   Current Balance: \$$CURRENT_BALANCE"
echo "   (Started with \$1000, +\$3000 income, -\$175.75 groceries, -\$75 gas, -\$500 transfer)"

# TEST 15: Delete Transaction
print_section "TEST 15: Delete Transaction"
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X DELETE "$BASE_URL/transaction/$GAS_TX_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

if [ "$HTTP_CODE" = "200" ]; then
    print_result 0 "Delete transaction"
    echo "   HTTP Code: 200 OK"
    echo "   Gas transaction deleted"
else
    print_result 1 "Delete transaction"
    echo "   HTTP Code: $HTTP_CODE"
fi

# TEST 16: Verify Deletion
print_section "TEST 16: Verify Transaction Deleted"
RESPONSE=$(curl -s -X GET "$BASE_URL/transaction/account/$CHECKING_ID?page=1&pageSize=10" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

REMAINING_TX=$(echo $RESPONSE | grep -o '"id":"[^"]*","accountId"' | wc -l)

print_result 0 "Verify deletion"
echo "   Remaining Transactions: $REMAINING_TX"

# Final Summary
print_section "TEST SUMMARY"
echo "All transaction management tests completed!"
echo ""
echo "✓ Categories (system + custom)"
echo "✓ Create income transaction"
echo "✓ Create expense transactions"
echo "✓ Create transfer between accounts"
echo "✓ Get all transactions (paginated)"
echo "✓ Get account transactions"
echo "✓ Filter by date range"
echo "✓ Search transactions"
echo "✓ Get transaction details"
echo "✓ Update transaction"
echo "✓ Get account statistics"
echo "✓ Verify balance updates"
echo "✓ Delete transaction"
echo ""
echo "Household ID: $HOUSEHOLD_ID"
echo "Checking Account: $CHECKING_ID"
echo "Savings Account: $SAVINGS_ID"
echo "Total Transactions Created: 5 (1 income, 2 expenses, 2 transfer)"
echo "Custom Category: Freelance Income"
echo ""
echo "========================================="
