using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileSync;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SkySyncRedir : LayoutsPageBase
{
	private static Guid UseResourcePathKillSwitchId = new Guid("f627eb21-0367-4acd-a4bf-7cf42b3994e1");

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)69632;

	protected override void TryToRedirectMobileAccess()
	{
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		try
		{
			SPSkySyncRedirHandler val = new SPSkySyncRedirHandler(HttpContext.Current, SPControl.GetContextWeb(HttpContext.Current));
			try
			{
				Uri redirectUri = val.RedirectUri;
				if (!SPKillSwitch.IsActivated(UseResourcePathKillSwitchId, "9/28/2017", "SNAP_SkySyncRedirResourcePathFix"))
				{
					string text = SPHttpUtility.UrlPathDecode(redirectUri.GetLeftPart(UriPartial.Path), true);
					string text2 = SPHttpUtility.UrlPathEncodeEx(text, false);
					string text3 = redirectUri.Query.TrimStart('?');
					SPUtility.Redirect(text2, (SPRedirectFlags)66, HttpContext.Current, text3);
				}
				else
				{
					string text4 = SPHttpUtility.UrlPathDecode(redirectUri.GetLeftPart(UriPartial.Path), true);
					string text5 = redirectUri.Query.TrimStart('?');
					SPUtility.Redirect(text4, (SPRedirectFlags)2, HttpContext.Current, text5);
				}
				return;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(9203990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_SkySync, (ULSTraceLevel)100, "SkySyncRedir.OnLoad : SPSkySyncRedirHandler failed to create. Exception: {0}", new object[1] { ex });
		}
		SPUtility.TransferToErrorPage(SPResource.GetString(CultureInfo.CurrentCulture, "ActionRedirector_IncorrectActionUrl", new object[0]));
	}
}
