-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 23, 2025 at 07:18 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `librarydb`
--

-- --------------------------------------------------------

--
-- Table structure for table `books`
--

CREATE TABLE `books` (
  `BookID` int(11) NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Author` varchar(100) DEFAULT NULL,
  `ISBN` varchar(50) DEFAULT NULL,
  `PublicationYear` int(11) DEFAULT NULL,
  `Category` varchar(100) DEFAULT NULL,
  `Status` enum('Available','Issued','Reserved') DEFAULT 'Available'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `books`
--

INSERT INTO `books` (`BookID`, `Title`, `Author`, `ISBN`, `PublicationYear`, `Category`, `Status`) VALUES
(1, 'The Great Gatsby', 'F. Scott Fitzgerald', '9780743273565', 1925, 'Fiction', 'Issued'),
(2, 'To Kill a Mockingbird', 'Harper Lee', '9780061120084', 1960, 'Fiction', 'Available'),
(3, '1984', 'George Orwell', '9780451524935', 1949, 'Dystopian', 'Available'),
(4, 'Introduction to Algorithms', 'Thomas H. Cormen', '9780262033848', 2009, 'Education', 'Issued'),
(5, 'Clean Code', 'Robert C. Martin', '9780132350884', 2008, 'Programming', 'Available'),
(6, 'Harry Potter and the Philosopher\'s Stone', 'J.K. Rowling', '9780747532699', 1997, 'Fantasy', 'Available'),
(7, 'Game ', 'loki', '978074111', 2000, 'game', 'Available');

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `MemberID` int(11) NOT NULL,
  `FullName` varchar(100) NOT NULL,
  `Contact` varchar(50) DEFAULT NULL,
  `MembershipDate` date DEFAULT curdate()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`MemberID`, `FullName`, `Contact`, `MembershipDate`) VALUES
(1, 'John Doe', '0771234567', '2023-05-10'),
(2, 'Jane Smith', '0719876543', '2023-06-15'),
(3, 'Ali Hassan', '0754567890', '2024-01-20'),
(4, 'Mary Fernando', '0761122334', '2024-03-05'),
(5, 'ahamedth', '0755260840', '2025-09-23');

-- --------------------------------------------------------

--
-- Table structure for table `transactions`
--

CREATE TABLE `transactions` (
  `TransactionID` int(11) NOT NULL,
  `MemberID` int(11) DEFAULT NULL,
  `BookID` int(11) DEFAULT NULL,
  `IssueDate` date DEFAULT NULL,
  `DueDate` date DEFAULT NULL,
  `ReturnDate` date DEFAULT NULL,
  `Fine` decimal(10,2) DEFAULT 0.00,
  `Type` enum('Issue','Return') DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `transactions`
--

INSERT INTO `transactions` (`TransactionID`, `MemberID`, `BookID`, `IssueDate`, `DueDate`, `ReturnDate`, `Fine`, `Type`) VALUES
(1, 1, 1, '2025-09-23', '2025-09-23', '2025-09-23', 0.00, 'Return'),
(2, 5, 7, '2025-09-23', '2025-09-16', '2025-09-23', 70.00, 'Return'),
(3, 4, 4, '2025-09-23', '2025-09-16', '2025-09-23', 70.00, 'Return'),
(4, 5, 7, '2025-09-23', '2025-09-15', '2025-09-23', 80.00, 'Return'),
(5, 4, 7, '2025-09-23', '2025-08-04', '2025-09-23', 500.00, 'Return');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserID` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(100) NOT NULL,
  `Role` enum('Admin','Librarian','Member') NOT NULL,
  `FullName` varchar(100) DEFAULT NULL,
  `Contact` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserID`, `Username`, `Password`, `Role`, `FullName`, `Contact`) VALUES
(1, 'a1', '12345', 'Admin', 'ahamed', '0750173057'),
(2, 'm1', '12345', 'Member', 'member1', '0761122334'),
(3, 'l1', '12345', 'Librarian', 'alam', '07517203051'),
(4, 'm2', '12345', 'Member', 'ahamedth', '0755260840');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `books`
--
ALTER TABLE `books`
  ADD PRIMARY KEY (`BookID`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`MemberID`);

--
-- Indexes for table `transactions`
--
ALTER TABLE `transactions`
  ADD PRIMARY KEY (`TransactionID`),
  ADD KEY `MemberID` (`MemberID`),
  ADD KEY `BookID` (`BookID`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `books`
--
ALTER TABLE `books`
  MODIFY `BookID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `members`
--
ALTER TABLE `members`
  MODIFY `MemberID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `transactions`
--
ALTER TABLE `transactions`
  MODIFY `TransactionID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `transactions`
--
ALTER TABLE `transactions`
  ADD CONSTRAINT `transactions_ibfk_1` FOREIGN KEY (`MemberID`) REFERENCES `members` (`MemberID`),
  ADD CONSTRAINT `transactions_ibfk_2` FOREIGN KEY (`BookID`) REFERENCES `books` (`BookID`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
