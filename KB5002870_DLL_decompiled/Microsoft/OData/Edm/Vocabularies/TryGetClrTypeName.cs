namespace Microsoft.OData.Edm.Vocabularies;

public delegate bool TryGetClrTypeName(IEdmModel edmModel, string edmTypeName, out string clrTypeName);
