using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200074D RID: 1869
	[Guid("8F1B4476-05D7-406d-9F65-8F4087788567")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPAntivirusJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x060048D9 RID: 18649 RVA: 0x0023B04B File Offset: 0x0023924B
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("AntivirusJobTitle", new object[0]);
			}
		}

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x060048DA RID: 18650 RVA: 0x0023B05D File Offset: 0x0023925D
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPAntivirusJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060048DB RID: 18651 RVA: 0x0023B06F File Offset: 0x0023926F
		public SPAntivirusJobDefinition()
		{
		}

		// Token: 0x060048DC RID: 18652 RVA: 0x0023B077 File Offset: 0x00239277
		public SPAntivirusJobDefinition(string name, SPTimerService timerService)
			: base(name, timerService, null, SPJobLockType.None)
		{
		}

		// Token: 0x060048DD RID: 18653 RVA: 0x0023B084 File Offset: 0x00239284
		public override void Execute(Guid targetInstanceId)
		{
			string text = null;
			SPAdministrationOperation spadministrationOperation = null;
			string text2 = null;
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				text2 = contentService.AntivirusSettings.AutomaticUpdateSchedule;
			}
			bool flag = false;
			if (string.IsNullOrEmpty(text2))
			{
				try
				{
					spadministrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					text = spadministrationOperation.DoGetAndClearAntivirusUpdate();
				}
				catch
				{
				}
				if (spadministrationOperation != null && text != null && text != "0")
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			if (flag && contentService != null)
			{
				contentService.AntivirusSettings.SetVendorId();
				contentService.AntivirusSettings.IncrementVendorUpdateCount();
				contentService.Update();
			}
		}
	}
}
