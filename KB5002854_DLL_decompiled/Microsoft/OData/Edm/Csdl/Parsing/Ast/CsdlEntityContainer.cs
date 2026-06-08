using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEntityContainer : CsdlNamedElement
{
	private readonly string extends;

	private readonly List<CsdlEntitySet> entitySets;

	private readonly List<CsdlSingleton> singletons;

	private readonly List<CsdlOperationImport> operationImports;

	public string Extends => extends;

	public IEnumerable<CsdlEntitySet> EntitySets => entitySets;

	public IEnumerable<CsdlSingleton> Singletons => singletons;

	public IEnumerable<CsdlOperationImport> OperationImports => operationImports;

	public CsdlEntityContainer(string name, string extends, IEnumerable<CsdlEntitySet> entitySets, IEnumerable<CsdlSingleton> singletons, IEnumerable<CsdlOperationImport> operationImports, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.extends = extends;
		this.entitySets = new List<CsdlEntitySet>(entitySets);
		this.singletons = new List<CsdlSingleton>(singletons);
		this.operationImports = new List<CsdlOperationImport>(operationImports);
	}
}
