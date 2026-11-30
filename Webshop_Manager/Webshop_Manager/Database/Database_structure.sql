CREATE DATABASE IF NOT EXISTS WebshopManager;
USE WebshopManager;

CREATE TABLE IF NOT EXISTS Categories(
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Products(
    ProductID INT AUTO_INCREMENT PRIMARY KEY,
    ProductCode NVARCHAR(20) NOT NULL UNIQUE,
    ProductName NVARCHAR(150) NOT NULL,
    CategoryID INT NOT NULL,
    Unit NVARCHAR(20) NOT NULL,
    ListPrice DECIMAL(12,2) NOT NULL CHECK(ListPrice >= 0),

    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

CREATE TABLE IF NOT EXISTS Customers(
    CustomerID INT AUTO_INCREMENT PRIMARY KEY,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    CustomerName NVARCHAR(150) NOT NULL,
    City NVARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS Orders(
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    OrderNumber NVARCHAR(20) NOT NULL UNIQUE,
    OrderDate DATE NOT NULL,
    CustomerID INT NOT NULL,
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')),

    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE IF NOT EXISTS OrderItems(
    OrderID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(12,2) NOT NULL CHECK (UnitPrice >= 0),

    PRIMARY KEY (OrderID, ProductID),
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);