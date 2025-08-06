use master;
create database University;

--student table
create table students
(
StudentID int not null,
sname varchar(40),
email varchar(30),
major varchar(25),
primary key(StudentID),
);
alter table students add unique (email);

--instructor table
create table instructors
(
instructorID int not null,
iname varchar(40),
department_ID int not null,
email varchar(30),
primary key(instructorID),
foreign key (department_ID) references department(departmentID)
);

alter table instructors add unique (email);

--department table
create table department
(
departmentID int,
dname varchar(30),
budget money,
startDate date,
primary key(departmentID),
);

alter table department add check (budget<1000000 and budget>200000);


--course table
create table courses
(
courseID int ,
title varchar(50),
credits varchar(20),
department_ID int,
primary key(courseID),
foreign key(department_ID) references department(departmentID),
);
ALTER TABLE courses
ALTER COLUMN credits int;

--enrollemet table
create table enrollments
(
enrollmentID int not null,
student_ID int,
course_ID int,
grade decimal(8,2),
primary key (enrollmentID),
foreign key(student_ID) references students(StudentID),
foreign key(course_ID) references courses(courseID),
);
alter table enrollments add CHECK (grade >= 0 AND grade <= 100);



         --SAMPLE DATA FOR ALL OF THE FOLLOWING TABLES---

INSERT INTO Students (StudentID, sName, Email, Major)
VALUES 
    (1001, 'John Doe', 'johndoe@example.com', 'Computer Science'),
    (1002, 'Jane Smith', 'janesmith@example.com', 'Mathematics'),
    (1003, 'Alice Johnson', 'alice@example.com', 'Physics'),
    (1004, 'Bob Williams', 'bob@example.com', 'History'),
    (1005, 'Emma Brown', 'emma@example.com', 'Computer Science'),
    (1006, 'David Lee', 'david@example.com', 'Mathematics'),
    (1007, 'Sarah Clark', 'sarah@example.com', 'Physics'),
    (1008, 'Michael Davis', 'michael@example.com', 'History');


INSERT INTO Courses (CourseID, Title, Credits, Department_ID)
VALUES 
    (101, 'Introduction to Programming', 3, 1),
    (102, 'Database Management Systems', 4, 1),
    (103, 'Linear Algebra', 3, 2),
    (104, 'Calculus II', 4, 2),
    (105, 'Classical Mechanics', 3, 3),
    (106, 'Modern Physics', 3, 3),
    (107, 'World History', 3, 4),
    (108, 'American History', 3, 4),
	(109, 'Organic Chemistry', 4, 5),
    (110, 'Physical Chemistry', 4, 5),
    (111, 'British Literature', 3, 6),
    (112, 'American Literature', 3, 6),
    (113, 'Web Development', 3, 1),
    (114, 'Software Engineering', 4, 1);


INSERT INTO Instructors (InstructorID, iName, Department_ID, Email)
VALUES 
    (201, 'Dr. Smith', 1, 'smith@example.com'),
    (202, 'Prof. Johnson', 2, 'johnson@example.com'),
    (203, 'Dr. Brown', 3, 'brown@example.com'),
    (204, 'Prof. White', 4, 'white@example.com'),
	(205, 'Prof. Adams', 5, 'adams@example.com'),
    (206, 'Dr. Taylor', 5, 'taylor@example.com'),
    (207, 'Prof. Wilson', 6, 'wilson@example.com'),
    (208, 'Dr. Moore', 6, 'moore@example.com');


INSERT INTO Department (DepartmentID, dName, Budget, StartDate)
VALUES 
    (1, 'Computer Science', 500000.00, '2000-09-01'),
    (2, 'Mathematics', 400000.00, '2005-07-01'),
    (3, 'Physics', 350000.00, '2008-03-15'),
    (4, 'History', 300000.00, '2010-06-20'),
	(5, 'Chemistry', 300000.00, '2012-09-01'),
    (6, 'English Literature', 250000.00, '2014-03-15');


INSERT INTO enrollments (enrollmentID, Student_id, Course_id, grade)
VALUES 
    (1, 1001, 101, 85),
    (2, 1001, 102, 78),
    (3, 1002, 103, 92),
    (4, 1002, 104, 88),
    (5, 1003, 105, 85),
    (6, 1003, 106, 90),
    (7, 1004, 107, 75),
    (8, 1005, 101, 80),
    (9, 1005, 102, 85),
    (10, 1006, 103, 87),
    (11, 1006, 104, 89),
    (12, 1007, 105, 91),
    (13, 1007, 106, 88),
    (14, 1008, 107, 79),
    (15, 1008, 108, 83),
    (16, 1001, 103, 90),
    (17, 1002, 105, 85),
    (18, 1003, 107, 82),
    (19, 1004, 101, 78),
    (20, 1005, 103, 91),
    (21, 1006, 105, 87),
    (22, 1007, 107, 84),
    (23, 1008, 102, 80),
    (24, 1001, 105, 88),
    (25, 1002, 107, 82),
    (26, 1003, 102, 90),
    (27, 1004, 103, 85),
    (28, 1005, 106, 92),
    (29, 1006, 108, 85),
    (30, 1007, 101, 80),
	(31, 1008, 109, 82),
    (32, 1001, 110, 88),
    (33, 1002, 111, 85),
    (34, 1003, 112, 90),
    (35, 1004, 113, 78),
    (36, 1005, 114, 85),
    (37, 1006, 109, 87),
    (38, 1007, 110, 84),
    (39, 1008, 111, 80),
    (40, 1001, 112, 88),
    (41, 1002, 113, 82),
    (42, 1003, 114, 90),
    (43, 1004, 109, 85),
    (44, 1005, 110, 92),
    (45, 1006, 111, 85),
    (46, 1007, 112, 91),
    (47, 1008, 113, 78),
    (48, 1001, 114, 89),
    (49, 1002, 109, 91),
    (50, 1003, 110, 88),
    (51, 1004, 111, 84),
    (52, 1005, 112, 82),
    (53, 1006, 113, 87),
    (54, 1007, 114, 80),
    (55, 1008, 109, 85),
    (56, 1001, 110, 90),
    (57, 1002, 111, 88),
    (58, 1003, 112, 82),
    (59, 1004, 113, 85),
    (60, 1005, 114, 91);


	         --QUERIES--

	--Retrieve all courses offered by a specific department:
	SELECT*
	FROM courses c , department d
	WHERE c.department_ID=d.departmentID 
	and dname='Computer Science';


	--List students enrolled in a particular course:
	select *
	from students s,courses c , enrollments e
	where s.StudentID=e.student_ID 
	and c.courseID=e.course_ID 
	and c.courseID=114
	order by s.StudentID;

	--Calculate the total number of credits a student is taking:
	select count(credits) as total#credit
	from courses c, enrollments e 
	where c.courseID=e.course_ID 
	and e.student_ID=1005;


	--index to improve performance

	CREATE INDEX IX_Courses_DepartmentID 
	ON Courses(Department_ID);

	CREATE INDEX IX_Enrolments_CourseID 
	ON Enrollments(Course_ID);

	CREATE INDEX IX_Students_StudentID 
	ON Students(StudentID);

	
  	       --Advanced Queries--

--Retrieve all courses offered by a specific department with their instructors:
	SELECT 
    CourseID,
    Title AS CourseTitle,
    Credits,
    dname AS DepartmentName,
    iname AS InstructorName
FROM 
    Courses c
JOIN 
    department d ON c.department_ID = d.departmentID
LEFT JOIN 
    Instructors i ON c.department_ID = i.department_ID
WHERE 
    dname = 'Computer Science'
ORDER BY 
    c.CourseID;


--List students enrolled in a particular course along with their grades:
	SELECT 
    s.StudentID,
    s.sname AS StudentName,
    grade
FROM 
    Students s
JOIN 
    enrollments e ON s.StudentID = e.student_ID
WHERE 
    e.course_ID = 101; 


--Retrieve the average grade for each course:
	SELECT 
    c.CourseID,
    c.Title AS CourseTitle,
    AVG(grade) AS AverageGrade
FROM 
    Courses c
LEFT JOIN 
    enrollments e ON c.CourseID = e.Course_ID
GROUP BY 
    c.CourseID, c.Title
ORDER BY 
    c.CourseID;

