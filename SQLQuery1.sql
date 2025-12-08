-- Criando Banco de Dados db_livraria
create database db_livraria

-- informando qual o banco de dados que quero usar
use db_livraria

create table tbl_atendente
(
cd_Atendente int primary key identity,
ds_Login varchar(20) not null,
ds_Senha varchar(8) not null,
nm_Atendente varchar(60) not null
)
-- insira na tabela o atendente
insert into tbl_atendente
(ds_login, ds_senha, nm_atendente)
values ('sonca','123Senha','Robson Faria')

-- selecione todos os campos da tabela atendente
select * from tbl_atendente
where ds_login = 'sonca' and ds_Senha = '123Senha'

insert into tbl_atendente
(ds_login, ds_senha, nm_atendente)
values ('login','123Pass','Carlos Faria')

select * from tbl_atendente
where ds_login = 'login' and ds_Senha = '123Pass'

create table tbl_cliente
(
cd_Cliente int primary key identity,
nm_CLiente varchar(60) not null,
ds_Email varchar(60) not null,
no_CPF char(11),
no_CNPJ char(14),
nm_Logradouro varchar not null,
no_Logradouro varchar(5) not null,
ds_Complemento varchar(25),
nm_Bairro varchar(20) not null,
nm_Cidade varchar(25) not null,
sg_UF char(2) not null,
no_CEP char(8) not null,
)

create table tbl_telefone
(
cd_Cliente int,
no_Telefone char(11)
primary key(cd_Cliente, no_Telefone)
foreign key(cd_Cliente) references tbl_cliente
)

select * from tbl_telefone
select * from tbl_cliente