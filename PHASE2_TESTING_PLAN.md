# Phase 2 Testing & Validation Plan

**Date**: February 17, 2026
**Scope**: Complete testing of Phase 2 features (Weeks 4-7)

---

## Testing Strategy

### 1. Manual End-to-End Testing
- Test complete user flows from frontend through backend
- Verify data integrity and consistency
- Test authorization and security
- Cross-browser testing (Chrome, Firefox, Edge)

### 2. Backend API Testing
- Test all API endpoints with automated scripts
- Verify response formats and status codes
- Test error handling and validation
- Test authorization and household scoping

### 3. Backend Unit Testing (Optional for this phase)
- AccountService unit tests
- TransactionService unit tests
- BalanceService unit tests
- Target: 70% code coverage

### 4. Frontend Testing (Optional for this phase)
- Component testing with React Testing Library
- Store logic testing
- Utility function testing
- Target: 60% code coverage

---

## Manual Test Plan

### Prerequisites
- ✅ Backend API running on http://localhost:5009
- ✅ Frontend dev server running on http://localhost:5173
- ✅ Fresh database (or known state)

---

## Test Suite 1: Authentication & User Management

### TC1.1: User Registration (Frontend)
**Steps**:
1. Navigate to http://localhost:5173
2. Verify redirect to /login
3. Click "Sign up" link
4. Fill registration form:
   - First Name: "Test"
   - Last Name: "User"
   - Email: "testuser@example.com"
   - Password: "SecurePass123!"
   - Confirm Password: "SecurePass123!"
5. Click "Create Account"

**Expected Results**:
- ✅ Form validates password strength
- ✅ Registration succeeds
- ✅ Toast notification shows success
- ✅ Auto-redirect to dashboard
- ✅ User is logged in

### TC1.2: User Login (Frontend)
**Steps**:
1. Logout if logged in
2. Navigate to /login
3. Enter credentials:
   - Email: "testuser@example.com"
   - Password: "SecurePass123!"
4. Click "Sign In"

**Expected Results**:
- ✅ Login succeeds
- ✅ Toast notification shows success
- ✅ Redirect to dashboard
- ✅ Header shows user name

### TC1.3: Invalid Login (Frontend)
**Steps**:
1. Navigate to /login
2. Enter invalid credentials
3. Click "Sign In"

**Expected Results**:
- ✅ Login fails
- ✅ Error message displayed
- ✅ No redirect
- ✅ Form remains usable

### TC1.4: Protected Route Access
**Steps**:
1. Logout
2. Try to access http://localhost:5173/accounts directly

**Expected Results**:
- ✅ Redirect to /login
- ✅ Not able to access protected content

### TC1.5: Token Refresh
**Steps**:
1. Login
2. Wait for token to expire (or manually expire in localStorage)
3. Make an API request (navigate to accounts)

**Expected Results**:
- ✅ Token refreshes automatically
- ✅ Request succeeds
- ✅ No logout or error

---

## Test Suite 2: Household Management

### TC2.1: Create First Household (Frontend + Backend)
**Steps**:
1. Login as new user
2. Observe dashboard
3. Check household selector in header

**Expected Results**:
- ✅ User is automatically added to a default household (or can create one)
- ✅ Household selector shows household name
- ✅ Dashboard displays household name

### TC2.2: Household API Tests
**Run backend test**:
```bash
cd "C:\Code\exp2\personal Finance"
bash test-household.sh
```

**Expected Results**:
- ✅ All household tests pass
- ✅ CRUD operations work
- ✅ Member management works
- ✅ Authorization enforced

---

## Test Suite 3: Account Management

### TC3.1: Account API Tests
**Run backend test**:
```bash
cd "C:\Code\exp2\personal Finance"
bash test-accounts.sh
```

**Expected Results**:
- ✅ All 11 account tests pass
- ✅ Account CRUD works
- ✅ Account types (Checking, Savings, CreditCard) work
- ✅ Balance tracking works
- ✅ Authorization enforced (household scoping)

### TC3.2: View Accounts Page (Frontend)
**Steps**:
1. Login
2. Navigate to /accounts
3. Observe page content

**Expected Results**:
- ✅ Accounts page loads
- ✅ "Add Account" button visible
- ✅ Empty state message if no accounts
- ✅ Sidebar shows "Accounts" as active

### TC3.3: Create Account (Manual API Test)
**Test with curl**:
```bash
# Get token from browser localStorage
# POST to create checking account
curl -X POST http://localhost:5009/api/v1/account/household/{householdId} \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Checking",
    "accountType": "Checking",
    "currentBalance": 1000.00
  }'
```

**Expected Results**:
- ✅ Account created successfully
- ✅ Returns account ID
- ✅ Balance is set correctly

---

## Test Suite 4: Transaction Management

### TC4.1: Transaction API Tests
**Run backend test**:
```bash
cd "C:\Code\exp2\personal Finance"
bash test-transactions.sh
```

**Expected Results**:
- ✅ All 16 transaction tests pass
- ✅ Transaction CRUD works
- ✅ Categories work
- ✅ Transfers link correctly
- ✅ Pagination works
- ✅ Filtering works
- ✅ Balance updates automatically

### TC4.2: View Transactions Page (Frontend)
**Steps**:
1. Login
2. Navigate to /transactions
3. Observe page content

**Expected Results**:
- ✅ Transactions page loads
- ✅ "Add Transaction" button visible
- ✅ Empty state message if no transactions
- ✅ Sidebar shows "Transactions" as active

### TC4.3: Transfer Between Accounts Test
**Verify from backend test**:
- ✅ Transfer creates two linked transactions
- ✅ From account balance decreases
- ✅ To account balance increases
- ✅ Transfer ID links both transactions

---

## Test Suite 5: Balance Tracking

### TC5.1: Balance Tracking API Tests
**Run backend test**:
```bash
cd "C:\Code\exp2\personal Finance"
bash test-balance.sh
```

**Expected Results**:
- ✅ All 9 balance tests pass
- ✅ Balance verification works (detects discrepancies)
- ✅ Balance snapshots created
- ✅ Balance history retrieved
- ✅ Balance recalculation works
- ✅ Household daily snapshots work
- ✅ Trend analysis works (daily/weekly/monthly)

### TC5.2: Balance Integrity Test
**Steps**:
1. Create account with initial balance $1000
2. Add transaction: +$500 (income)
3. Add transaction: -$200 (expense)
4. Verify balance endpoint

**Expected Results**:
- ✅ Current balance = $1,300
- ✅ Calculated balance matches
- ✅ Balance verification returns isBalanced: true

---

## Test Suite 6: Frontend Integration

### TC6.1: Dashboard Display
**Steps**:
1. Login
2. View dashboard
3. Check all elements

**Expected Results**:
- ✅ Dashboard shows active household name
- ✅ Summary cards display (even if $0.00)
- ✅ Recent transactions widget shows
- ✅ No console errors

### TC6.2: Navigation Flow
**Steps**:
1. Click each sidebar link:
   - Dashboard
   - Accounts
   - Transactions
   - Settings

**Expected Results**:
- ✅ Each page loads without error
- ✅ Active link highlights correctly
- ✅ URL changes correctly
- ✅ No console errors

### TC6.3: Household Selector
**Steps**:
1. Login as user with multiple households
2. Open household selector dropdown
3. Switch households

**Expected Results**:
- ✅ Dropdown shows all households
- ✅ Switching works
- ✅ Selection persists on refresh
- ✅ Dashboard updates to show new household name

### TC6.4: User Menu
**Steps**:
1. Click user avatar/name in header
2. Verify menu opens
3. Check user info display
4. Click logout

**Expected Results**:
- ✅ Menu opens on click
- ✅ Shows user name and email
- ✅ Logout button visible
- ✅ Logout redirects to login page
- ✅ Tokens cleared from localStorage

---

## Test Suite 7: Authorization & Security

### TC7.1: Household Data Isolation
**Steps**:
1. Create User A with Household A
2. Create User B with Household B
3. User A creates account in Household A
4. User B tries to access User A's account (via API)

**Expected Results**:
- ✅ User B gets 403 Forbidden
- ✅ Cannot access other household's data
- ✅ Authorization enforced at API level

### TC7.2: Role-Based Access Control
**Steps**:
1. Create household with Owner
2. Add member as Viewer
3. Viewer tries to create account
4. Viewer tries to delete transaction

**Expected Results**:
- ✅ Viewer can read data
- ✅ Viewer cannot create/edit/delete
- ✅ Returns 403 Forbidden for write operations

### TC7.3: JWT Token Validation
**Steps**:
1. Login and get token
2. Modify token in browser localStorage
3. Make API request

**Expected Results**:
- ✅ Invalid token rejected
- ✅ 401 Unauthorized returned
- ✅ User logged out

---

## Test Suite 8: Error Handling

### TC8.1: Network Error Handling (Frontend)
**Steps**:
1. Stop backend API
2. Try to login from frontend

**Expected Results**:
- ✅ Error message displayed
- ✅ No crash or blank screen
- ✅ User can retry

### TC8.2: Validation Errors (Frontend)
**Steps**:
1. Registration form with weak password
2. Submit form

**Expected Results**:
- ✅ Validation error shown
- ✅ Explains password requirements
- ✅ Form submission prevented

### TC8.3: API Validation Errors
**Steps**:
1. POST invalid data to API (e.g., negative balance)

**Expected Results**:
- ✅ Returns 400 Bad Request
- ✅ Returns validation error messages
- ✅ No data persisted

---

## Test Suite 9: Performance

### TC9.1: API Response Times
**Measure**:
- Account list endpoint
- Transaction list endpoint (with 100+ transactions)
- Dashboard summary endpoint

**Expected Results**:
- ✅ Response time < 500ms
- ✅ Pagination loads quickly
- ✅ No timeouts

### TC9.2: Frontend Load Times
**Measure**:
- Initial page load
- Dashboard render
- Navigation between pages

**Expected Results**:
- ✅ Initial load < 3 seconds
- ✅ Dashboard renders < 2 seconds
- ✅ Navigation instant (client-side routing)

---

## Test Suite 10: Cross-Browser Testing

### TC10.1: Chrome
- ✅ All features work
- ✅ Styling correct
- ✅ No console errors

### TC10.2: Firefox
- ✅ All features work
- ✅ Styling correct
- ✅ No console errors

### TC10.3: Edge
- ✅ All features work
- ✅ Styling correct
- ✅ No console errors

---

## Test Suite 11: Responsive Design

### TC11.1: Desktop (1920x1080)
- ✅ Layout looks correct
- ✅ No overflow or wrapping issues

### TC11.2: Tablet (768x1024)
- ✅ Layout adapts
- ✅ Sidebar and content readable

### TC11.3: Mobile (375x667)
- ✅ Layout stacks vertically
- ✅ Touch targets large enough
- ✅ Text readable

---

## Success Criteria

### Backend
- ✅ All automated tests pass (account, transaction, balance, household)
- ✅ 0 critical bugs
- ✅ Authorization enforced on all endpoints
- ✅ API response times < 500ms
- ✅ Proper error handling and validation

### Frontend
- ✅ All user flows work end-to-end
- ✅ No console errors or warnings
- ✅ Protected routes secured
- ✅ Error messages clear and helpful
- ✅ Responsive on desktop/tablet/mobile
- ✅ Cross-browser compatible

### Integration
- ✅ Frontend successfully communicates with backend
- ✅ Authentication flow works (register, login, logout, refresh)
- ✅ Data persists correctly
- ✅ Real-time balance updates work

---

## Test Execution Log

**Date**: _____________
**Tester**: _____________

| Test ID | Status | Notes |
|---------|--------|-------|
| TC1.1   |        |       |
| TC1.2   |        |       |
| TC1.3   |        |       |
| TC1.4   |        |       |
| TC1.5   |        |       |
| TC2.1   |        |       |
| TC2.2   |        |       |
| TC3.1   |        |       |
| TC3.2   |        |       |
| TC3.3   |        |       |
| TC4.1   |        |       |
| TC4.2   |        |       |
| TC4.3   |        |       |
| TC5.1   |        |       |
| TC5.2   |        |       |
| TC6.1   |        |       |
| TC6.2   |        |       |
| TC6.3   |        |       |
| TC6.4   |        |       |
| TC7.1   |        |       |
| TC7.2   |        |       |
| TC7.3   |        |       |
| TC8.1   |        |       |
| TC8.2   |        |       |
| TC8.3   |        |       |
| TC9.1   |        |       |
| TC9.2   |        |       |
| TC10.1  |        |       |
| TC10.2  |        |       |
| TC10.3  |        |       |
| TC11.1  |        |       |
| TC11.2  |        |       |
| TC11.3  |        |       |

---

## Issues Found

| ID | Severity | Description | Status |
|----|----------|-------------|--------|
|    |          |             |        |

**Severity Levels**: Critical, High, Medium, Low

---

## Test Summary

- **Total Tests**: 32
- **Passed**: ___
- **Failed**: ___
- **Blocked**: ___
- **Pass Rate**: ___%

**Overall Status**: ☐ Pass ☐ Fail ☐ Blocked

**Sign-off**: _______________ Date: _______________
