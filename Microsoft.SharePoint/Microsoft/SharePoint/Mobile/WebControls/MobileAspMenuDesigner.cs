using System;
using System.Security.Permissions;
using System.Web.UI.Design.WebControls;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200258B RID: 9611
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class MobileAspMenuDesigner : MenuDesigner
	{
		// Token: 0x06017860 RID: 96352 RVA: 0x008F62C4 File Offset: 0x008F44C4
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
				throw;
			}
		}

		// Token: 0x06017861 RID: 96353 RVA: 0x008F62F4 File Offset: 0x008F44F4
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml()
		{
			MobileAspMenu mobileAspMenu = (MobileAspMenu)base.ViewControl;
			int maximumDynamicDisplayLevels = mobileAspMenu.MaximumDynamicDisplayLevels;
			string text = string.Empty;
			try
			{
				text = base.GetDesignTimeHtml();
			}
			catch (Exception ex)
			{
				text = this.GetErrorDesignTimeHtml(ex);
				throw;
			}
			finally
			{
				mobileAspMenu.MaximumDynamicDisplayLevels = maximumDynamicDisplayLevels;
			}
			return text;
		}
	}
}
