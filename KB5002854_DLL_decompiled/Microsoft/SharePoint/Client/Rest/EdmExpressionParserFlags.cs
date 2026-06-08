using System;

namespace Microsoft.SharePoint.Client.Rest;

[Flags]
internal enum EdmExpressionParserFlags
{
	None = 0,
	AllowStarAsId = 1,
	AllowSlashInId = 2,
	ForUrlPath = 4,
	AllowMemberAccess = 8
}
