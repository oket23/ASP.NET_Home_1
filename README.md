# Customer Management API

A simple REST API server built with ASP.NET Core for managing customer data. This project implements basic CRUD operations, filtering, sorting, and data manipulation.

## 🚀 Technologies

* **Platform**: .NET 9
* **Framework**: ASP.NET Core Web API
* **Language**: C#
* **Architecture**: Controller-Service Pattern
* **Documentation**: Swagger UI

## 📋 Features

The API provides functionality to work with the `Customer` entity. Data is stored in **In-Memory** storage (RAM), so data resets to the initial state when the server is restarted.

### Key Capabilities:
* Retrieve a list of all customers.
* Filter customers by birth year (get those born after a specific year).
* Sort the list by name (A-Z).
* Get detailed customer information by ID.
* Create a new customer.
* Update customer data (supports partial field updates).
* Bulk delete multiple customers by ID.
* Retrieve a list of unique names of all customers.

## 🛠 Getting Started

1.  **Clone the repository:**
    ```bash
    git clone <your-repo-url>
    ```
2.  **Navigate to the project directory:**
    ```bash
    cd Home_1
    ```
3.  **Run the project:**
    ```bash
    dotnet run
    ```
4.  **Open Swagger Documentation:**
    After starting the application, navigate to the following URL in your browser (typically):
    `http://localhost:5000/swagger` or `https://localhost:5001/swagger`

## 🔌 API Endpoints

Base path: `/v1/customers`

### 1. Get All Customers
Retrieves a list of customers with optional filtering and sorting.

* **URL**: `GET /v1/customers`
* **Query Parameters**:
    * `year` (int, optional): Return customers born after this year.
    * `sortByName` (bool, optional): Sort by name (A-Z).

### 2. Get Customer by ID
* **URL**: `GET /v1/customers/{id}`
* **Response 200**: Customer object.
* **Response 404**: If the customer is not found.

### 3. Create Customer
* **URL**: `POST /v1/customers`
* **Body (JSON)**:
    ```json
    {
      "firstName": "John",
      "lastName": "Doe",
      "birthDate": "2000-01-01T00:00:00",
      "reputation": 10
    }
    ```

### 4. Update Customer
Updates an existing customer. You can send only the fields you want to change (other fields will remain unchanged).

* **URL**: `PUT /v1/customers/{id}`
* **Body (JSON)**:
    ```json
    {
      "id": 1,
      "firstName": "John Updated",
      "reputation": 20
    }
    ```
* **Response 404**: If the ID in the URL is not found in the database.

### 5. Delete Customers
Deletes one or multiple customers by their IDs.

* **URL**: `DELETE /v1/customers`
* **Query Parameters**:
    * `ids`: An array of IDs to delete (e.g., `?ids=1&ids=2`).

### 6. Get Unique Names
Returns a list of full names (First Name + Last Name) without duplicates.

* **URL**: `GET /v1/customers/names`
* **Response 200**: Array of strings (`["John Doe", "Jane Smith"]`).
