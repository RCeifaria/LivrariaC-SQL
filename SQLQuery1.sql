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
