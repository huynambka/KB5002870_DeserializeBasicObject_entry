using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UrlZonePicker : DropDownList
{
	private SPWebApplication m_webApplication;

	internal SPWebApplication WebApplication
	{
		get
		{
			return m_webApplication;
		}
		set
		{
			if (null != value)
			{
				m_webApplication = value;
				PopulateUrlZones();
			}
		}
	}

	private ListItem NoneOption
	{
		get
		{
			string text = SPResource.GetString("DropDownListNoneValue");
			string value = "-1";
			return new ListItem(text, value);
		}
	}

	private void PopulateUrlZones()
	{
		Items.Clear();
		Items.Add(NoneOption);
		foreach (SPAlternateUrl alternateUrl in WebApplication.AlternateUrls)
		{
			if (alternateUrl != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString("UrlZonePickerTextFormat");
				string zoneName = SPAlternateUrl.GetZoneName(alternateUrl.UrlZone);
				string text = ((alternateUrl != null) ? alternateUrl.IncomingUrl : string.Empty);
				string text2 = string.Format(invariantCulture, format, new object[2] { zoneName, text });
				string value = Convert.ToString((int)alternateUrl.UrlZone, invariantCulture);
				Items.Add(new ListItem(text2, value));
			}
		}
	}
}
