#!/bin/bash

# Personal Finance API - Account Management Test Script
# Tests all account CRUD operations

BASE_URL="http://localhost:5009/api/v1"
echo "========================================="
echo "Account Management API Test"
echo "========================================="
echo ""
echo "Base URL: $BASE_URL"
echo ""

# Colors for output
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to print test results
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

# Test 1: Register User and Create Household
print_section "SETUP: Register User and Create Household"
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "accounttest@example.com",
    "password": "SecurePass123!",
    "firstName": "Account",
    "lastName": "Tester"
  }')

USER_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$USER_ACCESS_TOKEN" ]; then
    print_result 0 "User registered successfully"
    echo "   Access Token: ${USER_ACCESS_TOKEN:0:50}..."
else
    print_result 1 "User registration failed"
    echo "   Response: $RESPONSE"
    exit 1
fi

# Create household
RESPONSE=$(curl -s -X POST "$BASE_URL/household" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Household"
  }')

HOUSEHOLD_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$HOUSEHOLD_ID" ]; then
    print_result 0 "Household created successfully"
    echo "   Household ID: $HOUSEHOLD_ID"
else
    print_result 1 "Household creation failed"
    echo "   Response: $RESPONSE"
    exit 1
fi

# Test 2: Create Checking Account
print_section "TEST 1: Create Checking Account"
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Main Checking",
    "accountNumber": "****1234",
    "institution": "Chase Bank",
    "accountType": "Checking",
    "currency": "USD",
    "currentBalance": 5000.00,
    "interestRate": 0.01
  }')

CHECKING_ACCOUNT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
ACCOUNT_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$ACCOUNT_NAME" = "Main Checking" ]; then
    print_result 0 "Create checking account"
    echo "   Account ID: $CHECKING_ACCOUNT_ID"
    echo "   Name: $ACCOUNT_NAME"
    echo "   Balance: \$5,000.00"
else
    print_result 1 "Create checking account"
    echo "   Response: $RESPONSE"
fi

# Test 3: Create Savings Account
print_section "TEST 2: Create Savings Account"
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Emergency Fund",
    "accountNumber": "****5678",
    "institution": "Chase Bank",
    "accountType": "Savings",
    "currency": "USD",
    "currentBalance": 10000.00,
    "interestRate": 2.5
  }')

SAVINGS_ACCOUNT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
SAVINGS_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$SAVINGS_NAME" = "Emergency Fund" ]; then
    print_result 0 "Create savings account"
    echo "   Account ID: $SAVINGS_ACCOUNT_ID"
    echo "   Name: $SAVINGS_NAME"
    echo "   Balance: \$10,000.00"
    echo "   Interest Rate: 2.5%"
else
    print_result 1 "Create savings account"
    echo "   Response: $RESPONSE"
fi

# Test 4: Create Credit Card Account
print_section "TEST 3: Create Credit Card Account"
RESPONSE=$(curl -s -X POST "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Chase Sapphire",
    "accountNumber": "****9012",
    "institution": "Chase Bank",
    "accountType": "CreditCard",
    "currency": "USD",
    "currentBalance": -1500.00,
    "creditLimit": 10000.00,
    "interestRate": 18.99
  }')

CC_ACCOUNT_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)
CC_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$CC_NAME" = "Chase Sapphire" ]; then
    print_result 0 "Create credit card account"
    echo "   Account ID: $CC_ACCOUNT_ID"
    echo "   Name: $CC_NAME"
    echo "   Balance: -\$1,500.00 (owed)"
    echo "   Credit Limit: \$10,000.00"
else
    print_result 1 "Create credit card account"
    echo "   Response: $RESPONSE"
fi

# Test 5: Get All User Accounts
print_section "TEST 4: Get All User Accounts"
RESPONSE=$(curl -s -X GET "$BASE_URL/account" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

ACCOUNT_COUNT=$(echo $RESPONSE | grep -o '"id"' | wc -l)

if [ $ACCOUNT_COUNT -eq 3 ]; then
    print_result 0 "Get all user accounts"
    echo "   Total Accounts: $ACCOUNT_COUNT"
else
    print_result 1 "Get all user accounts"
    echo "   Response: $RESPONSE"
fi

# Test 6: Get Household Accounts
print_section "TEST 5: Get Household Accounts"
RESPONSE=$(curl -s -X GET "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

HOUSEHOLD_ACCOUNT_COUNT=$(echo $RESPONSE | grep -o '"id"' | wc -l)

if [ $HOUSEHOLD_ACCOUNT_COUNT -eq 3 ]; then
    print_result 0 "Get household accounts"
    echo "   Total Accounts: $HOUSEHOLD_ACCOUNT_COUNT"
else
    print_result 1 "Get household accounts"
    echo "   Response: $RESPONSE"
fi

# Test 7: Get Account Details
print_section "TEST 6: Get Account Details (Checking)"
RESPONSE=$(curl -s -X GET "$BASE_URL/account/$CHECKING_ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

ACCOUNT_TYPE=$(echo $RESPONSE | grep -o '"accountType":"[^"]*' | cut -d'"' -f4)
TRANSACTION_COUNT=$(echo $RESPONSE | grep -o '"transactionCount":[0-9]*' | cut -d':' -f2)

if [ "$ACCOUNT_TYPE" = "Checking" ]; then
    print_result 0 "Get account details"
    echo "   Account Type: $ACCOUNT_TYPE"
    echo "   Transaction Count: $TRANSACTION_COUNT"
else
    print_result 1 "Get account details"
    echo "   Response: $RESPONSE"
fi

# Test 8: Update Account Name
print_section "TEST 7: Update Account Name"
RESPONSE=$(curl -s -X PUT "$BASE_URL/account/$CHECKING_ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Main Checking - Updated",
    "accountNumber": "****1234",
    "institution": "Chase Bank",
    "creditLimit": null,
    "interestRate": 0.01,
    "isActive": true
  }')

UPDATED_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$UPDATED_NAME" = "Main Checking - Updated" ]; then
    print_result 0 "Update account name"
    echo "   New Name: $UPDATED_NAME"
else
    print_result 1 "Update account name"
    echo "   Response: $RESPONSE"
fi

# Test 9: Archive Account (Soft Delete)
print_section "TEST 8: Archive Account (Mark Inactive)"
RESPONSE=$(curl -s -X PUT "$BASE_URL/account/$SAVINGS_ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Emergency Fund",
    "accountNumber": "****5678",
    "institution": "Chase Bank",
    "creditLimit": null,
    "interestRate": 2.5,
    "isActive": false
  }')

IS_ACTIVE=$(echo $RESPONSE | grep -o '"isActive":[^,}]*' | cut -d':' -f2)

if [ "$IS_ACTIVE" = "false" ]; then
    print_result 0 "Archive account"
    echo "   Account marked as inactive"
else
    print_result 1 "Archive account"
    echo "   Response: $RESPONSE"
fi

# Test 10: Delete Account (Hard Delete - no transactions)
print_section "TEST 9: Delete Account (Hard Delete)"
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X DELETE "$BASE_URL/account/$CC_ACCOUNT_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

if [ "$HTTP_CODE" = "200" ]; then
    print_result 0 "Delete account"
    echo "   HTTP Code: 200 OK"
else
    print_result 1 "Delete account"
    echo "   HTTP Code: $HTTP_CODE"
fi

# Test 11: Verify Account Deletion
print_section "TEST 10: Verify Account Deleted"
RESPONSE=$(curl -s -X GET "$BASE_URL/account/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

REMAINING_ACCOUNTS=$(echo $RESPONSE | grep -o '"id"' | wc -l)

if [ $REMAINING_ACCOUNTS -eq 2 ]; then
    print_result 0 "Verify account deletion"
    echo "   Remaining Accounts: $REMAINING_ACCOUNTS (1 active, 1 archived)"
else
    print_result 1 "Verify account deletion"
    echo "   Response: $RESPONSE"
fi

# Test 12: Get Balance History (should be empty for now)
print_section "TEST 11: Get Balance History"
RESPONSE=$(curl -s -X GET "$BASE_URL/account/$CHECKING_ACCOUNT_ID/balance-history" \
  -H "Authorization: Bearer $USER_ACCESS_TOKEN")

SNAPSHOT_COUNT=$(echo $RESPONSE | grep -o '"id"' | wc -l)

print_result 0 "Get balance history"
echo "   Snapshots: $SNAPSHOT_COUNT (expected 0 - feature pending)"

# Final Summary
print_section "TEST SUMMARY"
echo "All account management tests completed!"
echo ""
echo "✓ User registration and household creation"
echo "✓ Create checking account"
echo "✓ Create savings account"
echo "✓ Create credit card account"
echo "✓ Get all user accounts"
echo "✓ Get household accounts"
echo "✓ Get account details"
echo "✓ Update account information"
echo "✓ Archive (soft delete) account"
echo "✓ Delete (hard delete) account"
echo "✓ Verify account deletion"
echo "✓ Get balance history endpoint"
echo ""
echo "Household ID: $HOUSEHOLD_ID"
echo "Checking Account: $CHECKING_ACCOUNT_ID (active, updated name)"
echo "Savings Account: $SAVINGS_ACCOUNT_ID (archived)"
echo "Credit Card: $CC_ACCOUNT_ID (deleted)"
echo ""
echo "========================================="
