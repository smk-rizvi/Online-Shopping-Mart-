-- Insert admin user (password: Admin@123)
INSERT INTO "Users" ("Username", "Email", "HashedPassword", "Role", "CreatedAt", "UpdatedAt") 
VALUES ('admin', 'admin@shop.com', '$2a$11$YourHashedPasswordHere', 'admin', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
ON CONFLICT ("Email") DO NOTHING;

-- Insert sample products
INSERT INTO "Products" ("Name", "Description", "Price", "Stock", "Category", "ImageUrl", "CreatedAt", "UpdatedAt") 
VALUES 
('Gaming Laptop', 'High-performance laptop with RTX 4060 GPU', 1299.99, 15, 'Electronics', 'https://images.unsplash.com/photo-1603302576837-37561b2e2302?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Wireless Mouse', 'Ergonomic wireless mouse with RGB lighting', 29.99, 50, 'Electronics', 'https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Mechanical Keyboard', 'RGB mechanical keyboard with Cherry MX switches', 89.99, 30, 'Electronics', 'https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('4K Monitor', '27-inch 4K UHD monitor with HDR support', 399.99, 20, 'Electronics', 'https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('USB-C Hub', '7-in-1 USB-C hub with multiple ports', 49.99, 40, 'Electronics', 'https://images.unsplash.com/photo-1625948515291-69613efd103f?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Wireless Headphones', 'Noise-cancelling over-ear headphones', 199.99, 25, 'Electronics', 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Smartphone', 'Latest flagship smartphone with 5G', 799.99, 35, 'Electronics', 'https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Tablet', '10-inch tablet with stylus support', 449.99, 18, 'Electronics', 'https://images.unsplash.com/photo-1561154464-82e9adf32764?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('Smart Watch', 'Fitness tracking smartwatch with GPS', 249.99, 45, 'Electronics', 'https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP),
('External SSD', '1TB portable SSD with USB 3.2', 129.99, 60, 'Electronics', 'https://images.unsplash.com/photo-1531492746076-161ca9bcad58?w=400', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
ON CONFLICT DO NOTHING;
