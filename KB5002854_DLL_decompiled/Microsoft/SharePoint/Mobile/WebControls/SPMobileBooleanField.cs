using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileBooleanField : SPMobileBaseChoiceField
{
	public override object Value
	{
		get
		{
			if (SelectionListControl.Items.Count > 0)
			{
				return SelectionListControl.Items[0].Selected;
			}
			return false;
		}
	}

	internal override bool IsViewFilterField => true;

	protected override Control CreateControlForNew()
	{
		Control result = null;
		if (Field != null)
		{
			ListItem listItem = new ListItem();
			if (!Page.IsPostBack)
			{
				listItem.Selected = Convert.ToBoolean(ItemFieldValue, CultureInfo.InvariantCulture);
			}
			base.SelectType = ListSelectType.CheckBox;
			SelectionListControl.Items.Add(listItem);
			result = SelectionListControl;
		}
		return result;
	}
}
