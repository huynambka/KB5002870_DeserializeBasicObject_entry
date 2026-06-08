using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B9B RID: 7067
	[Guid("E376988D-6E2F-45a3-93E0-269721DD69F3")]
	internal sealed class SPWebApplicationMigrateUsersJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x0601194A RID: 72010 RVA: 0x006D1E02 File Offset: 0x006D0002
		public SPWebApplicationMigrateUsersJobDefinition()
		{
		}

		// Token: 0x0601194B RID: 72011 RVA: 0x006D1E0C File Offset: 0x006D000C
		public SPWebApplicationMigrateUsersJobDefinition(SPWebApplication webApplication, bool convertToClaims)
			: base("WebApplicationMigrateUsers-" + webApplication.Id.ToString(), webApplication.Farm.TimerService)
		{
			this.m_WebApplicationId = webApplication.Id;
			this.m_ConvertToClaims = convertToClaims;
		}

		// Token: 0x17005604 RID: 22020
		// (get) Token: 0x0601194C RID: 72012 RVA: 0x006D1E5C File Offset: 0x006D005C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebApplicationMigrateUserEventJobTitle", new object[] { this.m_WebApplicationId });
			}
		}

		// Token: 0x0601194D RID: 72013 RVA: 0x006D1E89 File Offset: 0x006D0089
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x0601194E RID: 72014 RVA: 0x006D1EB4 File Offset: 0x006D00B4
		public override void Update()
		{
			base.Update();
		}

		// Token: 0x0601194F RID: 72015 RVA: 0x006D1EBC File Offset: 0x006D00BC
		public override void Execute(SPJobState jobState)
		{
			ULS.SendTraceTag(1668231546U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplicationMigrateUsersJob converting WebApplication ID='{0}' {1} claims authentication.", new object[]
			{
				this.m_WebApplicationId,
				this.m_ConvertToClaims ? "to" : "from"
			});
			SPWebApplication spwebApplication = null;
			try
			{
				SPWebApplicationCollection webApplications = SPFarm.Local.Services.GetValue<SPWebService>(string.Empty).WebApplications;
				spwebApplication = webApplications[this.m_WebApplicationId];
				if (spwebApplication == null)
				{
					throw new ArgumentException("webApplicationId");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668231728U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPWebApplicationMigrateUsersJob could not find WebApplication with ID='{0}': {1}.", new object[] { this.m_WebApplicationId, ex });
				throw;
			}
			try
			{
				string name = WindowsIdentity.GetCurrent().Name;
				NTAccount ntaccount = new NTAccount(name);
				spwebApplication.MigrateUsersToClaims(ntaccount, true);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1668231729U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPWebApplicationMigrateUsersJob encountered an error while processing WebApplication with ID='{0}': {1}.", new object[] { this.m_WebApplicationId, ex2 });
				throw;
			}
			ULS.SendTraceTag(1668231730U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPWebApplicationMigrateUsersJob completed for WebApplication ID='{0}'.", new object[] { this.m_WebApplicationId });
		}

		// Token: 0x0400B8DD RID: 47325
		[Persisted]
		private Guid m_WebApplicationId;

		// Token: 0x0400B8DE RID: 47326
		[Persisted]
		private bool m_ConvertToClaims;
	}
}
