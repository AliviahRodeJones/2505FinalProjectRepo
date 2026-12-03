DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS OrderItems;

CREATE TABLE Users (
    UserId INTEGER PRIMARY KEY, 
    Username TEXT, 
    UserPassword TEXT, 
    ShoppingCart TEXT, 
    SavedList TEXT
);


INSERT INTO Users (Username, UserPassword) VALUES 
('David P', 'MyPassword123'),
('Morgan S', 'ThisPasswordISSecure987'),
('Patricia M', 'SecretCode11');

SELECT * FROM Users;

PRAGMA foreign_keys = ON;

CREATE TABLE Orders (
    OrderId INTEGER PRIMARY KEY, 
    UserId INTEGER,
    Total DECIMAL(10,2),
    OrderDate TEXT, 
    OrderStatus TEXT, 
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

SELECT * FROM Orders;

INSERT INTO Orders (UserId, Total, OrderDate, OrderStatus) VALUES
(3, 100.96, '11/24/2026', 'Shipped');


CREATE TABLE OrderItems (
    OrderItemId INTEGER PRIMARY KEY,
    OrderId INTEGER, 
    ProductId TEXT, 
    Quantity INTEGER,
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId),
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId)

);

INSERT INTO OrderItems (OrderId, ProductId, Quantity) VALUES
(1, 'PL-002', 2),
(1, 'PL-005', 1),
(1, 'SP-002', 1);

Select * from Users;
Select * from OrderItems;
Select * from Orders;

--Queries used for testing.  
-- SELECT * FROM Users;
-- SELECT UserId, Username, UserPassword FROM Users
-- UPDATE Users SET ShoppingCart = UpdatedUserProfile.ShoppingCart, SavedList = UpdatedUserProfile.SavedList WHERE UserId = UpdatedUserProfile.UserId