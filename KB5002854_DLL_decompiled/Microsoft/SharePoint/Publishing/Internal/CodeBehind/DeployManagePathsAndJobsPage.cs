using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.Administration;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DeployManagePathsAndJobsPage : ContentDeploymentPageBase
{
	private static class ToolBarPositions
	{
		internal const int NewPath = 1;

		internal const int NewJob = 3;
	}

	public const string Url = "/_admin/Deployment.aspx";

	private bool pathsExist;

	private ToolBar actionsToolbar;

	private DeployGridView deployGridView;

	private DeployPathJobDataSource pathJobDataSource;

	protected ToolBar ActionsToolbar
	{
		get
		{
			return actionsToolbar;
		}
		set
		{
			actionsToolbar = value;
		}
	}

	protected DeployGridView DeployGridView
	{
		get
		{
			return deployGridView;
		}
		set
		{
			deployGridView = value;
		}
	}

	protected DeployPathJobDataSource PathJobDataSource
	{
		get
		{
			return pathJobDataSource;
		}
		set
		{
			pathJobDataSource = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ULS.SendTraceTag(828859250u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "DeployManagePathsAndJobsPage.OnInit", null);
		((Control)(object)deployGridView).DataBinding += deployGridView_DataBinding;
		((BaseDataBoundControl)(object)deployGridView).DataBound += deployGridView_DataBound;
		deployGridView.PathBound += deployGridView_PathBound;
	}

	protected static string ConvertDateTimeToLocalTimeZone(object o)
	{
		string result = string.Empty;
		try
		{
			if (o != null)
			{
				DateTime dt = (DateTime)o;
				result = DeployUtilities.UTCDateTimeToLocalTimeZone(dt);
			}
		}
		catch (InvalidCastException)
		{
		}
		return result;
	}

	private void deployGridView_DataBinding(object sender, EventArgs e)
	{
		pathsExist = false;
	}

	private void deployGridView_DataBound(object sender, EventArgs e)
	{
		foreach (Control control3 in ((Control)(object)actionsToolbar.Buttons).Controls[3].Controls[0].Controls)
		{
			if (control3 is HtmlAnchor htmlAnchor)
			{
				htmlAnchor.Disabled = !pathsExist;
				if (htmlAnchor.Disabled)
				{
					htmlAnchor.HRef = null;
				}
			}
		}
		foreach (Control control4 in ((Control)(object)actionsToolbar.Buttons).Controls[3].Controls[1].Controls)
		{
			if (control4 is HtmlAnchor htmlAnchor2)
			{
				htmlAnchor2.Disabled = !pathsExist;
				if (htmlAnchor2.Disabled)
				{
					htmlAnchor2.HRef = null;
				}
			}
		}
	}

	private void deployGridView_PathBound(object sender, EventArgs e)
	{
		pathsExist = true;
	}
}
