Create TABLE Clientes (
IdCliente int IDENTITY(1,1) PRIMARY KEY,
Nombre NVARCHAR(50) NOT NULL,
Apellidos NVARCHAR(50) NOT NULL,
Direccion NVARCHAR(50) NOT NULL,
Deleted BIT NOT NULL DEFAULT 0, 
);

CREATE TABLE Tienda (
IdTienda int IDENTITY(1,1) PRIMARY KEY,
Sucursal NVARCHAR(100) NOT NULL,
Direccion NVARCHAR(200) NOT NULL,
Deleted BIT DEFAULT 0
);

CREATE TABLE Articulos(
IdArticulo int IDENTITY(1,1) PRIMARY KEY,
Codigo NVARCHAR(50) NOT NULL,
Descripcion NVARCHAR(50), 
Precio Decimal(10,2) NOT NULL,
Imagen  NVARCHAR(MAX),
Stock INT NOT NULL,
Deleted BIT NOT NULL DEFAULT 0
);

CREATE TABLE Articulo_Tienda (
    IdArticuloTienda INT IDENTITY(1,1) PRIMARY KEY,
    IdArticulo INT NOT NULL,
    IdTienda INT NOT NULL,
    Fecha DATE NOT NULL,
    Deleted BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_ArticuloTienda_Articulo 
        FOREIGN KEY (IdArticulo) REFERENCES Articulos(IdArticulo),

    CONSTRAINT FK_ArticuloTienda_Tienda 
        FOREIGN KEY (IdTienda) REFERENCES Tienda(IdTienda)
);

CREATE TABLE Cliente_Articulo (
    IdClienteArticulo INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente INT NOT NULL,
    IdArticulo INT NOT NULL,
    Fecha DATE NOT NULL,
    Deleted BIT NOT NULL DEFAULT 0,

    CONSTRAINT FK_ClienteArticulo_Cliente 
        FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente),

    CONSTRAINT FK_ClienteArticulo_Articulo 
        FOREIGN KEY (IdArticulo) REFERENCES Articulos(IdArticulo)
);

CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY PRIMARY KEY,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    Password NVARCHAR(MAX) NOT NULL,
    IdCliente INT NOT NULL,
    Deleted BIT DEFAULT 0,
    FechaCreacion DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Usuarios_Clientes
        FOREIGN KEY (IdCliente)
        REFERENCES Clientes(IdCliente)
);

