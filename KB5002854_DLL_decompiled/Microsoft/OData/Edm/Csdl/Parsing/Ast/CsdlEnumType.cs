using System.Collections.Generic;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlEnumType : CsdlNamedElement
{
	private readonly string underlyingTypeName;

	private readonly bool isFlags;

	private readonly List<CsdlEnumMember> members;

	public string UnderlyingTypeName => underlyingTypeName;

	public bool IsFlags => isFlags;

	public IEnumerable<CsdlEnumMember> Members => members;

	public CsdlEnumType(string name, string underlyingTypeName, bool isFlags, IEnumerable<CsdlEnumMember> members, CsdlDocumentation documentation, CsdlLocation location)
		: base(name, documentation, location)
	{
		this.underlyingTypeName = underlyingTypeName;
		this.isFlags = isFlags;
		this.members = new List<CsdlEnumMember>(members);
	}
}
