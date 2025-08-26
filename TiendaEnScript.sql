create database sebasTienda
go
use sebasTienda
go
Alter authorization on database::sebasTienda to sa
go

set dateformat dmy
set language spanish
go

create table Cliente(
idCliente int identity(1,1) not null,
NOMBRE nvarchar(max)not null,
APELLIDOS nvarchar(max)not null,
CORREO_ELECTRONICO nvarchar(max)not null,
[PASSWORD] nvarchar(max)not null,
TIPO_USUARIO int not null,
constraint PK_Cliente primary key (idCliente)
)
go

create table Domicilio(
idDomicilio int identity(1,1) not null,
idCliente int not null,
PROVINCIA nvarchar(max)not null,
CANTON nvarchar(max)not null,
DIRECCION nvarchar(max)not null,
constraint PK_Domicilio primary key (idDomicilio),
constraint FK_Domicilio_Cliente foreign key (idCliente)
references Cliente (idCliente)
)
go

create table Pedido(
idPedido int identity(1,1) not null,
idCliente int not null,
idDomicilio int not null,
CODIGO_PEDIDO nvarchar not null,
TOTAL numeric(10,2)not null,
constraint PK_Pedido primary key (idPedido),
constraint FK_Pedido_Cliente foreign key (idCliente)
references Cliente (idCliente),
constraint FK_Pedido_Domicilio foreign key (idDomicilio)
references Domicilio (idDomicilio)
)
go

create table Proveedor(
idProveedor int identity(1,1) not null,
NOMBRE nvarchar(max)not null,
TELEFONO nvarchar(max)not null,
constraint PK_Proveedor primary key (idProveedor)
)
go

create table Categoria(
idCategoria int identity(1,1) not null,
NOMBRE nvarchar(max)not null,
constraint PK_Categoria primary key (idCategoria)
)
go

create table Descuento(
idDescuento int identity(1,1) not null,
DESCUENTO int not null,
FECHA_INICIO datetime not null,
FECHA_FIN datetime not null,
constraint PK_Descuento primary key (idDescuento)
)
go

create table Producto(
idProducto int identity(1,1) not null,
NOMBRE nvarchar(max)not null,
DESCRIPCION nvarchar(max)not null,
STOCK int not null,
PRECIO numeric(10,2)not null,
idProveedor int not null,
idCategoria int not null,
idDescuento int not null,
constraint PK_Producto primary key (idProducto),
constraint FK_Producto_Proveedor foreign key (idProveedor)
references Proveedor (idProveedor),
constraint FK_Producto_Categoria foreign key (idCategoria)
references Categoria (idCategoria),
constraint FK_Producto_Descuento foreign key (idDescuento)
references Descuento (idDescuento)
)
go

create table Imagen(
idImagen int identity(1,1) not null,
idProducto int not null,
IMAGEN nvarchar(max) not null,
constraint PK_Imagen primary key (idImagen),
constraint FK_Imagen_Producto foreign key (idProducto)
references Producto (idProducto)
)
go

create table Carrito(
idCarrito int identity(1,1) not null,
idCliente int not null,
idProducto int not null,
CANTIDAD int not null,
VARIANTE nvarchar(max)not null,
constraint PK_Carrito primary key (idCarrito),
constraint FK_Carrito_Cliente foreign key (idCliente)
references Cliente (idCliente),
constraint FK_Carrito_Producto foreign key (idProducto)
references Producto (idProducto),
)
go

create table DetallePedido(
idDetallePedido int identity(1,1) not null,
idPedido int not null,
idProducto int not null,
CANTIDAD int not null,
VARIANTE nvarchar(max)not null,
PRECIO numeric(10,2) not null,
constraint PK_DetallePedido primary key (idDetallePedido),
constraint FK_DetallePedido_Pedido foreign key (idPedido)
references Pedido (idPedido),
constraint FK_DetallePedido_Producto foreign key (idProducto)
references Producto (idProducto),
)
go

create table VarianteProducto(
idVarianteProducto int identity(1,1) not null,
idProducto int not null,
VARIANTE nvarchar(max)not null,
constraint PK_VarianteProducto primary key (idVarianteProducto),
constraint FK_VarianteProducto_Producto foreign key (idProducto)
references Producto (idProducto),
)
go



--procedures

CREATE PROCEDURE [dbo].[SP_INGRESAR_CLIENTE]
(
@NOMBRE nvarchar(max),
@APELLIDOS nvarchar(max),
@CORREO_ELECTRONICO nvarchar(max),
@PASSWORD nvarchar(max),
@TIPO_USUARIO int,
	
	@IDRETURN int output,
	@ERRORID int output,
	@ERRORDESCRIPCION nvarchar(max) output
)
AS
BEGIN
	BEGIN TRY
	IF EXISTS (SELECT * FROM Cliente WHERE CORREO_ELECTRONICO =@CORREO_ELECTRONICO) --¿el correo está registrada?
		-- Si, el correo si está registrada. Devolver error.
		BEGIN
			SET @IDRETURN = -1;
			SET @ERRORID = 2; --correo ya registrada
			SET @ERRORDESCRIPCION = 'ERROR DESDE BD: CORREO YA REGISTRADO';
		END
	ELSE
		-- No, la el correo no está registrada.
		--¡TODO BIEN! El correo no está registrados
				BEGIN
					
					INSERT INTO Cliente 
					(
						[NOMBRE],
						[APELLIDOS],
						[CORREO_ELECTRONICO],
						[PASSWORD],
						[TIPO_USUARIO]
					)
				VALUES
					(
						@NOMBRE,
						@APELLIDOS,
						@CORREO_ELECTRONICO,
						@PASSWORD,
						2
					);

					set @idReturn = scope_identity();
			END
		

	END TRY
	
	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
		
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_VARIANTE](
@NOMBRE_PRODUCTO nvarchar(max),
@NOMBRE_VARIANTE nvarchar(max),

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN
DECLARE @IDPRODUCTO INT;
	BEGIN TRY
	IF NOT EXISTS (SELECT * FROM Producto WHERE NOMBRE = @NOMBRE_PRODUCTO)
	--Si el Producto no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 1; --El producto no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL PRODUCTO NO EXISTE';
		END
		ELSE
		--El producto existe 
		BEGIN
			SELECT @IDPRODUCTO = idProducto FROM Producto WHERE NOMBRE = @NOMBRE_PRODUCTO;

			INSERT INTO VarianteProducto
			(
			[idProducto],
			[VARIANTE]
			)
			VALUES
			(
			@IDPRODUCTO,
			@NOMBRE_VARIANTE
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_CATEGORIA]
(
@NOMBRE nvarchar(max),

	@IDRETURN int output,
	@ERRORID int output,
	@ERRORDESCRIPCION nvarchar(max) output
)
AS
BEGIN
	BEGIN TRY
	IF EXISTS (SELECT * FROM Categoria WHERE NOMBRE = @NOMBRE) --¿La categoria ya esta registrada?
		-- Si, la categoria si está registrada. Devolver error.
		BEGIN
			SET @IDRETURN = -1;
			SET @ERRORID = 3; --Categoria ya registrada
			SET @ERRORDESCRIPCION = 'ERROR DESDE BD: CATEGORIA YA REGISTRADA';
		END
	ELSE
		-- No, la el correo no está registrada.
		--¡TODO BIEN! El correo no está registrados
				BEGIN
					
					INSERT INTO Categoria 
					(
						[NOMBRE]
					)
				VALUES
					(
						@NOMBRE
					);

					set @idReturn = scope_identity();
			END
		

	END TRY
	
	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
		
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_PROVEEDOR]
(
@NOMBRE nvarchar(max),
@TELEFONO nvarchar(MAX),

	@IDRETURN int output,
	@ERRORID int output,
	@ERRORDESCRIPCION nvarchar(max) output
)
AS
BEGIN
	BEGIN TRY
	IF EXISTS (SELECT * FROM Proveedor WHERE NOMBRE = @NOMBRE) --¿El proveedor ya esta registrada?
		-- Si, el proveedor si está registrado. Devolver error.
		BEGIN
			SET @IDRETURN = -1;
			SET @ERRORID = 4; --Proveedor ya registrado
			SET @ERRORDESCRIPCION = 'ERROR DESDE BD: PROVEEDOR YA REGISTRADO';
		END
	ELSE
		-- No, la el correo no está registrada.
		--¡TODO BIEN! El correo no está registrados
				BEGIN
					
					INSERT INTO Proveedor 
					(
						[NOMBRE],
						[TELEFONO]
					)
				VALUES
					(
						@NOMBRE,
						@TELEFONO
					);

					set @idReturn = scope_identity();
			END
		

	END TRY
	
	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
		
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_DESCUENTO]
(
@DESCUENTO int,
@FECHA_INICIO datetime,
@FECHA_FIN datetime,

	@IDRETURN int output,
	@ERRORID int output,
	@ERRORDESCRIPCION nvarchar(max) output
)
AS
BEGIN
	BEGIN TRY
	IF EXISTS (SELECT * FROM Descuento WHERE DESCUENTO = @DESCUENTO) --¿El Descuento ya esta registrada?
		-- Si, el Descuento si está registrado. Devolver error.
		BEGIN
			SET @IDRETURN = -1;
			SET @ERRORID = 5; --Descuento ya registrado
			SET @ERRORDESCRIPCION = 'ERROR DESDE BD: DESCUENTO YA REGISTRADO';
		END
	ELSE
		-- No, la el Descuento no está registrada.
		--¡TODO BIEN! El Descuento no está registrados
				BEGIN
					
					INSERT INTO Descuento 
					(
						[DESCUENTO],
						[FECHA_INICIO],
						[FECHA_FIN]
					)
				VALUES
					(
						@DESCUENTO,
						@FECHA_INICIO,
						@FECHA_FIN 
					);

					set @idReturn = scope_identity();
			END
		

	END TRY
	
	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
		
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_IMAGEN](
@NOMBRE_PRODUCTO nvarchar(max),
@RUTA_IMAGEN nvarchar(max),

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN
DECLARE @IDPRODUCTO INT;
	BEGIN TRY
	IF NOT EXISTS (SELECT * FROM Producto WHERE NOMBRE = @NOMBRE_PRODUCTO)
	--Si el Producto no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 1; --El producto no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL PRODUCTO NO EXISTE';
		END
		ELSE
		--El producto existe 
		BEGIN
			SELECT @IDPRODUCTO = idProducto FROM Producto WHERE NOMBRE = @NOMBRE_PRODUCTO

			INSERT INTO Imagen
			(
			[idProducto],
			[IMAGEN]
			)
			VALUES
			(
			@IDPRODUCTO,
			@RUTA_IMAGEN
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_PRODUCTO](
@NOMBRE nvarchar(max),
@DESCRIPCION nvarchar(max),
@STOCK int,
@PRECIO numeric(10,2),
@NOMBRE_PROVEEDOR nvarchar(max),
@NOMBRE_CATEGORIA  nvarchar(max),

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN

DECLARE @IDPROVEEDOR INT;
DECLARE @IDCATEGORIA INT;


	BEGIN TRY
	IF NOT EXISTS (SELECT * FROM Proveedor WHERE NOMBRE = @NOMBRE_PROVEEDOR)
	--Si el Proveedor no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 7; --El producto no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL PROVEEDOR NO EXISTE';
		END
	ELSE IF NOT EXISTS (SELECT * FROM Categoria WHERE NOMBRE = @NOMBRE_CATEGORIA)
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 6; --La categoria no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: LA CATEGORIA NO EXISTE';
		END
	ELSE 

		--El producto existe 
		BEGIN
			SELECT @IDPROVEEDOR = idProveedor FROM Proveedor WHERE NOMBRE = @NOMBRE_PROVEEDOR;
			
			SELECT @IDCATEGORIA = idCategoria FROM Categoria WHERE NOMBRE = @NOMBRE_CATEGORIA;

			INSERT INTO Producto
			(
			[NOMBRE],
			[DESCRIPCION],
			[STOCK],
			[PRECIO],
			[idProveedor],
			[idCategoria],
			[idDescuento]
			)
			VALUES
			(
			@NOMBRE,
			@DESCRIPCION,
			@STOCK,
			@PRECIO,
			@IDPROVEEDOR,
			@IDCATEGORIA,
			1
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_DOMICILIO](
@IDCLIENTE int,
@PROVINCIA nvarchar(max),
@CANTON nvarchar(max),
@DIRECCION nvarchar(max),

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN

	BEGIN TRY
	IF NOT EXISTS (SELECT * FROM Cliente WHERE idCliente = @IDCLIENTE)
	--Si el cliente no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 9; --El cliente no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL CLIENTE NO EXISTE';
		END
		ELSE
		--El cliente existe 
		BEGIN
			

			INSERT INTO Domicilio
			(
			[idCliente],
			[PROVINCIA],
			[CANTON],
			[DIRECCION]
			)
			VALUES
			(
			@IDCLIENTE,
			@PROVINCIA,
			@CANTON,
			@DIRECCION
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_CARRITO](
@IDCLIENTE int,
@IDPRODUCTO int,
@CANTIDAD int,
@VARIANTE nvarchar(max) = NULL,

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN

	BEGIN TRY
	IF (@VARIANTE IS NULL)
	--Variante no existe.
		BEGIN 
			INSERT INTO Carrito
			(
			[idCliente],
			[idProducto],
			[CANTIDAD],
			[VARIANTE]
			)
			VALUES
			(
			@IDCLIENTE,
			@IDPRODUCTO,
			@CANTIDAD,
			'No aplica'
			);

			set @idReturn = scope_identity();
		END
		ELSE
		--Variante existe 
		BEGIN
			

			INSERT INTO Carrito
			(
			[idCliente],
			[idProducto],
			[CANTIDAD],
			[VARIANTE]
			)
			VALUES
			(
			@IDCLIENTE,
			@IDPRODUCTO,
			@CANTIDAD,
			@VARIANTE
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

CREATE PROCEDURE [dbo].[SP_INGRESAR_PEDIDO](
@IDCLIENTE int,
@IDDOMICILIO int,
@CODIGO_PEDIDO nvarchar(max),
@TOTAL numeric(10,2),

@IDRETURN int output,
@ERRORID int output,
@ERRORDESCRIPCION nvarchar(max) output
)
AS 
BEGIN

	BEGIN TRY
	IF NOT EXISTS (SELECT * FROM Cliente WHERE idCliente = @IDCLIENTE)
	--Si el cliente no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 9; --El cliente no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL CLIENTE NO EXISTE';
		END

		ELSE IF NOT EXISTS (SELECT * FROM Domicilio WHERE idDomicilio = @IDDOMICILIO)
	--Si el Domicilio no existe. Devolver error.
		BEGIN 
		SET @IDRETURN = -1;
		SET @ERRORID = 10; --El Domicilio no existe
		SET @ERRORDESCRIPCION = 'ERROR DESDE BD: EL DOMICILIO NO EXISTE';
		END

		ELSE
		--TODO BIEN
		BEGIN
			

			INSERT INTO Pedido
			(
			[idCliente],
			[idPedido],
			[CODIGO_PEDIDO],
			[TOTAL]
			)
			VALUES
			(
			@IDCLIENTE,
			@IDDOMICILIO,
			@CODIGO_PEDIDO,
			@TOTAL
			);

			set @idReturn = scope_identity();

		END


	END TRY

	BEGIN CATCH
		set @idReturn = -1;
		set @errorId = ERROR_NUMBER();
		set @errorDescripcion = ERROR_MESSAGE();
	END CATCH
END
GO

------------------------------------NUEVOS PROCEDURES----------------------------------------------------

CREATE PROCEDURE [dbo].[SP_LOGIN](
@CORREO_ELECTRONICO nvarchar(max),
@PASSWORD nvarchar(max),

  @IDCLIENTE INT OUTPUT, --IDRETURN pero con otro nombre
  @NOMBRE NVARCHAR(max) OUTPUT,
  @APELLIDOS NVARCHAR(max) OUTPUT,
  @TIPO_USUARIO int OUTPUT,

  @ERRORID int OUTPUT,
  @ERRORDESCRIPCION nvarchar(max) OUTPUT

)AS
BEGIN

	SET @IDCLIENTE = 0;
	SET @NOMBRE = '';
	SET @APELLIDOS = '';
	SET @TIPO_USUARIO = 0;
	
		IF NOT EXISTS(SELECT * FROM Cliente WHERE CORREO_ELECTRONICO = @CORREO_ELECTRONICO)
			BEGIN
			SET @IDCLIENTE = -1; --aca cumple con la misma funcion
			SET @ERRORID = 11;
			SET @ERRORDESCRIPCION = 'CORREO NO REGISTRADO';
			END
		ELSE IF NOT EXISTS(SELECT * FROM Cliente WHERE CORREO_ELECTRONICO = @CORREO_ELECTRONICO AND [PASSWORD] = @PASSWORD)
			BEGIN
			SET @IDCLIENTE = -1;
			SET @ERRORID = 12;
			SET @ERRORDESCRIPCION = 'PASSWORD INCORRECTA';
			END

		ELSE
			BEGIN

			SELECT @IDCLIENTE = idCliente , @NOMBRE = NOMBRE , @APELLIDOS = APELLIDOS, @TIPO_USUARIO = TIPO_USUARIO 
			FROM Cliente
			WHERE CORREO_ELECTRONICO = @CORREO_ELECTRONICO AND [PASSWORD] = @PASSWORD
	
			END
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_CLIENTES]
AS
BEGIN
   
        -- Consultar todos los registros de la tabla Cliente
        SELECT 
			idCliente,
			NOMBRE,
			APELLIDOS,
			CORREO_ELECTRONICO,
			TIPO_USUARIO

        FROM 
            [Cliente]
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_DOMICILIOS_CLIENTE]
@IDCLIENTE int
AS
BEGIN
   
		SELECT 
			idDomicilio,
			PROVINCIA,
			CANTON,
			DIRECCION
		FROM [Domicilio]
		WHERE idCliente = @IDCLIENTE
		
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_PROVEEDORES]
AS
BEGIN
		SELECT 
		idProveedor,
		NOMBRE,
		TELEFONO
		FROM Proveedor
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_IMAGENES_PRODUCTO]
@IDPRODUCTO int
AS
BEGIN
		SELECT 
		idImagen,
		IMAGEN
		FROM Imagen
		WHERE idProducto = @IDPRODUCTO
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_CARRITOS]
@IDPRODUCTO int
AS
BEGIN
		SELECT 
		C.idCarrito,
		P.NOMBRE,
		P.DESCRIPCION,
		C.CANTIDAD,
		P.PRECIO * CANTIDAD,
		C.VARIANTE
		FROM Carrito C
		INNER JOIN Producto P ON C.idProducto = P.idProducto
		WHERE C.idProducto = @IDPRODUCTO;
		
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_VARIANTEPRODUCTOS_PRODUCTO]
@IDPRODUCTO int
AS
BEGIN
		SELECT 
		idVarianteProducto,
		VARIANTE
		FROM VarianteProducto
		WHERE idProducto = @IDPRODUCTO;
		
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_CATEGORIAS]
AS
BEGIN
		SELECT 
		idCategoria,
		NOMBRE
		FROM Categoria
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_DESCUENTOS]
AS
BEGIN
		SELECT 
		idDescuento,
		FECHA_INICIO,
		FECHA_FIN
		FROM Descuento
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_PRODUCTOS]
AS
BEGIN
		SELECT 
		P.idProducto,
		P.NOMBRE,
		P.DESCRIPCION,
		P.STOCK,
		P.PRECIO,
		R.NOMBRE,
		C.NOMBRE,
		D.DESCUENTO
		FROM Producto P
		INNER JOIN Proveedor R ON P.idProveedor = R.idProveedor
		INNER JOIN Categoria C ON P.idCategoria = C.idCategoria
		INNER JOIN Descuento D on P.idDescuento = D.idDescuento
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_PEDIDOS]
AS
BEGIN
		SELECT 
		P.CODIGO_PEDIDO,
		P.TOTAL,
		C.NOMBRE,
		C.APELLIDOS,
		C.CORREO_ELECTRONICO,
		D.PROVINCIA,
		D.CANTON,
		D.DIRECCION
		FROM Pedido P
		INNER JOIN Cliente C ON P.idCliente = C.idCliente
		INNER JOIN Domicilio D ON P.idDomicilio = D.idDomicilio
END
GO

CREATE PROCEDURE [dbo].[SP_OBTENER_DETALLES_PEDIDO]
@IDPEDIDO int
AS
BEGIN
		SELECT 
		D.CANTIDAD,
		D.VARIANTE,
		D.PRECIO,
		P.NOMBRE,
		P.DESCRIPCION
		FROM DetallePedido D
		INNER JOIN Producto P ON D.idProducto = P.idProducto
		WHERE D.idPedido = @IDPEDIDO
END
GO


 

		