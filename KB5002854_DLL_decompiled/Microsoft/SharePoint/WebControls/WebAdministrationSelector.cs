using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebAdministrationSelector : ContextSelector<SPWeb>
{
	private SiteAdministrationSelector m_SiteSelector;

	protected override string NavigateUrl
	{
		get
		{
			string strUrl = "/_admin/SelectWeb.aspx";
			if (SiteSelector.UseContentDatabaseOnly)
			{
				strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "UseContentDatabase", "1");
			}
			return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "SiteId", SiteSelector.CurrentId);
		}
	}

	protected override string TypeName => SPResource.GetString("WebTypeName");

	public SiteAdministrationSelector SiteSelector
	{
		get
		{
			return m_SiteSelector;
		}
		set
		{
			m_SiteSelector = value;
		}
	}

	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				return base.CurrentItem.ServerRelativeUrl;
			}
			return string.Empty;
		}
	}

	protected override string Key => "WebId";

	public WebAdministrationSelector()
	{
		base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight"), NumberFormatInfo.InvariantInfo);
		base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth"), NumberFormatInfo.InvariantInfo);
	}

	protected override SPWeb GetItem()
	{
		try
		{
			if (!string.IsNullOrEmpty(base.CurrentId))
			{
				Guid id = new Guid(base.CurrentId);
				SPSiteAdministration currentItem = SiteSelector.CurrentItem;
				if (currentItem.Exists)
				{
					return currentItem.Site.AllWebs[id];
				}
			}
		}
		catch
		{
		}
		return null;
	}

	protected override string DefaultSelectionId()
	{
		return null;
	}
}
