using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class UpgradeApp : LayoutsPageBase
{
	protected HtmlInputFile OpenAppInputControl;

	protected Button btnApplyUpgrade;

	protected Guid appId;

	protected override void OnLoad(EventArgs e)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "AppId");
		if (guid.HasValue)
		{
			appId = guid.Value;
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(SPContext.Current.Web, appId);
			if ((int)appInstance.App.Source != 4)
			{
				ULS.SendTraceTag(5002129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UpgradeApp.OnLoad: The app specified is not installed from ObjectModel, thus not available for side loading upgrade.");
				SPUtility.TransferToErrorPage(SPResource.GetString(CultureInfo.CurrentUICulture, "SideLoadUpgradeNotSupported", new object[0]));
			}
			ULS.SendTraceTag(6158112u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UpgradeApp.OnLoad: Validated it's OK to launch the side loading upgrade dialog for the app {0}", new object[1] { appId });
		}
		else
		{
			ULS.SendTraceTag(5002130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UpgradeApp.OnLoad: AppId is not passed in.");
			SPUtility.TransferToErrorPage(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredQueryString", new object[1] { "AppId" }));
		}
	}

	protected void UpgradeApp_Click(object sender, EventArgs e)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(OpenAppInputControl.Value))
		{
			ULS.SendTraceTag(6158113u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UpgradeApp.UpgradeApp_Click: Starting to upgrade the app {0} from the side loading entry point.", new object[1] { appId });
			HttpPostedFile httpPostedFile = ((Page)this).Request.Files.Get(0);
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(SPContext.Current.Web, appId);
			try
			{
				SPLongOperation val = new SPLongOperation((Page)(object)this);
				try
				{
					val.Begin();
					appInstance.Upgrade(httpPostedFile.InputStream);
					val.EndScript("window.frameElement.commonModalDialogClose(1, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode("viewlsts.aspx", false)) + "');");
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				ULS.SendTraceTag(6158114u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "UpgradeApp.UpgradeApp_Click: Successfully upgraded the app {0} from the side loading entry point.", new object[1] { appId });
				return;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(5002132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "UpgradeApp.UpgradeApp_Click: The uploaded package contains mismatching product ID or lower version number, thus won't be able to upgrade the app {0}. {1}", new object[2] { appId, ex });
				SPUtility.TransferToErrorPage(SPResource.GetString(CultureInfo.CurrentUICulture, "IncompatibleAccessAppPackage", new object[0]));
				return;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5002133u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "UpgradeApp.UpgradeApp_Click: Failed to upgrade app {0} from the side loading entry point. {1}", new object[2] { appId, ex2 });
				throw;
			}
		}
		SPUtility.TransferToErrorPage(SPUtility.GetLocalizedString("$Resources:AccsvcWss,AddAccessAppFileRequired;", "AccsvcWss", SPContext.Current.Web.Language));
	}
}
