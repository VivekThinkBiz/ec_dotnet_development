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

No request body is required. The order is built from the customer's current cart and saved form data.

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
  "statusCode": 400,
  "success": false,
  "message": "Cart is empty.",
  "data": null,
  "errors": {
    "code": "BUSINESS_RULE_ERROR",
    "details": [
      "Cart is empty. Add products before placing an order."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 400 Bad Request — Product No Longer Active
```json
{
  "statusCode": 400,
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": {
    "code": "BUSINESS_RULE_ERROR",
    "details": [
      "Product 'Strawberry Christmas Cake' is not available for purchase."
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
      "Product 'Strawberry Christmas Cake' is out of stock."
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
      "Requested quantity for 'Strawberry Christmas Cake' exceeds available stock of 2."
    ]
  },
  "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
}
```

### 404 Not Found — Customer Account Not Found
```json
{
  "statusCode": 404,
  "success": false,
  "message": "Customer not found.",
  "data": null,
  "errors": {
    "code": "NOT_FOUND",
    "details": [
      "Customer account not found for the authenticated user."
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

## Response Fields (`data`)

| Field                        | Type     | Description                                              |
|------------------------------|----------|----------------------------------------------------------|
| orderId                      | integer  | ID of the newly created order record.                    |
| status                       | string   | Initial order status: always `"pending"`.                |
| orderedAt                    | datetime | Timestamp when the order was placed.                     |
| priceSummary.subtotal        | integer  | Sum of all line totals (pre-tax, in JPY).                |
| priceSummary.subtotalWithTax | decimal? | Sum of all line totals including tax (null if unavail.). |
| priceSummary.taxAmount       | decimal? | Tax portion (`subtotalWithTax - subtotal`).              |
| priceSummary.total           | decimal? | `subtotalWithTax` if available, otherwise `subtotal`.    |

---

## Validation Rules

| Rule                                        | HTTP Status | Error Code          | Error Detail                                                           |
|---------------------------------------------|-------------|---------------------|------------------------------------------------------------------------|
| Cart must contain at least 1 item           | 400         | BUSINESS_RULE_ERROR | Cart is empty. Add products before placing an order.                   |
| Each product must be active                 | 400         | BUSINESS_RULE_ERROR | Product '{name}' is not available for purchase.                        |
| Each product must not be out of stock       | 400         | STOCK_ERROR         | Product '{name}' is out of stock.                                      |
| Each product quantity must not exceed stock | 400         | STOCK_ERROR         | Requested quantity for '{name}' exceeds available stock of N.          |

---

## Business Logic

1. Email is extracted from the token and `CustomerId` is resolved.
2. All current `cart_items` with their associated `products` are fetched.
3. If the cart is empty, a 400 response is returned immediately.
4. **Stock is re-validated for every cart item** at the moment of generation — this guards against race conditions where stock changed since the item was added to the cart.
5. An `orders` record is inserted with `status = "pending"`.
6. For each cart item, an `order_items` record is created with `unit_price_cents` snapshotted from the current product price at time of order.
7. After successful order creation, **all `cart_items` for the customer are deleted** (cart is cleared).
8. The new `orderId`, status, timestamp, and price summary are returned.

> **Note:** Saved order form data is not required to generate an order. The form is stored separately in `order_forms` and is not validated at order generation time.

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
