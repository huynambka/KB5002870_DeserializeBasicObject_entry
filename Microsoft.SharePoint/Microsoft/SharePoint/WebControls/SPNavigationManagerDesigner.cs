using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023AA RID: 9130
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class SPNavigationManagerDesigner : PanelContainerDesigner
	{
		// Token: 0x06016653 RID: 91731 RVA: 0x00893ECC File Offset: 0x008920CC
		protected override void AddDesignTimeCssAttributes(IDictionary styleAttributes)
		{
			SPNavigationManager spnavigationManager = base.Component as SPNavigationManager;
			if (spnavigationManager != null && spnavigationManager.CalculateVisible())
			{
				base.AddDesignTimeCssAttributes(styleAttributes);
				return;
			}
			styleAttributes["display"] = "none";
		}

		// Token: 0x06016654 RID: 91732 RVA: 0x00893F08 File Offset: 0x00892108
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			SPNavigationManager spnavigationManager = base.Component as SPNavigationManager;
			if (spnavigationManager != null && spnavigationManager.CalculateVisible())
			{
				return base.GetDesignTimeHtml(regions);
			}
			return "<div display=\"none\"></div>";
		}
	}
}
