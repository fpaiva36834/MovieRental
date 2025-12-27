# Guia de Correção - MovieRental

Este documento explica os problemas que encontrei no projeto e como os corrigi.

---

## 1. Aplicação não inicia

### O Problema
A aplicação crashava ao iniciar porque o `MovieController` pedia `IMovieFeatures` no construtor, mas esta interface não estava registada no container de DI.

### A Correção
No `Program.cs`, adicionei o registo que faltava:

```csharp
builder.Services.AddScoped<IMovieFeatures, MovieFeatures>();
builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();
```

---

## 2. Singleton vs Scoped

### O Problema
O `RentalFeatures` estava como **Singleton** mas depende do `DbContext` que é **Scoped**. Isto causava erros porque o DbContext ficava disposed após o primeiro request.

### A Correção
Mudei para Scoped porque a regra é simples: um serviço não pode depender de outro com lifetime mais curto.

---

## 3. Método Save não é Async

### O Problema
O método `Save` era síncrono, bloqueando threads desnecessariamente em operações de I/O.

### A Correção
Converti para async em três passos:

**Interface:**
```csharp
Task<Rental> Save(Rental rental);
```

**Implementação:**
```csharp
public async Task<Rental> Save(Rental rental)
{
    _movieRentalDb.Rentals.Add(rental);
    await _movieRentalDb.SaveChangesAsync();
    return rental;
}
```

**Controller:**
```csharp
public async Task<IActionResult> Post([FromBody] Rental.Rental rental)
{
    return Ok(await _features.Save(rental));
}
```

---

## 4. GetRentalsByCustomerName vazio

### O Problema
O método retornava sempre lista vazia.

### A Correção
Implementei a query com Include para trazer os dados relacionados:

```csharp
public IEnumerable<Rental> GetRentalsByCustomerName(string customerName)
{
    return _movieRentalDb.Rentals
        .Include(r => r.Movie)
        .Where(r => r.CustomerName == customerName)
        .ToList();
}
```

---

## 5. Falta de Entidade Customer

### O Problema
O cliente era apenas uma string, violando a 3ª Forma Normal e impedindo guardar mais dados do cliente.

### A Correção
Criei uma entidade `Customer` e atualizei o `Rental` para usar Foreign Key:

```csharp
public class Customer
{
    [Key]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    public string? Email { get; set; }
}
```

---

## 6. GetAll sem paginação

### O Problema
Carregava todos os filmes de uma vez, causando problemas de performance com muitos registos.

### A Correção
Adicionei paginação e otimizações:

```csharp
public async Task<IEnumerable<Movie>> GetAll(int page = 1, int pageSize = 20)
{
    return await _movieRentalDb.Movies
        .AsNoTracking()
        .OrderBy(m => m.Title)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();
}
```

---

## 7. Sem tratamento de exceções

### O Problema
Qualquer erro resultava num 500 genérico, expondo potencialmente informação sensível.

### A Correção
Optei por criar um middleware global para centralizar o tratamento:

```csharp
public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Erro não tratado");
        await HandleExceptionAsync(context, ex);
    }
}
```

---

## 8. Sistema de Pagamentos

### A Solução
Decidi usar o padrão Factory + Strategy para tornar o sistema extensível:

1. **Interface comum** - `IPaymentProvider` define o contrato
2. **Factory** - Seleciona o provider correto baseado no `PaymentMethod`
3. **Integração** - No `Save`, processo o pagamento antes de guardar

```csharp
public async Task<Rental> Save(Rental rental)
{
    var provider = _paymentFactory.GetProvider(rental.PaymentMethod);
    bool success = await provider.Pay(rental.DaysRented * 5.0);
    
    if (!success)
        throw new InvalidOperationException("Pagamento falhou");
    
    _movieRentalDb.Rentals.Add(rental);
    await _movieRentalDb.SaveChangesAsync();
    return rental;
}
```

Para adicionar um novo provider, basta criar a classe e registar no DI.

---

## Conceitos-Chave

| Conceito | O que é |
|----------|---------|
| **DI** | Passar dependências de fora em vez de criar dentro |
| **Scoped** | Uma instância por request HTTP |
| **Async/Await** | Código que não bloqueia durante I/O |
| **Factory Pattern** | Classe que decide qual implementação criar |
| **Strategy Pattern** | Algoritmos intercambiáveis em runtime |


Após estás melhorias acabei por avançar mais no projeto e alterar bastante para integrar mais a minha organização.