using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchAdminNavSubListCategoryItemTemplate : ITemplate
{
	private string category;

	private Guid searchApplicationId;

	private bool isReadOnlyMode;

	public SearchAdminNavSubListCategoryItemTemplate(string category, Guid searchApplicationId, bool isReadOnlyMode)
	{
		this.category = category;
		this.searchApplicationId = searchApplicationId;
		this.isReadOnlyMode = isReadOnlyMode;
	}

	public void InstantiateIn(Control container)
	{
		LiteralControl literalControl = new LiteralControl();
		literalControl.DataBinding += OnDataBinding;
		container.Controls.Add(literalControl);
	}

	private void OnDataBinding(object sender, EventArgs e)
	{
		LiteralControl literalControl = sender as LiteralControl;
		RepeaterItem repeaterItem = literalControl.BindingContainer as RepeaterItem;
		literalControl.Text = PublicUtilities.GetMarkup(repeaterItem.DataItem, category, searchApplicationId, isReadOnlyMode);
	}
}
