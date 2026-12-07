using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace AllowTool.Logic
{
  /// <summary>
  /// Thread-safe registry mapping target designator types to ordered immutable
  /// lists of context action descriptors without runtime reflection.
  /// </summary>
  /// <typeparam name="TAction">Action descriptor type.</typeparam>
  public sealed class TypedActionRegistry<TAction>
  {
    private readonly ConcurrentDictionary<Type, ImmutableArray<TAction>> _actions =
      new ConcurrentDictionary<Type, ImmutableArray<TAction>>();

    /// <summary>
    /// Appends one or more actions for <paramref name="designatorType"/> atomically.
    /// </summary>
    /// <param name="designatorType">Designator <see cref="Type"/> key.</param>
    /// <param name="actions">Actions to append in order.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="designatorType"/> or <paramref name="actions"/> is null.
    /// </exception>
    public void Register(Type designatorType, params TAction[] actions)
    {
      if (designatorType == null)
      {
        throw new ArgumentNullException(nameof(designatorType));
      }
      if (actions == null)
      {
        throw new ArgumentNullException(nameof(actions));
      }
      if (actions.Length == 0)
      {
        return;
      }

      _actions.AddOrUpdate(
        designatorType,
        _ => ImmutableArray.Create(actions),
        (_, existing) => existing.AddRange(actions));
    }

    /// <summary>
    /// Returns an immutable snapshot of actions registered for <paramref name="designatorType"/>.
    /// </summary>
    /// <param name="designatorType">Designator <see cref="Type"/> key.</param>
    /// <returns>Registered actions, or an empty list if none exist.</returns>
    public IReadOnlyList<TAction> GetActions(Type? designatorType)
    {
      if (designatorType == null)
      {
        return ImmutableArray<TAction>.Empty;
      }
      return _actions.TryGetValue(designatorType, out ImmutableArray<TAction> list)
        ? list
        : ImmutableArray<TAction>.Empty;
    }

    /// <summary>
    /// Checks whether at least one action is registered for <paramref name="designatorType"/>.
    /// </summary>
    /// <param name="designatorType">Designator <see cref="Type"/> key.</param>
    /// <returns><c>true</c> if one or more actions are registered.</returns>
    public bool HasActions(Type? designatorType)
    {
      if (designatorType == null)
      {
        return false;
      }
      return _actions.TryGetValue(designatorType, out ImmutableArray<TAction> list) &&
        list.Length > 0;
    }

    /// <summary>
    /// Clears all registered actions.
    /// </summary>
    public void Clear()
    {
      _actions.Clear();
    }
  }
}
