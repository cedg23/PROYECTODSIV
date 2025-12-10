--- INSERTS CATEGORIAS
INSERT INTO CategoriaRopa (NombreCategoria)
VALUES
    -- Categorías de Mujer
    ('Blusas'),
    ('Vestidos'),
    ('Faldas'),
    ('Conjuntos'),
    ('Ropa Formal'),
    ('Vestidos Tipicos'),

    -- Categorías de Hombre
    ('Pantalones'),
    ('Sweaters'),
    ('Ropa Casual'),
    ('Ropa Formal'),
    ('Trajes Tipicos');

--INSERTS PARA ROPA DE MUJER ---
--BLUSAS
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Blusa Básica Algodón', 'Mujer', 1, 12.99, 'https://i.ibb.co/XZGHY4J3/1.jpg', GETDATE()),
('Blusa Manga Corta', 'Mujer', 1, 14.50, 'https://i.ibb.co/8nGj2Syw/unnamed.jpg', GETDATE()),
('Blusa Estampado Floral', 'Mujer', 1, 16.99, 'https://i.ibb.co/hJ9BBR4X/unnamed.jpg', GETDATE()),
('Blusa Elegante Seda', 'Mujer', 1, 24.90, 'https://i.ibb.co/V4Zz3yJ/unnamed.jpg', GETDATE()),
('Blusa Casual Cuello V', 'Mujer', 1, 18.50, 'https://i.ibb.co/XZjHzbjN/unnamed.jpg', GETDATE()),
('Blusa Manga Larga', 'Mujer', 1, 19.99, 'https://i.ibb.co/sddxJR7G/unnamed.jpg', GETDATE()),
('Blusa Crop Top', 'Mujer', 1, 13.50, 'https://i.ibb.co/VYDHvjtw/unnamed.jpg', GETDATE()),
('Blusa Tejida Ligera', 'Mujer', 1, 17.50, 'https://i.ibb.co/q3KYZGZw/unnamed.jpg', GETDATE()),
('Blusa Estilo Boho', 'Mujer', 1, 21.99, 'https://i.ibb.co/CphJWL6n/unnamed.jpg', GETDATE()),
('Blusa de Oficina', 'Mujer', 1, 22.50, 'https://i.ibb.co/h14TLVrX/unnamed.jpg', GETDATE());
-- VESTIDOS
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Vestido Casual Verano', 'Mujer', 2, 27.99, 'https://i.ibb.co/kVQ7p5RG/unnamed.jpg', GETDATE()),
('Vestido Elegante Liso', 'Mujer', 2, 45.99, 'https://i.ibb.co/PpsymLG/unnamed.jpg', GETDATE()),
('Vestido Floral Corto', 'Mujer', 2, 32.50, 'https://i.ibb.co/yFrmQ1ZB/unnamed.jpg', GETDATE()),
('Vestido de Fiesta Largo', 'Mujer', 2, 59.99, 'https://i.ibb.co/3XVmZWX/unnamed.jpg', GETDATE()),
('Vestido Casual Manga Corta', 'Mujer', 2, 24.50, 'https://i.ibb.co/RpNBnNQx/unnamed.jpg', GETDATE()),
('Vestido Bodycon', 'Mujer', 2, 34.99, 'https://i.ibb.co/wh2GFWHL/unnamed.jpg', GETDATE()),
('Vestido Elegante Brillante', 'Mujer', 2, 69.50, 'https://i.ibb.co/6c5pJR1H/unnamed.jpg', GETDATE()),
('Vestido Denim', 'Mujer', 2, 28.50, 'https://i.ibb.co/m5J13TvQ/unnamed.jpg', GETDATE()),
('Vestido Plisado', 'Mujer', 2, 33.99, 'https://i.ibb.co/PsVgkFsH/unnamed.jpg', GETDATE()),
('Vestido Maxi', 'Mujer', 2, 38.75, 'https://i.ibb.co/9mXtW1W9/unnamed.jpg', GETDATE());

--FALDAS
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Falda Plisada', 'Mujer', 3, 18.99, 'https://i.ibb.co/ksCFWhZx/Captura-de-pantalla-2025-12-08-034830.png', GETDATE()),
('Falda Lápiz', 'Mujer', 3, 24.50, 'https://i.ibb.co/4wXCjXZk/lapiz.png', GETDATE()),
('Falda Denim Corta', 'Mujer', 3, 21.99, 'https://i.ibb.co/ffrT3zp/corta.png', GETDATE()),
('Falda Casual Verano', 'Mujer', 3, 17.50, 'https://i.ibb.co/8Dp1G6wv/casual-Verano.png', GETDATE()),
('Falda Tabla Escolar', 'Mujer', 3, 16.99, 'https://i.ibb.co/m5qjWqYw/escuela.png', GETDATE()),
('Falda Midi Elegante', 'Mujer', 3, 29.99, 'https://i.ibb.co/qQWJTQH/midi.png', GETDATE()),
('Falda Satinada', 'Mujer', 3, 27.50, 'https://i.ibb.co/Q3MgXTMC/satinada.png', GETDATE()),
('Falda Vintage', 'Mujer', 3, 23.99, 'https://i.ibb.co/VW96ptwX/falda.png', GETDATE()),
('Falda Stretch', 'Mujer', 3, 19.50, 'https://i.ibb.co/p6NngrZF/faldanegra.png', GETDATE()),
('Falda Bohemia', 'Mujer', 3, 26.50, 'https://i.ibb.co/SX7nWvq9/Captura-de-pantalla-2025-12-08-041811.png', GETDATE());

--CONJUNTOS
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Conjunto Deportivo Mujer', 'Mujer', 4, 32.99, 'https://i.ibb.co/JwQKQyXk/unnamed.jpg', GETDATE()),
('Conjunto Casual 2 Piezas', 'Mujer', 4, 29.99, 'https://i.ibb.co/7TyJ9QD/unnamed.jpg', GETDATE()),
('Conjunto Elegante', 'Mujer', 4, 45.50, 'https://i.ibb.co/G4xVwZ9n/unnamed.jpg', GETDATE()),
('Conjunto de Verano', 'Mujer', 4, 27.50, 'https://i.ibb.co/R4v7Vq95/unnamed.jpg', GETDATE()),
('Conjunto Oversize', 'Mujer', 4, 34.99, 'https://i.ibb.co/YFrT2vVY/unnamed.jpg', GETDATE()),
('Conjunto Formal Femenino', 'Mujer', 4, 49.99, 'https://i.ibb.co/xdyj1wG/unnamed.jpg', GETDATE()),
('Conjunto Croptop + Falda', 'Mujer', 4, 31.75, 'https://i.ibb.co/1Gsrss4D/unnamed.jpg', GETDATE()),
('Conjunto Suave Algodón', 'Mujer', 4, 25.99, 'https://i.ibb.co/DfZGFqhc/unnamed.jpg', GETDATE()),
('Conjunto Estampado', 'Mujer', 4, 33.50, 'https://i.ibb.co/6R65vrss/unnamed.jpg', GETDATE()),
('Conjunto Nocturno Mujer', 'Mujer', 4, 42.99, 'https://i.ibb.co/ksMRsWks/unnamed.jpg', GETDATE());

-- ROPA FORMAL
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Blazer Formal Mujer', 'Mujer', 5, 39.99, 'https://i.ibb.co/yc12xqqc/Captura-de-pantalla-2025-12-08-141650.png', GETDATE()),
('Blazer Blanco Mujer', 'Mujer', 5, 42.50, 'https://i.ibb.co/Sp0bJqJ/blazerblanco.png', GETDATE()),
('Pantalón Formal Mujer', 'Mujer', 5, 28.99, 'https://i.ibb.co/2Y6Mz9mb/Captura-de-pantalla-2025-12-08-142244.png', GETDATE()),
('Camisa Formal Femenina', 'Mujer', 5, 21.99, 'https://i.ibb.co/pBxMkJ5d/Captura-de-pantalla-2025-12-08-142329.png', GETDATE()),
('Falda Formal Oficina', 'Mujer', 5, 24.75, 'https://i.ibb.co/wrQ0Kwf5/Captura-de-pantalla-2025-12-08-142415.png', GETDATE()),
('Blazer Beige Mujer', 'Mujer', 5, 44.99, 'https://i.ibb.co/Z6gC1jsF/Captura-de-pantalla-2025-12-08-142502.png', GETDATE()),
('Camisa Manga Larga Formal', 'Mujer', 5, 23.50, 'https://i.ibb.co/JwhQJyDN/mangalarga.png', GETDATE()),
('Chaqueta Sastre Negra', 'Mujer', 5, 29.50, 'https://i.ibb.co/PZ6YsBG1/cnegra.png', GETDATE()),
('Blazer Corte Italiano', 'Mujer', 5, 48.99, 'https://i.ibb.co/rKy1Z46K/aaa.png', GETDATE()),
('Camisa Satinada Formal', 'Mujer', 5, 27.99, 'https://i.ibb.co/nNhSfJnd/Captura-de-pantalla-2025-12-08-143917.png', GETDATE());

--VESTIDOS TIPICOS 

INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Conjunto Tipico', 'Mujer', 6, 39.99, 'https://i.ibb.co/Vc0qQztG/unnamed.jpg', GETDATE()),
('Camisa Tipica alusiva Anaranjada', 'Mujer', 6, 30.99, 'https://i.ibb.co/215RW1Gv/unnamed.jpg', GETDATE()),
('Camisa Tipica alusiva Morada', 'Mujer', 6, 30.99, 'https://i.ibb.co/CKy0pLdN/unnamed.jpg', GETDATE()),
('Camisa Tipica - Nagua', 'Mujer', 6, 40.99, 'https://i.ibb.co/dwGZN54F/62e5bb38-c58e-445c-a1eb-89ee1e2cbcf6.jpg', GETDATE()),
('Camisa Tipica alusiva - Verde/Anaranjada', 'Mujer', 6, 29.99, 'https://i.ibb.co/whJv0Jbr/7b82db02-95d7-4990-821c-b85daa52dbf2.jpg', GETDATE()),
('Camisa Tipica alusiva - Blanca', 'Mujer', 6, 50.99, 'https://i.ibb.co/nMPT3PFp/ca37914b-d0f0-489f-bfbe-67b97dc024bd.jpg', GETDATE()),
('Camisa Tipica Morada', 'Mujer', 6, 44.99, 'https://i.ibb.co/ZpMRpy4S/7d882faa-7dfd-467a-9051-f3186736f1a2.jpg', GETDATE()),
('Camisa Tipica - Camisola', 'Mujer', 6, 44.99, 'https://i.ibb.co/4RDmqW64/unnamed.jpg', GETDATE()),
('Camisa Tipica - Tonosieña Rosada', 'Mujer', 6, 44.99, 'https://i.ibb.co/yBkxjjL8/unnamed.jpg', GETDATE());



--INSERTS PARA ROPA DE HOMBRE ---

--PANTALONES HOMBRE
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Pantalón Jeans', 'Hombre', 7, 29.99, 'https://i.ibb.co/VcG0HRpj/unnamed.jpg', GETDATE()),
('Pantalón Casual', 'Hombre', 7, 25.50, 'https://i.ibb.co/7xcb46fx/unnamed.jpg', GETDATE()),
('Pantalón Cargo', 'Hombre', 7, 34.75, 'https://i.ibb.co/J6j1952/Captura-de-pantalla-2025-12-08-145004.png', GETDATE()),
('Pantalón Chino', 'Hombre', 7, 31.99, 'https://i.ibb.co/2Yqp8395/Pchino.png', GETDATE()),
('Pantalón Slim Fit', 'Hombre', 7, 28.99, 'https://i.ibb.co/zhtqdb5w/Captura-de-pantalla-2025-12-08-145128.png', GETDATE()),
('Pantalón Jogger Hombre', 'Hombre', 7, 22.50, 'https://i.ibb.co/wNZR426r/Captura-de-pantalla-2025-12-08-145212.png', GETDATE()),
('Pantalón Deportivo Hombre', 'Hombre', 7, 24.99, 'https://i.ibb.co/yF466DrC/Pdeportivo.png', GETDATE()),
('Pantalón Azul Casual', 'Hombre', 7, 26.90, 'https://i.ibb.co/zW76d35n/azulcasual.png', GETDATE()),
('Pantalón Negro Elegante', 'Hombre', 7, 33.50, 'https://i.ibb.co/N60rGPWv/negroformal.png', GETDATE());

-- SUETERES HOMBRE
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Suéter Tejido', 'Hombre', 8, 24.99, 'https://i.ibb.co/cKKmWJTf/Tejido.png', GETDATE()),
('Suéter Ligero', 'Hombre', 8, 19.50, 'https://i.ibb.co/zHbgJgGG/Ligero.png', GETDATE()),
('Suéter Invierno', 'Hombre', 8, 29.99, 'https://i.ibb.co/zVVbnKkD/Invierno.png', GETDATE()),
('Suéter Cuello Alto', 'Hombre', 8, 32.50, 'https://i.ibb.co/xqfgdcsy/Cuello-Alto.png', GETDATE()),
('Suéter Casual Algodón', 'Hombre', 8, 22.50, 'https://i.ibb.co/cKDDbpJq/casualalgodon.png', GETDATE()),
('Suéter Cuello V', 'Hombre', 8, 34.99, 'https://i.ibb.co/4w285DLM/cuello-V.png', GETDATE()),
('Suéter Manga corta', 'Hombre', 8, 18.75, 'https://i.ibb.co/Fqd63S4L/mangacorta.png', GETDATE()),
('Suéter Rayado', 'Hombre', 8, 23.99, 'https://i.ibb.co/kVY8D4jr/rayado.png', GETDATE()),
('Suéter Deportivo', 'Hombre', 8, 27.50, 'https://i.ibb.co/DPr6kF5x/deportivo.png', GETDATE()),
('Suéter Blanco Clasico', 'Hombre', 8, 25.99, 'https://i.ibb.co/4RBkNtym/clasico.png', GETDATE());
--ROPA CASUAL HOMBRE
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Polo Azul Casual','Hombre',9,11.99,'https://i.ibb.co/qLwGqp1T/Polo-Azul-Casual.png',GETDATE()),
('Camisa de Jean Casual','Hombre',9,12.99,'https://i.ibb.co/jkwgf4Xq/Camisajean-Casual.png',GETDATE()),
('Camisa Estampado Veraniego','Hombre',9,8.99,'https://i.ibb.co/yF7wDLz6/Camisa-Estampado-Veraniego.png',GETDATE()),
('Camisa Casual - Cuadros Rojos','Hombre',9,11.99,'https://i.ibb.co/YB7YZYL9/Camisade-Cuadro-Roja.png',GETDATE()),
('Camiseta Casual', 'Hombre', 9, 12.99, 'https://i.ibb.co/D6K1b7F/camisetacasual.png', GETDATE()),
('Hoodie Casual', 'Hombre', 9, 29.99, 'https://i.ibb.co/27DzgZmj/hoodiecasual.png', GETDATE()),
('Short Casual', 'Hombre', 9, 16.50, 'https://i.ibb.co/MHC9nbH/shortcasual.png', GETDATE()),
('Camiseta Oversize', 'Hombre', 9, 14.99, 'https://i.ibb.co/5XHVp9mm/oversize.png', GETDATE()),
('Hoodie Estampado', 'Hombre', 9, 32.50, 'https://i.ibb.co/FqfjkhJv/hoodieestampado.png', GETDATE()),
('Camiseta Básica', 'Hombre', 9, 9.99, 'https://i.ibb.co/zhQSqpkW/camisetabasica.png', GETDATE()),
('Short Deportivo', 'Hombre', 9, 17.75, 'https://i.ibb.co/gF9Z4frL/shortdeportivo.png', GETDATE()),
('Camiseta Azul Casual', 'Hombre', 9, 24.99, 'https://i.ibb.co/9mJvNgwM/Camisetaazulcasual.png', GETDATE()),
('Sudadera Ligera', 'Hombre', 9, 26.99, 'https://i.ibb.co/Wvd4y95j/sudaderaligera.png', GETDATE()),
('Camiseta Rayas', 'Hombre', 9, 13.50, 'https://i.ibb.co/Nn3hXhCS/camisetaderayas.png', GETDATE());
--ROPA FORMAL HOMBRE
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Camisa Formal Manga Corta', 'Hombre', 10, 10.50, 'https://i.ibb.co/7mKqY0S/camisaformalmangacortablanca.png', GETDATE()),
('Saco Formal', 'Hombre', 10, 31.99, 'https://i.ibb.co/bMR65r2c/sacoformal.png', GETDATE()),
('Blazer Formal Hombre', 'Hombre', 10, 54.99, 'https://i.ibb.co/fgXm54G/blazerformal.png', GETDATE()),
('Camisa Elegante Slim', 'Hombre', 10, 29.50, 'https://i.ibb.co/xSJ6PHhM/eleganteslim.png', GETDATE()),
('Camisa Formal Blanca', 'Hombre', 10, 34.90, 'https://i.ibb.co/svffv3gP/formalblanca.png', GETDATE()),
('Camisa Formal Celeste', 'Hombre', 10, 58.50, 'https://i.ibb.co/qLt63G3W/unnamed.jpg', GETDATE()),
('Camisa Formal Negra', 'Hombre', 10, 39.99, 'https://i.ibb.co/zTN8gTMd/formalnegra.png', GETDATE()),
('Camisa Rayas Finas', 'Hombre', 10, 27.99, 'https://i.ibb.co/HfdRZSV1/rayasfinas.png', GETDATE());
-- ROPA TIPICA
INSERT INTO ProductosRopa (NombreProducto, Genero, IdCategoria, Precio, EnlaceIMG, FechaCreacion)
VALUES
('Camisa Tipica - Rayas Celestes', 'Hombre', 11, 45.00, 'https://i.ibb.co/21MF8hVg/Rayascelestes.png', GETDATE()),
('Camisa Tipica - Rayas Azules', 'Hombre', 11, 50.00, 'https://i.ibb.co/CsvVkVxd/Rayas-Azules.png', GETDATE()),
('Camisa Tipica de Gala', 'Hombre', 11, 55.99, 'https://i.ibb.co/67w96PDn/Degala.png', GETDATE()),
('Camisa Tipica- Tonosieña', 'Hombre', 11, 60.00, 'https://i.ibb.co/fdxyLKHq/Tonosie-a.png', GETDATE())

--- DESCUENTOS
-- OFERTAS MUJER
-- Categoria 1: Blusas
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (1, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (2, 7.50, 1);

-- Categoria 2: Vestidos
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (11, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (12, 7.50, 1);

-- Categoria 3: Faldas
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (21, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (22, 7.25, 1);

-- Categoria 4: Conjuntos
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (31, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (32, 7.50, 1);

-- Categoria 5: Ropa Formal Mujer
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (41, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (42, 7.50, 1);

-- Categoria 6: Vestidos típicos Mujer
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (51, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (52, 7.25, 1);

-- OFERTAS HOMBRE
-- Categoria 7: Pantalones
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (60, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (61, 7.50, 1);

-- Categoria 8: Suéteres
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (69, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (70, 7.25, 1);

-- Categoria 9: Ropa casual Hombre
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (79, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (80, 7.50, 1);

-- Categoria 10: Ropa formal Hombre
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (89, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (90, 7.50, 1);

-- Categoria 11: Ropa típica Hombre
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (96, 7.00, 1);
INSERT INTO Ofertas (IdProducto, DescuentoMonto, Activa) VALUES (97, 7.25, 1);


---- INVENTARIO DE PRODUCTOS
-- INVENTARIO MUJER
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (1, 50);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (2, 40);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (3, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (4, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (5, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (6, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (7, 45);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (8, 50);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (9, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (10, 22);

INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (11, 40);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (12, 15);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (13, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (14, 10);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (15, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (16, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (17, 8);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (18, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (19, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (20, 20);

-- FALDAS (Categoría 3) - Faltan IDs 21-30
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (21, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (22, 40);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (23, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (24, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (25, 32);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (26, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (27, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (28, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (29, 26);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (30, 28);

-- CONJUNTOS (Categoría 4) - Faltan IDs 31-40
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (31, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (32, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (33, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (34, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (35, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (36, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (37, 24);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (38, 26);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (39, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (40, 25);

-- ROPA FORMAL MUJER (Categoría 5) - Faltan IDs 41-50
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (41, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (42, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (43, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (44, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (45, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (46, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (47, 24);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (48, 26);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (49, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (50, 28);

-- VESTIDOS TÍPICOS MUJER (Categoría 6) - Faltan IDs 51-59
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (51, 15);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (52, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (53, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (54, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (55, 16);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (56, 14);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (57, 10);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (58, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (59, 15);

-- INVENTARIO HOMBRE
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (60, 40);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (61, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (62, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (63, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (64, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (65, 45);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (66, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (67, 32);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (68, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (69, 22);

INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (70, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (71, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (72, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (73, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (74, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (75, 15);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (76, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (77, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (78, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (79, 40);

INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (80, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (81, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (82, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (83, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (84, 40);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (85, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (86, 32);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (87, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (88, 38);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (89, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (90, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (91, 35);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (92, 28);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (93, 20);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (94, 25);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (95, 30);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (96, 22);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (97, 18);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (98, 15);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (99, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (100, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (101, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (102, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (103, 12);
INSERT INTO InventarioProductos (IdProducto, Stock) VALUES (104, 12);

-- USUARIOS REGISTRADOS
INSERT INTO UsuariosInfo (NombreApellido, Email, Telefono, Contrasenia, Rol, DireccionCompleta, Provincia, Distrito) VALUES
('Zoraima Barsallo', 'zogleyCouture@gmail.com', '6843-1231', '$2a$11$WDzSNc9.AJ1ISwOLY77JeeS7JvZICiGO.pE5/MqQ6WjE7j.ukhSC6', 'Admin', 'Calle 50, Edificio Plaza 2000, Piso 5', 'Panamá', 'Panamá'),
('María Gómez', 'maria.gomez1@gmail.com', '6901-1123', '$2a$11$chqKNweXyIHtPDOvYCIvUes8581Mn7TfjISV5vovoUgKSzW.Dls.2', 'Cliente', 'Avenida Balboa, Residencial Costa del Este', 'Panamá', 'Panamá'),
('Carlos Pérez', 'carlos.perez2@gmail.com', '6123-8841', '$2a$11$bC0NDV.mmksZnTaCbCYyc.ob1HxF9JnXQZlGxoukHpd8dtaf7Ckv.', 'Cliente', 'Calle 12, Villa Lucre, Casa 45-B', 'Panamá', 'San Miguelito'),
('Ana Rodríguez', 'ana.rodriguez3@gmail.com', '6782-9911', '$2a$11$xHOcQZBXHjSBp1qYTII4wuySDWfEQFRQynX.NSvlkawzD1uVfqh36', 'Cliente', 'Avenida Central, Plaza Arraiján Local 23', 'Panamá Oeste', 'Arraiján'),
('Luis Morales', 'luis.morales4@gmail.com', '6012-4478', '$2a$11$Pevqy0BzBmRdHIRkRE4hh.TXgn9Ih0k2FvuyFPhwp6OtShxLyrxqi', 'Cliente', 'Calle Principal, Pueblo Nuevo, Casa 78', 'Panamá Oeste', 'La Chorrera'),
('Daniela Castillo', 'daniela.castillo5@gmail.com', '6992-3311', '$2a$11$0ZCcYdn8GwxsvtdJ3mNHxelV8FzJ6pP7Pejuh9MuqFhUJOUIgQzrm', 'Cliente', 'Vía España, Edificio Torres del Mar, Apto 302', 'Panamá', 'Panamá'),
('Jorge Sánchez', 'jorge.sanchez6@gmail.com', '6201-1188', '$2a$11$McvilXrbdtW2OH9lMi9A7uHjzi654nEO.VnfAACYdM0NaoFw8mwBq', 'Cliente', 'Calle 5ta, Residencial El Valle, Casa 156', 'Panamá', 'Panamá'),
('Patricia Medina', 'patricia.medina7@gmail.com', '6783-4400', '$2a$11$vcosjTv9MAFf5espBnGJpelWIYVLIjyHUHqVYYnzTeXa3p4Gyc3di', 'Cliente', 'Avenida Omar Torrijos, Sector 8 de Diciembre', 'Panamá', 'San Miguelito'),
('Ricardo Herrera', 'ricardo.herrera8@gmail.com', '6900-9912', '$2a$11$5Ql5Me6S7qn07xHMhJoQIuD2SW4lWPbTpLVzJUASEdZRmO03qm/Ti', 'Cliente', 'Calle Norte, David Centro, Edificio Santa Fe', 'Chiriqui', 'David'),
('Laura Torres', 'laura.torres9@gmail.com', '6344-5101', '$2a$11$HjJ2W0KcLI/KQCMoJNdcGeOKALlPJMgr/cLP60oxr/kNulZ9HyGfi', 'Cliente', 'Urbanización Los Alpes, Casa 234', 'Chiriqui', 'Boquete'),
('Miguel Vargas', 'miguel.vargas10@gmail.com', '6611-8710', '$2a$11$idnKC8HyKb/49i4Na.S4/O74Sx7sKproGi1435mtjGs4zMyykKOy.', 'Cliente', 'Calle Colón, Frente al Parque Central', 'Colon', 'Colón'),
('Verónica Salcedo', 'veronica.salcedo11@gmail.com', '6904-2232', '$2a$11$JzmuG9teb/DLloSjHDCCpOnYmh6jTpqhjfU2k5BiOuYjQA7M6hkwm', 'Cliente', 'Vía Transistmica, Residencial Las Acacias', 'Panamá Oeste', 'Arraiján'),
('Jonathan Ríos', 'jonathan.rios12@gmail.com', '6784-3321', '$2a$11$8IerqKLcWu/V6NkYzJOAA.t3IQeL.Gc4nntiiEsHliDZqe6lhzPoa', 'Cliente', 'Avenida Principal, Santiago Centro, Casa 67', 'Veraguas', 'Santiago'),
('Elena Batista', 'elena.batista13@gmail.com', '6019-1002', '$2a$11$24MsDIvcZa1xrjZPYJIOI.mTAY0GVoLJoP6QvF190B0WG0me70mBO', 'Cliente', 'Calle 2da, Chitré, Barrio San Juan', 'Herrera', 'Chitré'),
('Oscar Núñez', 'oscar.nunez14@gmail.com', '6931-4482', '$2a$11$nCDgWPdIUbjeFUkvJ3O1R.FzmaKuEDvPqN6gbTFlcnRVA8blqyj1i', 'Cliente', 'Urbanización Los Jardines, Las Tablas', 'Los Santos', 'Las Tablas'),
('Gabriela Rentería', 'gabriela.renteria15@gmail.com', '6200-9999', '$2a$11$fnsK/boHYBk5kwGlIa/AYerKlXCLJTQKkB/2ACKCdf2C8UttN1dIG', 'Cliente', 'Avenida Ricardo J. Alfaro, Plaza Centenario', 'Panamá', 'Panamá'),
('Samuel Aguilar', 'samuel.aguilar16@gmail.com', '6992-8100', '$2a$11$xPj0.QTwV02YF7ntDNUIR.gN4yIhqbjMQF2ZDn0GAsOS0JOm5nSMO', 'Cliente', 'Calle Principal, Penonomé Centro, Casa 89', 'Cocle', 'Penonomé'),
('Natalia Escobar', 'natalia.escobar17@gmail.com', '6123-5002', '$2a$11$eAIR1/3i97Bt8gSjN/TTPOfAdwSZ7JdNDqgl8N1NRYeFRiDrt8RjW', 'Cliente', 'Barrio El Carmen, Bocas del Toro, Casa Azul', 'Bocas del Toro', 'Bocas del Toro'),
('Victor Mendoza', 'victor.mendoza18@gmail.com', '6768-1200', '$2a$11$PDoK0sQ2.frLYkv0o8tgD.x4YVGwEE9wwADdspIJ3unAnaTDVdnAu', 'Cliente', 'Calle 8va, Conjunto Balboa Heights', 'Panamá', 'Balboa'),
('Alejandra Domínguez', 'alejandra.dominguez19@gmail.com', '6333-5544', '$2a$11$cDqOzDeID/WR0mPEdfsI7u4Oeh6nPJjNFll5iO/MsV73KqPNF7/RS', 'Cliente', 'Vía Chepo, Comunidad Las Palmas, Casa 12', 'Panamá', 'Chepo'),
('Roberto Carrillo', 'roberto.carrillo20@gmail.com', '6903-1140', '$2a$11$b03AMbrfb.CsaDaUij9sY.m/eAmoH/18n/yxwHHFrpnLQamAAVlHq', 'Cliente', 'Avenida Sur, Capira Centro, Frente a la Iglesia', 'Panamá Oeste', 'Capira'),
('Carmen Rivera', 'carmen.rivera21@gmail.com', '6777-2010', '$2a$11$xu04qXS5OFVlO8ums4Ub5OATaJM1lmhsklj0/f5TYJaNL6d.Asopa', 'Cliente', 'Calle del Comercio, Chame, Local 45', 'Panamá Oeste', 'Chame'),
('Héctor Lozano', 'hector.lozano22@gmail.com', '6222-9931', '$2a$11$HPA6z./tVXQjjD56N9TFrO4ZbAG.KSHN9v/8QrTIUvDeaKtvEJYLy', 'Cliente', 'Residencial Villa del Mar, San Carlos', 'Panamá Oeste', 'San Carlos'),
('Lucía Andrade', 'lucia.andrade23@gmail.com', '6390-4400', '$2a$11$JBeOrjWYN76LIjZTPEE1bO6H1zj1Qyra..5kjb72yfFkcWoIANvOy', 'Cliente', 'Calle Principal, Chagres, Casa 34-A', 'Colon', 'Chagres'),
('Pablo Jiménez', 'pablo.jimenez24@gmail.com', '6888-1290', '$2a$11$buCZltj8iXV8dGwOHfqw4OL9Y6VyzjdBQISbEt58yu7NLW6fx0y3u', 'Cliente', 'Urbanización Portobelo Gardens, Casa 78', 'Colon', 'Portobelo'),
('Claudia Rivas', 'claudia.rivas25@gmail.com', '6789-3355', '$2a$11$LeNl4eF0l6UKl7KpdZpFdOjEHtMCwG0AiWqeMloNyXFXZsvHLmogG', 'Cliente', 'Avenida Central, Alanje, Casa 23', 'Chiriqui', 'Alanje'),
('Diego Cárdenas', 'diego.cardenas26@gmail.com', '6904-4120', '$2a$11$ZwNx4551t6E3yseQKkKAyO1dLMlC875UYHSHQKTT0Q0Tcdwtl.5Zm', 'Cliente', 'Barrio San Martín, Bugaba Centro', 'Chiriqui', 'Bugaba'),
('Silvia López', 'silvia.lopez27@gmail.com', '6033-8899', '$2a$11$nCRY/LzRp3LHFJHVstiL.OgjfgjernkHpAqPNmtD69KWzGNyVEyKq', 'Cliente', 'Calle Los Naranjos, Dolega, Casa 56', 'Chiriqui', 'Dolega'),
('Fernando Garay', 'fernando.garay28@gmail.com', '6910-5550', '$2a$11$O4wdEE8QY7cSPRfCcgY07.HqzLKaPWvp/uXpgHR2asRjJwnwOgdxS', 'Cliente', 'Avenida Principal, Remedios, Casa 90', 'Chiriqui', 'Remedios'),
('Paola Bermúdez', 'paola.bermudez29@gmail.com', '6201-6622', '$2a$11$4FsNoByGYvaA0/igrjcFdeoaG7Wbe96tUPLhGacCt/iUlGD4vfU9K', 'Cliente', 'Urbanización El Progreso, Tolé', 'Chiriqui', 'Tolé'),
('Javier Sucre', 'javier.sucre30@gmail.com', '6991-2001', '$2a$11$H1.gqDOyz.CG97AymxLS7.gmvDn606QNfy7DDUD4dB2iWxsRqwaE.', 'Cliente', 'Calle 3ra, Atalaya Centro, Casa 45', 'Veraguas', 'Atalaya'),
('Isabel Cedeño', 'isabel.cedeno31@gmail.com', '6333-7700', '$2a$11$rmAr5rInuHniTvg5ySx4V.dBv0ll3TpjgxZBeIIiiLdeaG.tKFHca', 'Cliente', 'Barrio El Oeste, Soná, Casa 12', 'Veraguas', 'Soná'),
('Rafael Quintero', 'rafael.quintero32@gmail.com', '6800-1125', '$2a$11$lXMv44scJvgAQ64eSXh0oufQdjegTT8yagBIm59xbcEAjBoIrM2bK', 'Cliente', 'Avenida Central, Santa Fe de Veraguas', 'Veraguas', 'Santa Fe'),
('Monica Tapia', 'monica.tapia33@gmail.com', '6012-3331', '$2a$11$W3qM4jnOHGgP5PI1nLc8meN35wW31lmQ4eOrTcgf2hjHxyGYljAJ6', 'Cliente', 'Calle Principal, Las Minas, Casa 67', 'Herrera', 'Las Minas'),
('Esteban Fuentes', 'esteban.fuentes34@gmail.com', '6782-5511', '$2a$11$xX99a965fqdrlgpOuxlIyukqI0okfl.kv7sgrYqoniE3p2uagDCXO', 'Cliente', 'Urbanización Los Pozos, Calle 5ta', 'Herrera', 'Los Pozos'),
('Rosa Villarreal', 'rosa.villarreal35@gmail.com', '6904-1128', '$2a$11$ARqeOSMsrxsOX2rpH1BuCu82MhpKTqZeGsrzdo1qBipwO0MXmAjhW', 'Cliente', 'Barrio Santa María, Casa 89', 'Herrera', 'Santa María'),
('Andrés Correa', 'andres.correa36@gmail.com', '6401-9901', '$2a$11$FnMUbG7vd/Y4nF62Owa5julqYQQmw8mLRsfRKEByvpH9Ep7uZGUf6', 'Cliente', 'Calle del Sol, Guararé Centro', 'Los Santos', 'Guararé'),
('Julieta Olmos', 'julieta.olmos37@gmail.com', '6994-8820', '$2a$11$YZQl1XlHfmvwDrDrmqqrXe6NOCQQ94ak5jibpc6e8XEzq2QrOL.LW', 'Cliente', 'Avenida Principal, Los Santos, Casa 34', 'Los Santos', 'Los Santos'),
('Marco Jurado', 'marco.jurado38@gmail.com', '6122-7880', '$2a$11$e8yeQlTmk7vQwGkHG44sq.pL5lM2oZAbr6R1ZWV4TrmmZqA76uzlO', 'Cliente', 'Urbanización Pedasí Beach, Casa 12', 'Los Santos', 'Pedasí'),
('Yolanda Ortega', 'yolanda.ortega39@gmail.com', '6901-5112', '$2a$11$AB57rBhqbR68cXIkiyAWZ.K9aUZSnlEfC0PYDIg2OZu5Ijx5Shv6m', 'Cliente', 'Calle Principal, Aguadulce Centro, Casa 56', 'Cocle', 'Aguadulce'),
('Tomás Beltrán', 'tomas.beltran40@gmail.com', '6788-3310', '$2a$11$TeoH/ZGydPzVSzTElT5y4.1tZTPUFkJT9a6JTbXzmldP8XNhmVD.i', 'Cliente', 'Barrio El Centro, Antón, Casa 78', 'Cocle', 'Antón'),
('Miranda Salazar', 'miranda.salazar41@gmail.com', '6034-4455', '$2a$11$3ksHRBSXTC54UOFYVaCTNuA187SPDa1bsNRElpP7PLoelEbC7YoVu', 'Cliente', 'Avenida Principal, Natá, Casa 23', 'Cocle', 'Natá'),
('Sergio Barrios', 'sergio.barrios42@gmail.com', '6930-2240', '$2a$11$H18LlyJb64CQlzpX98HHhedvo6XbXMH8IHJD9CJYdxIGNILFhUWgm', 'Cliente', 'Calle del Mar, Changuinola Centro', 'Bocas del Toro', 'Changuinola'),
('Karina Polo', 'karina.polo43@gmail.com', '6204-9877', '$2a$11$PqpOT2eXrbO1jFyqgnwooev4Ox.fjlg/tbgjQMFYiBE6tPsvgPuI6', 'Cliente', 'Urbanización Marina, Chiriquí Grande', 'Bocas del Toro', 'Chiriquí Grande'),
('Adrián Castillo', 'adrian.castillo44@gmail.com', '6601-7322', '$2a$11$QrXYKP898BA7O/vfBLcYmO7s7yZMd1wRXeb0T1MJE3avE0/2w3f4W', 'Cliente', 'Calle Principal, La Palma, Darién', 'Darien', 'La Palma'),
('Marcela Sáenz', 'marcela.saenz45@gmail.com', '6998-2170', '$2a$11$7RvREWeRsVVWTr9cJ5sniesYLRXhWQfNKurKLaXMim16ZEMZnx3.e', 'Cliente', 'Vía Tumba Muerto, Condado del Rey', 'Panamá', 'Panamá'),
('Diana Paredes', 'diana.paredes47@gmail.com', '6712-5520', '$2a$11$hqKcR.T0r48C0U0x6o6J7uemgUWm/0QRBlqWWovWNKWeYKm8fOuLG', 'Cliente', 'Calle Bella Vista, San Miguelito Centro', 'Panamá', 'San Miguelito'),
('Eduardo Pinto', 'eduardo.pinto48@gmail.com', '6011-2400', '$2a$11$dZ6K10xkbcanujSHj4rXaeJcLGLZaAB.XWi4KYihCrcuI0HN8jYqG', 'Cliente', 'Residencial Vista Hermosa, Arraiján', 'Panamá Oeste', 'Arraiján'),
('Melany Castro', 'melany.castro49@gmail.com', '6802-9915', '$2a$11$RoclOy5YAg/6fdqnoo8wuO2rSBDwxEM/q0eHq.HHQxnO6M3mksgPe', 'Cliente', 'Avenida Domingo Díaz, Parque Lefevre', 'Panamá', 'Panamá'),
('Francisco Villar', 'francisco.villar50@gmail.com', '6909-8840', '$2a$11$jkjkkJjDhSqi6CYc/AWG6uVR7jdtxii1VcbNC1JGr9c6VJpxTL9QO', 'Cliente', 'Calle 50, San Francisco, Edificio Plaza 500', 'Panamá', 'Panamá');



--- PEDIDOS DEL DIA 08 DEL 12 DEL 2025
INSERT INTO Pedido (IdUsuario, TipoEntrega, Direccion, Provincia, Distrito, Referencia, Total, Fecha) VALUES
(5, 'recoger', 'Calle Principal 78', 'Panamá', 'Panamá', 'Frente al parque', 32.50, '2025-12-08'),
(12, 'envio', 'Av. Balboa, Apto 12-A', 'Panamá', 'Panamá', 'Edificio Azul', 58.80, '2025-12-08'),
(3, 'recoger', 'Villa Lucre, Casa 21', 'Panamá', 'San Miguelito', 'Casa roja', 25.00, '2025-12-08'),
(14, 'envio', 'Plaza Arraiján Local 2', 'Panamá Oeste', 'Arraiján', 'Ferretería', 42.75, '2025-12-08'),
(9, 'recoger', 'Calle 5ta, Casa 156', 'Panamá', 'Panamá', 'Portón negro', 61.20, '2025-12-08'),
(8, 'envio', '8 de Diciembre, Casa 4', 'Panamá', 'San Miguelito', 'Frente a minisuper', 28.00, '2025-12-08'),
(1, 'recoger', 'Plaza 2000 Piso 5', 'Panamá', 'Panamá', 'Recepción', 75.00, '2025-12-08'),
(21, 'envio', 'Chame Local 45', 'Panamá Oeste', 'Chame', 'Cancha', 36.50, '2025-12-08'),
(33, 'recoger', 'Las Minas, Casa 67', 'Herrera', 'Las Minas', 'Portón gris', 49.90, '2025-12-08'),
(41, 'envio', 'Natá Casa 23', 'Cocle', 'Natá', 'Parque central', 22.40, '2025-12-08');

-- PEDIDOS DEL DIA 10  DEL 12 DEL 2025
INSERT INTO Pedido (IdUsuario, TipoEntrega, Direccion, Provincia, Distrito, Referencia, Total, Fecha) VALUES
(17, 'envio', 'El Carmen, Casa Azul', 'Bocas del Toro', 'Bocas del Toro', 'Puerta verde', 34.50, '2025-12-10'),
(47, 'recoger', 'San Miguelito Centro', 'Panamá', 'San Miguelito', 'Super cerca', 55.25, '2025-12-10'),
(28, 'envio', 'Remedios Casa 90', 'Chiriqui', 'Remedios', 'Frente escuela', 48.00, '2025-12-10'),
(45, 'recoger', 'Condado del Rey', 'Panamá', 'Panamá', 'Torres A', 66.75, '2025-12-10'),
(32, 'envio', 'Santa Fe de Veraguas', 'Veraguas', 'Santa Fe', 'Calle principal', 21.60, '2025-12-10'),
(26, 'recoger', 'Bugaba Centro', 'Chiriqui', 'Bugaba', 'Iglesia', 37.00, '2025-12-10'),
(2, 'envio', 'Costa del Este', 'Panamá', 'Panamá', 'Torre 1', 70.90, '2025-12-10'),
(4, 'recoger', 'Plaza Arraiján', 'Panamá Oeste', 'Arraiján', 'Puerta amarilla', 29.75, '2025-12-10'),
(11, 'envio', 'Los Alpes, Casa 234', 'Chiriqui', 'Boquete', 'Curva', 52.10, '2025-12-10'),
(50, 'recoger', 'San Francisco Plaza 500', 'Panamá', 'Panamá', 'Lobby', 90.00, '2025-12-10');

INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Talla) VALUES
-- Pedido 1
(1, 1, 1, 12.50, 'M'),
(1, 3, 2, 10.00, 'L'),

-- Pedido 2
(2, 4, 2, 18.90, 'M'),
(2, 2, 1, 21.00, 'S'),

-- Pedido 3
(3, 1, 2, 12.50, 'S'),

-- Pedido 4
(4, 5, 1, 22.75, 'L'),
(4, 2, 1, 20.00, 'M'),

-- Pedido 5
(5, 3, 3, 17.40, 'M'),

-- Pedido 6
(6, 8, 2, 14.00, 'S'),

-- Pedido 7
(7, 6, 1, 25.00, 'L'),
(7, 7, 2, 25.00, 'XL'),

-- Pedido 8
(8, 3, 1, 18.50, 'S'),
(8, 1, 1, 18.00, 'M'),

-- Pedido 9
(9, 9, 2, 24.95, 'L'),

-- Pedido 10
(10, 4, 1, 22.40, 'S'),


-- Pedido 11
(11, 2, 1, 15.50, 'M'),
(11, 1, 1, 19.00, 'L'),

-- Pedido 12
(12, 1, 1, 25.25, 'S'),
(12, 3, 2, 15.00, 'M'),

-- Pedido 13
(13, 8, 3, 16.00, 'L'),

-- Pedido 14
(14, 7, 2, 33.37, 'XL'),

-- Pedido 15
(15, 6, 1, 21.60, 'M'),

-- Pedido 16
(16, 5, 1, 37.00, 'L'),

-- Pedido 17
(17, 1, 2, 18.90, 'S'),
(17, 4, 1, 33.10, 'M'),

-- Pedido 18
(18, 3, 1, 29.75, 'L'),

-- Pedido 19
(19, 9, 2, 26.05, 'XL'),

-- Pedido 20
(20, 6, 2, 45.00, 'M');


--- DATOS E INFORMACION DE LOS USUARIOS CORREO/CONTRASEÑA
/*Usuarios
Zoraima Barsallo | zogleyCouture@gmail.com | 6843-1231 | ZogleyCouture1234
María Gómez | maria.gomez1@gmail.com | 6901-1123 | MariaG1234
Carlos Pérez | carlos.perez2@gmail.com | 6123-8841 | CarlosP1234
Ana Rodríguez | ana.rodriguez3@gmail.com | 6782-9911 | AnaR1234
Luis Morales | luis.morales4@gmail.com | 6012-4478 | LuisM1234
Daniela Castillo | daniela.castillo5@gmail.com | 6992-3311 | DanielaC1234
Jorge Sánchez | jorge.sanchez6@gmail.com | 6201-1188 | JorgeS1234
Patricia Medina | patricia.medina7@gmail.com | 6783-4400 | PatriciaM1234
Ricardo Herrera | ricardo.herrera8@gmail.com | 6900-9912 | RicardoH1234
Laura Torres | laura.torres9@gmail.com | 6344-5101 | LauraT1234
Miguel Vargas | miguel.vargas10@gmail.com | 6611-8710 | MiguelV1234
Verónica Salcedo | veronica.salcedo11@gmail.com | 6904-2232 | VeronicaS1234
Jonathan Ríos | jonathan.rios12@gmail.com | 6784-3321 | JonathanR1234
Elena Batista | elena.batista13@gmail.com | 6019-1002 | ElenaB1234
Oscar Núñez | oscar.nunez14@gmail.com | 6931-4482 | OscarN1234
Gabriela Rentería | gabriela.renteria15@gmail.com | 6200-9999 | GabrielaR1234
Samuel Aguilar | samuel.aguilar16@gmail.com | 6992-8100 | SamuelA1234
Natalia Escobar | natalia.escobar17@gmail.com | 6123-5002 | NataliaE1234
Victor Mendoza | victor.mendoza18@gmail.com | 6768-1200 | VictorM1234
Alejandra Domínguez | alejandra.dominguez19@gmail.com | 6333-5544 | AlejandraD1234
Roberto Carrillo | roberto.carrillo20@gmail.com | 6903-1140 | RobertoC1234
Carmen Rivera | carmen.rivera21@gmail.com | 6777-2010 | CarmenR1234
Héctor Lozano | hector.lozano22@gmail.com | 6222-9931 | HectorL1234
Lucía Andrade | lucia.andrade23@gmail.com | 6390-4400 | LuciaA1234
Pablo Jiménez | pablo.jimenez24@gmail.com | 6888-1290 | PabloJ1234
Claudia Rivas | claudia.rivas25@gmail.com | 6789-3355 | ClaudiaR1234
Diego Cárdenas | diego.cardenas26@gmail.com | 6904-4120 | DiegoC1234
Silvia López | silvia.lopez27@gmail.com | 6033-8899 | SilviaL1234
Fernando Garay | fernando.garay28@gmail.com | 6910-5550 | FernandoG1234
Paola Bermúdez | paola.bermudez29@gmail.com | 6201-6622 | PaolaB1234
Javier Sucre | javier.sucre30@gmail.com | 6991-2001 | JavierS1234
Isabel Cedeño | isabel.cedeno31@gmail.com | 6333-7700 | IsabelC1234
Rafael Quintero | rafael.quintero32@gmail.com | 6800-1125 | RafaelQ1234
Monica Tapia | monica.tapia33@gmail.com | 6012-3331 | MonicaT1234
Esteban Fuentes | esteban.fuentes34@gmail.com | 6782-5511 | EstebanF1234
Rosa Villarreal | rosa.villarreal35@gmail.com | 6904-1128 | RosaV1234
Andrés Correa | andres.correa36@gmail.com | 6401-9901 | AndresC1234
Julieta Olmos | julieta.olmos37@gmail.com | 6994-8820 | JulietaO1234
Marco Jurado | marco.jurado38@gmail.com | 6122-7880 | MarcoJ1234
Yolanda Ortega | yolanda.ortega39@gmail.com | 6901-5112 | YolandaO1234
Tomás Beltrán | tomas.beltran40@gmail.com | 6788-3310 | TomasB1234
Miranda Salazar | miranda.salazar41@gmail.com | 6034-4455 | MirandaS1234
Sergio Barrios | sergio.barrios42@gmail.com | 6930-2240 | SergioB1234
Karina Polo | karina.polo43@gmail.com | 6204-9877 | KarinaP1234
Adrián Castillo | adrian.castillo44@gmail.com | 6601-7322 | AdrianC1234
Marcela Sáenz | marcela.saenz45@gmail.com | 6998-2170 | MarcelaS1234
Nicolás Jara | nicolas.jara46@gmail.com | 6091-4411 | NicolasJ1234
Diana Paredes | diana.paredes47@gmail.com | 6712-5520 | DianaP1234
Eduardo Pinto | eduardo.pinto48@gmail.com | 6011-2400 | EduardoP1234
Melany Castro | melany.castro49@gmail.com | 6802-9915 | MelanyC1234
Francisco Villar | francisco.villar50@gmail.com | 6909-8840 | FranciscoV1234
*/