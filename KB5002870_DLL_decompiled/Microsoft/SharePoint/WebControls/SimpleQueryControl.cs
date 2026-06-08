using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SimpleQueryControl : PickerQueryControlBase
{
	private const string strSearchColumnNames = "SEARCHCOLUMNNAMES";

	public ArrayList SearchColumnNames
	{
		get
		{
			ArrayList arrayList = (ArrayList)ViewState["SEARCHCOLUMNNAMES"];
			if (arrayList == null)
			{
				ViewState["SEARCHCOLUMNNAMES"] = new ArrayList();
			}
			return (ArrayList)ViewState["SEARCHCOLUMNNAMES"];
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureColumnList();
	}

	protected void EnsureColumnList()
	{
		base.ColumnList.Items.Clear();
		foreach (string searchColumnName in SearchColumnNames)
		{
			base.ColumnList.Items.Add(new ListItem(searchColumnName));
		}
	}
}
