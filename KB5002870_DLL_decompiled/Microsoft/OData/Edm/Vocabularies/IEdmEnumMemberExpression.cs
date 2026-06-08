using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public interface IEdmEnumMemberExpression : IEdmExpression, IEdmElement
{
	IEnumerable<IEdmEnumMember> EnumMembers { get; }
}
