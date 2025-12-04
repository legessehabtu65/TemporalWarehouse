# Testing Concurrency with Postman

This guide explains how to test optimistic concurrency control (RowVersion) using Postman.

## Prerequisites

1. **Backend API running** on `http://localhost:5183`
2. **Postman** installed
3. **PostgreSQL database** with migrations applied
4. **A test product** created in the database

## Understanding Concurrency in This System

- **RowVersion** is used for optimistic concurrency control
- **Stock adjustments** (add/remove stock) DO trigger concurrency checks - this is the main requirement
- **Product updates** (PUT `/api/products/{id}`) also trigger concurrency checks
- When two users try to remove the last item simultaneously, only one will succeed (409 Conflict)

## Step-by-Step Concurrency Test for Stock Adjustments

**Important:** The concurrency requirement specifically applies to stock adjustments. This test demonstrates how two concurrent stock removal operations are handled.

### Step 1: Create a Test Product

**Request:**
```
POST http://localhost:5183/api/products
Content-Type: application/json

{
  "name": "Test Product for Concurrency",
  "sku": "TEST-CONC-001",
  "price": 99.99,
  "initialQuantity": 100
}
```

**Response:** Note the `id` from the response (e.g., `"id": "3fa85f64-5717-4562-b3fc-2c963f66afa6"`)

### Step 2: Set Up Product with Low Stock

**Request:**
```
GET http://localhost:5183/api/products/{product-id}
```

**Response:** Note the `currentQuantity`. For this test, ensure the product has a low quantity (e.g., 1 or 2).

### Step 3: Simulate Concurrent Stock Removals

You need to make **two simultaneous requests** that both try to remove stock from the same product.

#### Option A: Using Postman Runner (Recommended)

1. **Create Request 1** - Remove Stock (User A):
   ```
   POST http://localhost:5183/api/products/{product-id}/stock/remove
   Content-Type: application/json
   Authorization: Bearer {token}
   
   {
     "quantity": 1
   }
   ```

2. **Create Request 2** - Remove Stock (User B):
   ```
   POST http://localhost:5183/api/products/{product-id}/stock/remove
   Content-Type: application/json
   Authorization: Bearer {token}
   
   {
     "quantity": 1
   }
   ```

3. **Use Postman Runner:**
   - Click "Runner" in Postman
   - Add both requests
   - Set **Iterations: 1**
   - Set **Delay: 0ms** (to make them concurrent)
   - Click "Run"

#### Option B: Using Two Postman Windows/Tabs

1. Open **two Postman windows** (or use two tabs)
2. In **Window 1**: Prepare the PUT request but don't send it yet
3. In **Window 2**: Prepare the same PUT request with different data
4. **Quickly send both requests** (within 1-2 seconds of each other)

#### Option C: Using cURL in Parallel

Open two terminal windows and run simultaneously:

**Terminal 1:**
```bash
curl -X POST 'http://localhost:5183/api/products/{product-id}/stock/remove' \
  -H 'Content-Type: application/json' \
  -H 'Authorization: Bearer {token}' \
  -d '{
    "quantity": 1
  }'
```

**Terminal 2:**
```bash
curl -X POST 'http://localhost:5183/api/products/{product-id}/stock/remove' \
  -H 'Content-Type: application/json' \
  -H 'Authorization: Bearer {token}' \
  -d '{
    "quantity": 1
  }'
```

### Step 4: Expected Results

**One request will succeed:**
- Status: `200 OK`
- Response body contains the stock adjustment details:
```json
{
  "id": "...",
  "productId": "...",
  "type": "Remove",
  "quantityChanged": 1,
  "newTotal": 0,
  "occurredAt": "..."
}
```

**One request will fail with concurrency error:**
- Status: `409 Conflict`
- Response body:
```json
{
  "statusCode": 409,
  "message": "The resource has been modified by another user. Please refresh and try again.",
  "type": "ConcurrencyConflict"
}
```
- In development mode, the response also includes a `stackTrace` field with detailed error information

### Step 5: Verify the Result

**Request:**
```
GET http://localhost:5183/api/products/{product-id}
```

**Expected:** 
- If product started with `currentQuantity: 1`
- After both requests: `currentQuantity: 0` (only one removal succeeded)
- The other request received `409 Conflict`

**This demonstrates:** When two users try to remove the last item simultaneously, only one succeeds, as required by the specification.

## Complete Postman Collection Example

### Collection: Concurrency Test

#### 1. Create Test Product
- **Method:** POST
- **URL:** `http://localhost:5183/api/products`
- **Body:**
```json
{
  "name": "Concurrency Test Product",
  "sku": "CONC-TEST-001",
  "price": 50.00,
  "initialQuantity": 50
}
```
- **Tests Tab:** Save the product ID
```javascript
pm.test("Save product ID", function () {
    var jsonData = pm.response.json();
    pm.environment.set("productId", jsonData.id);
});
```

#### 2. Get Product (User A)
- **Method:** GET
- **URL:** `http://localhost:5183/api/products/{{productId}}`

#### 3. Update Product (User A)
- **Method:** PUT
- **URL:** `http://localhost:5183/api/products/{{productId}}`
- **Body:**
```json
{
  "name": "Updated by User A",
  "sku": "CONC-TEST-001",
  "price": 75.00
}
```

#### 4. Update Product (User B) - Concurrent
- **Method:** PUT
- **URL:** `http://localhost:5183/api/products/{{productId}}`
- **Body:**
```json
{
  "name": "Updated by User B",
  "sku": "CONC-TEST-001",
  "price": 100.00
}
```

#### 5. Verify Final State
- **Method:** GET
- **URL:** `http://localhost:5183/api/products/{{productId}}`

## Advanced: Testing with Postman Pre-request Scripts

You can use Postman's pre-request scripts to add delays and make testing easier:

**Pre-request Script (for User B request):**
```javascript
// Add a small delay to simulate concurrent access
// Remove this if you want true concurrency
// pm.sendRequest({
//     url: 'http://localhost:5183/api/products/' + pm.environment.get("productId"),
//     method: 'GET'
// }, function (err, res) {
//     // Wait a bit before updating
// });
```

## Troubleshooting

### Issue: Both requests succeed
**Cause:** Requests are not truly concurrent (one finishes before the other starts)
**Solution:** 
- Use Postman Runner with 0ms delay
- Or use two terminal windows with cURL
- Or add a delay in the handler to simulate processing time

### Issue: No concurrency error
**Possible causes:**
1. Requests are sequential (not concurrent)
2. Database trigger not working
3. RowVersion not configured correctly

**Check:**
```sql
-- Verify trigger exists
SELECT * FROM pg_trigger WHERE tgname = 'update_products_row_version';

-- Verify row_version column exists
\d products

-- Check if row_version is being updated
SELECT id, name, row_version FROM products WHERE id = 'your-product-id';
```

### Issue: Getting 401 Unauthorized
**Solution:** If authentication is enabled, add the JWT token:
```
Authorization: Bearer {your-token}
```

## Testing Stock Adjustments (WITH Concurrency)

Stock adjustments (`/stock/add` and `/stock/remove`) **DO** trigger concurrency conflicts:
- They update the Product entity's `CurrentQuantity` to trigger RowVersion checks
- This ensures that concurrent stock adjustments are properly handled
- If two users try to remove the last item simultaneously, only one will succeed

**Example Scenario:**
- Product has `currentQuantity: 1`
- User A tries to remove 1 → Success (quantity becomes 0)
- User B tries to remove 1 → 409 Conflict (concurrency error)

Both requests read the product, but when saving, EF Core checks the RowVersion. The first request updates it, so the second request's RowVersion is stale and triggers a concurrency exception.

## Summary

- ✅ **Product Updates (PUT)** → Trigger concurrency checks
- ❌ **Stock Adjustments** → Do NOT trigger concurrency checks
- Use **Postman Runner** or **parallel cURL** for best results
- One request succeeds, one fails with concurrency error
- The successful request's changes are persisted

