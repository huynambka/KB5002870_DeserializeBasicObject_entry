using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ViewIcon : AlphaImage
{
	public override string Src
	{
		get
		{
			if (string.IsNullOrEmpty(base.Src))
			{
				if (SPContext.Current.IsDesignTime)
				{
					string absolutePageUrl = SPContext.Current.AbsolutePageUrl;
					if (!string.IsNullOrEmpty(absolutePageUrl))
					{
						string serverRelativeUrlFromUrl = SPContext.Current.Web.GetServerRelativeUrlFromUrl(absolutePageUrl);
						foreach (SPView lightweightView in SPContext.Current.List.LightweightViews)
						{
							if (SPUtility.StsCompareStrings(lightweightView.ServerRelativeUrl, serverRelativeUrlFromUrl))
							{
								return lightweightView.ImageUrl;
							}
						}
					}
				}
				else
				{
					Guid empty = Guid.Empty;
					SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(Page);
					if (sPWebPartManager != null && sPWebPartManager.WebParts != null && sPWebPartManager.WebParts.Count > 0)
					{
						System.Web.UI.WebControls.WebParts.WebPart webPart = sPWebPartManager.WebParts[0];
						empty = sPWebPartManager.GetStorageKey(webPart);
						SPContext sPContext = null;
						SPList sPList = null;
						if (webPart is XsltListViewWebPart)
						{
							sPContext = SPContext.GetContext(Context, empty, new Guid(((XsltListViewWebPart)webPart).ListName), ((XsltListViewWebPart)webPart).Web);
						}
						if (sPContext != null)
						{
							sPList = sPContext.List;
						}
						if (sPList == null)
						{
							sPList = SPContext.Current.List;
						}
						if (sPList != null)
						{
							foreach (SPView lightweightView2 in sPList.LightweightViews)
							{
								if (lightweightView2.ID == empty)
								{
									return lightweightView2.ImageUrl;
								}
							}
						}
					}
				}
			}
			return base.Src;
		}
		set
		{
			base.Src = value;
		}
	}

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (string.IsNullOrEmpty(base.ID))
			{
				return "onetidtpweb1";
			}
			return base.ID;
		}
	}
}
