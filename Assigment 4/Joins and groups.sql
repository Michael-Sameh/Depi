--1
select Dnum,Dname,MGRSSN,concat(Fname,Lname) as 'Manager Name' from Departments Inner join Employee on MGRSSN=SSN;

--2
select Dname,Pname from Departments inner join Project on Departments.Dnum=Project.Dnum;

--3
select Dependent.*,concat(Fname,Lname) as 'Employee Name' from Dependent inner join Employee on SSN=ESSN;

--4
----a
SELECT Dependent_name, Dependent.Sex FROM Dependent INNER JOIN Employee ON SSN = ESSN WHERE Dependent.Sex='F' AND Employee.Sex='F';

---b
SELECT Dependent_name, Dependent.Sex FROM Dependent INNER JOIN Employee ON SSN = ESSN WHERE Dependent.Sex='M' AND Employee.Sex='M';

--5
select Employee.* from Employee inner join Departments on SSN=MGRSSN;

--6
select Pnumber,Pname,Plocation from Project where City='Alex' or City='Cairo';

--7
select * from Project where Pname Like 'a%';

--8
select * from Employee where Dno=30 AND (Salary Between 1000 AND 2000);

--9
select CONCAT(Fname,Lname) from Employee inner join Works_for on ESSN=SSN Inner Join Project on Works_for.Pno=Project.Pnumber where Pname='Al Rabwah' AND Hours>=10 AND Dno=10 ;

--10 Assumption (the employees under the same supervisor as kamel mohamed)
select CONCAT(Fname,Lname) from Employee where Superssn=(select Superssn from Employee where Fname='Kamel' AND Lname='Mohamed') AND NOT (Fname = 'Kamel' AND Lname = 'Mohamed');

--11
select Pname,SUM(Hours) as 'Total Hours' from Project inner join Works_for on Pno=Pnumber group by Pname;

--12
SELECT CONCAT(Fname, ' ', Lname) AS [Employee Name]FROM Employee INNER JOIN Works_for ON SSN = ESSN GROUP BY SSN, Fname, Lname HAVING COUNT(DISTINCT Pno) = (SELECT COUNT(*)from Project) ORDER BY Fname,Lname;
--13
select * from Departments where Dnum=(select Dno from Employee where SSN=(select MIN(SSN) from Employee)); 

--14
select Dname,AVG(Salary) as 'AVG',MIN(Salary) as 'MIN',MAX(Salary) AS 'MAX' from Departments inner join Employee on Dno=Dnum group by Dname;

--15
select CONCAT(Fname,Lname) as 'Employee Name' from Employee inner join Departments on SSN=MGRSSN where MGRSSN not in(select ESSN from Dependent);

--16
select CONCAT(Fname,Lname) as 'Employee Name' ,Pname,Dno from Employee inner join Works_for on SSN=ESSn INNER JOIN Project ON Pno=Pnumber order by Dno,Lname,Fname;

--17
select Pnumber, Pname, Dname,Lname,Address,Bdate from Project Inner join Departments on Project.Dnum=Departments.Dnum inner join Employee on SSN=MGRSSN where Project.City='Cairo';