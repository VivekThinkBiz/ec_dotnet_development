# API Documentation: Update Cart Quantity

## API Name
Update Cart Quantity

## Endpoint URL
```
PUT /api/v1/cart
```

## HTTP Method
`PUT`

## Authentication
Bearer token required. Customer identity is resolved from the **email claim** in the token.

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
  "quantity": 3
}
```

| Field     | Type    | Required | Description                            |
|-----------|---------|----------|----------------------------------------|
| productId | integer | Yes      | ID of the product already in the cart. |
| quantity  | integer | Yes      | New quantity to set. Minimum: 1.       |

---

## Response Structure

### 200 OK — Success
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Cart quantity updated successfully.",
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

### 400 Bad Request — Product Out of Stock
```json
{
  "statusCode": 400,
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "code": "STOCK_ERROR",
    "details": [
      "Product is out of stock."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 404 Not Found — Cart Item Not Found
```json
{
  "statusCode": 404,
  "success": false,
  "message": "Cart item not found.",
  "data": null,
  "errors": {
    "code": "NOT_FOUND",
    "details": [
      "Cart item not found for the specified product."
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

| Rule                                      | HTTP Status | Error Code       | Error Detail                                            |
|-------------------------------------------|-------------|------------------|---------------------------------------------------------|
| `productId` must be > 0                   | 400         | VALIDATION_ERROR | ProductId must be greater than zero.                    |
| `quantity` must be ≥ 1                    | 400         | VALIDATION_ERROR | Quantity must be at least 1.                            |
| Cart item for product must exist          | 404         | NOT_FOUND        | Cart item not found for the specified product.          |
| Product must not be out of stock          | 400         | STOCK_ERROR      | Product is out of stock.                                |
| Quantity must not exceed `AvailableStock` | 400         | STOCK_ERROR      | Requested quantity exceeds available stock of N.        |

---

## Business Logic

1. Email is extracted from the token claim, and `CustomerId` is resolved via the `customers` table.
2. The `cart_items` record for `(customerId, productId)` is fetched.
   - If it does not exist, a 404 response is returned.
3. The product is re-fetched to validate current stock availability.
4. If `IsLimitedQuantity` is `true`, the new `quantity` is compared against `AvailableStock`.
5. If all checks pass, the `quantity` and `updated_at` columns of the cart item are updated.

---

## Example Request
```http
PUT /api/v1/cart HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "productId": 42,
  "quantity": 3
}
```

## Example Response (200 OK)
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Cart quantity updated successfully.",
  "data": null,
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
