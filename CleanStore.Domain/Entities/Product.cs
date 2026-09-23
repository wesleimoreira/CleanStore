using CleanStore.Domain.Abstractions;

namespace CleanStore.Domain.Entities
{
    public class Product : Entity, IAggregateRoot
    {
        public string Title { get; set; } = string.Empty;
    }
}
