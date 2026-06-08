using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlModel
{
	private readonly List<CsdlSchema> schemata = new List<CsdlSchema>();

	private readonly List<IEdmReference> currentModelReferences = new List<IEdmReference>();

	private readonly List<IEdmReference> parentModelReferences = new List<IEdmReference>();

	public IEnumerable<IEdmReference> CurrentModelReferences => currentModelReferences;

	public IEnumerable<IEdmReference> ParentModelReferences => parentModelReferences;

	public IEnumerable<CsdlSchema> Schemata => schemata;

	public void AddSchema(CsdlSchema schema)
	{
		schemata.Add(schema);
	}

	public void AddCurrentModelReferences(IEnumerable<IEdmReference> referencesToAdd)
	{
		currentModelReferences.AddRange(referencesToAdd);
	}

	public void AddParentModelReferences(IEdmReference referenceToAdd)
	{
		parentModelReferences.Add(referenceToAdd);
	}
}
