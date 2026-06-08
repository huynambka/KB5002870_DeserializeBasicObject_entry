using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlNavigationProperty : CsdlNamedElement
{
	private readonly string type;

	private readonly bool? nullable;

	private readonly IEdmPathExpression partnerPath;

	private readonly bool containsTarget;

	private readonly CsdlOnDelete onDelete;

	private readonly IEnumerable<CsdlReferentialConstraint> referentialConstraints;

	public string Type => type;

	public bool? Nullable => nullable;

	public IEdmPathExpression PartnerPath => partnerPath;

	public bool ContainsTarget => containsTarget;

	public CsdlOnDelete OnDelete => onDelete;

	public IEnumerable<CsdlReferentialConstraint> ReferentialConstraints => referentialConstraints;

	public CsdlNavigationProperty(string name, string type, bool? nullable, string partner, bool containsTarget, CsdlOnDelete onDelete, IEnumerable<CsdlReferentialConstraint> referentialConstraints, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.type = type;
		this.nullable = nullable;
		partnerPath = ((partner == null) ? null : new EdmPathExpression(partner));
		this.containsTarget = containsTarget;
		this.onDelete = onDelete;
		this.referentialConstraints = referentialConstraints;
	}
}
