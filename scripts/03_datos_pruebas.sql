-- ==========================================
-- SCRIPT DE DATOS DE PRUEBA
-- ==========================================

USE 5to_mckingya_db;

-- Cadenas
INSERT INTO CADENAS (nombre, activo) VALUES 
('McDonalds', TRUE),
('Burger King', TRUE),
('KFC', TRUE);

-- Categorías
INSERT INTO CATEGORIAS (id_cadena, nombre) VALUES 
(1, 'Hamburguesas'),
(1, 'Papas y Acompañamientos'),
(1, 'Bebidas'),
(1, 'Postres'),
(2, 'Hamburguesas'),
(2, 'Papas'),
(2, 'Bebidas'),
(3, 'Combos Especiales'),
(3, 'Piezas de Pollo'),
(3, 'Bebidas');

-- Productos
INSERT INTO PRODUCTOS (id_categoria, nombre, precio, imagen_url, disponible) VALUES
(1, 'Big Mac', 5.99, 'bigmac.png', TRUE),
(1, 'Cuarto de Libra con Queso', 5.49, 'cuarto_libra.png', TRUE),
(1, 'McNuggets 6 unidades', 4.29, 'mcnuggets.png', TRUE),
(2, 'Papas Fritas Grandes', 2.99, 'papas_grandes.png', TRUE),
(2, 'Papas Fritas Medianas', 2.49, 'papas_medianas.png', TRUE),
(3, 'Coca Cola 500ml', 1.99, 'coca.png', TRUE),
(3, 'Agua Mineral 500ml', 1.49, 'agua.png', TRUE),
(4, 'Helado de Vainilla', 2.49, 'helado_vainilla.png', TRUE),
(5, 'Whopper', 6.49, 'whopper.png', TRUE),
(5, 'Stacker Doble', 5.99, 'stacker.png', TRUE),
(6, 'Papas King Grandes', 3.29, 'papas_king.png', TRUE),
(7, 'Pepsi 500ml', 1.89, 'pepsi.png', TRUE),
(8, 'Combo Pollo Familiar', 19.99, 'combo_familiar.png', TRUE),
(9, 'Piezas de Pollo x9', 11.99, 'pollo_9.png', TRUE),
(10, 'Sprite 500ml', 1.79, 'sprite.png', TRUE);

-- Combos
INSERT INTO COMBOS (id_cadena, nombre, precio, imagen_url, disponible) VALUES
(1, 'Combo Big Mac', 8.99, 'combo_bigmac.png', TRUE),
(1, 'Combo Cuarto de Libra', 8.49, 'combo_cuarto.png', TRUE),
(1, 'Combo McFiesta', 7.99, 'combo_mcfiesta.png', TRUE),
(2, 'Combo Whopper', 9.49, 'combo_whopper.png', TRUE);

-- Productos que componen cada combo
INSERT INTO COMBO_PRODUCTOS (id_combo, id_producto, cantidad) VALUES
-- Combo Big Mac: 1 Big Mac + 1 Papas Grandes + 1 Coca
(1, 1, 1), (1, 4, 1), (1, 6, 1),
-- Combo Cuarto de Libra: 1 Cuarto de Libra + 1 Papas Grandes + 1 Coca
(2, 2, 1), (2, 4, 1), (2, 6, 1),
-- Combo McFiesta: 1 McNuggets + 1 Papas Medianas + 1 Coca
(3, 3, 1), (3, 5, 1), (3, 6, 1),
-- Combo Whopper: 1 Whopper + 1 Papas King Grandes + 1 Pepsi
(4, 8, 1), (4, 11, 1), (4, 13, 1);

-- Clientes de prueba
INSERT INTO CLIENTES (nombre) VALUES 
('Juan Pérez'),
('María López'),
('Carlos Gómez'),
('Ana Martínez');
