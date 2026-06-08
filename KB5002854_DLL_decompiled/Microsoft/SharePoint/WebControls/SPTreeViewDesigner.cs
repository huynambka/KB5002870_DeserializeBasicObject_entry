using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SPTreeViewDesigner : TreeViewDesigner
{
	protected override void DataBind(BaseDataBoundControl dataBoundControl)
	{
		try
		{
			if (dataBoundControl is SPTreeView sPTreeView)
			{
				sPTreeView.AddInternalDataBinding();
				dataBoundControl.DataBind();
			}
		}
		catch
		{
			base.DataBind(dataBoundControl);
		}
	}
}
