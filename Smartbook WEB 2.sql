-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: smartbook
-- ------------------------------------------------------
-- Server version	9.4.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `clientes`
--

DROP TABLE IF EXISTS `clientes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clientes` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Identificacion` varchar(20) NOT NULL,
  `Nombres` varchar(100) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `Celular` varchar(10) NOT NULL,
  `FechaNacimiento` date DEFAULT NULL,
  `FechaCreacion` datetime DEFAULT CURRENT_TIMESTAMP,
  `FechaActualizacion` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Identificacion` (`Identificacion`),
  UNIQUE KEY `Email` (`Email`),
  UNIQUE KEY `Celular` (`Celular`),
  CONSTRAINT `chk_telefono_valido` CHECK (regexp_like(`Celular`,_utf8mb4'^[0-9]{10}$'))
) ENGINE=InnoDB AUTO_INCREMENT=12 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clientes`
--

LOCK TABLES `clientes` WRITE;
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` VALUES (2,'888866129','Roberto Martínez','roberto.martinez@example.com','3105559876','2010-03-25','2025-11-12 21:21:10',NULL),(3,'1122334455','Luis Sanchez Actualizado','luis.guerrero@gmail.com','3105588888','2010-01-01','2025-11-12 21:43:35','2025-11-23 20:37:56'),(4,'6666666666','Luis González','luis.gonzalez@example.com','3009876543','2011-01-01','2025-11-12 21:57:12',NULL),(6,'555555555','Carlos Mendoza','carlos.mendoza@example.com','3109998877','2000-05-15','2025-11-12 22:22:50',NULL),(7,'9911223344','Carlos Test Actualizado','carlostestupdate@example.com','3205567788','2000-05-20','2025-11-12 22:40:06','2025-11-12 22:43:35'),(8,'800123444','Carlos A. Mendoza','carlos.mendozaA@mail.com','3015556677','1999-03-20','2025-11-13 22:21:15','2025-11-13 22:36:13'),(9,'8887776665','Mark Z','markz@example.com','3029988776','1999-03-20','2025-11-17 16:26:21','2025-11-17 16:29:56'),(10,'77656565','Cliente Prueba','cliente.prueba@correo.com','3000030567','2000-05-21','2025-11-21 12:01:57','2025-11-21 12:01:57'),(11,'0000567337','Eugenio','eugenio34@gmail.com','6667628890','1999-05-20','2025-11-23 20:33:31','2025-11-23 20:33:31');
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `detalleventas`
--

DROP TABLE IF EXISTS `detalleventas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `detalleventas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `VentaId` int NOT NULL,
  `LibroId` int NOT NULL,
  `Lote` varchar(10) NOT NULL,
  `Cantidad` int NOT NULL,
  `Precio` decimal(10,2) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `VentaId` (`VentaId`),
  KEY `LibroId` (`LibroId`,`Lote`),
  CONSTRAINT `detalleventas_ibfk_1` FOREIGN KEY (`VentaId`) REFERENCES `ventas` (`Id`),
  CONSTRAINT `detalleventas_ibfk_2` FOREIGN KEY (`LibroId`) REFERENCES `libros` (`Id`),
  CONSTRAINT `detalleventas_ibfk_3` FOREIGN KEY (`LibroId`, `Lote`) REFERENCES `inventario` (`LibroId`, `Lote`),
  CONSTRAINT `chk_detalle_cantidad_pos` CHECK ((`Cantidad` > 0)),
  CONSTRAINT `chk_detalle_precio_pos` CHECK ((`Precio` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `detalleventas`
--

LOCK TABLES `detalleventas` WRITE;
/*!40000 ALTER TABLE `detalleventas` DISABLE KEYS */;
INSERT INTO `detalleventas` VALUES (1,2,1,'2025-1',2,150000.00),(2,3,1,'2025-2',3,150000.00),(3,4,1,'2025-2',1,60000.00),(4,6,2,'2025-6',5,30000.00),(5,7,2,'2025-6',2,28000.00),(6,11,2,'2025-6',3,30000.00),(7,12,2,'2025-6',5,30000.00),(8,13,2,'2025-6',5,30000.00);
/*!40000 ALTER TABLE `detalleventas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ingresos`
--

DROP TABLE IF EXISTS `ingresos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ingresos` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Fecha` datetime DEFAULT CURRENT_TIMESTAMP,
  `LibroId` int NOT NULL,
  `Lote` varchar(10) NOT NULL,
  `Unidades` int NOT NULL,
  `ValorCompra` decimal(10,2) NOT NULL,
  `ValorVentaPublico` decimal(10,2) NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `LibroId` (`LibroId`,`Lote`),
  CONSTRAINT `ingresos_ibfk_1` FOREIGN KEY (`LibroId`) REFERENCES `libros` (`Id`),
  CONSTRAINT `ingresos_ibfk_2` FOREIGN KEY (`LibroId`, `Lote`) REFERENCES `inventario` (`LibroId`, `Lote`),
  CONSTRAINT `chk_ingreso_unidades_pos` CHECK ((`Unidades` > 0)),
  CONSTRAINT `chk_ingreso_valores_pos` CHECK (((`ValorCompra` > 0) and (`ValorVentaPublico` > 0)))
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ingresos`
--

LOCK TABLES `ingresos` WRITE;
/*!40000 ALTER TABLE `ingresos` DISABLE KEYS */;
INSERT INTO `ingresos` VALUES (1,'2025-11-16 22:02:18',1,'2025-1',50,18000.00,30000.00),(2,'2025-11-16 22:20:19',1,'2025-2',50,18000.00,30000.00),(3,'2025-11-16 22:38:40',1,'2025-3',35,20000.00,32000.00),(4,'2025-11-16 22:44:57',1,'2025-4',40,15000.00,28000.00),(5,'2025-11-17 17:00:06',2,'2025-5',50,18000.00,24000.00),(6,'2025-11-17 17:04:48',2,'2025-6',20,20000.00,30000.00),(7,'2025-11-18 21:36:20',2,'2025-7',100,15000.00,30000.00);
/*!40000 ALTER TABLE `ingresos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventario`
--

DROP TABLE IF EXISTS `inventario`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventario` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `LibroId` int NOT NULL,
  `Lote` varchar(10) NOT NULL,
  `StockDisponible` int NOT NULL,
  `FechaIngreso` datetime DEFAULT CURRENT_TIMESTAMP,
  `Anio` int DEFAULT NULL,
  `Consecutivo` int DEFAULT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `uq_inventario_libro_lote` (`LibroId`,`Lote`),
  CONSTRAINT `inventario_ibfk_1` FOREIGN KEY (`LibroId`) REFERENCES `libros` (`Id`),
  CONSTRAINT `chk_inventario_lote_formato` CHECK (regexp_like(`Lote`,_utf8mb4'^[0-9]{4}-[1-9][0-9]*$')),
  CONSTRAINT `chk_inventario_stock_no_neg` CHECK ((`StockDisponible` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventario`
--

LOCK TABLES `inventario` WRITE;
/*!40000 ALTER TABLE `inventario` DISABLE KEYS */;
INSERT INTO `inventario` VALUES (1,1,'2025-1',48,'2025-11-16 22:02:18',2025,1),(2,1,'2025-2',46,'2025-11-16 22:20:19',2025,2),(3,1,'2025-3',35,'2025-11-16 22:38:40',2025,3),(4,1,'2025-4',40,'2025-11-16 22:44:57',2025,4),(5,2,'2025-5',50,'2025-11-17 17:00:06',2025,5),(6,2,'2025-6',0,'2025-11-17 17:04:48',2025,6),(7,2,'2025-7',100,'2025-11-18 21:36:20',2025,7);
/*!40000 ALTER TABLE `inventario` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `libros`
--

DROP TABLE IF EXISTS `libros`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `libros` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(150) NOT NULL,
  `Nivel` varchar(50) NOT NULL,
  `Stock` int NOT NULL DEFAULT '0',
  `Tipo` enum('StudentBook','Workbook') NOT NULL,
  `Editorial` varchar(100) DEFAULT NULL,
  `Edicion` int NOT NULL,
  `FechaCreacion` datetime DEFAULT CURRENT_TIMESTAMP,
  `FechaActualizacion` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Nombre` (`Nombre`,`Nivel`,`Tipo`,`Edicion`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `libros`
--

LOCK TABLES `libros` WRITE;
/*!40000 ALTER TABLE `libros` DISABLE KEYS */;
INSERT INTO `libros` VALUES (1,'Superminds 2','KIDS A1.2',125,'StudentBook','Cambridge',2,'2025-11-16 11:10:39','2025-11-16 22:44:57'),(2,'Explorer Math 1 - Updated FINAL','Kids A1.1',170,'Workbook','Cambridge',3,'2025-11-17 16:48:38','2025-11-22 16:39:04');
/*!40000 ALTER TABLE `libros` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `usuarios` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Identificacion` varchar(20) NOT NULL,
  `Contrasena` varchar(255) NOT NULL,
  `Nombres` varchar(100) NOT NULL,
  `Correo` varchar(100) NOT NULL,
  `Rol` enum('Admin','Vendedor') NOT NULL,
  `Activo` tinyint(1) DEFAULT '1',
  `FechaCreacion` datetime DEFAULT CURRENT_TIMESTAMP,
  `FechaActualizacion` datetime DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Identificacion` (`Identificacion`),
  UNIQUE KEY `Correo` (`Correo`),
  CONSTRAINT `chk_contrasena_longitud` CHECK ((char_length(`Contrasena`) >= 8)),
  CONSTRAINT `chk_usuario_correo_institucional` CHECK (regexp_like(`Correo`,_utf8mb4'^[A-Za-z0-9._%+-]+@cecar\\.edu\\.co$'))
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'1088999555','usuario123','Pedro Jiménez','pedro.jimenez@cecar.edu.co','Vendedor',1,'2025-11-10 23:55:55',NULL),(2,'1234567890','password123','Juan Pérez','juan.perez@cecar.edu.co','Vendedor',1,'2025-11-11 20:43:00',NULL),(3,'20001','$2a$11$t7KEf.3HtXFRwF.lSz5uiuNP.505ZXOQJqj5Te/ba0JanXbJDqKqK','Luis Guerrero Actualizado','luis@cecar.edu.co','Admin',1,'2025-11-14 22:13:21','2025-11-22 15:49:32'),(4,'60001','ClaveNueva123','Rosa M. Martínez','rosa.martinez@cecar.edu.co','Admin',1,'2025-11-15 11:10:48','2025-11-15 15:00:53'),(5,'999','$2a$11$JIzypvUgt5lPF2zA00VaZ.vZAh0A3FsE1kr41z0agEEzotiuUcgHW','Lucas Perez','lucas.perez@cecar.edu.co','Admin',1,'2025-11-15 16:29:02',NULL),(6,'9988776655','$2a$11$pIT2TO8qGPNJj5Ov.5.lpOl1iEQQyzKOV2zmN/w5U/jk0bc5/Bi4O','MARIO TORRES','mariotorres@cecar.edu.co','Vendedor',1,'2025-11-17 16:34:08','2025-11-17 16:38:01'),(7,'55667788','$2a$11$xl7APtsAxJ4FtldV6RQnrOFXZD8xQP5tsEquRYda7EfmInzXpsQ.u','AnaAuth Test','ana.auth@cecar.edu.co','Admin',1,'2025-11-17 16:55:14','2025-11-17 16:57:20'),(8,'88213457','$2a$11$v11vwL8Vi0WkVl8Ki8zNEOwXTrswihYlz99KLNasQfed31i0.MT1i','Argemiro Tapias','argemiro.tapias@cecar.edu.co','Admin',1,'2025-11-20 22:46:16',NULL),(9,'1107721805','$2a$11$SRZWR/5HteXyogx.H.6xXupL7xe2U2esgubUQbmInywg3dnDIpcQS','Ana oliva','ana.oliva@cecar.edu.co','Vendedor',1,'2025-11-23 16:02:42',NULL),(10,'1111111111','$2a$11$25ayHsLH.OP/Drbd9bOvxONUQfIKVkOir4TyMTLwkY06N1p1hu4sW','Manuel Pineda','manuel.pinedao@cecar.edu.co','Vendedor',1,'2025-11-23 16:17:15',NULL),(11,'6667770003','$2a$11$GJMdy6k.wHxKD4d8zGgCCOGfCPubL3abrZqrIoBQCAIoMuryAxVGW','Jose Arcia','Jose.arciaj@cecar.edu.co','Vendedor',1,'2025-11-23 17:22:00',NULL),(12,'0001','$2a$11$CVyOgmaq3GtgueUZG02Imesjrpb/WYsE9PajloEePXQ4WOasqqqWC','AdminCDI','Admincdi@cecar.edu.co','Admin',1,'2025-11-23 20:01:16',NULL),(13,'1102824685','$2a$11$GKQUPFscgF5z7YWq26VbEOul27IZ4daeplk7goG/7kUw2ReTAn4T2','Julian Martinez Arroyo','julian.martineza@cecar.edu.co','Vendedor',1,'2025-11-24 18:29:49',NULL);
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ventas`
--

DROP TABLE IF EXISTS `ventas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ventas` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `NumeroReciboPago` varchar(30) NOT NULL,
  `Fecha` datetime DEFAULT CURRENT_TIMESTAMP,
  `ClienteId` int NOT NULL,
  `UsuarioId` int NOT NULL,
  `Observaciones` text,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `NumeroReciboPago` (`NumeroReciboPago`),
  KEY `ClienteId` (`ClienteId`),
  KEY `UsuarioId` (`UsuarioId`),
  CONSTRAINT `ventas_ibfk_1` FOREIGN KEY (`ClienteId`) REFERENCES `clientes` (`Id`),
  CONSTRAINT `ventas_ibfk_2` FOREIGN KEY (`UsuarioId`) REFERENCES `usuarios` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ventas`
--

LOCK TABLES `ventas` WRITE;
/*!40000 ALTER TABLE `ventas` DISABLE KEYS */;
INSERT INTO `ventas` VALUES (2,'REC-001','2025-11-17 10:07:29',2,1,NULL),(3,'00234','2025-11-17 11:07:23',2,1,NULL),(4,'R-0002','2025-11-17 12:20:28',2,1,NULL),(6,'RC-001','2025-11-17 17:23:52',2,3,NULL),(7,'RC-002','2025-11-17 17:32:36',2,3,NULL),(11,'RC-003','2025-11-17 17:42:15',2,3,NULL),(12,'RC-666','2025-11-18 20:18:45',2,3,NULL),(13,'RC-999','2025-11-18 20:39:03',2,3,NULL);
/*!40000 ALTER TABLE `ventas` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-11-24 20:55:13
