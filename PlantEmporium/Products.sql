DROP TABLE IF EXISTS Products;

CREATE TABLE Products (
    ProductId TEXT PRIMARY KEY,
    ProductName TEXT,
    Price DECIMAL,
    Details TEXT,
    ImageFileName TEXT,
    ProductType TEXT
);

INSERT INTO Products (ProductId, ProductName, Details, Price, ImageFileName, ProductType) VALUES
('PL-001', 'Hydrangea', 'Product Details for the Hydrangea Plant', 12.99, 'SampleFlowerImage.jpg', 'Plant'),
('PL-002', 'African Violets', 'Product Details for African Violets Here', 5.49, 'SampleFlowerImage.jpg', 'Plant'),
('PL-003', 'Snake Plant', 'Product Details for Snake Plant', 6.49, 'SampleFlowerImage.jpg', 'Plant'),
('PL-004', 'Aloe Vera', 'Product Details for Aloe Vera', 11.00, 'SampleFlowerImage.jpg', 'Plant'),
('PL-005', 'Tomato', 'Product Details for Tomato', 12.00, 'SampleFlowerImage.jpg', 'Plant'),
('PL-006', 'Roses', 'Product Details for Roses', 15.00, 'SampleFlowerImage.jpg', 'Plant'),
('SP-001', 'Shovel', 'Product Details for Shovel', 5.49, 'SampleFlowerImage.jpg', 'Supply'),
('SP-002', 'Clay Pot', 'Product Details for Clay Pot', 7.00, 'SampleFlowerImage.jpg', 'Supply');


DROP TABLE IF EXISTS RecommendedProducts;

CREATE TABLE RecommendedProducts (
    RecommendationId INTEGER PRIMARY KEY,
    OriginalProductId TEXT,
    RecommendedProductId TEXT, 
    FOREIGN KEY (OriginalProductId) REFERENCES Products(ProductId),
    FOREIGN KEY (RecommendedProductId) REFERENCES Products(ProductId)
);

INSERT INTO RecommendedProducts (RecommendationID, OriginalProductID, RecommendedProductId) VALUES
(001, 'PL-001', 'SP-001'),
(002, 'PL-002', 'SP-002'),
(003, 'PL-003', 'SP-002'),
(004, 'PL-004', 'SP-002'),
(005, 'PL-005', 'SP-001'),
(006, 'PL-005', 'SP-002');

-- Queries used for testing.
-- Select * from Products;
-- Select * from RecommendedProducts;
-- SELECT ProductId, ProductName, Details, Price, ImageFileName, ProductType FROM Products WHERE ProductType = 'Plant';

-- SELECT RecommendedProducts.RecommendedProductId, Products.ProductName FROM RecommendedProducts INNER JOIN Products ON RecommendedProducts.RecommendedProductId = Products.ProductId WHERE OriginalProductId = "PL-001" 
