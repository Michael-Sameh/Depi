create database musicana;
use musicana;


create table musician(
ID int identity primary key,
FullName varchar(50) not null,
phone varchar(11) not null,
st varchar(50) ,
city varchar(50)
);

create table album(
ID int identity primary key,
[Date] date not null,
title varchar(50) not null,
musician_id int not null,
constraint fk_musician_id foreign key(musician_id) references musician(ID)
);

create table instrument(
[name] varchar(50) primary key,
[key] varchar(50) not null
);

create table song(
title varchar(50) primary key,
author varchar(50) not null,
album_id int not null,
constraint fk_album_id foreign key(album_id) references album(ID)
);


create table musician_song(
musician_id int,
song_title varchar(50) ,
constraint pk_musician_song primary key(musician_id,song_title),
constraint fk_musician_song_id foreign key(musician_id) references musician(ID),
constraint fk_song_title foreign key(song_title) references song(title)
);

create table instrument_musician(
musician_id int,
instrument_name varchar(50) ,
constraint pk_musician_instrument primary key(musician_id,instrument_name),
constraint fk_musician_instrument_id foreign key(musician_id) references musician(ID),
constraint fk_instrument_name foreign key(instrument_name) references instrument(name)
);