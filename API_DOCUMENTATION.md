# Enterprise CODEX API Documentation

## Overview

The Enterprise CODEX API provides a comprehensive solution for managing hierarchical category and subcategory structures with enterprise-grade security and features.

## Authentication

All endpoints (except `/health`) require authentication using Microsoft Entra ID (Azure AD) with OAuth 2.0.

### Authorization Header

```
Authorization: Bearer {your_access_token}
```

### Required Scopes

- `api://{ClientId}/access_as_user`

## API Endpoints

### Categories

#### 1. Get All Categories

Retrieve all categories with optional filtering for inactive items.

**Endpoint:** `GET /api/categories`

**Query Parameters:**
- `includeInactive` (boolean, optional) - Include inactive categories. Default: `false`

**Response:** `200 OK`

```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Technology",
    "description": "Technology related categories",
    "code": "TECH",
    "subCategories": [],
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00Z",
    "modifiedAt": null,
    "createdBy": "user@example.com"
  }
]
```

---

#### 2. Get Category by ID

Retrieve a specific category by its unique identifier.

**Endpoint:** `GET /api/categories/{id}`

**Path Parameters:**
- `id` (guid) - Category unique identifier

**Response:** `200 OK` or `404 Not Found`

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Technology",
  "description": "Technology related categories",
  "code": "TECH",
  "subCategories": [],
  "isActive": true,
  "createdAt": "2024-01-01T00:00:00Z",
  "modifiedAt": null,
  "createdBy": "user@example.com"
}
```

---

#### 3. Get Category by Code

Retrieve a category by its code.

**Endpoint:** `GET /api/categories/code/{code}`

**Path Parameters:**
- `code` (string) - Category code

**Response:** `200 OK` or `404 Not Found`

---

#### 4. Get Category with All Subcategories

Retrieve a category with its complete hierarchical subcategory structure.

**Endpoint:** `GET /api/categories/{id}/full`

**Path Parameters:**
- `id` (guid) - Category unique identifier

**Response:** `200 OK` or `404 Not Found`

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Technology",
  "description": "Technology related categories",
  "code": "TECH",
  "subCategories": [
    {
      "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
      "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "name": "Software Development",
      "code": "TECH-SD",
      "level": 1,
      "nestedSubCategories": [
        {
          "id": "5fa85f64-5717-4562-b3fc-2c963f66afa8",
          "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
          "parentSubCategoryId": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
          "name": "Frontend Development",
          "code": "TECH-SD-FE",
          "level": 2,
          "nestedSubCategories": []
        }
      ]
    }
  ],
  "isActive": true,
  "createdAt": "2024-01-01T00:00:00Z",
  "modifiedAt": null,
  "createdBy": "user@example.com"
}
```

---

#### 5. Create Category

Create a new category.

**Endpoint:** `POST /api/categories`

**Request Body:**

```json
{
  "name": "Technology",
  "description": "Technology related categories",
  "code": "TECH",
  "isActive": true
}
```

**Validation:**
- `name` - Required, 1-200 characters
- `code` - Required, 1-50 characters
- `description` - Optional, max 1000 characters

**Response:** `201 Created`

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Technology",
  "description": "Technology related categories",
  "code": "TECH",
  "subCategories": [],
  "isActive": true,
  "createdAt": "2024-01-01T00:00:00Z",
  "modifiedAt": null,
  "createdBy": "user@example.com"
}
```

---

#### 6. Update Category

Update an existing category.

**Endpoint:** `PUT /api/categories/{id}`

**Path Parameters:**
- `id` (guid) - Category unique identifier

**Request Body:**

```json
{
  "name": "Updated Technology",
  "description": "Updated description",
  "code": "TECH",
  "isActive": true
}
```

**Response:** `200 OK` or `404 Not Found`

---

#### 7. Delete Category

Delete a category and all its subcategories.

**Endpoint:** `DELETE /api/categories/{id}`

**Path Parameters:**
- `id` (guid) - Category unique identifier

**Response:** `204 No Content` or `404 Not Found`

---

### SubCategories

#### 1. Get SubCategories by Category

Retrieve all subcategories for a specific category.

**Endpoint:** `GET /api/categories/{categoryId}/subcategories`

**Path Parameters:**
- `categoryId` (guid) - Parent category unique identifier

**Query Parameters:**
- `includeInactive` (boolean, optional) - Include inactive subcategories. Default: `false`

**Response:** `200 OK`

```json
[
  {
    "id": "4fa85f64-5717-4562-b3fc-2c963f66afa7",
    "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Software Development",
    "description": "Software development subcategory",
    "code": "TECH-SD",
    "parentSubCategoryId": null,
    "level": 1,
    "nestedSubCategories": [],
    "isActive": true,
    "displayOrder": 1,
    "createdAt": "2024-01-01T00:00:00Z",
    "modifiedAt": null,
    "createdBy": "user@example.com"
  }
]
```

---

#### 2. Get SubCategory by ID

Retrieve a specific subcategory.

**Endpoint:** `GET /api/subcategories/{id}`

**Path Parameters:**
- `id` (guid) - SubCategory unique identifier

**Response:** `200 OK` or `404 Not Found`

---

#### 3. Get Nested SubCategories

Retrieve all nested subcategories for a parent subcategory.

**Endpoint:** `GET /api/subcategories/{id}/nested`

**Path Parameters:**
- `id` (guid) - Parent SubCategory unique identifier

**Response:** `200 OK`

---

#### 4. Create SubCategory

Create a new subcategory.

**Endpoint:** `POST /api/subcategories`

**Request Body:**

```json
{
  "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Software Development",
  "description": "Software development subcategory",
  "code": "TECH-SD",
  "parentSubCategoryId": null,
  "displayOrder": 1,
  "isActive": true
}
```

**Validation:**
- `categoryId` - Required
- `name` - Required, 1-200 characters
- `code` - Required, 1-50 characters
- `description` - Optional, max 1000 characters
- `parentSubCategoryId` - Optional (for nested subcategories)

**Response:** `201 Created`

---

#### 5. Update SubCategory

Update an existing subcategory.

**Endpoint:** `PUT /api/subcategories/{id}`

**Path Parameters:**
- `id` (guid) - SubCategory unique identifier

**Request Body:**

```json
{
  "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "Updated Software Development",
  "description": "Updated description",
  "code": "TECH-SD",
  "parentSubCategoryId": null,
  "displayOrder": 1,
  "isActive": true
}
```

**Response:** `200 OK` or `404 Not Found`

---

#### 6. Delete SubCategory

Delete a subcategory and all its nested subcategories.

**Endpoint:** `DELETE /api/subcategories/{id}`

**Path Parameters:**
- `id` (guid) - SubCategory unique identifier

**Response:** `204 No Content` or `404 Not Found`

---

### Health Check

#### Get Health Status

Check the API health status.

**Endpoint:** `GET /health`

**Authentication:** Not required

**Response:** `200 OK`

```json
{
  "status": "Healthy",
  "timestamp": "2024-01-01T00:00:00Z",
  "service": "Enterprise CODEX API",
  "version": "1.0.0"
}
```

---

## Error Responses

### 400 Bad Request

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["The Name field is required."]
  }
}
```

### 401 Unauthorized

```json
{
  "message": "Unauthorized access"
}
```

### 404 Not Found

```json
{
  "message": "Category with ID {id} not found"
}
```

### 500 Internal Server Error

```json
{
  "message": "An error occurred while processing your request"
}
```

---

## Examples

### Creating a Hierarchical Structure

1. Create a root category:

```bash
POST /api/categories
{
  "name": "Technology",
  "code": "TECH",
  "description": "Technology categories"
}
```

2. Create a first-level subcategory:

```bash
POST /api/subcategories
{
  "categoryId": "{CATEGORY_ID}",
  "name": "Software Development",
  "code": "TECH-SD",
  "displayOrder": 1
}
```

3. Create a nested subcategory:

```bash
POST /api/subcategories
{
  "categoryId": "{CATEGORY_ID}",
  "parentSubCategoryId": "{PARENT_SUBCATEGORY_ID}",
  "name": "Frontend Development",
  "code": "TECH-SD-FE",
  "displayOrder": 1
}
```

4. Query the full hierarchy:

```bash
GET /api/categories/{CATEGORY_ID}/full
```

---

## Rate Limiting

Currently, there are no rate limits. This may be implemented in future versions.

## Versioning

Current API version: **v1**

Future versions will be accessible via URL versioning (e.g., `/api/v2/categories`)
