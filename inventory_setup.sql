CREATE TABLE IF NOT EXISTS inventory (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    product_name TEXT NOT NULL,
    size TEXT NOT NULL,
    stock_count INTEGER NOT NULL,
    price REAL NOT NULL
);

DELETE FROM inventory;

INSERT INTO inventory (product_name, size, stock_count, price) VALUES
('Waterproof Commuter Jacket', 'S', 5, 89.99),
('Waterproof Commuter Jacket', 'M', 0, 89.99),
('Waterproof Commuter Jacket', 'L', 2, 89.99),
('Waterproof Commuter Jacket', 'XL', 3, 89.99),
('Tech-Knit Hoodie', 'S', 8, 54.99),
('Tech-Knit Hoodie', 'M', 10, 54.99),
('Tech-Knit Hoodie', 'L', 6, 54.99),
('Tech-Knit Hoodie', 'XL', 4, 54.99),
('Dry-Fit Running Tee', 'S', 15, 25.00),
('Dry-Fit Running Tee', 'M', 12, 25.00),
('Dry-Fit Running Tee', 'L', 20, 25.00),
('Dry-Fit Running Tee', 'XL', 18, 25.00);