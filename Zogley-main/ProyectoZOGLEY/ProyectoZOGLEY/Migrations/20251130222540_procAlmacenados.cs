using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoZOGLEY.Migrations
{
    /// <inheritdoc />
    public partial class procAlmacenados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosPorGenero
    @Genero NVARCHAR(20)
AS
BEGIN
    SELECT 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        c.NombreCategoria AS Categoria,
        Precio = CONVERT(DECIMAL(10,2), 
                    CASE 
                        WHEN o.IdOferta IS NOT NULL AND o.Activa = 1 
                        THEN p.Precio - o.DescuentoMonto 
                        ELSE p.Precio 
                    END),
        p.EnlaceIMG
    FROM ProductosRopa p
    JOIN CategoriaRopa c ON p.IdCategoria = c.IdCategoria
    LEFT JOIN Ofertas o ON o.IdProducto = p.IdProducto AND o.Activa = 1
    WHERE p.Genero = @Genero
    ORDER BY Precio ASC;
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosPorCategoriaYGenero
    @Categoria NVARCHAR(50),
    @Genero NVARCHAR(20)
AS
BEGIN
    SELECT 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        c.NombreCategoria AS Categoria,
        Precio = CONVERT(DECIMAL(10,2),
                    CASE 
                        WHEN o.IdOferta IS NOT NULL AND o.Activa = 1
                        THEN p.Precio - o.DescuentoMonto
                        ELSE p.Precio
                    END),
        p.EnlaceIMG
    FROM ProductosRopa p
    JOIN CategoriaRopa c ON p.IdCategoria = c.IdCategoria
    LEFT JOIN Ofertas o ON o.IdProducto = p.IdProducto AND o.Activa = 1
    WHERE c.NombreCategoria = @Categoria
      AND p.Genero = @Genero
    ORDER BY Precio ASC;
END
");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosMasComprados
    @Genero NVARCHAR(20)
AS
BEGIN
    SELECT TOP 20 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        cat.NombreCategoria AS Categoria,
        Precio = CONVERT(DECIMAL(10,2),
                    CASE 
                        WHEN o.Activa = 1 THEN p.Precio - o.DescuentoMonto
                        ELSE p.Precio
                    END),
        p.EnlaceIMG,
        SUM(dp.Cantidad) AS Ventas
    FROM ProductosRopa p
    JOIN CategoriaRopa cat ON p.IdCategoria = cat.IdCategoria
    JOIN DetallePedido dp ON p.IdProducto = dp.IdProducto
    JOIN Pedido ped ON dp.IdPedido = ped.IdPedido
    LEFT JOIN Ofertas o ON p.IdProducto = o.IdProducto AND o.Activa = 1
    WHERE p.Genero = @Genero
    GROUP BY 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        cat.NombreCategoria,
        p.Precio,
        p.EnlaceIMG,
        o.DescuentoMonto,
        o.Activa
    ORDER BY Ventas DESC;
END
");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_VentasAgrupadas
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        SUM(dp.Cantidad) AS CantidadTotal,
        p.Precio AS PrecioIndividual,
        SUM(dp.Cantidad * dp.PrecioUnitario) AS TotalGenerado
    FROM DetallePedido dp
    INNER JOIN Pedido ped ON dp.IdPedido = ped.IdPedido
    INNER JOIN ProductosRopa p ON dp.IdProducto = p.IdProducto
    GROUP BY 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        p.Precio
    ORDER BY p.IdProducto;
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_VentasDelDia
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        COUNT(*) AS TotalVentas
    FROM Pedido
    WHERE CAST(Fecha AS DATE) = CAST(GETDATE() AS DATE);
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_IngresosMesActual
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        FORMAT(GETDATE(), 'MMMM', 'es-ES') AS Mes,
        YEAR(GETDATE()) AS Año,
        ISNULL(SUM(ped.Total), 0) AS IngresosTotales
    FROM Pedido ped
    WHERE 
        MONTH(ped.Fecha) = MONTH(GETDATE())
        AND YEAR(ped.Fecha) = YEAR(GETDATE());
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosMasBaratos
    @Genero NVARCHAR(20)
AS
BEGIN
    SELECT 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        c.NombreCategoria AS Categoria,
        Precio = CONVERT(DECIMAL(10,2), p.Precio),
        p.EnlaceIMG
    FROM ProductosRopa p
    JOIN CategoriaRopa c ON p.IdCategoria = c.IdCategoria
    JOIN Ofertas o ON o.IdProducto = p.IdProducto AND o.Activa = 1  -- Solo productos con oferta activa
    WHERE p.Genero = @Genero
    ORDER BY p.Precio ASC;
END
");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosNuevosPorGenero
    @Genero NVARCHAR(20)
AS
BEGIN
    SELECT TOP 20 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        c.NombreCategoria AS Categoria,
        Precio = CONVERT(DECIMAL(10,2), p.Precio),
        p.EnlaceIMG
    FROM ProductosRopa p
    JOIN CategoriaRopa c ON p.IdCategoria = c.IdCategoria
    WHERE p.Genero = @Genero
    ORDER BY p.FechaCreacion DESC;
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_UsuariosRegistrados
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        COUNT(*) AS TotalUsuarios
    FROM UsuariosInfo;
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_UsuariosInfoSimple
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        NombreApellido,
        Email,
        Telefono,
        Rol
    FROM UsuariosInfo;
END");

            migrationBuilder.Sql(@"
CREATE PROCEDURE sp_ProductosRopaSimple
AS
BEGIN
    SET NOCOUNT ON;

    -- Productos con nombre de categoría
    SELECT 
        p.IdProducto,
        p.NombreProducto,
        p.Genero,
        c.NombreCategoria AS Categoria, 
        p.Precio,
        p.EnlaceIMG
    FROM ProductosRopa p
    INNER JOIN CategoriaRopa c
        ON p.IdCategoria = c.IdCategoria
    ORDER BY p.IdProducto;
END");

            migrationBuilder.Sql(@"CREATE PROCEDURE sp_InfoUsuarios

    @IdUsuario INT

AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        NombreApellido,
        Email,
        Telefono
    FROM UsuariosInfo WHERE IdUsuario=@IdUsuario;
END");
            migrationBuilder.Sql(@"CREATE PROCEDURE RegistrarPedido
    @IdUsuario INT,
    @TipoEntrega VARCHAR(20),
    @Direccion NVARCHAR(200),
    @Provincia NVARCHAR(100),
    @Distrito NVARCHAR(100),
    @Referencia NVARCHAR(200),
    @Total DECIMAL(10,2),
    @Productos NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRAN;
        
        -- Validar stock antes de insertar
        DECLARE @ProductosSinStock NVARCHAR(MAX);
        
        SELECT @ProductosSinStock = STRING_AGG(p.NombreProducto, ', ')
        FROM OPENJSON(@Productos) 
        CROSS APPLY (
            SELECT 
                CAST(JSON_VALUE(value, '$.IdProducto') AS INT) AS IdProducto,
                CAST(JSON_VALUE(value, '$.Cantidad') AS INT) AS Cantidad
        ) AS prod
        INNER JOIN ProductosRopa p ON prod.IdProducto = p.IdProducto
        LEFT JOIN InventarioProductos inv ON prod.IdProducto = inv.IdProducto
        WHERE inv.Stock IS NULL OR inv.Stock < prod.Cantidad;
        
        IF (@ProductosSinStock IS NOT NULL)
        BEGIN
            RAISERROR('Stock insuficiente para: %s', 16, 1, @ProductosSinStock);
            RETURN;
        END
        
        -- Insertar pedido con fecha actual
        INSERT INTO Pedido (IdUsuario, TipoEntrega, Direccion, Provincia, Distrito, Referencia, Total, Fecha)
        VALUES (@IdUsuario, @TipoEntrega, @Direccion, @Provincia, @Distrito, @Referencia, @Total, GETDATE());
        
        DECLARE @IdPedido INT = SCOPE_IDENTITY();
        
        -- Insertar detalles del pedido
        INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Talla)
        SELECT 
            @IdPedido,
            JSON_VALUE(value, '$.IdProducto'),
            JSON_VALUE(value, '$.Cantidad'),
            JSON_VALUE(value, '$.PrecioUnitario'),
            JSON_VALUE(value, '$.Talla')
        FROM OPENJSON(@Productos);
        
        -- Actualizar inventario
        UPDATE inv
        SET inv.Stock = inv.Stock - prod.Cantidad
        FROM InventarioProductos inv
        INNER JOIN (
            SELECT 
                CAST(JSON_VALUE(value, '$.IdProducto') AS INT) AS IdProducto,
                CAST(JSON_VALUE(value, '$.Cantidad') AS INT) AS Cantidad
            FROM OPENJSON(@Productos)
        ) AS prod ON inv.IdProducto = prod.IdProducto;
        
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH
END");

            migrationBuilder.Sql(@"CREATE PROCEDURE sp_ActualizarUsuarioInfo
(
    @IdUsuario INT,
    @NombreApellido VARCHAR(200),
    @Email VARCHAR(200),
    @Contrasenia VARCHAR(200),
    @Telefono VARCHAR(20),
    @DireccionCompleta VARCHAR(300),
    @Provincia VARCHAR(100),
    @Distrito VARCHAR(100)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Verificar si el usuario existe
    IF NOT EXISTS (SELECT 1 FROM UsuariosInfo WHERE IdUsuario = @IdUsuario)
    BEGIN
        RAISERROR('Usuario no encontrado', 16, 1);
        RETURN;
    END

    -- Actualizar solo los campos que tengan valor
    UPDATE UsuariosInfo
    SET
        NombreApellido     = COALESCE(NULLIF(@NombreApellido, ''), NombreApellido),
        Email              = COALESCE(NULLIF(@Email, ''), Email),
        Contrasenia        = COALESCE(NULLIF(@Contrasenia, ''), Contrasenia),
        Telefono           = COALESCE(NULLIF(@Telefono, ''), Telefono),
        DireccionCompleta  = COALESCE(NULLIF(@DireccionCompleta, ''), DireccionCompleta),
        Provincia          = COALESCE(NULLIF(@Provincia, ''), Provincia),
        Distrito           = COALESCE(NULLIF(@Distrito, ''), Distrito)
    WHERE IdUsuario = @IdUsuario;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}