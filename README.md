# Biblioteca

Trabalho prático de desenvolvimento web e API REST em C#/.NET.

## Identificação

- Integrante: Gustavo Jesus Damiço De Sousa
- Domínio: Biblioteca
- Entidades: Autor (1) e Livro (N)

## Pré-requisitos

- .NET 10 SDK
- PostgreSQL local

## Regras de negócio

- Um autor com livros cadastrados não pode ser excluído.
- O ano de publicação do livro deve estar entre 1450 e o ano atual.

## Estrutura

- `Biblioteca.Domain`: entidades e contratos dos repositórios.
- `Biblioteca.Infrastructure`: persistência com Entity Framework Core e PostgreSQL.
- `Biblioteca.Service`: regras de negócio e validações.
- `Biblioteca.Web`: interface MVC e API REST.

## Configuração e execução

1. Clone o repositório e entre na pasta `biblioteca`.
2. Ajuste a conexão PostgreSQL em `src/Biblioteca.Web/appsettings.json` se necessário. O valor inicial usa a configuração local de exemplo `postgres/postgres`.
3. Restaure as ferramentas e os pacotes:

   ```bash
   dotnet tool restore
   dotnet restore
   ```

4. Crie a migration e atualize o banco:

   ```bash
   dotnet ef migrations add CriacaoInicial --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web --output-dir Data/Migrations
   dotnet ef database update --project src/Biblioteca.Infrastructure --startup-project src/Biblioteca.Web
   ```

5. Inicie a aplicação:

   ```bash
   dotnet run --project src/Biblioteca.Web --launch-profile http
   ```

   A interface fica em `http://localhost:5214`.

## API REST

Base: `api/livros`. Os exemplos também estão no arquivo `requests.http`.

Exemplo de `POST /api/livros`:

```json
{
  "titulo": "Dom Casmurro",
  "autorId": 1,
  "anoPublicacao": 1899,
  "disponivel": true
}
```

Exemplo de `PUT /api/livros/1`:

```json
{
  "titulo": "Dom Casmurro",
  "autorId": 1,
  "anoPublicacao": 1899,
  "disponivel": false
}
```
