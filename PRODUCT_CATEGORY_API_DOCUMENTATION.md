# Product Listing Category Wise API

## Overview
This documentation defines three API endpoints:
1. **Category List** — Lightweight endpoint returning minimal category information (ID and name only)
2. **Product Listing by Category** — Retrieves all categories with their associated products and images with pagination (with optional categoryId filter)
3. **Product Details** — Retrieves detailed information for a single product with its images

---

## Database Tables

| Table | Key Fields | Purpose |
|-------|-----------|---------|
| `categories` | id, name, code, parentId, position, isActive, createdAt, updatedAt | Stores category master data |
| `products` | id, name, slug, price, productCode, availableStock, isActive, createdAt, updatedAt | Stores product details |
| `product_categories` | productId, categoryId | Join table linking products to categories (Many-to-Many) |
| `product_images` | id, productId, imageUrl, altText, sortOrder, isPrimary, createdAt | Stores product images |

---

## API #1: Category List (Lightweight)

### Request
```http
GET /api/v1/categories
Authorization: Bearer {token}
```

### Query Parameters
None

### Authorization
- **Type**: Bearer Token
- **Token**: Static bearer token from appsettings.json

### Response Structure

#### Success Response (200 OK)

```json
{
  "statusCode": 200,
  "success": true,
  "message": "Categories retrieved successfully.",
  "data": [
    {
      "categoryId": <long>,
      "categoryName": "<string>"
    },
    {
      "categoryId": 30,
      "categoryName": "和菓子 (Wagashi)"
    },
    {
      "categoryId": 31,
      "categoryName": "お茶 (Ocha)"
    }
  ],
  "errors": null,
  "correlationId": "<string>"
}
```

#### Error Response (500 Internal Server Error)

```json
{
  "statusCode": 500,
  "success": false,
  "message": "<error message>",
  "data": null,
  "errors": [
    {
      "code": "<error code>",
      "details": [
        "<error detail>"
      ]
    }
  ],
  "correlationId": "<string>"
}
```

---

## Response Structure

### Success Response (200 OK)

```json
{
  "statusCode": 200,
  "success": true,
  "message": "Categories with products and images retrieved successfully",
  "data": [
    {
      "categoryId": <long>,
      "categoryName": "<string>",
      "products": [
        {
          "id": <long>,
          "name": "<string>",
          "slug": "<string>",
          "description": "<string>",
          "longDescription": "<string>",
          "price": <decimal>,
          "priceWithoutTax": <decimal>,
          "priceWithTax": <decimal>,
          "taxPercentage": <decimal>,
          "productCode": "<string>",
          "makerName": "<string>",
          "size": "<string>",
          "availableStock": <int>,
          "isLimitedQuantity": <boolean>,
          "isOutOfStock": <boolean>,
          "isActive": <boolean>,
          "createdAt": "<DateTime>",
          "updatedAt": "<DateTime>",
          "images": [
            {
              "id": <long>,
              "productId": <long>,
              "imageUrl": "<string>",
              "altText": "<string>",
              "sortOrder": <int>,
              "isPrimary": <boolean>,
              "createdAt": "<DateTime>"
            }
          ]
        }
      ]
    }
  ],
  "pagination": {
    "totalCount": <int>,
    "totalPages": <int>,
    "currentPage": <int>,
    "pageSize": <int>,
    "hasNextPage": <boolean>,
    "hasPreviousPage": <boolean>
  },
  "errors": null,
  "correlationId": "<string>"
}
```

### Error Response (500 Internal Server Error)

```json
{
  "statusCode": 500,
  "success": false,
  "message": "<error message>",
  "data": null,
  "errors": [
    {
      "code": "<error code>",
      "details": [
        "<error detail>"
      ]
    }
  ],
  "correlationId": "<string>"
}
```

---

## Data Transfer Objects (DTOs)

### Product Listing API

| DTO Name | Location | Fields |
|----------|----------|--------|
| `CategoryWithProductsResponse` | `ECWebApi.Repositories/Models/Category/` | categoryId (long), categoryName (string), products (List<ProductResponse>) |
| `ProductImageResponse` | `ECWebApi.Repositories/Models/Product/` | id (long), productId (long), imageUrl (string), altText (string), sortOrder (int), isPrimary (bool), createdAt (DateTime) |
| `PaginationMetadata` | `ECWebApi.Repositories/Models/Common/` | totalCount, totalPages, currentPage, pageSize, hasNextPage, hasPreviousPage |

### Category List API

| DTO Name | Location | Fields |
|----------|----------|--------|
| `CategoryListResponse` | `ECWebApi.Repositories/Models/Category/` | categoryId (long), categoryName (string) |

### Updates to Existing DTOs

| File | Update |
|------|--------|
| `ECWebApi.Repositories/Models/Common/ApiResponse.cs` | Add property: `pagination` (PaginationMetadata) |
| `ECWebApi.Repositories/Models/Product/ProductResponse.cs` | Add property: `images` (List<ProductImageResponse>) |

---

## API #2: Product Listing by Category

### Request
```http
GET /api/v1/products?pageNumber=1&pageSize=10
Authorization: Bearer {token}
```

### Query Parameters
| Parameter | Type | Default | Required | Description |
|-----------|------|---------|----------|-------------|
| `categoryId` | long | null | No | Optional filter: retrieve only products from a specific category by ID |
| `pageNumber` | int | 1 | No | Current page (1-based indexing) |
| `pageSize` | int | 10 | No | Items per page |

### Authorization
- **Type**: Bearer Token
- **Token**: Static bearer token from appsettings.json

### Response Structure

#### Success Response (200 OK)

```json
{
  "statusCode": 200,
  "success": true,
  "message": "Categories retrieved successfully.",
  "data": [
    {
      "categoryId": <long>,
      "categoryName": "<string>"
    },
    {
      "categoryId": 30,
      "categoryName": "和菓子 (Wagashi)"
    },
    {
      "categoryId": 31,
      "categoryName": "大福 (Daifuku)"
    }
  ],
  "errors": null,
  "correlationId": "<string>"
}
```

#### Error Response (500 Internal Server Error)

```json
{
  "statusCode": 500,
  "success": false,
  "message": "<error message>",
  "data": null,
  "errors": [
    {
      "code": "<error code>",
      "details": [
        "<error detail>"
      ]
    }
  ],
  "correlationId": "<string>"
}
```

---

## API #3: Product Details

### Request
```http
GET /api/v1/products/{id}
Authorization: Bearer {token}
```

### Path Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| `id` | long | Yes | Product ID |

### Authorization
- **Type**: Bearer Token
- **Token**: Static bearer token from appsettings.json

### Response Structure

#### Success Response (200 OK)
Same as product details in the Product Listing API response

#### Error Response (404 Not Found / 500 Internal Server Error)
```json
{
  "statusCode": 404,
  "success": false,
  "message": "Product not found",
  "data": null,
  "errors": null,
  "correlationId": "<string>"
}
```

---

## API Usage Examples

### Category List Examples

```bash
# Get lightweight category list (minimal fields)
curl -X GET "http://localhost:5081/api/v1/categories" \
  -H "Authorization: Bearer {token}"
```

### Product Listing by Category Examples

```bash
# Get all categories with products (page 1, 5 items per page)
curl -X GET "http://localhost:5081/api/v1/products?pageNumber=1&pageSize=5" \
  -H "Authorization: Bearer {token}"

# Get specific category (categoryId=30) with all products
curl -X GET "http://localhost:5081/api/v1/products?categoryId=30" \
  -H "Authorization: Bearer {token}"

# Get specific category with custom pagination
curl -X GET "http://localhost:5081/api/v1/products?categoryId=31&pageNumber=1&pageSize=10" \
  -H "Authorization: Bearer {token}"
```

### Product Details Examples

```bash
# Get product details with images
curl -X GET "http://localhost:5081/api/v1/products/16" \
  -H "Authorization: Bearer {token}"
```

---

## Verification Checklist

### Category List API

- [x] CategoryListResponse DTO created
- [x] Repository method GetCategoriesAsync implemented
- [x] Service method GetCategoryListAsync implemented
- [x] AutoMapper mapping Category → CategoryListResponse configured
- [x] CategoriesController created with [HttpGet] action
- [x] Test lightweight endpoint: `/api/v1/categories`
- [x] Verify minimal category data (categoryId, categoryName only)
- [x] Check correlation ID is included in response
- [x] Validate authorization header is required
- [x] Verify response excludes pagination metadata

### Product Listing API

- [x] DTOs created in correct folders
- [x] Repository method returns categories with products and images
- [x] Service method calculates pagination metadata correctly
- [x] AutoMapper mappings configured for nested objects
- [x] Controller endpoint accepts categoryId (optional), pageNumber, and pageSize parameters
- [x] Test without categoryId (all categories): `/api/v1/products?pageNumber=1&pageSize=5`
- [x] Test with categoryId (specific category): `/api/v1/products?categoryId=30`
- [x] Test pagination: verify totalPages, hasNextPage, hasPreviousPage
- [x] Verify product images are included for each product
- [x] Test with category having no products (empty array)
- [x] Test with product having no images (empty array)
- [x] Verify only active categories and products are returned
- [x] Check correlation ID is included in response
- [x] Validate authorization header is required

### Product Details API

- [x] Endpoint accepts productId as path parameter
- [x] Test with valid product ID: `/api/v1/products/{id}`
- [x] Test with invalid product ID (404 response)
- [x] Verify product images are included in response
- [x] Verify only active products are returned
- [x] Check correlation ID is included in response
- [x] Validate authorization header is required
- [x] Verify error response for non-existent product
