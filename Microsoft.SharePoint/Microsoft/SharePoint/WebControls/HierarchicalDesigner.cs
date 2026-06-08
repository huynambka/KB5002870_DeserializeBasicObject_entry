using System;
using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002245 RID: 8773
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class HierarchicalDesigner : HierarchicalDataBoundControlDesigner
	{
		// Token: 0x06015816 RID: 88086 RVA: 0x00842DA4 File Offset: 0x00840FA4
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
}
