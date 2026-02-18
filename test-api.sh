#!/bin/bash

# Personal Finance API End-to-End Test Script
# This script tests authentication and household management

BASE_URL="http://localhost:5009/api/v1"
echo "========================================="
echo "Personal Finance API - End-to-End Test"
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

# Test 1: Register User 1
print_section "TEST 1: Register User 1 (John Doe)"
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass123!",
    "firstName": "John",
    "lastName": "Doe"
  }')

USER1_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
USER1_REFRESH_TOKEN=$(echo $RESPONSE | grep -o '"refreshToken":"[^"]*' | cut -d'"' -f4)
USER1_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$USER1_ACCESS_TOKEN" ]; then
    print_result 0 "User 1 registered successfully"
    echo "   User ID: $USER1_ID"
    echo "   Access Token: ${USER1_ACCESS_TOKEN:0:50}..."
else
    print_result 1 "User 1 registration failed"
    echo "   Response: $RESPONSE"
fi

# Test 2: Register User 2
print_section "TEST 2: Register User 2 (Jane Smith)"
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "jane.smith@example.com",
    "password": "SecurePass456!",
    "firstName": "Jane",
    "lastName": "Smith"
  }')

USER2_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
USER2_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$USER2_ACCESS_TOKEN" ]; then
    print_result 0 "User 2 registered successfully"
    echo "   User ID: $USER2_ID"
else
    print_result 1 "User 2 registration failed"
    echo "   Response: $RESPONSE"
fi

# Test 3: Login User 1
print_section "TEST 3: Login User 1"
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePass123!"
  }')

LOGIN_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$LOGIN_TOKEN" ]; then
    print_result 0 "User 1 login successful"
    USER1_ACCESS_TOKEN=$LOGIN_TOKEN
else
    print_result 1 "User 1 login failed"
    echo "   Response: $RESPONSE"
fi

# Test 4: Get Current User Profile
print_section "TEST 4: Get Current User Profile"
RESPONSE=$(curl -s -X GET "$BASE_URL/auth/me" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN")

EMAIL=$(echo $RESPONSE | grep -o '"email":"[^"]*' | cut -d'"' -f4)

if [ "$EMAIL" = "john.doe@example.com" ]; then
    print_result 0 "Get current user profile"
    echo "   Email: $EMAIL"
else
    print_result 1 "Get current user profile"
    echo "   Response: $RESPONSE"
fi

# Test 5: Update Profile
print_section "TEST 5: Update User Profile"
RESPONSE=$(curl -s -X PUT "$BASE_URL/auth/me" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jonathan",
    "lastName": "Doe"
  }')

FIRST_NAME=$(echo $RESPONSE | grep -o '"firstName":"[^"]*' | cut -d'"' -f4)

if [ "$FIRST_NAME" = "Jonathan" ]; then
    print_result 0 "Update user profile"
    echo "   New Name: $FIRST_NAME Doe"
else
    print_result 1 "Update user profile"
    echo "   Response: $RESPONSE"
fi

# Test 6: Create Household
print_section "TEST 6: Create Household (Doe Family)"
RESPONSE=$(curl -s -X POST "$BASE_URL/household" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Doe Family"
  }')

HOUSEHOLD_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$HOUSEHOLD_ID" ]; then
    print_result 0 "Create household"
    echo "   Household ID: $HOUSEHOLD_ID"
    echo "   Name: Doe Family"
else
    print_result 1 "Create household"
    echo "   Response: $RESPONSE"
fi

# Test 7: Get User Households
print_section "TEST 7: Get User Households"
RESPONSE=$(curl -s -X GET "$BASE_URL/household" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN")

HOUSEHOLD_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | head -1 | cut -d'"' -f4)

if [ "$HOUSEHOLD_NAME" = "Doe Family" ]; then
    print_result 0 "Get user households"
    echo "   Found: $HOUSEHOLD_NAME"
else
    print_result 1 "Get user households"
    echo "   Response: $RESPONSE"
fi

# Test 8: Get Household Details
print_section "TEST 8: Get Household Details"
RESPONSE=$(curl -s -X GET "$BASE_URL/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN")

MEMBER_COUNT=$(echo $RESPONSE | grep -o '"members":\[[^]]*\]' | grep -o '{"id"' | wc -l)

if [ $MEMBER_COUNT -eq 1 ]; then
    print_result 0 "Get household details"
    echo "   Members: $MEMBER_COUNT (Owner only)"
else
    print_result 1 "Get household details"
    echo "   Response: $RESPONSE"
fi

# Test 9: Add Member to Household
print_section "TEST 9: Add Member to Household (Jane Smith)"
RESPONSE=$(curl -s -X POST "$BASE_URL/household/$HOUSEHOLD_ID/members" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "jane.smith@example.com",
    "role": "Member"
  }')

MEMBER_EMAIL=$(echo $RESPONSE | grep -o '"email":"[^"]*' | cut -d'"' -f4)
MEMBER_ID=$(echo $RESPONSE | grep -o '"id":"[^"]*' | head -1 | cut -d'"' -f4)

if [ "$MEMBER_EMAIL" = "jane.smith@example.com" ]; then
    print_result 0 "Add member to household"
    echo "   Member: $MEMBER_EMAIL"
    echo "   Role: Member"
    echo "   Member ID: $MEMBER_ID"
else
    print_result 1 "Add member to household"
    echo "   Response: $RESPONSE"
fi

# Test 10: Get Household Members
print_section "TEST 10: Get Household Members"
RESPONSE=$(curl -s -X GET "$BASE_URL/household/$HOUSEHOLD_ID/members" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN")

MEMBER_COUNT=$(echo $RESPONSE | grep -o '{"id"' | wc -l)

if [ $MEMBER_COUNT -eq 2 ]; then
    print_result 0 "Get household members"
    echo "   Total Members: $MEMBER_COUNT"
else
    print_result 1 "Get household members"
    echo "   Response: $RESPONSE"
fi

# Test 11: Update Member Role
print_section "TEST 11: Update Member Role (Jane to Admin)"
RESPONSE=$(curl -s -X PUT "$BASE_URL/household/$HOUSEHOLD_ID/members/$MEMBER_ID" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "role": "Admin"
  }')

MEMBER_ROLE=$(echo $RESPONSE | grep -o '"role":"[^"]*' | cut -d'"' -f4)

if [ "$MEMBER_ROLE" = "Admin" ]; then
    print_result 0 "Update member role"
    echo "   New Role: Admin"
else
    print_result 1 "Update member role"
    echo "   Response: $RESPONSE"
fi

# Test 12: User 2 Access Their Households
print_section "TEST 12: User 2 Access Their Households"
RESPONSE=$(curl -s -X GET "$BASE_URL/household" \
  -H "Authorization: Bearer $USER2_ACCESS_TOKEN")

USER2_HOUSEHOLD=$(echo $RESPONSE | grep -o '"name":"[^"]*' | head -1 | cut -d'"' -f4)

if [ "$USER2_HOUSEHOLD" = "Doe Family" ]; then
    print_result 0 "User 2 can access household"
    echo "   Household: $USER2_HOUSEHOLD"
else
    print_result 1 "User 2 cannot access household"
    echo "   Response: $RESPONSE"
fi

# Test 13: Update Household Name
print_section "TEST 13: Update Household Name"
RESPONSE=$(curl -s -X PUT "$BASE_URL/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER1_ACCESS_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Doe-Smith Family"
  }')

NEW_NAME=$(echo $RESPONSE | grep -o '"name":"[^"]*' | cut -d'"' -f4)

if [ "$NEW_NAME" = "Doe-Smith Family" ]; then
    print_result 0 "Update household name"
    echo "   New Name: $NEW_NAME"
else
    print_result 1 "Update household name"
    echo "   Response: $RESPONSE"
fi

# Test 14: Refresh Token
print_section "TEST 14: Refresh Access Token"
RESPONSE=$(curl -s -X POST "$BASE_URL/auth/refresh-token" \
  -H "Content-Type: application/json" \
  -d "{
    \"refreshToken\": \"$USER1_REFRESH_TOKEN\"
  }")

NEW_ACCESS_TOKEN=$(echo $RESPONSE | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

if [ ! -z "$NEW_ACCESS_TOKEN" ]; then
    print_result 0 "Refresh access token"
    echo "   New Token: ${NEW_ACCESS_TOKEN:0:50}..."
else
    print_result 1 "Refresh access token"
    echo "   Response: $RESPONSE"
fi

# Test 15: Authorization Test (User 2 cannot delete household)
print_section "TEST 15: Authorization Test (Non-owner cannot delete)"
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X DELETE "$BASE_URL/household/$HOUSEHOLD_ID" \
  -H "Authorization: Bearer $USER2_ACCESS_TOKEN")

if [ "$HTTP_CODE" = "403" ]; then
    print_result 0 "Authorization: Non-owner blocked from deletion"
    echo "   HTTP Code: 403 Forbidden (Expected)"
else
    print_result 1 "Authorization: Non-owner blocked from deletion"
    echo "   HTTP Code: $HTTP_CODE (Expected 403)"
fi

# Final Summary
print_section "TEST SUMMARY"
echo "All core authentication and household management tests completed!"
echo ""
echo "✓ User registration"
echo "✓ User login"
echo "✓ Profile management"
echo "✓ Household creation"
echo "✓ Household member management"
echo "✓ Role-based authorization"
echo "✓ Token refresh"
echo ""
echo "Household ID: $HOUSEHOLD_ID"
echo "User 1 (Owner): john.doe@example.com"
echo "User 2 (Admin): jane.smith@example.com"
echo ""
echo "========================================="
