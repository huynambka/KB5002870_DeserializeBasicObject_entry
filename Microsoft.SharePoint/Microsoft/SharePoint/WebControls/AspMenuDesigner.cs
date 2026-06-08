using System;
using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226D RID: 8813
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class AspMenuDesigner : MenuDesigner
	{
		// Token: 0x060159BD RID: 88509 RVA: 0x0084B170 File Offset: 0x00849370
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

		// Token: 0x060159BE RID: 88510 RVA: 0x0084B1A0 File Offset: 0x008493A0
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml()
		{
			AspMenu aspMenu = (AspMenu)base.ViewControl;
			int maximumDynamicDisplayLevels = aspMenu.MaximumDynamicDisplayLevels;
			string text = string.Empty;
			try
			{
				if (!aspMenu.UseSimpleRendering)
				{
					aspMenu.MaximumDynamicDisplayLevels = 0;
				}
				text = base.GetDesignTimeHtml();
			}
			catch (Exception ex)
			{
				text = this.GetErrorDesignTimeHtml(ex);
			}
			finally
			{
				aspMenu.MaximumDynamicDisplayLevels = maximumDynamicDisplayLevels;
			}
			return text;
		}
	}
}
