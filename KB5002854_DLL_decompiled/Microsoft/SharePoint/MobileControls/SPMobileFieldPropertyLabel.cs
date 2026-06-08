using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileFieldPropertyLabel : SPMobileFieldProperty
{
	private string m_FormatString = string.Empty;

	public string FormatString
	{
		get
		{
			return m_FormatString;
		}
		set
		{
			m_FormatString = value;
		}
	}

	public override string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(FormatString))
			{
				return string.Empty;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = base.DisplayName;
			if (Field is SPFieldLookup { IsDependentLookup: not false })
			{
				int num = 2;
				StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
				string[] array = text.Split(new char[1] { ':' }, num, options);
				string format = SPResource.GetString("MobileDependentLookupFieldTitle");
				if (array.Length == num)
				{
					text = string.Format(invariantCulture, format, new object[2]
					{
						array[0],
						array[1]
					});
				}
			}
			return string.Format(invariantCulture, FormatString, new object[1] { text });
		}
	}
}
