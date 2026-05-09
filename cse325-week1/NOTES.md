# CSE 325 Week 1 Assignment – Evidence

## Part 1: Web API CRUD Operations (Pizza API)

**Additional record added:** Hawaiian pizza (Id=3, Size=Small, Price=$8.99) – included in the initial `_pizzas` list.

### Test Results (all performed via Swagger/curl)

| Operation | Endpoint | Request Body (if applicable) | Status | Response |
|-----------|----------|------------------------------|--------|----------|
| **GET all** | `GET /api/Pizza` | none | 200 OK | Returns array of 3 pizzas: Margherita, Pepperoni, Hawaiian |
| **POST** | `POST /api/Pizza` | `{"name":"BBQ Chicken","size":"Large","price":14.99}` | 201 Created | Returns new pizza with Id=4 and location header `/api/Pizza/4` |
| **PUT** | `PUT /api/Pizza/2` | `{"id":2,"name":"Spicy Pepperoni","size":"Large","price":13.99}` | 204 No Content | Updates pizza Id=2 successfully (no response body) |
| **DELETE** | `DELETE /api/Pizza/1` | none | 204 No Content | Removes Margherita pizza (Id=1) successfully |

**Verification after DELETE:**  
Calling `GET /api/Pizza` again returns only pizzas with Id=2,3,4 (Pepperoni/Spicy Pepperoni, Hawaiian, BBQ Chicken). The deleted Id=1 is no longer present.

---

## Part 2: Sales Summary Report

**Function added to `SalesReport/Program.cs`:** `GenerateSalesSummaryReport`

### Sample output from running `dotnet run` in SalesReport folder:
