# API Documentation: Get Order Preview

## API Name
Get Order Preview

## Endpoint URL
```
GET /api/v1/orders/preview
```

## HTTP Method
`GET`

## Authentication
Bearer token required. Customer identity is resolved from the **email claim** in the token.

---

## Request Structure

### Headers
| Header        | Value             | Required |
|---------------|-------------------|----------|
| Authorization | `Bearer <token>`  | Yes      |

No request body is required.

---

## Response Structure

### 200 OK — Success
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Order preview retrieved successfully.",
  "data": {
    "formData": {
      "id": 5,
      "pickupDate": "2024-12-24",
      "pickupTime": "10:00-12:00",
      "storeName": "Belc Hachioji Store",
      "recipientName": "Yamada Taro",
      "phone": "090-1234-5678",
      "remarks": "Please wrap as a gift.",
      "updatedAt": "2024-12-01T10:30:00Z"
    },
    "cartItems": [
      {
        "cartItemId": 1,
        "productId": 42,
        "productName": "Strawberry Christmas Cake",
        "productCode": "CAKE-001",
        "imageUrl": "https://cdn.example.com/images/cake-001.jpg",
        "makerName": "Belc Patisserie",
        "size": "15cm",
        "unitPrice": 3800,
        "unitPriceWithTax": 4180.00,
        "taxPercentage": 10.00,
        "quantity": 1,
        "lineTotal": 3800,
        "lineTotalWithTax": 4180.00,
        "availableStock": 20,
        "isOutOfStock": false
      }
    ],
    "cartItemCount": 1,
    "priceSummary": {
      "subtotal": 3800,
      "subtotalWithTax": 4180.00,
      "taxAmount": 380.00,
      "total": 4180.00
    }
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```

### Response Fields

#### `data.formData` (nullable)
The saved checkout form. `null` if no form has been saved yet.

| Field         | Type    | Description                          |
|---------------|---------|--------------------------------------|
| id            | integer | Form record ID.                      |
| pickupDate    | date?   | Requested pickup / delivery date.    |
| pickupTime    | string? | Requested time slot.                 |
| storeName     | string? | Store / branch for pickup.           |
| recipientName | string? | Recipient full name.                 |
| phone         | string? | Contact phone number.                |
| remarks       | string? | Additional delivery remarks.         |
| updatedAt     | datetime| Timestamp of last update.            |

#### `data.priceSummary`
| Field           | Type     | Description                                         |
|-----------------|----------|-----------------------------------------------------|
| subtotal        | integer  | Total of all line prices (pre-tax, in JPY).         |
| subtotalWithTax | decimal? | Total including tax (null if tax data unavailable). |
| taxAmount       | decimal? | Tax portion (`subtotalWithTax - subtotal`).         |
| total           | decimal? | `subtotalWithTax` if available, else `subtotal`.    |

---

## Validation Rules

None — read-only endpoint. Both `formData` and `cartItems` are returned as-is from the database. An empty cart or missing form does not produce an error.

---

## Business Logic

1. Email is extracted from the token and `CustomerId` is resolved.
2. The `order_forms` table is queried for the customer's saved form data (may be `null`).
3. All `cart_items` with their associated `products` and `product_images` are fetched.
4. Line totals and price summary are calculated in memory.
5. The combined preview is returned — this endpoint is a **read-only aggregation** and makes no writes to the database.

---

## Example Request
```http
GET /api/v1/orders/preview HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Example Response (200 OK — no form saved yet)
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Order preview retrieved successfully.",
  "data": {
    "formData": null,
    "cartItems": [
      {
        "cartItemId": 3,
        "productId": 7,
        "productName": "Roast Chicken Set",
        "productCode": "CHICKEN-02",
        "imageUrl": null,
        "makerName": null,
        "size": "1kg",
        "unitPrice": 2500,
        "unitPriceWithTax": 2750.00,
        "taxPercentage": 10.00,
        "quantity": 2,
        "lineTotal": 5000,
        "lineTotalWithTax": 5500.00,
        "availableStock": 50,
        "isOutOfStock": false
      }
    ],
    "cartItemCount": 1,
    "priceSummary": {
      "subtotal": 5000,
      "subtotalWithTax": 5500.00,
      "taxAmount": 500.00,
      "total": 5500.00
    }
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
