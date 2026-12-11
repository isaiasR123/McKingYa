-- ==========================================
-- SCRIPT DE PROCEDIMIENTOS ALMACENADOS
-- ==========================================

USE 5to_mckingya_db;

-- 1. Registrar un nuevo pedido completo
DROP PROCEDURE IF EXISTS sp_RegistrarPedido;
DELIMITER //
CREATE PROCEDURE sp_RegistrarPedido(
    IN p_id_cadena INT,
    IN p_id_cliente INT,
    IN p_total DECIMAL(10,2),
    OUT p_nro_pedido INT,
    OUT p_mensaje VARCHAR(100)
)
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        SET p_mensaje = 'Error: No se pudo registrar el pedido';
        SET p_nro_pedido = 0;
    END;

    START TRANSACTION;
        INSERT INTO PEDIDOS (id_cadena, id_cliente, total, estado)
        VALUES (p_id_cadena, p_id_cliente, p_total, 'Pendiente');
        
        SET p_nro_pedido = LAST_INSERT_ID();
        SET p_mensaje = 'Pedido registrado correctamente';
    COMMIT;
END //
DELIMITER ;

-- 2. Agregar una línea al pedido
DROP PROCEDURE IF EXISTS sp_AgregarLineaPedido;
DELIMITER //
CREATE PROCEDURE sp_AgregarLineaPedido(
    IN p_id_pedido INT,
    IN p_nombre_item VARCHAR(100),
    IN p_tipo_item VARCHAR(50),
    IN p_cantidad INT,
    IN p_precio_unitario DECIMAL(10,2)
)
BEGIN
    INSERT INTO PEDIDO_LINEAS (id_pedido, nombre_item, tipo_item, cantidad, precio_unitario_historico)
    VALUES (p_id_pedido, p_nombre_item, p_tipo_item, p_cantidad, p_precio_unitario);
END //
DELIMITER ;

-- 3. Listar pedidos de un cliente
DROP PROCEDURE IF EXISTS sp_ListarPedidosPorCliente;
DELIMITER //
CREATE PROCEDURE sp_ListarPedidosPorCliente(IN p_id_cliente INT)
BEGIN
    SELECT 
        p.id_pedido,
        c.nombre AS cadena_nombre,
        p.fecha_hora,
        p.total,
        p.estado
    FROM PEDIDOS p
    JOIN CADENAS c ON p.id_cadena = c.id_cadena
    WHERE p.id_cliente = p_id_cliente
    ORDER BY p.fecha_hora DESC;
END //
DELIMITER ;

-- 4. Obtener catálogo de una cadena
DROP PROCEDURE IF EXISTS sp_ObtenerCatalogoCadena;
DELIMITER //
CREATE PROCEDURE sp_ObtenerCatalogoCadena(
    IN p_id_cadena INT,
    IN p_solo_disponibles BOOLEAN
)
BEGIN
    -- Productos
    SELECT 
        id_producto AS id,
        nombre,
        precio,
        imagen_url,
        'producto' AS tipo
    FROM PRODUCTOS p
    JOIN CATEGORIAS cat ON p.id_categoria = cat.id_categoria
    WHERE cat.id_cadena = p_id_cadena
      AND (p_solo_disponibles = FALSE OR p.disponible = TRUE)
    UNION ALL
    -- Combos
    SELECT 
        id_combo AS id,
        nombre,
        precio,
        imagen_url,
        'combo' AS tipo
    FROM COMBOS
    WHERE id_cadena = p_id_cadena
      AND (p_solo_disponibles = FALSE OR disponible = TRUE)
    ORDER BY tipo, nombre;
END //
DELIMITER ;
