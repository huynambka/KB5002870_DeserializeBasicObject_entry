using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSimpleViewItemFieldIterator : SPMobileItemFieldIterator
{
	private SPField m_linkTitleField;

	public override string DefaultTemplateName => "MobileSimpleViewItemFieldIterator";

	internal SPField LinkTitleField
	{
		get
		{
			if (m_linkTitleField == null && View != null)
			{
				string text = string.Empty;
				if (View.ViewFields.Exists("LinkTitle"))
				{
					text = "LinkTitle";
				}
				else if (View.ViewFields.Exists("LinkTitleNoMenu"))
				{
					text = "LinkTitleNoMenu";
				}
				if (!string.IsNullOrEmpty(text))
				{
					m_linkTitleField = List.Fields.GetFieldByInternalName(text);
				}
			}
			return m_linkTitleField;
		}
	}

	protected override void CreateChildControlsForListView()
	{
		if (View == null)
		{
			return;
		}
		SPField sPField = null;
		string mobileSimpleViewField = View.MobileSimpleViewField;
		if (!string.IsNullOrEmpty(mobileSimpleViewField))
		{
			sPField = List.Fields.GetFieldByInternalName(mobileSimpleViewField, bThrowException: false);
		}
		if (sPField == null)
		{
			foreach (string viewField in View.ViewFields)
			{
				sPField = List.Fields.GetFieldByInternalName(viewField, bThrowException: false);
				if (!SPMobileUtility.IsViewFieldExcluded(sPField))
				{
					break;
				}
			}
		}
		if (sPField != null)
		{
			InstantiateFormField(sPField);
		}
	}

	internal string GetFieldValueAsText(SPField field)
	{
		if (field == null)
		{
			return string.Empty;
		}
		object value = ListItem[field.InternalName];
		return field.GetFieldValueAsText(value);
	}

	internal SPMobileLink GetNavigationLink(string text, string url, bool breakAfter)
	{
		SPMobileLink sPMobileLink = new SPMobileLink();
		sPMobileLink.Text = text;
		sPMobileLink.NavigateUrl = url;
		sPMobileLink.BreakAfter = breakAfter;
		return sPMobileLink;
	}
}
