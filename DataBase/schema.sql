

-- 1. Crear la base de datos
IF DB_ID('PedidosDb') IS NULL
    CREATE DATABASE PedidosDb1;
GO

USE PedidosDb;
GO

-- 2. Tabla historial de migraciones (EF Core)
IF OBJECT_ID('dbo.__EFMigrationsHistory') IS NULL
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- 3. Tabla de Pedidos
IF OBJECT_ID('dbo.Pedidos') IS NULL
CREATE TABLE [dbo].[Pedidos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[NumeroPedido] [varchar](50) NOT NULL,
	[Cliente] [varchar](150) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[Total] [decimal](10, 2) NOT NULL,
	[Estado] [varchar](50) NOT NULL,
	[Eliminado] [bit] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[UpdatedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

-- 4. Tabla de Pedidos
IF OBJECT_ID('dbo.Usuarios') IS NULL
CREATE TABLE [dbo].[Usuarios](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Email] [varchar](200) NOT NULL,
	[PasswordHash] [varchar](500) NOT NULL,
	[Nombre] [varchar](150) NOT NULL,
	[Rol] [varchar](50) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


SET IDENTITY_INSERT [dbo].[Pedidos] ON 
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (1, N'PED-001', N'Antonio Sanchez', CAST(N'2026-09-23T04:28:52.970' AS DateTime), CAST(250.75 AS Decimal(10, 2)), N'Completado', 0, CAST(N'2026-09-28T04:28:52.9695977' AS DateTime2), NULL)
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (2, N'PED-002', N'Jose Garcia', CAST(N'2026-09-26T04:28:52.970' AS DateTime), CAST(89.90 AS Decimal(10, 2)), N'Eliminado', 1, CAST(N'2026-09-28T04:28:52.9695977' AS DateTime2), CAST(N'2026-12-07T18:01:44.9605368' AS DateTime2))
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (3, N'PED-003', N'Carlos Ramirez', CAST(N'2026-09-28T04:28:52.970' AS DateTime), CAST(1200.00 AS Decimal(10, 2)), N'Registrado', 0, CAST(N'2026-09-28T04:28:52.9695977' AS DateTime2), NULL)
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (4, N'PED-004', N'Javier Medina', CAST(N'2026-09-30T00:00:00.000' AS DateTime), CAST(8500.00 AS Decimal(10, 2)), N'En Proceso', 0, CAST(N'2026-09-28T07:38:51.1587956' AS DateTime2), CAST(N'2026-09-28T07:42:34.5676048' AS DateTime2))
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (5, N'PED-005', N'Magno Sanchez Roldan', CAST(N'2026-12-07T00:00:00.000' AS DateTime), CAST(9200.00 AS Decimal(10, 2)), N'En Proceso', 0, CAST(N'2026-09-28T09:21:03.8297469' AS DateTime2), CAST(N'2026-12-07T17:58:46.8258148' AS DateTime2))
GO
INSERT [dbo].[Pedidos] ([Id], [NumeroPedido], [Cliente], [Fecha], [Total], [Estado], [Eliminado], [CreatedAt], [UpdatedAt]) VALUES (6, N'PED-007', N'Mario Gomez', CAST(N'2026-12-06T00:00:00.000' AS DateTime), CAST(6000.00 AS Decimal(10, 2)), N'Registrado', 0, CAST(N'2026-12-07T18:03:17.7842106' AS DateTime2), NULL)
GO
SET IDENTITY_INSERT [dbo].[Pedidos] OFF
GO
SET IDENTITY_INSERT [dbo].[Usuarios] ON 
GO
INSERT [dbo].[Usuarios] ([Id], [Email], [PasswordHash], [Nombre], [Rol], [CreatedAt]) VALUES (1, N'admin@pedido.com', N'$2a$11$MGSpzoiafbEqeWFOgZiCDuZn0RAf4lSY6tv0PjJEZShJdFIqh90Py', N'Administrador', N'Admin', CAST(N'2026-09-28T07:27:43.2928921' AS DateTime2))
GO
INSERT [dbo].[Usuarios] ([Id], [Email], [PasswordHash], [Nombre], [Rol], [CreatedAt]) VALUES (2, N'user@pedido.com', N'$2a$11$ZA8rqmzeH8gq39yKaBuhFeCQKMzUWaJ/njmUEU8TR3tB1SDOvJqUS', N'Usuario Pedido', N'User', CAST(N'2026-09-28T07:27:43.4160552' AS DateTime2))
GO
SET IDENTITY_INSERT [dbo].[Usuarios] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Pedidos_NumeroPedido]    Script Date: 10/12/2026 10:22:50 ******/
ALTER TABLE [dbo].[Pedidos] ADD  CONSTRAINT [UQ_Pedidos_NumeroPedido] UNIQUE NONCLUSTERED 
(
	[NumeroPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ_Usuarios_Email]    Script Date: 10/12/2026 10:22:50 ******/
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [UQ_Usuarios_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Pedidos] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Pedidos] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Usuarios] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Pedidos]  WITH CHECK ADD  CONSTRAINT [CK_Pedidos_Total] CHECK  (([Total]>(0)))
GO
ALTER TABLE [dbo].[Pedidos] CHECK CONSTRAINT [CK_Pedidos_Total]
GO
