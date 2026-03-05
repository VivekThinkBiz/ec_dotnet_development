# API Documentation: Generate Order

## API Name
Generate Order

## Endpoint URL
```
POST /api/v1/orders/generate
```

## HTTP Method
`POST`

## Authentication
Bearer token required. Customer identity is resolved from the **email claim** in the token.

---

## Request Structure

### Headers
| Header        | Value             | Required |
|---------------|-------------------|----------|
| Authorization | `Bearer <token>`  | Yes      |

No request body is required. The order is built from the customer's current cart data and saved form.

---

## Response Structure

### 201 Created — Order Successfully Generated
```json
{
  "statusCode": 201,
  "success": true,
  "message": "Order created successfully.",
  "data": {
    "orderId": 1042,
    "status": "pending",
    "orderedAt": "2024-12-01T11:05:00Z",
    "priceSummary": {
      "subtotal": 6300,
      "subtotalWithTax": 6930.00,
      "taxAmount": 630.00,
      "total": 6930.00
    }
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```

### 400 Bad Request — Empty Cart
```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Validation failed",
  "status": 400,
  "detail": "Cart is empty. Add products before placing an order.",
  "instance": "/api/v1/orders/generate",
  "correlationId": "..."
}
```

### 422 Unprocessable Entity — Stock Validation Failure
```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Validation failed",
  "status": 400,
  "detail": "Requested quantity for 'Strawberry Cake' exceeds available stock of 2.",
  "instance": "/api/v1/orders/generate",
  "correlationId": "..."
}
```

---

## Validation Rules

| Rule                                              | HTTP Status | Error                                                                    |
|---------------------------------------------------|-------------|--------------------------------------------------------------------------|
| Cart must contain at least 1 item                 | 400         | Cart is empty. Add products before placing an order.                     |
| Each product must be active                       | 400         | Product '{name}' is not available for purchase.                          |
| Each product must not be out of stock             | 400         | Product '{name}' is out of stock.                                        |
| Each product quantity must not exceed stock       | 400         | Requested quantity for '{name}' exceeds available stock of N.            |

---

## Business Logic

1. Email is extracted from the token and `CustomerId` is resolved.
2. All current `cart_items` with their associated `products` are fetched.
3. If the cart is empty, `InvalidOperationException` is thrown (400 Bad Request).
4. **Stock is re-validated** for every cart item at the moment of order generation — this prevents race conditions where stock changed since the item was added.
5. An `orders` record is inserted with `status = "pending"`.
6. For each cart item, an `order_items` record is created with `unit_price_cents` snapshotted from the current product price.
7. After successful order creation, **all cart items for the customer are deleted** (cart is cleared).
8. The new `orderId`, status, timestamp, and price summary are returned.

> **Note:** The order form data is not required to generate an order. It is stored separately in `order_forms` and is not validated here.

---

## Response Fields

| Field                       | Type     | Description                                              |
|-----------------------------|----------|----------------------------------------------------------|
| orderId                     | integer  | ID of the newly created order record.                    |
| status                      | string   | Initial order status: `"pending"`.                       |
| orderedAt                   | datetime | Timestamp when the order was placed.                     |
| priceSummary.subtotal       | integer  | Total of all line prices (pre-tax).                      |
| priceSummary.subtotalWithTax| decimal? | Total including tax (null if unavailable).               |
| priceSummary.taxAmount      | decimal? | Tax portion.                                             |
| priceSummary.total          | decimal? | Final total (`subtotalWithTax` or `subtotal`).           |

---

## Example Request
```http
POST /api/v1/orders/generate HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Example Response (201 Created)
```json
{
  "statusCode": 201,
  "success": true,
  "message": "Order created successfully.",
  "data": {
    "orderId": 1042,
    "status": "pending",
    "orderedAt": "2024-12-01T11:05:00Z",
    "priceSummary": {
      "subtotal": 6300,
      "subtotalWithTax": 6930.00,
      "taxAmount": 630.00,
      "total": 6930.00
    }
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
