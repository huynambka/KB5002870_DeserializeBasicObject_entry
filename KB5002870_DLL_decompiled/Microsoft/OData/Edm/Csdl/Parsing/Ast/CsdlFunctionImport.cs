namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlFunctionImport : CsdlOperationImport
{
	public bool IncludeInServiceDocument { get; private set; }

	public CsdlFunctionImport(string name, string schemaOperationQualifiedTypeName, string entitySet, bool includeInServiceDocument, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, schemaOperationQualifiedTypeName, entitySet, new CsdlOperationParameter[0], null, documentation, location)
	{
		IncludeInServiceDocument = includeInServiceDocument;
	}
}
