using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerResultControlBase : UserControl, INamingContainer
{
	private const string strPageSize = "PAGESIZE";

	private PickerDialog DialogControl;

	public PickerDialog PickerDialog
	{
		get
		{
			return DialogControl;
		}
		set
		{
			DialogControl = value;
		}
	}

	public int PageSize
	{
		get
		{
			if (ViewState["PAGESIZE"] == null)
			{
				return 200;
			}
			return (int)ViewState["PAGESIZE"];
		}
		set
		{
			ViewState["PAGESIZE"] = value;
		}
	}

	public int CurrentPageIndex
	{
		get
		{
			return Convert.ToInt32((string)ViewState["CurrentPage"], CultureInfo.InvariantCulture);
		}
		set
		{
			ViewState["CurrentPage"] = value.ToString(CultureInfo.InvariantCulture);
			if (CurrentPageIndex < 1)
			{
				ViewState["CurrentPage"] = 1;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CurrentPageIndex = 1;
	}

	protected virtual void RenderRowColumn(DataRow row, int iColumn, Control parent)
	{
	}

	public virtual string GenerateResults()
	{
		return string.Empty;
	}
}
