# API Documentation: Add to Cart

## API Name
Add to Cart

## Endpoint URL
```
POST /api/v1/cart
```

## HTTP Method
`POST`

## Authentication
Bearer token required. The customer is identified by the **email claim** extracted from the token — `CustomerId` must **not** be passed in the request.

---

## Request Structure

### Headers
| Header        | Value               | Required |
|---------------|---------------------|----------|
| Authorization | `Bearer <token>`    | Yes      |
| Content-Type  | `application/json`  | Yes      |

### Request Body
```json
{
  "productId": 123,
  "quantity": 2
}
```

| Field     | Type    | Required | Description                           |
|-----------|---------|----------|---------------------------------------|
| productId | integer | Yes      | ID of the product to add to the cart. |
| quantity  | integer | Yes      | Number of units to add. Minimum: 1.   |

---

## Response Structure

### 201 Created — Success
```json
{
  "statusCode": 201,
  "success": true,
  "message": "Product added to cart successfully.",
  "data": null,
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```

### 400 Bad Request — Validation Error
```json
{
  "statusCode": 400,
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "code": "VALIDATION_ERROR",
    "details": [
      "Quantity must be at least 1."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 400 Bad Request — Product Not Active
```json
{
  "statusCode": 400,
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "code": "BUSINESS_RULE_ERROR",
    "details": [
      "Product is not available for purchase."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 400 Bad Request — Quantity Exceeds Stock
```json
{
  "statusCode": 400,
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "code": "STOCK_ERROR",
    "details": [
      "Requested quantity exceeds available stock of 5."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 404 Not Found — Product Does Not Exist
```json
{
  "statusCode": 404,
  "success": false,
  "message": "Product not found.",
  "data": null,
  "errors": {
    "code": "NOT_FOUND",
    "details": [
      "No product found for the requested productId."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 409 Conflict — Product Already in Cart
```json
{
  "statusCode": 409,
  "success": false,
  "message": "Product is already in the cart.",
  "data": null,
  "errors": {
    "code": "CONFLICT",
    "details": [
      "Product is already in the cart. Use the update endpoint to change the quantity."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 500 Internal Server Error
```json
{
  "statusCode": 500,
  "success": false,
  "message": "Unexpected server error.",
  "data": null,
  "errors": {
    "code": "UNEXPECTED_ERROR",
    "details": [
      "An error occurred. Please contact support."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

---

## Validation Rules

| Rule                                        | HTTP Status | Error Code          | Error Detail                                     |
|---------------------------------------------|-------------|---------------------|--------------------------------------------------|
| `productId` must be > 0                     | 400         | VALIDATION_ERROR    | ProductId must be greater than zero.             |
| `quantity` must be ≥ 1                      | 400         | VALIDATION_ERROR    | Quantity must be at least 1.                     |
| Product must exist in the database          | 404         | NOT_FOUND           | No product found for the requested productId.    |
| Product must be active (`IsActive = true`)  | 400         | BUSINESS_RULE_ERROR | Product is not available for purchase.           |
| Product must not be out of stock            | 400         | STOCK_ERROR         | Product is out of stock.                         |
| Quantity must not exceed `AvailableStock`   | 400         | STOCK_ERROR         | Requested quantity exceeds available stock of N. |
| Product must not already be in the cart     | 409         | CONFLICT            | Product is already in the cart.                  |

---

## Business Logic

1. The authenticated user's email is extracted from the `ClaimTypes.Email` claim in the bearer token.
2. The email is used to look up the `customers` table and resolve `CustomerId`.
3. If no matching customer is found, a 404 response is returned.
4. The product is fetched from the `products` table by `productId`.
5. Business validation is applied in order: existence → active status → out-of-stock → stock quantity → duplicate check.
6. If all checks pass, a new `cart_items` row is inserted with `(customer_id, product_id, quantity)`.

---

## Example Request
```http
POST /api/v1/cart HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "productId": 42,
  "quantity": 1
}
```

## Example Response (201 Created)
```json
{
  "statusCode": 201,
  "success": true,
  "message": "Product added to cart successfully.",
  "data": null,
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
