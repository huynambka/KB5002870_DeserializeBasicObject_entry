namespace Microsoft.OData.Edm;

public interface IEdmIncludeAnnotations
{
	string TermNamespace { get; }

	string Qualifier { get; }

	string TargetNamespace { get; }
}
