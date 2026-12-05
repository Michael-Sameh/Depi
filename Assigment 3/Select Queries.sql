--1
select * from Employee;

--2
select Fname,Lname,Salary,Dno from Employee;

--3
select Pname,Plocation,Dnum from Project;

--4
select concat(Fname,Lname) as 'Full Name',0.1*(12*Salary) as 'ANNUAL COMM'  from Employee;

--5 Assumption (Salary Represent Monthly Salary)
select SSN ,concat(Fname,Lname) as 'Full Name' from Employee where Salary>1000;

--6 Assumption (Salary Represent Monthly Salary)
select SSN ,concat(Fname,Lname) as 'Full Name' from Employee where (Salary*12)>10000;

--7
select concat(Fname,Lname) as 'Full Name',Salary from Employee where Sex='F';

--8
select Dnum, Dname from Departments where MGRSSN=968574;

--9
select Pnumber,Pname,Plocation from Project where Dnum=10;