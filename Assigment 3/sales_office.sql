create table sales_office(
num int identity primary key,
loc varchar(50),
manager_id int NOT NULL unique,
);

create table employee(
id int identity primary key,
[name] varchar(50) NOT NULL,
office_num int NOT NULL,
constraint fk_off_num foreign key(office_num) references sales_office(num)
);

alter table sales_office add constraint fk_manager_id foreign key(manager_id) references employee(id);

create table property(
id int identity primary key,
[address] varchar(50),
city varchar(50),
[state] varchar(50),
zip varchar(50),
office_id int NOT NULL,
constraint fk_prop_off foreign key(office_id)  references sales_office(num)
);

create table [owner](
id int identity primary key,
[name] varchar(50) 
);

create table owner_prop(
prop_id int,
owner_id int,
percent_owned int,
constraint pk_own_prop primary key(prop_id,owner_id),
constraint fk_prop_id foreign key(prop_id) references property(id),
constraint fk_owner_id foreign key(owner_id) references owner(id)
);