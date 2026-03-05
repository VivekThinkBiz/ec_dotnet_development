# API Documentation: Get Cart Products

## API Name
Get Cart Products

## Endpoint URL
```
GET /api/v1/cart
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
  "message": "Cart retrieved successfully.",
  "data": {
    "items": [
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
    "itemCount": 1,
    "subtotal": 3800,
    "subtotalWithTax": 4180.00
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```

### 401 Unauthorized — Missing or Invalid Token
```json
{
  "statusCode": 401,
  "success": false,
  "message": "Unauthorized.",
  "data": null,
  "errors": {
    "code": "UNAUTHORIZED",
    "details": [
      "A valid bearer token is required to access this endpoint."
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

### Response Fields

#### Root (`data`)
| Field           | Type    | Description                                           |
|-----------------|---------|-------------------------------------------------------|
| items           | array   | List of cart items with full product details.         |
| itemCount       | integer | Total number of distinct products in the cart.        |
| subtotal        | integer | Sum of all line totals (pre-tax, in JPY).             |
| subtotalWithTax | decimal | Sum of all line totals including tax (nullable).      |

#### Each item in `items`
| Field            | Type     | Description                                      |
|------------------|----------|--------------------------------------------------|
| cartItemId       | integer  | ID of the `cart_items` row.                      |
| productId        | integer  | Product ID.                                      |
| productName      | string   | Product display name.                            |
| productCode      | string?  | SKU / product code.                              |
| imageUrl         | string?  | URL to the product thumbnail image.              |
| makerName        | string?  | Manufacturer or brand name.                      |
| size             | string?  | Product size or weight.                          |
| unitPrice        | integer  | Unit price in JPY (pre-tax).                     |
| unitPriceWithTax | decimal? | Unit price including tax.                        |
| taxPercentage    | decimal? | Applicable tax percentage.                       |
| quantity         | integer  | Quantity in cart.                                |
| lineTotal        | integer  | `unitPrice × quantity` (pre-tax).                |
| lineTotalWithTax | decimal? | `unitPriceWithTax × quantity`.                   |
| availableStock   | integer? | Remaining available stock.                       |
| isOutOfStock     | boolean  | Whether the product is currently out of stock.   |

---

## Validation Rules

None — this is a read-only endpoint. An empty cart is returned as a valid 200 response with an empty `items` array.

---

## Business Logic

1. Email is extracted from the token claim and `CustomerId` is resolved.
2. All `cart_items` rows for the customer are fetched, eagerly loading `products` and `product_images`.
3. For each item, the thumbnail image is selected from `ProductImages` where `image_type = 'thumbnail'`, sorted by `sort_order`. If no thumbnail exists, the first image in sort order is used.
4. Line totals are computed: `unitPrice × quantity` (and `unitPriceWithTax × quantity` when available).
5. Cart subtotals are aggregated across all items.

---

## Example Request
```http
GET /api/v1/cart HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Example Response (200 OK — empty cart)
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Cart retrieved successfully.",
  "data": {
    "items": [],
    "itemCount": 0,
    "subtotal": 0,
    "subtotalWithTax": null
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
