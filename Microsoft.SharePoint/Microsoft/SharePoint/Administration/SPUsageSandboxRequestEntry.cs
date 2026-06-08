using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C32 RID: 3122
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPUsageSandboxRequestEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06008606 RID: 34310 RVA: 0x003BA960 File Offset: 0x003B8B60
		public SPUsageSandboxRequestEntry()
		{
		}

		// Token: 0x06008607 RID: 34311 RVA: 0x003BA968 File Offset: 0x003B8B68
		public SPUsageSandboxRequestEntry(object[] value)
			: base(value)
		{
			this.m_siteId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SiteId"].Position];
			this.m_solutionId = (Guid)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SolutionId"].Position];
			this.m_solutionHash = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SolutionHash"].Position];
			this.m_durationInMs = (long)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["DurationInMs"].Position];
			this.m_wasRequestRetried = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["WasRequestRetried"].Position];
			this.m_sandboxedRequestServer = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SandboxRequestServer"].Position];
			this.m_sandboxWrapperType = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SandboxWrapperType"].Position];
			this.m_didRequestSucceed = (bool)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["DidRequestSucceed"].Position];
			this.m_siteFullUrl = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["SiteFullUrl"].Position];
			this.m_serverRelativeRequestUrl = (string)value[SPUsageEntry.CommonColumnCount + SPUsageSandboxRequestProvider.TableDefinition["ServerRelativeRequestUrl"].Position];
		}

		// Token: 0x06008608 RID: 34312 RVA: 0x003BAB04 File Offset: 0x003B8D04
		public SPUsageSandboxRequestEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.m_siteId);
			info.TryGetValue<Guid>("SolutionId", out this.m_solutionId);
			info.TryGetValue<string>("SolutionHash", out this.m_solutionHash);
			info.TryGetValue<long>("DurationInMs", out this.m_durationInMs);
			info.TryGetValue<bool>("WasRequestRetried", out this.m_wasRequestRetried);
			info.TryGetValue<string>("SandboxRequestServer", out this.m_sandboxedRequestServer);
			info.TryGetValue<string>("SandboxWrapperType", out this.m_sandboxWrapperType);
			info.TryGetValue<bool>("DidRequestSucceed", out this.m_didRequestSucceed);
			info.TryGetValue<string>("SiteFullUrl", out this.m_siteFullUrl);
			info.TryGetValue<string>("ServerRelativeRequestUrl", out this.m_serverRelativeRequestUrl);
		}

		// Token: 0x170027D8 RID: 10200
		// (get) Token: 0x06008609 RID: 34313 RVA: 0x003BABCC File Offset: 0x003B8DCC
		public override Type ParentType
		{
			get
			{
				return typeof(SPUsageSandboxRequestProvider);
			}
		}

		// Token: 0x170027D9 RID: 10201
		// (get) Token: 0x0600860A RID: 34314 RVA: 0x003BABD8 File Offset: 0x003B8DD8
		// (set) Token: 0x0600860B RID: 34315 RVA: 0x003BABE0 File Offset: 0x003B8DE0
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x170027DA RID: 10202
		// (get) Token: 0x0600860C RID: 34316 RVA: 0x003BABE9 File Offset: 0x003B8DE9
		// (set) Token: 0x0600860D RID: 34317 RVA: 0x003BABF1 File Offset: 0x003B8DF1
		public Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
			set
			{
				this.m_solutionId = value;
			}
		}

		// Token: 0x170027DB RID: 10203
		// (get) Token: 0x0600860E RID: 34318 RVA: 0x003BABFA File Offset: 0x003B8DFA
		// (set) Token: 0x0600860F RID: 34319 RVA: 0x003BAC02 File Offset: 0x003B8E02
		public string SolutionHash
		{
			get
			{
				return this.m_solutionHash;
			}
			set
			{
				this.m_solutionHash = value;
			}
		}

		// Token: 0x170027DC RID: 10204
		// (get) Token: 0x06008610 RID: 34320 RVA: 0x003BAC0B File Offset: 0x003B8E0B
		// (set) Token: 0x06008611 RID: 34321 RVA: 0x003BAC13 File Offset: 0x003B8E13
		public long DurationInMs
		{
			get
			{
				return this.m_durationInMs;
			}
			set
			{
				this.m_durationInMs = value;
			}
		}

		// Token: 0x170027DD RID: 10205
		// (get) Token: 0x06008612 RID: 34322 RVA: 0x003BAC1C File Offset: 0x003B8E1C
		// (set) Token: 0x06008613 RID: 34323 RVA: 0x003BAC24 File Offset: 0x003B8E24
		public bool WasRequestRetried
		{
			get
			{
				return this.m_wasRequestRetried;
			}
			set
			{
				this.m_wasRequestRetried = value;
			}
		}

		// Token: 0x170027DE RID: 10206
		// (get) Token: 0x06008614 RID: 34324 RVA: 0x003BAC2D File Offset: 0x003B8E2D
		// (set) Token: 0x06008615 RID: 34325 RVA: 0x003BAC35 File Offset: 0x003B8E35
		public string SandboxedRequestServer
		{
			get
			{
				return this.m_sandboxedRequestServer;
			}
			set
			{
				this.m_sandboxedRequestServer = value;
			}
		}

		// Token: 0x170027DF RID: 10207
		// (get) Token: 0x06008616 RID: 34326 RVA: 0x003BAC3E File Offset: 0x003B8E3E
		// (set) Token: 0x06008617 RID: 34327 RVA: 0x003BAC46 File Offset: 0x003B8E46
		public string SandboxWrapperType
		{
			get
			{
				return this.m_sandboxWrapperType;
			}
			set
			{
				this.m_sandboxWrapperType = value;
			}
		}

		// Token: 0x170027E0 RID: 10208
		// (get) Token: 0x06008618 RID: 34328 RVA: 0x003BAC4F File Offset: 0x003B8E4F
		// (set) Token: 0x06008619 RID: 34329 RVA: 0x003BAC57 File Offset: 0x003B8E57
		public bool DidRequestSucceed
		{
			get
			{
				return this.m_didRequestSucceed;
			}
			set
			{
				this.m_didRequestSucceed = value;
			}
		}

		// Token: 0x170027E1 RID: 10209
		// (get) Token: 0x0600861A RID: 34330 RVA: 0x003BAC60 File Offset: 0x003B8E60
		// (set) Token: 0x0600861B RID: 34331 RVA: 0x003BAC68 File Offset: 0x003B8E68
		public string SiteFullUrl
		{
			get
			{
				return this.m_siteFullUrl;
			}
			set
			{
				this.m_siteFullUrl = value;
			}
		}

		// Token: 0x170027E2 RID: 10210
		// (get) Token: 0x0600861C RID: 34332 RVA: 0x003BAC71 File Offset: 0x003B8E71
		// (set) Token: 0x0600861D RID: 34333 RVA: 0x003BAC79 File Offset: 0x003B8E79
		public string ServerRelativeRequestUrl
		{
			get
			{
				return this.m_serverRelativeRequestUrl;
			}
			set
			{
				this.m_serverRelativeRequestUrl = value;
			}
		}

		// Token: 0x0600861E RID: 34334 RVA: 0x003BAC84 File Offset: 0x003B8E84
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_siteId);
			info.AddValue("SolutionId", this.m_solutionId);
			info.AddValue("SolutionHash", this.m_solutionHash);
			info.AddValue("DurationInMs", this.m_durationInMs);
			info.AddValue("WasRequestRetried", this.m_wasRequestRetried);
			info.AddValue("SandboxRequestServer", this.m_sandboxedRequestServer);
			info.AddValue("SandboxWrapperType", this.m_sandboxWrapperType);
			info.AddValue("DidRequestSucceed", this.m_didRequestSucceed);
			info.AddValue("SiteFullUrl", this.m_siteFullUrl);
			info.AddValue("ServerRelativeRequestUrl", this.m_serverRelativeRequestUrl);
		}

		// Token: 0x04004B6A RID: 19306
		private Guid m_siteId;

		// Token: 0x04004B6B RID: 19307
		private Guid m_solutionId;

		// Token: 0x04004B6C RID: 19308
		private string m_solutionHash;

		// Token: 0x04004B6D RID: 19309
		private long m_durationInMs;

		// Token: 0x04004B6E RID: 19310
		private bool m_wasRequestRetried;

		// Token: 0x04004B6F RID: 19311
		private string m_sandboxedRequestServer;

		// Token: 0x04004B70 RID: 19312
		private string m_sandboxWrapperType;

		// Token: 0x04004B71 RID: 19313
		private bool m_didRequestSucceed;

		// Token: 0x04004B72 RID: 19314
		private string m_siteFullUrl;

		// Token: 0x04004B73 RID: 19315
		private string m_serverRelativeRequestUrl;
	}
}
