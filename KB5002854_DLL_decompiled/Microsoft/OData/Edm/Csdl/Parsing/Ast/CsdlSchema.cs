using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlSchema : CsdlElementWithDocumentation
{
	private readonly List<CsdlStructuredType> structuredTypes;

	private readonly List<CsdlEnumType> enumTypes;

	private readonly List<CsdlOperation> operations;

	private readonly List<CsdlTerm> terms;

	private readonly List<CsdlEntityContainer> entityContainers;

	private readonly List<CsdlAnnotations> outOfLineAnnotations;

	private readonly List<CsdlTypeDefinition> typeDefinitions;

	private readonly string alias;

	private readonly string namespaceName;

	private readonly Version version;

	public IEnumerable<CsdlStructuredType> StructuredTypes => structuredTypes;

	public IEnumerable<CsdlEnumType> EnumTypes => enumTypes;

	public IEnumerable<CsdlOperation> Operations => operations;

	public IEnumerable<CsdlTerm> Terms => terms;

	public IEnumerable<CsdlEntityContainer> EntityContainers => entityContainers;

	public IEnumerable<CsdlAnnotations> OutOfLineAnnotations => outOfLineAnnotations;

	public IEnumerable<CsdlTypeDefinition> TypeDefinitions => typeDefinitions;

	public string Alias => alias;

	public string Namespace => namespaceName;

	public Version Version => version;

	public CsdlSchema(string namespaceName, string alias, Version version, IEnumerable<CsdlStructuredType> structuredTypes, IEnumerable<CsdlEnumType> enumTypes, IEnumerable<CsdlOperation> operations, IEnumerable<CsdlTerm> terms, IEnumerable<CsdlEntityContainer> entityContainers, IEnumerable<CsdlAnnotations> outOfLineAnnotations, IEnumerable<CsdlTypeDefinition> typeDefinitions, CsdlDocumentation documentation, CsdlLocation location)
		: base(documentation, location)
	{
		this.alias = alias;
		this.namespaceName = namespaceName;
		this.version = version;
		this.structuredTypes = new List<CsdlStructuredType>(structuredTypes);
		this.enumTypes = new List<CsdlEnumType>(enumTypes);
		this.operations = new List<CsdlOperation>(operations);
		this.terms = new List<CsdlTerm>(terms);
		this.entityContainers = new List<CsdlEntityContainer>(entityContainers);
		this.outOfLineAnnotations = new List<CsdlAnnotations>(outOfLineAnnotations);
		this.typeDefinitions = new List<CsdlTypeDefinition>(typeDefinitions);
	}
}
