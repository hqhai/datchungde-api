# MuaChungKhum API Documentation

## Base Configuration

### Local Development URLs
- **HTTP**: `http://localhost:5110`
- **HTTPS**: `https://localhost:7102`
- **Swagger UI**: `http://localhost:5110/swagger`

### Database
- **MongoDB**: `mongodb://localhost:27017`
- **Database Name**: `muachungkhum`

### Authentication
- JWT Bearer Token authentication is required for most endpoints (except Auth endpoints marked as `[AllowAnonymous]`)
- Token expiry: 60 minutes
- Include token in requests: `Authorization: Bearer {token}`

---

## API Endpoints

### 1. Authentication (`/api/Auth`)

#### 1.1 Register User
**POST** `/api/Auth/register`

Register a new user account.

**Authentication**: None required

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "yourPassword123",
  "displayName": "John Doe"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "507f1f77bcf86cd799439011",
  "email": "user@example.com",
  "displayName": "John Doe",
  "expiresAt": "2024-01-01T12:00:00Z"
}
```

**Error Responses**:
- `400 Bad Request`: Email already exists or invalid data
- `500 Internal Server Error`: Server error

---

#### 1.2 Login
**POST** `/api/Auth/login`

Authenticate and get access token.

**Authentication**: None required

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "yourPassword123"
}
```

**Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": "507f1f77bcf86cd799439011",
  "email": "user@example.com",
  "displayName": "John Doe",
  "expiresAt": "2024-01-01T12:00:00Z"
}
```

**Error Responses**:
- `401 Unauthorized`: Invalid credentials
- `500 Internal Server Error`: Server error

---

#### 1.3 Get Current User
**GET** `/api/Auth/me`

Get current authenticated user information.

**Authentication**: Required

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439011",
  "email": "user@example.com",
  "displayName": "John Doe"
}
```

**Error Responses**:
- `401 Unauthorized`: Invalid or missing token
- `500 Internal Server Error`: Server error

---

### 2. Groups (`/api/Groups`)

All endpoints require authentication.

#### 2.1 Get Group by ID
**GET** `/api/Groups/{id}`

Get detailed information about a specific group.

**Parameters**:
- `id` (path): Group ID

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439011",
  "name": "Family Group",
  "creatorId": "507f1f77bcf86cd799439012",
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-02T15:30:00Z"
}
```

**Error Responses**:
- `404 Not Found`: Group not found
- `500 Internal Server Error`: Server error

---

#### 2.2 Get My Groups
**GET** `/api/Groups/my-groups`

Get all groups for the current authenticated user.

**Response** (200 OK):
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "name": "Family Group",
    "creatorId": "507f1f77bcf86cd799439012",
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": null
  },
  {
    "id": "507f1f77bcf86cd799439013",
    "name": "Friends",
    "creatorId": "507f1f77bcf86cd799439012",
    "createdAt": "2024-01-01T11:00:00Z",
    "updatedAt": null
  }
]
```

---

#### 2.3 Create Group
**POST** `/api/Groups`

Create a new group.

**Request Body**:
```json
{
  "name": "Office Team",
  "creatorId": "507f1f77bcf86cd799439012"
}
```

**Response** (201 Created):
```json
{
  "id": "507f1f77bcf86cd799439014",
  "name": "Office Team",
  "creatorId": "507f1f77bcf86cd799439012",
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": null
}
```

---

#### 2.4 Update Group
**PUT** `/api/Groups/{id}`

Update group information.

**Parameters**:
- `id` (path): Group ID

**Request Body**:
```json
{
  "name": "Updated Group Name"
}
```

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439011",
  "name": "Updated Group Name",
  "creatorId": "507f1f77bcf86cd799439012",
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-03T12:00:00Z"
}
```

**Error Responses**:
- `404 Not Found`: Group not found

---

#### 2.5 Delete Group
**DELETE** `/api/Groups/{id}`

Delete a group.

**Parameters**:
- `id` (path): Group ID

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Group deleted successfully"
}
```

**Error Responses**:
- `404 Not Found`: Group not found

---

#### 2.6 Get Group Members
**GET** `/api/Groups/{id}/members`

Get all members of a group.

**Parameters**:
- `id` (path): Group ID

**Response** (200 OK):
```json
[
  {
    "userId": "507f1f77bcf86cd799439012",
    "role": "Admin",
    "joinedAt": "2024-01-01T10:00:00Z"
  },
  {
    "userId": "507f1f77bcf86cd799439013",
    "role": "Member",
    "joinedAt": "2024-01-02T14:00:00Z"
  }
]
```

---

#### 2.7 Add Group Member
**POST** `/api/Groups/{id}/members`

Add a new member to a group.

**Parameters**:
- `id` (path): Group ID

**Request Body**:
```json
{
  "userId": "507f1f77bcf86cd799439015",
  "role": "Member"
}
```

**Response** (200 OK):
```json
{
  "userId": "507f1f77bcf86cd799439015",
  "role": "Member",
  "joinedAt": "2024-01-03T10:00:00Z"
}
```

**Error Responses**:
- `400 Bad Request`: Member already exists or invalid data

---

#### 2.8 Remove Group Member
**DELETE** `/api/Groups/{id}/members/{userId}`

Remove a member from a group.

**Parameters**:
- `id` (path): Group ID
- `userId` (path): User ID to remove

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Member removed successfully"
}
```

**Error Responses**:
- `404 Not Found`: Group or member not found

---

#### 2.9 Update Member Role
**PUT** `/api/Groups/{id}/members/{userId}/role`

Update a member's role in a group.

**Parameters**:
- `id` (path): Group ID
- `userId` (path): User ID

**Request Body**:
```json
{
  "role": "Admin"
}
```

**Response** (200 OK):
```json
{
  "userId": "507f1f77bcf86cd799439013",
  "role": "Admin",
  "joinedAt": "2024-01-02T14:00:00Z"
}
```

**Error Responses**:
- `404 Not Found`: Group or member not found

---

### 3. Sessions (`/api/Sessions`)

All endpoints require authentication.

#### 3.1 Create Session
**POST** `/api/Sessions`

Create a new buying session for a group.

**Request Body**:
```json
{
  "groupId": "507f1f77bcf86cd799439011",
  "name": "Grocery Shopping",
  "buyerId": "507f1f77bcf86cd799439012"
}
```

**Response** (201 Created):
```json
{
  "id": "507f1f77bcf86cd799439020",
  "groupId": "507f1f77bcf86cd799439011",
  "name": "Grocery Shopping",
  "buyerId": "507f1f77bcf86cd799439012",
  "status": "Active",
  "createdAt": "2024-01-01T10:00:00Z",
  "completedAt": null,
  "products": null,
  "totalAmount": null
}
```

---

#### 3.2 Get Session by ID
**GET** `/api/Sessions/{id}`

Get detailed information about a session.

**Parameters**:
- `id` (path): Session ID

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439020",
  "groupId": "507f1f77bcf86cd799439011",
  "name": "Grocery Shopping",
  "buyerId": "507f1f77bcf86cd799439012",
  "status": "Active",
  "createdAt": "2024-01-01T10:00:00Z",
  "completedAt": null,
  "products": [
    {
      "id": "507f1f77bcf86cd799439030",
      "sessionId": "507f1f77bcf86cd799439020",
      "name": "Apples",
      "price": 2.50,
      "quantity": 5,
      "totalPrice": 12.50,
      "createdAt": "2024-01-01T10:05:00Z",
      "shares": null
    }
  ],
  "totalAmount": 12.50
}
```

**Error Responses**:
- `404 Not Found`: Session not found

---

#### 3.3 Get Sessions by Group
**GET** `/api/Sessions/group/{groupId}`

Get all sessions for a specific group.

**Parameters**:
- `groupId` (path): Group ID

**Response** (200 OK):
```json
[
  {
    "id": "507f1f77bcf86cd799439020",
    "groupId": "507f1f77bcf86cd799439011",
    "name": "Grocery Shopping",
    "buyerId": "507f1f77bcf86cd799439012",
    "status": "Active",
    "createdAt": "2024-01-01T10:00:00Z",
    "completedAt": null,
    "products": null,
    "totalAmount": null
  }
]
```

---

#### 3.4 Update Session
**PUT** `/api/Sessions/{id}`

Update session information.

**Parameters**:
- `id` (path): Session ID

**Request Body**:
```json
{
  "name": "Updated Session Name",
  "status": "Active"
}
```

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439020",
  "groupId": "507f1f77bcf86cd799439011",
  "name": "Updated Session Name",
  "buyerId": "507f1f77bcf86cd799439012",
  "status": "Active",
  "createdAt": "2024-01-01T10:00:00Z",
  "completedAt": null,
  "products": null,
  "totalAmount": null
}
```

**Error Responses**:
- `404 Not Found`: Session not found

---

#### 3.5 Complete Session
**POST** `/api/Sessions/{id}/complete`

Mark a session as completed.

**Parameters**:
- `id` (path): Session ID

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439020",
  "groupId": "507f1f77bcf86cd799439011",
  "name": "Grocery Shopping",
  "buyerId": "507f1f77bcf86cd799439012",
  "status": "Completed",
  "createdAt": "2024-01-01T10:00:00Z",
  "completedAt": "2024-01-01T15:00:00Z",
  "products": null,
  "totalAmount": null
}
```

**Error Responses**:
- `404 Not Found`: Session not found

---

### 4. Products (`/api/Products`)

All endpoints require authentication.

#### 4.1 Get Product by ID
**GET** `/api/Products/{id}`

Get detailed information about a product.

**Parameters**:
- `id` (path): Product ID

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439030",
  "sessionId": "507f1f77bcf86cd799439020",
  "name": "Apples",
  "price": 2.50,
  "quantity": 5,
  "totalPrice": 12.50,
  "createdAt": "2024-01-01T10:05:00Z",
  "shares": null
}
```

**Error Responses**:
- `404 Not Found`: Product not found

---

#### 4.2 Get Products by Session
**GET** `/api/Products/session/{sessionId}`

Get all products in a session.

**Parameters**:
- `sessionId` (path): Session ID

**Response** (200 OK):
```json
[
  {
    "id": "507f1f77bcf86cd799439030",
    "sessionId": "507f1f77bcf86cd799439020",
    "name": "Apples",
    "price": 2.50,
    "quantity": 5,
    "totalPrice": 12.50,
    "createdAt": "2024-01-01T10:05:00Z",
    "shares": null
  },
  {
    "id": "507f1f77bcf86cd799439031",
    "sessionId": "507f1f77bcf86cd799439020",
    "name": "Milk",
    "price": 3.00,
    "quantity": 2,
    "totalPrice": 6.00,
    "createdAt": "2024-01-01T10:10:00Z",
    "shares": null
  }
]
```

---

#### 4.3 Create Product
**POST** `/api/Products`

Add a new product to a session.

**Request Body**:
```json
{
  "sessionId": "507f1f77bcf86cd799439020",
  "name": "Bananas",
  "price": 1.50,
  "quantity": 10
}
```

**Response** (201 Created):
```json
{
  "id": "507f1f77bcf86cd799439032",
  "sessionId": "507f1f77bcf86cd799439020",
  "name": "Bananas",
  "price": 1.50,
  "quantity": 10,
  "totalPrice": 15.00,
  "createdAt": "2024-01-01T10:15:00Z",
  "shares": null
}
```

**Error Responses**:
- `400 Bad Request`: Invalid data

---

#### 4.4 Update Product
**PUT** `/api/Products/{id}`

Update product information.

**Parameters**:
- `id` (path): Product ID

**Request Body**:
```json
{
  "name": "Red Apples",
  "price": 2.75,
  "quantity": 6
}
```

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439030",
  "sessionId": "507f1f77bcf86cd799439020",
  "name": "Red Apples",
  "price": 2.75,
  "quantity": 6,
  "totalPrice": 16.50,
  "createdAt": "2024-01-01T10:05:00Z",
  "shares": null
}
```

**Error Responses**:
- `404 Not Found`: Product not found

---

#### 4.5 Delete Product
**DELETE** `/api/Products/{id}`

Delete a product from a session.

**Parameters**:
- `id` (path): Product ID

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Product deleted successfully"
}
```

**Error Responses**:
- `404 Not Found`: Product not found

---

#### 4.6 Get Product Shares
**GET** `/api/Products/{id}/shares`

Get all shares (user allocations) for a product.

**Parameters**:
- `id` (path): Product ID

**Response** (200 OK):
```json
[
  {
    "id": "507f1f77bcf86cd799439040",
    "productId": "507f1f77bcf86cd799439030",
    "userId": "507f1f77bcf86cd799439012",
    "shareAmount": 2,
    "createdAt": "2024-01-01T10:20:00Z"
  },
  {
    "id": "507f1f77bcf86cd799439041",
    "productId": "507f1f77bcf86cd799439030",
    "userId": "507f1f77bcf86cd799439013",
    "shareAmount": 3,
    "createdAt": "2024-01-01T10:21:00Z"
  }
]
```

---

#### 4.7 Create Product Share
**POST** `/api/Products/{id}/shares`

Assign product to a user (create a share).

**Parameters**:
- `id` (path): Product ID

**Request Body**:
```json
{
  "userId": "507f1f77bcf86cd799439014",
  "shareAmount": 2
}
```

**Response** (200 OK):
```json
{
  "id": "507f1f77bcf86cd799439042",
  "productId": "507f1f77bcf86cd799439030",
  "userId": "507f1f77bcf86cd799439014",
  "shareAmount": 2,
  "createdAt": "2024-01-01T10:25:00Z"
}
```

**Error Responses**:
- `400 Bad Request`: Invalid data or share amount exceeds available quantity

---

#### 4.8 Delete Product Share
**DELETE** `/api/Products/shares/{shareId}`

Remove a product share.

**Parameters**:
- `shareId` (path): Share ID

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Product share deleted successfully"
}
```

**Error Responses**:
- `404 Not Found`: Share not found

---

### 5. Debts (`/api/Debts`)

All endpoints require authentication.

#### 5.1 Calculate Session Debts
**POST** `/api/Debts/sessions/{sessionId}/calculate`

Calculate debts for a session based on product shares. This determines who owes money to the buyer.

**Parameters**:
- `sessionId` (path): Session ID

**Response** (200 OK):
```json
{
  "message": "Debts calculated successfully",
  "debts": [
    {
      "id": "507f1f77bcf86cd799439050",
      "sessionId": "507f1f77bcf86cd799439020",
      "debtorId": "507f1f77bcf86cd799439013",
      "creditorId": "507f1f77bcf86cd799439012",
      "amount": 15.50,
      "isPaid": false,
      "paidAt": null,
      "createdAt": "2024-01-01T11:00:00Z",
      "debtor": null,
      "creditor": null
    }
  ],
  "totalDebts": 1
}
```

**Error Responses**:
- `400 Bad Request`: Invalid session or calculation error

---

#### 5.2 Get Session Debts
**GET** `/api/Debts/sessions/{sessionId}`

Get all debts for a specific session.

**Parameters**:
- `sessionId` (path): Session ID

**Response** (200 OK):
```json
[
  {
    "id": "507f1f77bcf86cd799439050",
    "sessionId": "507f1f77bcf86cd799439020",
    "debtorId": "507f1f77bcf86cd799439013",
    "creditorId": "507f1f77bcf86cd799439012",
    "amount": 15.50,
    "isPaid": false,
    "paidAt": null,
    "createdAt": "2024-01-01T11:00:00Z",
    "debtor": {
      "id": "507f1f77bcf86cd799439013",
      "email": "member@example.com",
      "displayName": "Jane Smith",
      "avatar": null,
      "createdAt": "2024-01-01T09:00:00Z"
    },
    "creditor": {
      "id": "507f1f77bcf86cd799439012",
      "email": "buyer@example.com",
      "displayName": "John Doe",
      "avatar": null,
      "createdAt": "2024-01-01T08:00:00Z"
    }
  }
]
```

---

#### 5.3 Get User Debt Summary
**GET** `/api/Debts/users/{userId}/summary`

Get debt summary for a specific user (all debts across all sessions).

**Parameters**:
- `userId` (path): User ID

**Response** (200 OK):
```json
{
  "userId": "507f1f77bcf86cd799439013",
  "totalOwed": 45.75,
  "totalOwedToMe": 20.00,
  "debts": [
    {
      "id": "507f1f77bcf86cd799439050",
      "sessionId": "507f1f77bcf86cd799439020",
      "debtorId": "507f1f77bcf86cd799439013",
      "creditorId": "507f1f77bcf86cd799439012",
      "amount": 15.50,
      "isPaid": false,
      "paidAt": null,
      "createdAt": "2024-01-01T11:00:00Z",
      "debtor": null,
      "creditor": null
    }
  ]
}
```

---

#### 5.4 Get My Debt Summary
**GET** `/api/Debts/my-summary`

Get debt summary for the current authenticated user.

**Response** (200 OK):
```json
{
  "userId": "507f1f77bcf86cd799439012",
  "totalOwed": 0,
  "totalOwedToMe": 65.25,
  "debts": [
    {
      "id": "507f1f77bcf86cd799439050",
      "sessionId": "507f1f77bcf86cd799439020",
      "debtorId": "507f1f77bcf86cd799439013",
      "creditorId": "507f1f77bcf86cd799439012",
      "amount": 15.50,
      "isPaid": false,
      "paidAt": null,
      "createdAt": "2024-01-01T11:00:00Z",
      "debtor": null,
      "creditor": null
    }
  ]
}
```

**Error Responses**:
- `401 Unauthorized`: Invalid or missing token

---

#### 5.5 Mark Debt as Paid
**PUT** `/api/Debts/{debtId}/mark-paid`

Mark a debt as paid.

**Parameters**:
- `debtId` (path): Debt ID

**Response** (200 OK):
```json
{
  "message": "Debt marked as paid successfully",
  "debt": {
    "id": "507f1f77bcf86cd799439050",
    "sessionId": "507f1f77bcf86cd799439020",
    "debtorId": "507f1f77bcf86cd799439013",
    "creditorId": "507f1f77bcf86cd799439012",
    "amount": 15.50,
    "isPaid": true,
    "paidAt": "2024-01-02T10:00:00Z",
    "createdAt": "2024-01-01T11:00:00Z",
    "debtor": null,
    "creditor": null
  }
}
```

**Error Responses**:
- `404 Not Found`: Debt not found

---

## Common Error Response Format

All error responses follow this format:

```json
{
  "message": "Error description here"
}
```

### HTTP Status Codes

- `200 OK`: Request succeeded
- `201 Created`: Resource created successfully
- `400 Bad Request`: Invalid request data
- `401 Unauthorized`: Authentication required or invalid token
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server error

---

## Authentication Flow

1. **Register** or **Login** to get JWT token
2. Store the token securely (localStorage, sessionStorage, or secure cookie)
3. Include token in all subsequent requests:
   ```
   Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
   ```
4. Token expires after 60 minutes - implement refresh or re-login

---

## Example Frontend Integration (JavaScript/Axios)

### Setup Axios Instance

```javascript
import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5110/api',
  headers: {
    'Content-Type': 'application/json'
  }
});

// Add token to requests
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('authToken');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

export default api;
```

### Usage Examples

```javascript
// Login
const login = async (email, password) => {
  try {
    const response = await api.post('/Auth/login', { email, password });
    localStorage.setItem('authToken', response.data.token);
    return response.data;
  } catch (error) {
    console.error('Login failed:', error.response.data);
    throw error;
  }
};

// Get my groups
const getMyGroups = async () => {
  try {
    const response = await api.get('/Groups/my-groups');
    return response.data;
  } catch (error) {
    console.error('Failed to fetch groups:', error.response.data);
    throw error;
  }
};

// Create a session
const createSession = async (groupId, name, buyerId) => {
  try {
    const response = await api.post('/Sessions', { groupId, name, buyerId });
    return response.data;
  } catch (error) {
    console.error('Failed to create session:', error.response.data);
    throw error;
  }
};

// Add a product
const addProduct = async (sessionId, name, price, quantity) => {
  try {
    const response = await api.post('/Products', {
      sessionId,
      name,
      price,
      quantity
    });
    return response.data;
  } catch (error) {
    console.error('Failed to add product:', error.response.data);
    throw error;
  }
};

// Calculate debts for a session
const calculateDebts = async (sessionId) => {
  try {
    const response = await api.post(`/Debts/sessions/${sessionId}/calculate`);
    return response.data;
  } catch (error) {
    console.error('Failed to calculate debts:', error.response.data);
    throw error;
  }
};
```

---

## Typical Workflow

1. **Authentication**: Register/Login to get token
2. **Create Group**: Create a group for shared purchases
3. **Add Members**: Add users to the group
4. **Create Session**: Start a buying session (e.g., grocery shopping trip)
5. **Add Products**: Add products purchased in the session
6. **Create Shares**: Assign products to users (who gets what)
7. **Calculate Debts**: Calculate who owes money to the buyer
8. **Mark as Paid**: Users mark their debts as paid when they settle up

---

## Database Connection

Make sure MongoDB is running locally before starting the API:

```bash
# Start MongoDB (if using Docker)
docker run -d -p 27017:27017 --name mongodb mongo:latest

# Or start your local MongoDB service
```

---

## Running the API

```bash
# Navigate to the backend directory
cd D:\LandingPage\src\backend

# Run the API
dotnet run --project MuaChungKhum.API

# Or use watch mode for development
dotnet watch --project MuaChungKhum.API
```

---

## Additional Notes

- All datetime values are in ISO 8601 format (UTC)
- Currency amounts are represented as decimal numbers
- IDs are MongoDB ObjectId strings
- The API supports CORS for local development
- Swagger UI is available for interactive testing at `/swagger`
