# StudentAPI

StudentAPI é uma API REST para gestão de estudantes, cursos, disciplinas e
matrículas. O projeto está em desenvolvimento e disponibiliza operações CRUD
(criar, consultar, atualizar e eliminar) para estas entidades.

## Tecnologias

- .NET 9 e ASP.NET Core Web API
- Entity Framework Core 9
- MySQL, através do provider Pomelo
- OpenAPI e Swagger UI para documentação e exploração da API

## Estrutura

- `Controllers/`: endpoints HTTP da API.
- `Services/`: lógica de aplicação usada pelos controllers.
- `Repositories/`: acesso a dados através do Entity Framework Core.
- `Models/`: entidades Curso, Disciplina, Estudante e Matrícula.
- `Context/AppDbContext.cs`: contexto da base de dados.
- `Migrations/`: migrations do Entity Framework Core.

As entidades implementam `IEntity`, que define a chave inteira `Id`.
`GenericRepository<TEntity>` centraliza as operações `FindAll`, `Find`,
`Create`, `Update` e `Delete`. Cada modelo tem um repositório específico que
herda esse CRUD e pode receber operações próprias sem duplicar o código comum.
Os repositórios e serviços são registados por injeção de dependências em
`Program.cs`.

## Requisitos

- .NET 9 SDK
- Uma instância MySQL acessível
- Ferramenta `dotnet-ef` para aplicar migrations

## Configuração e execução

Na raiz do projeto, configure a connection string como User Secret para não
guardar credenciais no repositório:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=localhost;Port=3306;Database=studentapi;User=SEU_USUARIO;Password=SUA_SENHA;" \
  --project StudentAPI.csproj
```

Restaure as dependências, aplique as migrations existentes e execute a API:

```bash
dotnet restore StudentAPI.csproj
dotnet tool install --global dotnet-ef --version '9.*'
dotnet ef database update --project StudentAPI.csproj
ASPNETCORE_ENVIRONMENT=Development dotnet run --project StudentAPI.csproj
```

Se `dotnet-ef` já estiver instalado, não é necessário executar novamente o
comando de instalação. A connection string `DefaultConnection` é obrigatória;
a aplicação falha explicitamente se ela não estiver configurada.

## Endpoints

Os controllers expõem os mesmos métodos para cada recurso:

| Recurso | Rota |
| --- | --- |
| Estudantes | `/api/Estudante` |
| Cursos | `/api/Curso` |
| Disciplinas | `/api/Disciplina` |
| Matrículas | `/api/Matricula` |

Em cada rota, `GET /{id}` consulta um registo, `POST` cria, `PUT /{id}`
atualiza e `DELETE /{id}` elimina. Um `GET` na rota sem identificador lista
todos os registos.

Em ambiente de desenvolvimento, a documentação OpenAPI está disponível em
`/openapi/v1.json` e a interface Swagger UI em `/swagger`.
