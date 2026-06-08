using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ListAdministrationSelector : ContextSelector<SPList>
{
	private SiteAdministrationSelector m_SiteSelector;

	private WebAdministrationSelector m_WebSelector;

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

	public WebAdministrationSelector WebSelector
	{
		get
		{
			return m_WebSelector;
		}
		set
		{
			m_WebSelector = value;
		}
	}

	protected override string NavigateUrl
	{
		get
		{
			string strUrl = "/_admin/SelectList.aspx";
			if (SiteSelector.UseContentDatabaseOnly)
			{
				strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "UseContentDatabase", "1");
			}
			strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "SiteId", SiteSelector.CurrentId);
			if (WebSelector == null)
			{
				return strUrl;
			}
			return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "WebId", WebSelector.CurrentId);
		}
	}

	protected override string TypeName => SPResource.GetString("ListTypeName");

	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				return base.CurrentItem.Title;
			}
			return string.Empty;
		}
	}

	protected override string Key => "ListId";

	public ListAdministrationSelector()
	{
		base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight"), NumberFormatInfo.InvariantInfo);
		base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth"), NumberFormatInfo.InvariantInfo);
	}

	protected override SPList GetItem()
	{
		try
		{
			if (!string.IsNullOrEmpty(base.CurrentId))
			{
				Guid uniqueID = new Guid(base.CurrentId);
				SPWeb currentItem = WebSelector.CurrentItem;
				if (currentItem != null)
				{
					return currentItem.Lists[uniqueID];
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
