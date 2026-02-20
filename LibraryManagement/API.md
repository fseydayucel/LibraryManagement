# LibraryManagement API Documentation

Version: v1  
Base URL: https://localhost:{port}  
Swagger UI: /swagger

Security: All requests require an API key header:

```
X-Api-Key: your-api-key
```

---

## GET /api/Authors
Returns all authors. Optional filter: `?name=`.

### Example Response
```json
[
  {
    "authorId": 1,
    "name": "J. K. Rowling",
    "books": []
  }
]
```

---

## POST /api/Authors
Creates a new author.

### Example Request
```json
{
  "name": "New Author",
  "books": []
}
```

### Example Response
```json
{
  "authorId": 5,
  "name": "New Author",
  "books": []
}
```

---

## GET /api/Authors/{id}
Returns an author by ID.

### Example Response
```json
{
  "authorId": 1,
  "name": "J. K. Rowling",
  "books": []
}
```

---

## PUT /api/Authors/{id}
Updates an author.

### Example Request
```json
{
  "authorId": 1,
  "name": "Updated Name",
  "books": []
}
```

---

## DELETE /api/Authors/{id}
Deletes an author.

---

# Books API

## GET /api/Books
Optional filters: `title`, `author`, `categoryId`.

### Example Response
```json
[
  {
    "bookId": 10,
    "title": "Sample Book",
    "isbn": "9780747532743",
    "publicationYear": 1997,
    "categoryId": 2,
    "libraryBranchId": 1,
    "shelfLocation": "A1-3",
    "status": 0,
    "isAvailable": true
  }
]
```

---

## POST /api/Books
Creates a new book.

### Example Request
```json
{
  "title": "New Book",
  "isbn": "1234567890",
  "publicationYear": 2024,
  "categoryId": 1,
  "libraryBranchId": 1,
  "shelfLocation": "B2-1",
  "status": 0
}
```

---

## GET /api/Books/{id}
Returns a book by ID.

### Example Response
```json
{
  "bookId": 10,
  "title": "Sample Book",
  "isbn": "9780747532743",
  "publicationYear": 1997,
  "categoryId": 2,
  "libraryBranchId": 1,
  "shelfLocation": "A1-3",
  "status": 0,
  "isAvailable": true
}
```

---

## PUT /api/Books/{id}
Updates a book.

---

## DELETE /api/Books/{id}
Deletes a book.

---

# Categories API

## GET /api/Categories
Returns all categories.

---

## POST /api/Categories
Creates a category.

### Example Request
```json
{
  "name": "New Category"
}
```

---

## GET /api/Categories/{id}
Returns a category.

### Example Response
```json
{
  "categoryId": 1,
  "name": "Sci-Fi"
}
```

---

## PUT /api/Categories/{id}
Updates a category.

---

## DELETE /api/Categories/{id}
Deletes a category.

---

# Customers API

## GET /api/Customers
Returns all customers.

---

## POST /api/Customers
Creates a customer.

### Example Request
```json
{
  "name": "Jane Smith",
  "cardNumber": "CARD-002",
  "email": "jane@example.com",
  "phone": "555-1000",
  "joinedAtUtc": "2025-01-01T10:00:00Z",
  "maxLoans": 5
}
```

---

## GET /api/Customers/{id}
Returns a customer.

### Example Response
```json
{
  "customerId": 1,
  "name": "John Doe",
  "cardNumber": "CARD-001",
  "email": "john@example.com",
  "maxLoans": 10
}
```

---

## PUT /api/Customers/{id}
Updates a customer.

---

## DELETE /api/Customers/{id}
Deletes a customer.

---

# Library Branches API

## GET /api/LibraryBranches
Returns all branches.

---

## POST /api/LibraryBranches
Creates a branch.

### Example Request
```json
{
  "branchName": "New Branch"
}
```

---

## GET /api/LibraryBranches/{id}
Returns a branch.

---

## PUT /api/LibraryBranches/{id}
Updates a branch.

---

## DELETE /api/LibraryBranches/{id}
Deletes a branch.

---

# Loans API

## GET /api/Loans
Returns all loans.

### Example Response
```json
{
  "loanId": 1,
  "bookId": 10,
  "customerId": 1,
  "loanedAtUtc": "2025-01-20T09:00:00Z",
  "dueAtUtc": "2025-02-03T09:00:00Z",
  "returnedAtUtc": null,
  "renewalCount": 0
}
```

---

## POST /api/Loans
Creates a loan.

### Example Request
```json
{
  "bookId": 10,
  "customerId": 1,
  "dueAtUtc": "2025-02-03T09:00:00Z"
}
```

---

## GET /api/Loans/{id}
Returns a loan.

---

## DELETE /api/Loans/{id}
Deletes a loan.

---

## POST /api/Loans/{id}/return
Marks a loan as returned.

---

## POST /api/Loans/{id}/renew
Renews a loan.
