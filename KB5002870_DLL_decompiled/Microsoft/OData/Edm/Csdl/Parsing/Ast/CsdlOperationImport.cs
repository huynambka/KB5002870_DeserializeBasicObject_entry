using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal abstract class CsdlOperationImport : CsdlFunctionBase
{
	private readonly string entitySet;

	public string EntitySet => entitySet;

	public string SchemaOperationQualifiedTypeName { get; private set; }

	protected CsdlOperationImport(string name, string schemaOperationQualifiedTypeName, string entitySet, IEnumerable<CsdlOperationParameter> parameters, CsdlTypeReference returnType, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, parameters, returnType, documentation, location)
	{
		this.entitySet = entitySet;
		SchemaOperationQualifiedTypeName = schemaOperationQualifiedTypeName;
	}
}
