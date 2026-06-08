using System;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A1B RID: 2587
	internal class SPWorkflowResourceTrackingSettings : SPResourceTrackingSettingsWithCache
	{
		// Token: 0x06006C51 RID: 27729 RVA: 0x0032E95E File Offset: 0x0032CB5E
		internal SPWorkflowResourceTrackingSettings(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C52 RID: 27730 RVA: 0x0032E967 File Offset: 0x0032CB67
		public SPWorkflowResourceTrackingSettings()
		{
		}

		// Token: 0x06006C53 RID: 27731 RVA: 0x0032E970 File Offset: 0x0032CB70
		internal override SPResourceTrackingSettings SettingsFromContext(HttpContext context)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			if (contextWebApplication != null)
			{
				return contextWebApplication.WorkflowResourceTrackingSettings;
			}
			return null;
		}

		// Token: 0x17001EB4 RID: 7860
		// (get) Token: 0x06006C54 RID: 27732 RVA: 0x0032E995 File Offset: 0x0032CB95
		internal override SPResourceTallyType ResourceTallyType
		{
			get
			{
				return SPResourceTallyType.Workflow;
			}
		}
	}
}
