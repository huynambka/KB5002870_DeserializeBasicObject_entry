using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmEnumMemberExpression : EdmElement, IEdmEnumMemberExpression, IEdmExpression, IEdmElement
{
	private readonly List<IEdmEnumMember> enumMembers;

	public IEnumerable<IEdmEnumMember> EnumMembers => enumMembers;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.EnumMember;

	public EdmEnumMemberExpression(params IEdmEnumMember[] enumMembers)
	{
		EdmUtil.CheckArgumentNull(enumMembers, "referencedEnumMember");
		this.enumMembers = enumMembers.ToList();
	}
}
