using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C3A RID: 3130
	[Guid("5dadf271-9344-4d23-9a6a-1e909ff6339a")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageServiceInstance : SPServiceInstance
	{
		// Token: 0x06008689 RID: 34441 RVA: 0x003BE85C File Offset: 0x003BCA5C
		public SPUsageServiceInstance()
		{
		}

		// Token: 0x0600868A RID: 34442 RVA: 0x003BE864 File Offset: 0x003BCA64
		public SPUsageServiceInstance(SPServer server, SPUsageService service)
			: this(SPConstants.DefaultLocalObjectName, server, service)
		{
		}

		// Token: 0x0600868B RID: 34443 RVA: 0x003BE873 File Offset: 0x003BCA73
		internal SPUsageServiceInstance(string name, SPServer server, SPUsageService service)
			: base(name, server, service)
		{
		}

		// Token: 0x17002800 RID: 10240
		// (get) Token: 0x0600868C RID: 34444 RVA: 0x003BE87E File Offset: 0x003BCA7E
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPUsageServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x0600868D RID: 34445 RVA: 0x003BE890 File Offset: 0x003BCA90
		public override void Provision()
		{
			ULS.SendTraceTag(943023718U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Begin usage service instance provisioning.");
			SPUsageService spusageService = base.Service as SPUsageService;
			if (spusageService != null && spusageService.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(943023719U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ensure usage service is provisioned.");
				spusageService.Provision();
				spusageService.Update();
			}
			base.Provision();
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				local.Provision();
			}
			ULS.SendTraceTag(943023720U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Ended usage service instance provisioning.");
		}

		// Token: 0x0600868E RID: 34446 RVA: 0x003BE923 File Offset: 0x003BCB23
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.DistributedCache == serverRole || SPServerRole.Search == serverRole || SPServerRole.Custom == serverRole;
		}

		// Token: 0x17002801 RID: 10241
		// (get) Token: 0x0600868F RID: 34447 RVA: 0x003BE93F File Offset: 0x003BCB3F
		internal SPUsageLogImporter UsageLogImporter
		{
			get
			{
				if (this.m_UsageLogImporter == null)
				{
					this.m_UsageLogImporter = new SPUsageLogImporter();
				}
				return this.m_UsageLogImporter;
			}
		}

		// Token: 0x06008690 RID: 34448 RVA: 0x003BE95C File Offset: 0x003BCB5C
		internal static SPUsageServiceInstance GetServiceInstance()
		{
			SPServer local = SPServer.Local;
			if (null == local)
			{
				return null;
			}
			return local.ServiceInstances.GetValue<SPUsageServiceInstance>();
		}

		// Token: 0x06008691 RID: 34449 RVA: 0x003BE985 File Offset: 0x003BCB85
		internal static SPUsageServiceInstance GetServiceInstance(SPServer server)
		{
			if (null == server)
			{
				return null;
			}
			return server.ServiceInstances.GetValue<SPUsageServiceInstance>();
		}

		// Token: 0x06008692 RID: 34450 RVA: 0x003BE9A0 File Offset: 0x003BCBA0
		internal bool TryGetPropertyValue<T>(string name, out T value)
		{
			return this.TryGetPropertyValue<T>(name, out value, default(T));
		}

		// Token: 0x06008693 RID: 34451 RVA: 0x003BE9BE File Offset: 0x003BCBBE
		internal bool TryGetPropertyValue<T>(string name, out T value, T defaultValue)
		{
			if (!base.Properties.ContainsKey(name))
			{
				value = defaultValue;
				return false;
			}
			value = (T)((object)base.Properties[name]);
			return true;
		}

		// Token: 0x04004BAC RID: 19372
		private SPUsageLogImporter m_UsageLogImporter;
	}
}
