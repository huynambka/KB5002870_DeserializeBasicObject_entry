using System;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UnsubscribeAlert : UnsecuredLayoutsPageBase
{
	protected override bool AllowAnonymousAccess => true;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		throw new NotImplementedException();
	}
}
