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
| Header        | Value                | Required |
|---------------|----------------------|----------|
| Authorization | `Bearer <token>`     | Yes      |
| Content-Type  | `application/json`   | Yes      |

### Request Body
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

| Field         | Type         | Required | Max Length | Description                                     |
|---------------|--------------|----------|------------|-------------------------------------------------|
| pickupDate    | date string  | No       | —          | Pickup / delivery date (`YYYY-MM-DD` format).   |
| pickupTime    | string       | No       | 50         | Preferred time slot (e.g. "10:00-12:00").       |
| storeName     | string       | No       | 200        | Store name or branch for in-store pickup.       |
| recipientName | string       | No       | 200        | Full name of the recipient.                     |
| phone         | string       | No       | 30         | Contact phone number.                           |
| remarks       | string       | No       | 2000       | Additional remarks or delivery instructions.    |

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
  "type": "https://httpstatuses.com/400",
  "title": "Validation failed",
  "status": 400,
  "detail": "RecipientName must not exceed 200 characters.",
  "instance": "/api/v1/orders/form",
  "correlationId": "..."
}
```

---

## Validation Rules

| Rule                                   | HTTP Status | Error                                          |
|----------------------------------------|-------------|------------------------------------------------|
| `recipientName` max 200 characters     | 400         | RecipientName must not exceed 200 characters.  |
| `phone` max 30 characters              | 400         | Phone must not exceed 30 characters.           |
| `storeName` max 200 characters         | 400         | StoreName must not exceed 200 characters.      |
| `pickupTime` max 50 characters         | 400         | PickupTime must not exceed 50 characters.      |
| `remarks` max 2000 characters          | 400         | Remarks must not exceed 2000 characters.       |

All fields are optional; the form can be saved as a partial draft.

---

## Business Logic

1. Email is extracted from the token claim, and `CustomerId` is resolved.
2. The service performs an **upsert** on `order_forms`:
   - If no row exists for the customer, a new row is inserted.
   - If a row already exists, it is overwritten with the new values (idempotent save).
3. The saved form data is fetched and returned.
4. Calling this endpoint multiple times replaces the previous form data — there is always at most **one form per customer**.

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
