using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DataSourceReplacer : WebControl
{
	private string controlPath;

	public string ControlID
	{
		get
		{
			return controlPath;
		}
		set
		{
			controlPath = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
		IDataSource dataSource = null;
		foreach (Control control in Controls)
		{
			dataSource = control as IDataSource;
			if (dataSource != null)
			{
				break;
			}
		}
		if (dataSource != null && !string.IsNullOrEmpty(controlPath))
		{
			string[] array = controlPath.Split('/');
			BaseDataBoundControl baseDataBoundControl = FindBoundControl(Page.Master, array);
			if (baseDataBoundControl == null)
			{
				baseDataBoundControl = FindBoundControl(Page, array);
			}
			if (baseDataBoundControl == null)
			{
				baseDataBoundControl = WCUtil.FindControl(Page.Controls, array[checked(array.Length - 1)]) as BaseDataBoundControl;
			}
			if (baseDataBoundControl != null)
			{
				baseDataBoundControl.DataSourceID = null;
				baseDataBoundControl.DataSource = dataSource;
			}
		}
	}

	private static BaseDataBoundControl FindBoundControl(Control parent, string[] pathParts)
	{
		Control control = parent;
		for (int i = 0; i < pathParts.Length; i = checked(i + 1))
		{
			if (control == null)
			{
				break;
			}
			control = control.FindControl(pathParts[i]);
		}
		return control as BaseDataBoundControl;
	}
}
