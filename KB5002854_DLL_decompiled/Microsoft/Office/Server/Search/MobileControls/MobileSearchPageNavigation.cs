using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.MobileControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class MobileSearchPageNavigation : SPMobileLinkNavigation
{
	internal const string EnhancedSearchId = "4750C984-7721-4feb-BE61-C660C6190D43";

	protected override string PageFileName => "mobilesearch.aspx";

	protected override bool DisplayNavigation
	{
		get
		{
			SPContext context = SPContext.GetContext(((Control)(object)this).Context);
			if (context == null || context.Site == null)
			{
				return false;
			}
			SPWebApplication webApplication = context.Site.WebApplication;
			Guid guid = new Guid("4750C984-7721-4feb-BE61-C660C6190D43");
			if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null && webApplication.Features != null && webApplication.Features[guid] != null)
			{
				string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
				if (!absolutePath.EndsWith(((SPMobileLinkNavigation)this).PageFileName, StringComparison.OrdinalIgnoreCase) && IsSearchServiceAvailable)
				{
					return true;
				}
			}
			return false;
		}
	}

	public override string Text
	{
		get
		{
			if (string.IsNullOrEmpty(((SPMobileLinkNavigation)this).Text))
			{
				((SPMobileLinkNavigation)this).Text = StringResourceManager.GetString(LocStringId.MobileSearch_NavigationText);
			}
			return ((SPMobileLinkNavigation)this).Text;
		}
	}

	public override string AccessKey
	{
		get
		{
			if (string.IsNullOrEmpty(((WebControl)this).AccessKey))
			{
				((WebControl)this).AccessKey = StringResourceManager.GetString(LocStringId.MobileSearch_NavigationAccessKey);
			}
			return ((WebControl)this).AccessKey;
		}
	}

	private static bool IsSearchServiceAvailable
	{
		get
		{
			SearchServiceApplicationProxy searchServiceApplicationProxy = null;
			try
			{
				searchServiceApplicationProxy = MobileSearchCommon.GetSearchServiceApplicationProxy();
			}
			catch (SearchServiceNotFoundException)
			{
				return false;
			}
			if ((SPPersistedObject)(object)searchServiceApplicationProxy == (SPPersistedObject)null)
			{
				return false;
			}
			return true;
		}
	}

	internal static string GetPageUrl(string pageFileName, SPWeb web)
	{
		if (string.IsNullOrEmpty(pageFileName) || web == null)
		{
			return string.Empty;
		}
		string text = SPMobileUtility.GetApplicationPath(web) + pageFileName;
		return SPHttpUtility.UrlPathEncode(text, true, true);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	protected override string GenerateUrl()
	{
		return GetPageUrl(((SPMobileLinkNavigation)this).PageFileName, ((SPMobileComponent)this).Web);
	}
}
