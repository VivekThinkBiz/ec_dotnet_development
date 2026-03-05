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
| Header          | Value                | Required |
|-----------------|----------------------|----------|
| Authorization   | `Bearer <token>`     | Yes      |
| Content-Type    | `application/json`   | Yes      |

### Request Body
```json
{
  "productId": 123,
  "quantity": 3
}
```

| Field      | Type    | Required | Description                                |
|------------|---------|----------|--------------------------------------------|
| productId  | integer | Yes      | ID of the product already in the cart.     |
| quantity   | integer | Yes      | New quantity to set. Minimum: 1.           |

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

### 400 Bad Request — Validation / Stock Error
```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Validation failed",
  "status": 400,
  "detail": "Requested quantity exceeds available stock of 5.",
  "instance": "/api/v1/cart",
  "correlationId": "..."
}
```

### 404 Not Found — Cart Item Not Found
```json
{
  "type": "https://httpstatuses.com/404",
  "title": "Validation failed",
  "status": 404,
  "detail": "Cart item not found for the specified product.",
  "instance": "/api/v1/cart",
  "correlationId": "..."
}
```

---

## Validation Rules

| Rule                                          | HTTP Status | Error                                             |
|-----------------------------------------------|-------------|---------------------------------------------------|
| `productId` must be > 0                       | 400         | ProductId must be greater than zero.              |
| `quantity` must be ≥ 1                        | 400         | Quantity must be at least 1.                      |
| Cart item for product must exist              | 404         | Cart item not found for the specified product.    |
| Product must not be out of stock              | 400         | Product is out of stock.                          |
| Quantity must not exceed `AvailableStock`     | 400         | Requested quantity exceeds available stock of N.  |

---

## Business Logic

1. Email is extracted from the token claim, and the `CustomerId` is resolved via the `customers` table.
2. The `cart_items` record for `(customerId, productId)` is fetched.  
   - If it doesn't exist, `KeyNotFoundException` is thrown → 404.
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
