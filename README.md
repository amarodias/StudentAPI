Esta é uma Web API que segue o padrão REST em processo de implementação. Basicamente está a ser desenvolvida no ambiente .NET 9 com os frameworks ASP.NET Core e Entity Framework Core que serve de ponte de comunicação com o SGBD MySQL usando comandos nativos da linguagem C#.
Esta API consiste num sistema de Gestão de Estudantes. Posteriormente tratarei das requisições http ao longo do do desenvolvimento da API.
A SGBD utilizada durante o processo de documentação foi o MySQL.
Documentada com o Swagger e Postman.

Em construção...

## Repositórios

As entidades implementam `IEntity`, que define a chave inteira `Id`. O
`GenericRepository<TEntity>` centraliza as operações CRUD usadas pelos modelos:
`FindAll`, `Find`, `Create`, `Update` e `Delete`.

Cada modelo possui uma interface e uma classe de repositório próprias, que
herdam do repositório genérico. Operações específicas podem ser adicionadas à
interface e à classe do modelo sem duplicar o CRUD comum. Os repositórios são
registados por injeção de dependências em `Program.cs`.