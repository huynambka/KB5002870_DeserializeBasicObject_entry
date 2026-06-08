using System.Collections.Generic;

namespace Microsoft.SharePoint.Packaging;

internal interface ITokenSource
{
	Dictionary<string, ITokenValue> GetTokens();
}
