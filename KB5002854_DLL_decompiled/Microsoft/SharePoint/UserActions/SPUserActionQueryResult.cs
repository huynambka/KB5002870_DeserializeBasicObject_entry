using System.Collections.Generic;

namespace Microsoft.SharePoint.UserActions;

internal class SPUserActionQueryResult
{
	internal IList<SPUserAction> UserActions { get; set; }

	internal string SkipToken { get; set; }
}
