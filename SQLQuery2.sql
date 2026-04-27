CREATE DATABASE DSULMS;

CREATE TABLE Student (
ID INT IDENTITY(300,1) PRIMARY KEY,
Name VARCHAR(100),
Phone VARCHAR(20),
Address VARCHAR(200),
Email VARCHAR(100),
Semester VARCHAR(50),
GPA FLOAT
);

INSERT INTO Student (Name, Phone, Address, Email, Semester, GPA) VALUES
('Ali Raza', '03001234567', 'Karachi', 'ali@example.com', '6th', '3.2'),
('Ahsan Khan', '03111234567', 'Lahore', 'ahsan@example.com', '5th', '2.9'),
('Zara Sheikh', '03211234567', 'Islamabad', 'zara@example.com', '4th', '3.5'),
('Hassan Ali', '03331234567', 'Multan', 'hassan@example.com', '3rd', '2.7'),
('Fatima Noor', '03451234567', 'Rawalpindi', 'fatima@example.com', '1st', '3.8'),
('Usman Malik', '03031234567', 'Peshawar', 'usman@example.com', '2nd', '3.1'),
('Mehwish Tariq', '03151234567', 'Faisalabad', 'mehwish@example.com', '6th', '2.5'),
('Bilal Ahmed', '03261234567', 'Hyderabad', 'bilal@example.com', '4th', '3.0'),
('Rabia Naz', '03371234567', 'Quetta', 'rabia@example.com', '5th', '3.4'),
('Shahzaib Iqbal', '03481234567', 'Sukkur', 'shahzaib@example.com', '3rd', '3.6');

select * from Student;