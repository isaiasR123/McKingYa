-- ==========================================
-- SCRIPT DE ESTRUCTURA DE BASE DE DATOS (DDL)
-- ==========================================

CREATE DATABASE IF NOT EXISTS 5to_mckingya_db;
USE 5to_mckingya_db;

-- Tabla CADENAS
CREATE TABLE IF NOT EXISTS CADENAS (
    id_cadena INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    activo BOOLEAN DEFAULT TRUE
);

-- Tabla CATEGORIAS
CREATE TABLE IF NOT EXISTS CATEGORIAS (
    id_categoria INT PRIMARY KEY AUTO_INCREMENT,
    id_cadena INT NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    FOREIGN KEY (id_cadena) REFERENCES CADENAS(id_cadena) ON DELETE CASCADE
);

-- Tabla PRODUCTOS
CREATE TABLE IF NOT EXISTS PRODUCTOS (
    id_producto INT PRIMARY KEY AUTO_INCREMENT,
    id_categoria INT NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    imagen_url VARCHAR(255),
    disponible BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (id_categoria) REFERENCES CATEGORIAS(id_categoria) ON DELETE CASCADE
);

-- Tabla COMBOS
CREATE TABLE IF NOT EXISTS COMBOS (
    id_combo INT PRIMARY KEY AUTO_INCREMENT,
    id_cadena INT NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    precio DECIMAL(10,2) NOT NULL,
    imagen_url VARCHAR(255),
    disponible BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (id_cadena) REFERENCES CADENAS(id_cadena) ON DELETE CASCADE
);

-- Tabla COMBO_PRODUCTOS (tabla intermedia)
CREATE TABLE IF NOT EXISTS COMBO_PRODUCTOS (
    id_combo INT NOT NULL,
    id_producto INT NOT NULL,
    cantidad INT NOT NULL DEFAULT 1,
    PRIMARY KEY (id_combo, id_producto),
    FOREIGN KEY (id_combo) REFERENCES COMBOS(id_combo) ON DELETE CASCADE,
    FOREIGN KEY (id_producto) REFERENCES PRODUCTOS(id_producto) ON DELETE CASCADE
);

-- Tabla CLIENTES
CREATE TABLE IF NOT EXISTS CLIENTES (
    id_cliente INT PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL
);

-- Tabla PEDIDOS
CREATE TABLE IF NOT EXISTS PEDIDOS (
    id_pedido INT PRIMARY KEY AUTO_INCREMENT,
    id_cadena INT NOT NULL,
    id_cliente INT NOT NULL,
    fecha_hora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    total DECIMAL(10,2) NOT NULL,
    estado VARCHAR(50) NOT NULL DEFAULT 'Pendiente',
    FOREIGN KEY (id_cadena) REFERENCES CADENAS(id_cadena),
    FOREIGN KEY (id_cliente) REFERENCES CLIENTES(id_cliente)
);

-- Tabla PEDIDO_LINEAS
CREATE TABLE IF NOT EXISTS PEDIDO_LINEAS (
    id_linea INT PRIMARY KEY AUTO_INCREMENT,
    id_pedido INT NOT NULL,
    nombre_item VARCHAR(100) NOT NULL,
    tipo_item VARCHAR(50) NOT NULL,
    cantidad INT NOT NULL,
    precio_unitario_historico DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (id_pedido) REFERENCES PEDIDOS(id_pedido) ON DELETE CASCADE
);
