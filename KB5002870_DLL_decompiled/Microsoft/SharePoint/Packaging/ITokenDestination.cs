using System.Collections.Generic;

namespace Microsoft.SharePoint.Packaging;

internal interface ITokenDestination
{
	void SetTokens(Dictionary<string, ITokenValue> tokens);
}
