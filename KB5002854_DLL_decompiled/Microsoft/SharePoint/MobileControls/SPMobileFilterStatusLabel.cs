using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileFilterStatusLabel : Label
{
	private string m_filterField;

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!string.IsNullOrEmpty(FilterField))
			{
				return !string.IsNullOrEmpty(FilterValue);
			}
			return false;
		}
	}

	private SPList ContextList => SPContext.GetContext(Context)?.List;

	private string FilterField
	{
		get
		{
			if (string.IsNullOrEmpty(m_filterField) && ContextList != null)
			{
				string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
				if (!string.IsNullOrEmpty(filterFieldQueryString))
				{
					SPField fieldByInternalName = ContextList.Fields.GetFieldByInternalName(filterFieldQueryString);
					m_filterField = fieldByInternalName.Title;
				}
			}
			return m_filterField;
		}
	}

	private string FilterValue => SPMobileUtility.GetFilterValueQueryString();

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = SPResource.GetString("MobileViewFilterStatusLabel");
		base.Text = string.Format(invariantCulture, format, new object[2] { FilterField, FilterValue });
	}
}
