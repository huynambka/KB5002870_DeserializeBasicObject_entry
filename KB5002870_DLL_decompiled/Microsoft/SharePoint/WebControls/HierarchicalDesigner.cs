using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class HierarchicalDesigner : HierarchicalDataBoundControlDesigner
{
	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void DataBind(BaseDataBoundControl dataBoundControl)
	{
		try
		{
			dataBoundControl.DataBind();
		}
		catch
		{
			base.DataBind(dataBoundControl);
		}
	}
}
