using System;
using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023A7 RID: 9127
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPTreeViewDesigner : TreeViewDesigner
	{
		// Token: 0x06016638 RID: 91704 RVA: 0x00893798 File Offset: 0x00891998
		protected override void DataBind(BaseDataBoundControl dataBoundControl)
		{
			try
			{
				SPTreeView sptreeView = dataBoundControl as SPTreeView;
				if (sptreeView != null)
				{
					sptreeView.AddInternalDataBinding();
					dataBoundControl.DataBind();
				}
			}
			catch
			{
				base.DataBind(dataBoundControl);
			}
		}
	}
}
