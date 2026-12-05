--1
insert into Employee values('Michael','Sameh', 102672,'2005-8-19','El-Obour City,El-Shabab','M',1800,112233,30);

--2
insert into Employee(Fname,Lname,SSN,Bdate,Address,Sex,Dno) values('David','Brown', 102660,'2005-11-20','El-Obour City,El-Shabab','M',30);

--3
insert into Departments values('DEPT IT',100,112233,'2006-11-1');

--4

--a 
update Departments set MGRSSN=968574 where Dnum=100;
update Employee set Dno=100 where SSN=968574;

--(Assumption Name Noha Mohamed  unique)
update Departments set MGRSSN=(select SSN from Employee where Fname='Noha' AND Lname='Mohamed') where Dnum=100;
update Employee set Dno=100 where SSN=(select SSN from Employee where Fname='Noha' AND Lname='Mohamed');

--b

update Departments set MGRSSN=102660 where Dnum=20;
update Employee set Dno=20 where SSN=102660;

--5
update Departments set MGRSSN=102672 where MGRSSN=(select SSN from Employee where Fname='Kamel' AND Lname='Mohamed');
update Employee set Superssn=102672 where Superssn=(select SSN from Employee where Fname='Kamel' AND Lname='Mohamed');
update Works_for set ESSn=102672 where ESSn=(select SSN from Employee where Fname='Kamel' AND Lname='Mohamed');
update Employee set Dno=(select Dno from Employee where Fname='Kamel' AND Lname='Mohamed') where SSN=102672;

delete from Employee where Fname='Kamel' AND Lname='Mohamed';

--6
update Employee set Salary=Salary+(Salary*0.2) where SSN=102672;
