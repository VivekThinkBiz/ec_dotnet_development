# API Documentation: Save Order Form

## API Name
Save Order Form (Checkout Form Data)

## Endpoint URL
```
POST /api/v1/orders/form
```

## HTTP Method
`POST`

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

All fields are optional. The form can be saved as a partial draft and updated multiple times before order generation.

```json
{
  "pickupDate": "2024-12-24",
  "pickupTime": "10:00-12:00",
  "storeName": "Belc Hachioji Store",
  "recipientName": "Yamada Taro",
  "phone": "090-1234-5678",
  "remarks": "Please wrap as a gift."
}
```

| Field         | Type        | Required | Max Length | DB Column        | Description                                                                 |
|---------------|-------------|----------|------------|------------------|-----------------------------------------------------------------------------|
| pickupDate    | date string | No       | —          | `pickup_date`    | Requested pickup or delivery date in `YYYY-MM-DD` format.                   |
| pickupTime    | string      | No       | 50         | `pickup_time`    | Preferred time slot for pickup (e.g. `"10:00-12:00"`, `"14:00-16:00"`).    |
| storeName     | string      | No       | 200        | `store_name`     | Store name or branch selected for in-store pickup.                          |
| recipientName | string      | No       | 200        | `recipient_name` | Full name of the person who will receive or pick up the order.              |
| phone         | string      | No       | 30         | `phone`          | Contact phone number for delivery or pickup coordination.                   |
| remarks       | string      | No       | 2000       | `remarks`        | Additional delivery instructions, special requests, or gift message notes.  |

> **Note on DB Schema:** The `order_forms` table currently supports the 6 fields above. Fields visible in the UI design (e.g. separate first name / last name, postal code, address lines) are not yet available as individual columns in the database. When those fields are needed, a schema migration must be applied first before adding them here.

---

## Response Structure

### 200 OK — Success
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Order form saved successfully.",
  "data": {
    "id": 5,
    "pickupDate": "2024-12-24",
    "pickupTime": "10:00-12:00",
    "storeName": "Belc Hachioji Store",
    "recipientName": "Yamada Taro",
    "phone": "090-1234-5678",
    "remarks": "Please wrap as a gift.",
    "updatedAt": "2024-12-01T10:30:00Z"
  },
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
      "RecipientName must not exceed 200 characters.",
      "Phone must not exceed 30 characters."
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

| Field         | Type     | Description                                      |
|---------------|----------|--------------------------------------------------|
| id            | integer  | ID of the saved `order_forms` record.            |
| pickupDate    | date?    | Requested pickup or delivery date.               |
| pickupTime    | string?  | Preferred time slot.                             |
| storeName     | string?  | Store / branch selected for pickup.              |
| recipientName | string?  | Full name of the recipient.                      |
| phone         | string?  | Contact phone number.                            |
| remarks       | string?  | Additional delivery instructions or notes.       |
| updatedAt     | datetime | Timestamp of the most recent save.               |

---

## Validation Rules

| Rule                               | HTTP Status | Error Code       | Error Detail                                  |
|------------------------------------|-------------|------------------|-----------------------------------------------|
| `recipientName` max 200 characters | 400         | VALIDATION_ERROR | RecipientName must not exceed 200 characters. |
| `phone` max 30 characters          | 400         | VALIDATION_ERROR | Phone must not exceed 30 characters.          |
| `storeName` max 200 characters     | 400         | VALIDATION_ERROR | StoreName must not exceed 200 characters.     |
| `pickupTime` max 50 characters     | 400         | VALIDATION_ERROR | PickupTime must not exceed 50 characters.     |
| `remarks` max 2000 characters      | 400         | VALIDATION_ERROR | Remarks must not exceed 2000 characters.      |

Multiple validation errors can be returned together in the `details` array.

---

## Business Logic

1. Email is extracted from the token claim and `CustomerId` is resolved.
2. The service performs an **upsert** on the `order_forms` table:
   - If no row exists for the customer, a new row is inserted.
   - If a row already exists, it is overwritten entirely with the new values (idempotent save).
3. Calling this endpoint multiple times always replaces the previous form — there is at most **one form draft per customer** at any time.
4. The saved form is fetched and returned in the response.

---

## Example Request
```http
POST /api/v1/orders/form HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "pickupDate": "2024-12-24",
  "pickupTime": "10:00-12:00",
  "storeName": "Belc Hachioji Store",
  "recipientName": "Yamada Taro",
  "phone": "090-1234-5678",
  "remarks": "Please wrap as a gift."
}
```

## Example Response (200 OK)
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Order form saved successfully.",
  "data": {
    "id": 5,
    "pickupDate": "2024-12-24",
    "pickupTime": "10:00-12:00",
    "storeName": "Belc Hachioji Store",
    "recipientName": "Yamada Taro",
    "phone": "090-1234-5678",
    "remarks": "Please wrap as a gift.",
    "updatedAt": "2024-12-01T10:30:00Z"
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```

## Example Request — Partial Draft Save
```http
POST /api/v1/orders/form HTTP/1.1
Host: api.domain.com
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "recipientName": "Yamada Taro",
  "phone": "090-1234-5678"
}
```

## Example Response — Partial Draft (200 OK)
```json
{
  "statusCode": 200,
  "success": true,
  "message": "Order form saved successfully.",
  "data": {
    "id": 5,
    "pickupDate": null,
    "pickupTime": null,
    "storeName": null,
    "recipientName": "Yamada Taro",
    "phone": "090-1234-5678",
    "remarks": null,
    "updatedAt": "2024-12-01T10:35:00Z"
  },
  "errors": null,
  "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
}
```
