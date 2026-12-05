create table sales_office(
num int,
[location] varchar(50),
employee_id int unique,
constraint pk_num primary key(num)
);

create table employee(
id int primary key,
name varchar(50) unique,
sale_office_num int ,
constraint fk_officenum foreign key(sale_office_num) references  sales_office(num)
);

alter table sales_office add constraint fk_emp_id foreign key(employee_id) references employee(id);

create table property(
id int primary key,
[address] varchar(50) ,
city varchar(50) ,
[state] varchar(50) ,
zip varchar(50) ,
[sales office_num] int  ,
constraint fk_property_officenum foreign key([sales office_num]) references  sales_office(num)
);

create table [owner](
id int primary key,
[name] varchar(50) unique
);


create table property_owner(
property_id int,
owner_id int,
percent_owned int,
constraint pk_property_owner_id primary key(property_id,owner_id),
constraint fk_property_id foreign key(property_id) references property(id),
constraint fk_owner_id foreign key(owner_id) references [owner](id)
);

