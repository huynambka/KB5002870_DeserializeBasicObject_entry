using System;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class Viewer : UnsecuredLayoutsPageBase
{
	internal const string SourceDocParamName = "sourcedoc";

	protected override bool AllowAnonymousAccess => true;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		try
		{
			Guid.TryParse(((Control)(object)this).Context.Request.Params["sourcedoc"], out var result);
			SPFile file = contextWeb.GetFile(result);
			if (file.Exists)
			{
				((Control)(object)this).Context.Response.Redirect(file.FullPath.DecodedUrl);
			}
		}
		finally
		{
			((IDisposable)contextWeb)?.Dispose();
		}
	}
}
