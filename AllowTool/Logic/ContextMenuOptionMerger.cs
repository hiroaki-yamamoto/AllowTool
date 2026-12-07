namespace AllowTool.Logic
{
  /// <summary>
  /// Thread-safe, stateless helper that appends context menu options onto an
  /// existing option sequence while invoking an optional tagging callback.
  /// </summary>
  public static class ContextMenuOptionMerger
  {
    /// <summary>
    /// Combines <paramref name="existing"/> and <paramref name="additions"/> into
    /// a materialized list, invoking <paramref name="onAdded"/> for each added item.
    /// </summary>
    /// <typeparam name="TOption">Menu option type.</typeparam>
    /// <param name="existing">Existing options sequence, or <c>null</c>.</param>
    /// <param name="additions">Context options to append.</param>
    /// <param name="onAdded">Optional callback invoked for each appended option.</param>
    /// <returns>Combined list preserving existing order followed by additions.</returns>
    public static List<TOption> AppendAndMark<TOption>(
      IEnumerable<TOption>? existing,
      IEnumerable<TOption> additions,
      Action<TOption>? onAdded = null)
    {
      if (additions == null)
      {
        throw new ArgumentNullException(nameof(additions));
      }

      var combined = new List<TOption>();
      if (existing != null)
      {
        combined.AddRange(existing);
      }

      foreach (TOption option in additions)
      {
        onAdded?.Invoke(option);
        combined.Add(option);
      }

      return combined;
    }
  }
}
