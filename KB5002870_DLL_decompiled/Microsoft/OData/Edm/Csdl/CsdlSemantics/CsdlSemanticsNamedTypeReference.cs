using System;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;

namespace Microsoft.OData.Edm.Csdl.CsdlSemantics;

internal class CsdlSemanticsNamedTypeReference : CsdlSemanticsElement, IEdmTypeReference, IEdmElement
{
	private readonly CsdlSemanticsSchema schema;

	private readonly CsdlNamedTypeReference reference;

	private readonly Cache<CsdlSemanticsNamedTypeReference, IEdmType> definitionCache = new Cache<CsdlSemanticsNamedTypeReference, IEdmType>();

	private static readonly Func<CsdlSemanticsNamedTypeReference, IEdmType> ComputeDefinitionFunc = (CsdlSemanticsNamedTypeReference me) => me.ComputeDefinition();

	public IEdmType Definition => definitionCache.GetValue(this, ComputeDefinitionFunc, null);

	public bool IsNullable => reference.IsNullable;

	public override CsdlSemanticsModel Model => schema.Model;

	public override CsdlElement Element => reference;

	public CsdlSemanticsNamedTypeReference(CsdlSemanticsSchema schema, CsdlNamedTypeReference reference)
		: base(reference)
	{
		this.schema = schema;
		this.reference = reference;
	}

	public override string ToString()
	{
		return this.ToTraceString();
	}

	private IEdmType ComputeDefinition()
	{
		IEdmType edmType = schema.FindType(reference.FullName);
		return edmType ?? new UnresolvedType(schema.ReplaceAlias(reference.FullName) ?? reference.FullName, base.Location);
	}
}
