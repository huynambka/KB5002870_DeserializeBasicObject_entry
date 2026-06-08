using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebApplicationSelector : PersistedObjectContextSelector<SPWebApplication>
{
	internal virtual WebApplicationShowMode ShowMode
	{
		get
		{
			if (!AllowAdministrationWebApplication)
			{
				return WebApplicationShowMode.NoAdministration;
			}
			return WebApplicationShowMode.All;
		}
	}

	public bool AllowAdministrationWebApplication
	{
		get
		{
			if (ViewState["AllowAdministrationWebApplication"] == null)
			{
				return true;
			}
			return (bool)ViewState["AllowAdministrationWebApplication"];
		}
		set
		{
			ViewState["AllowAdministrationWebApplication"] = value;
		}
	}

	protected override string NavigateUrl => SPUtilityInternal.AppendQueryStringParameterToUrl("/_admin/SelectWebApplication.aspx", "Mode", ShowMode.ToString());

	protected override string TypeName => SPResource.GetString("WebApplicationTypeName");

	public override string CurrentName
	{
		get
		{
			if (base.CurrentItem != null)
			{
				SPSite contextSite = SPControl.GetContextSite(Context);
				return base.CurrentItem.GetResponseUri(contextSite.Zone).ToString();
			}
			return string.Empty;
		}
	}

	protected override string IdFromQueryString
	{
		get
		{
			string idFromQueryString = base.IdFromQueryString;
			if (idFromQueryString == null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "VirtualServer");
				if (!string.IsNullOrEmpty(value))
				{
					SPWebApplication sPWebApplication = SPWebApplication.Lookup(new Uri(value));
					if (sPWebApplication != null)
					{
						return sPWebApplication.Id.ToString();
					}
				}
			}
			return idFromQueryString;
		}
	}

	protected override string Key => "WebApplicationId";

	public WebApplicationSelector()
	{
		base.NameDirection = ContentDirection.LeftToRight;
		base.DialogHeight = uint.Parse(SPResource.GetString("SiteSelectorHeight"), NumberFormatInfo.InvariantInfo);
		base.DialogWidth = uint.Parse(SPResource.GetString("SiteSelectorWidth"), NumberFormatInfo.InvariantInfo);
	}

	protected override SPWebApplication GetItem()
	{
		SPWebApplication item = base.GetItem();
		if (!AllowAdministrationWebApplication && item is SPAdministrationWebApplication)
		{
			return null;
		}
		return item;
	}

	protected override string DefaultSelectionId()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			using IEnumerator<SPWebApplication> enumerator = contentService.WebApplications.GetEnumerator();
			if (enumerator.MoveNext())
			{
				SPWebApplication current = enumerator.Current;
				return current.Id.ToString();
			}
		}
		return null;
	}

	public string AppendWebApplicationIdToUrl(string strUrl)
	{
		return SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, "WebApplicationId", base.CurrentId);
	}
}
