### Problema
O método `GetAll` em `MovieFeatures` tem vários problemas de performance e boas práticas.

```csharp
// ATUAL
public List<Movie> GetAll()
{
    return _movieRentalDb.Movies.ToList();
}
```

### Porquê é problemático?

1. **Sem paginação**: Carrega TODOS os filmes de uma vez
   - Com 1 milhão de filmes = 1 milhão de objetos em memória
   - Resposta HTTP gigante
   - Timeout provável

2. **Com tracking**: EF Core faz tracking de todas as entidades
   - Consome memória extra
   - Desnecessário para leitura simples

3. **Sem projeção**: Retorna a entidade completa
   - Pode ter campos desnecessários
   - Expõe estrutura interna da BD

### Como corrigir

```csharp
public async Task<IEnumerable<Movie>> GetAllAsync(int page = 1, int pageSize = 20)
{
    return await _movieRentalDb.Movies
        .AsNoTracking()                      // Não faz tracking (performance)
        .OrderBy(m => m.Title)               // Ordenação consistente
        .Skip((page - 1) * pageSize)         // Paginação
        .Take(pageSize)
        .ToListAsync();                      // Assíncrono
}
```

### Justificação Técnica

| Problema | Solução | Benefício |
|----------|---------|-----------|
| Sem paginação | `Skip/Take` | Carrega só o necessário |
| Com tracking | `AsNoTracking` | -50% memória em leituras |
| Ordem aleatória | `OrderBy` | Resultados consistentes |