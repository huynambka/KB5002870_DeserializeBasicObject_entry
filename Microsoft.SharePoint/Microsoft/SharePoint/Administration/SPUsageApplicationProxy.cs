using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C06 RID: 3078
	[Guid("de60d7b3-f039-47ee-964a-5567d8acdce4")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageApplicationProxy : SPServiceApplicationProxy
	{
		// Token: 0x0600847C RID: 33916 RVA: 0x003B29D8 File Offset: 0x003B0BD8
		public SPUsageApplicationProxy()
		{
		}

		// Token: 0x0600847D RID: 33917 RVA: 0x003B29E0 File Offset: 0x003B0BE0
		internal SPUsageApplicationProxy(string name, SPUsageServiceProxy serviceProxy, SPUsageApplication serviceApplication)
			: base(name, serviceProxy)
		{
			if (serviceApplication == null)
			{
				throw new ArgumentNullException("serviceApplication");
			}
			this.m_UsageApplication = serviceApplication;
		}

		// Token: 0x17002766 RID: 10086
		// (get) Token: 0x0600847E RID: 33918 RVA: 0x003B2A08 File Offset: 0x003B0C08
		public static SPUsageApplicationProxy Default
		{
			get
			{
				SPUsageApplicationProxy spusageApplicationProxy = null;
				SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in @default.Proxies)
				{
					if (spserviceApplicationProxy.GetType() == typeof(SPUsageApplicationProxy))
					{
						spusageApplicationProxy = spserviceApplicationProxy as SPUsageApplicationProxy;
						break;
					}
				}
				return spusageApplicationProxy;
			}
		}

		// Token: 0x17002767 RID: 10087
		// (get) Token: 0x0600847F RID: 33919 RVA: 0x003B2A78 File Offset: 0x003B0C78
		public string DatabaseConnectionString
		{
			get
			{
				return this.m_UsageApplication.UsageDatabase.DatabaseConnectionString;
			}
		}

		// Token: 0x17002768 RID: 10088
		// (get) Token: 0x06008480 RID: 33920 RVA: 0x003B2A8A File Offset: 0x003B0C8A
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPUsageApplicationProxyType", new object[0]);
			}
		}

		// Token: 0x06008481 RID: 33921 RVA: 0x003B2A9C File Offset: 0x003B0C9C
		public static SPUsageApplicationProxy GetProxy(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				return null;
			}
			SPUsageApplicationProxy spusageApplicationProxy = serviceContext.GetDefaultProxy(typeof(SPUsageApplicationProxy)) as SPUsageApplicationProxy;
			if (spusageApplicationProxy == null)
			{
				return null;
			}
			return spusageApplicationProxy;
		}

		// Token: 0x17002769 RID: 10089
		// (get) Token: 0x06008482 RID: 33922 RVA: 0x003B2AD6 File Offset: 0x003B0CD6
		internal SPUsageApplication UsageApplication
		{
			get
			{
				return this.m_UsageApplication;
			}
		}

		// Token: 0x1700276A RID: 10090
		// (get) Token: 0x06008483 RID: 33923 RVA: 0x003B2ADE File Offset: 0x003B0CDE
		internal SPUsageDataProcessor UsageDataProcessor
		{
			get
			{
				return new SPUsageDataProcessor(this.UsageApplication);
			}
		}

		// Token: 0x06008484 RID: 33924 RVA: 0x003B2AEC File Offset: 0x003B0CEC
		internal static SPUsageApplicationProxy GetProxy(SPUsageApplication application)
		{
			if (application == null)
			{
				return null;
			}
			SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
			if (@default == null)
			{
				return null;
			}
			SPUsageApplicationProxy spusageApplicationProxy = null;
			foreach (SPServiceApplicationProxy spserviceApplicationProxy in @default.Proxies)
			{
				SPUsageApplicationProxy spusageApplicationProxy2 = spserviceApplicationProxy as SPUsageApplicationProxy;
				if (!(spusageApplicationProxy2 == null) && spusageApplicationProxy2.UsageApplication == application)
				{
					spusageApplicationProxy = spusageApplicationProxy2;
					break;
				}
			}
			return spusageApplicationProxy;
		}

		// Token: 0x04004A70 RID: 19056
		[Persisted]
		private SPUsageApplication m_UsageApplication;
	}
}
