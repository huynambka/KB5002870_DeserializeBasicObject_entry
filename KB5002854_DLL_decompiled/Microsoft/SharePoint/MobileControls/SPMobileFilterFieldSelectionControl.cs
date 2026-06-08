using System;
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
public sealed class SPMobileFilterFieldSelectionControl : SPMobileItemFieldIterator
{
	private SelectionList m_viewFieldSelectionList;

	internal SelectionList ViewFieldSelectionList
	{
		get
		{
			if (m_viewFieldSelectionList == null)
			{
				m_viewFieldSelectionList = new SelectionList
				{
					BreakAfter = BreakAfter
				};
			}
			return m_viewFieldSelectionList;
		}
	}

	internal string SelectedViewFieldName
	{
		get
		{
			MobileListItem selection = ViewFieldSelectionList.Selection;
			if (selection == null)
			{
				return string.Empty;
			}
			return selection.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
		foreach (string viewField in View.ViewFields)
		{
			SPField fieldByInternalName = List.Fields.GetFieldByInternalName(viewField, bThrowException: false);
			SPMobileBaseFieldControl sPMobileBaseFieldControl = fieldByInternalName?.FieldRenderingMobileControl;
			if (sPMobileBaseFieldControl == null)
			{
				continue;
			}
			sPMobileBaseFieldControl.Field = fieldByInternalName;
			if (sPMobileBaseFieldControl.IsViewFilterField)
			{
				MobileListItem mobileListItem = new MobileListItem();
				mobileListItem.Text = fieldByInternalName.Title;
				mobileListItem.Value = viewField;
				MobileListItem mobileListItem2 = mobileListItem;
				if (!base.MobilePage.IsPostBack)
				{
					mobileListItem2.Selected = viewField.Equals(filterFieldQueryString);
				}
				ViewFieldSelectionList.Items.Add(mobileListItem2);
			}
		}
		Controls.Add(ViewFieldSelectionList);
	}
}
