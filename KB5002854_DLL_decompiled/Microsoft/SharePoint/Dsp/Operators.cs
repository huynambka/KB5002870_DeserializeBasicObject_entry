using System;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
internal class Operators
{
	internal const string IsNull = "IsNull";

	internal const string IsNotNull = "IsNotNull";

	internal const string Eq = "Eq";

	internal const string Neq = "Neq";

	internal const string Lt = "Lt";

	internal const string Gt = "Gt";

	internal const string Leq = "Leq";

	internal const string Geq = "Geq";

	internal const string Contains = "Contains";

	internal const string NotContains = "NotContains";

	internal const string BeginsWith = "BeginsWith";

	internal const string NotBeginsWith = "NotBeginsWith";

	internal const string Like = "Like";

	internal const string NotLike = "NotLike";

	private Operators()
	{
	}
}
