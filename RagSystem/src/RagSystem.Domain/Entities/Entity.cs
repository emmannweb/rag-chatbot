namespace RagSystem.Domain.Entities;

public abstract class Entity<TId> where TId : notnull
{
  /// <summary>
  /// Identificador único do banco (UUID)
  /// </summary>
  public TId Id { get; protected set; } = default!;

  /// <summary>
  /// Data e hora da criação do registro
  /// </summary>
  public DateTime CreatedAt { get; protected set; }

  /// <summary>
  /// Data e hora da última atualização do registro
  /// </summary>
  public DateTime? UpdatedAt { get; protected set; }

  protected Entity() { }

  protected Entity(TId id)
  {
    if (EqualityComparer<TId>.Default.Equals(id, default!))
      throw new ArgumentException("Entity ID cannot be default/empty.", nameof(id));
    Id = id;
    CreatedAt = DateTime.UtcNow;
  }
}
