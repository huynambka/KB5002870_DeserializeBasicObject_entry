namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlActionImport : CsdlOperationImport
{
	public CsdlActionImport(string name, string schemaOperationQualifiedTypeName, string entitySet, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, schemaOperationQualifiedTypeName, entitySet, new CsdlOperationParameter[0], null, documentation, location)
	{
	}
}
