namespace ZeroAlloc.Notify.Generator.Models;

/// <param name="ContinuationName">
/// The name of the private method that finishes the setter after a pending PropertyChanging
/// handler, chosen so that it collides with no member of the type or of its base types.
/// </param>
internal sealed record ObservableFieldModel(
    string FieldName,
    string PropertyName,
    string TypeName,
    bool Sequential,
    string ContinuationName);
