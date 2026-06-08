using System;
using System.Globalization;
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
public sealed class SPMobileContactsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
{
	private SPField m_firstNameField;

	private SPField m_additionalContactInfoField;

	private string NameText
	{
		get
		{
			string fieldValueAsText = GetFieldValueAsText(base.LinkTitleField);
			string fieldValueAsText2 = GetFieldValueAsText(FirstNameField);
			if (string.IsNullOrEmpty(fieldValueAsText) && string.IsNullOrEmpty(fieldValueAsText2))
			{
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(fieldValueAsText) && !string.IsNullOrEmpty(fieldValueAsText2))
			{
				string format = SPResource.GetString("MobileContactsSimpleViewNameFormat");
				return string.Format(CultureInfo.InvariantCulture, format, new object[2] { fieldValueAsText, fieldValueAsText2 });
			}
			if (string.IsNullOrEmpty(fieldValueAsText))
			{
				return fieldValueAsText2;
			}
			return fieldValueAsText;
		}
	}

	internal SPField FirstNameField
	{
		get
		{
			if (m_firstNameField == null && View != null)
			{
				string text = "FirstName";
				if (View.ViewFields.Exists(text))
				{
					m_firstNameField = List.Fields.GetFieldByInternalName(text);
				}
			}
			return m_firstNameField;
		}
	}

	internal SPField AdditionalContactInfoField
	{
		get
		{
			if (m_additionalContactInfoField == null && View != null)
			{
				foreach (string viewField in View.ViewFields)
				{
					if (!string.IsNullOrEmpty(viewField) && !viewField.Equals("LinkTitle") && !viewField.Equals("LinkTitleNoMenu") && !viewField.Equals("FirstName"))
					{
						SPField fieldByInternalName = List.Fields.GetFieldByInternalName(viewField);
						if (!SPMobileUtility.IsViewFieldExcluded(fieldByInternalName))
						{
							m_additionalContactInfoField = fieldByInternalName;
							break;
						}
					}
				}
			}
			return m_additionalContactInfoField;
		}
	}

	protected override void CreateChildControlsForListView()
	{
		if (string.IsNullOrEmpty(NameText))
		{
			base.CreateChildControlsForListView();
			return;
		}
		string text = NameText;
		string fieldValueAsText = GetFieldValueAsText(AdditionalContactInfoField);
		if (!string.IsNullOrEmpty(fieldValueAsText))
		{
			string format = SPResource.GetString("MobileContactsSimpleViewItemFormat");
			text = string.Format(CultureInfo.InvariantCulture, format, new object[2] { NameText, fieldValueAsText });
		}
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		SPMobileLink navigationLink = GetNavigationLink(text, dispFormUrl, breakAfter: false);
		TryCreateFieldDirectionPanel(SPMobileUtility.GetTextDirection(List.Direction));
		base.DirectionPanelChildren.Add(navigationLink);
	}
}
