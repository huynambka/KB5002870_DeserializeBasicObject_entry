using System;
using System.Collections.Generic;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Spx.WebsiteCore;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public class Default : SharepointLayoutsPageBase
{
	protected WHRibbon ribbonControl;

	private static string buildVersionHexString;

	protected HtmlGenericControl contentContainer;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)262144;

	protected static string BuildVersionHexString
	{
		get
		{
			if (buildVersionHexString == null)
			{
				buildVersionHexString = SPHttpUtility.UrlKeyValueEncode(Convert.ToBase64String(Encoding.UTF8.GetBytes(Constants.AssemblyFileVersion)));
			}
			return buildVersionHexString;
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		CodeToRunWithUnsafeUpdates val = null;
		SPUserEngagement.WriteLog("SiteDesigner_DefaultAspxPageLoad", (Dictionary<string, object>)null);
		if (WHUtils.IsEmailEditMode(((Page)this).Request))
		{
			contentContainer.Attributes["src"] = "RootMasterDesignTime.aspx?editMode=email";
		}
		SPWeb web = SPContext.Current.Web;
		FileManager fileManager = new FileManager(web);
		SPFolder liveFolder = web.GetFolder(fileManager.SiteBackgroundFilePath);
		if (!liveFolder.Exists)
		{
			return;
		}
		SPWeb obj = web;
		if (val == null)
		{
			val = (CodeToRunWithUnsafeUpdates)delegate
			{
				SPFolder folder = web.GetFolder(fileManager.SiteBackgroundDesignFilePath);
				if (folder.Exists)
				{
					folder.Delete();
				}
				liveFolder.CopyTo(fileManager.SiteBackgroundDesignFilePath);
			};
		}
		Global.AllowUnsafeUpdates((object)obj, val);
	}
}
