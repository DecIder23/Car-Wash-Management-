-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jan 16, 2024 at 06:31 PM
-- Server version: 10.4.28-MariaDB
-- PHP Version: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `carwash`
--

-- --------------------------------------------------------

--
-- Table structure for table `customerreg`
--

CREATE TABLE `customerreg` (
  `name` text NOT NULL,
  `phone` text NOT NULL,
  `car_no` text NOT NULL,
  `car_model` text NOT NULL,
  `car_type` text NOT NULL,
  `address` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `customerreg`
--

INSERT INTO `customerreg` (`name`, `phone`, `car_no`, `car_model`, `car_type`, `address`) VALUES
('test11', '+123456', '1234', 'sdwq', 'Truck', 'islamabad'),
('test2', '+23', '23', '332e', 'Truck', 'kilacjd'),
('test3', '+33', '44', '55r', 'Vans', 'llp');

-- --------------------------------------------------------

--
-- Table structure for table `employerreg`
--

CREATE TABLE `employerreg` (
  `name` text NOT NULL,
  `phone` text NOT NULL,
  `address` text NOT NULL,
  `role` text NOT NULL,
  `salary` text NOT NULL,
  `gender` text NOT NULL,
  `password` text NOT NULL,
  `bloodgroup` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `employerreg`
--

INSERT INTO `employerreg` (`name`, `phone`, `address`, `role`, `salary`, `gender`, `password`, `bloodgroup`) VALUES
('test1', '+', 'islamabad', 'Cashier', '$', 'Female', '1234', 'a+');

-- --------------------------------------------------------

--
-- Table structure for table `loginform`
--

CREATE TABLE `loginform` (
  `Name` text NOT NULL,
  `Password` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `mpayment`
--

CREATE TABLE `mpayment` (
  `name` text NOT NULL,
  `transaction` text NOT NULL,
  `amount` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `mpayment`
--

INSERT INTO `mpayment` (`name`, `transaction`, `amount`) VALUES
('test11', '1', '$2'),
('test2', '2', '$20');

-- --------------------------------------------------------

--
-- Table structure for table `mservice`
--

CREATE TABLE `mservice` (
  `Name` text NOT NULL,
  `Price` text NOT NULL,
  `Details` text NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `mservice`
--

INSERT INTO `mservice` (`Name`, `Price`, `Details`) VALUES
('service1', '$', 'best'),
('car wash', '$123', 'outer body ');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `mservice`
--
ALTER TABLE `mservice` ADD FULLTEXT KEY `Details` (`Details`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
