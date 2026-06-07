USE [master]
GO

if db_id ('AuthorsAndBooks') is not null
begin
	drop database AuthorsAndBooks;
end

create database	[AuthorsAndBooks]
go

use [AuthorsAndBooks]
go

CREATE TABLE [Authors]
(
	[Id] int not null identity(1,1) primary key,
	[FullName] nvarchar(50) unique check(N'' <> [FullName])
);
go

CREATE TABLE [Books]
(
	[Id] int not null identity(1,1) primary key,
	[Name] nvarchar(50) unique check(N'' <> [Name]),
	[AuthorId] int 
);
go

alter table [Books]
add foreign key ([AuthorId]) references [Authors]([Id]);
go

INSERT INTO [Authors]
(FullName)
VALUES ('Рей Бредбері'),
	   ('Френсіс Скотт Фіцджеральд'),
	   ('Ернест Гемінґвей'),
	   ('Олдос Гакслі'),
	   ('Кен Кізі'),
	   ('Ден Браун'),
	   ('Дуглас Адамс'),
	   ('Артур Конан Дойл'),
	   ('Стівен Кінґ'),
	   ('Чарльз Діккенс')
GO

INSERT INTO [Books]
(Name, AuthorId)
VALUES ('451 градус за Фаренгейтом', 1),
	   ('Великий Гетсбі', 2),
	   ('Старий і море', 3),
	   ('Який чудесний світ новий', 4),
	   ('Над зозулиним гніздом', 5),
	   ('Код да Вінчі', 6),
	   ('Путівник по Галактиці для космотуристів', 7),
	   ('Пригоди Шерлока Холмса', 8),
	   ('Сяйво', 9),
	   ('Пригоди Олівера Твіста', 10),
	   ('Повість про два міста', 10),
	   ('Холодний дім', 10),
	   ('Етюд у багряних тонах',8),
	   ('Знак чотирьох', 8),
	   ('Зелені тіні, Білий Кит', 1),
	   ('Острів', 4),
	   ('Ресторан на краю Всесвіту', 7)
GO