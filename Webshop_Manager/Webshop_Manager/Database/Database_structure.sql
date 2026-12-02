CREATE DATABASE IF NOT EXISTS WebshopManager;
USE WebshopManager;

CREATE TABLE IF NOT EXISTS Categories(
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Products(
    ProductID INT AUTO_INCREMENT PRIMARY KEY,
    ProductCode VARCHAR(20) NOT NULL UNIQUE,
    ProductName VARCHAR(150) NOT NULL,
    CategoryID INT NOT NULL,
    Unit VARCHAR(20) NOT NULL,
    ListPrice DECIMAL(12,2) NOT NULL CHECK(ListPrice >= 0),

    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

CREATE TABLE IF NOT EXISTS Customers(
    CustomerID INT AUTO_INCREMENT PRIMARY KEY,
    Email VARCHAR(150) NOT NULL UNIQUE,
    CustomerName VARCHAR(150) NOT NULL,
    City VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS Orders(
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    OrderNumber VARCHAR(20) NOT NULL UNIQUE,
    OrderDate DATE NOT NULL,
    CustomerID INT NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'New' CHECK (Status IN ('New', 'Processing', 'Shipped', 'Completed', 'Cancelled')),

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