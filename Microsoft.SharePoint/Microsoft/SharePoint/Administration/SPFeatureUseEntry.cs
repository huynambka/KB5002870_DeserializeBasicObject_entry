using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC1 RID: 3009
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFeatureUseEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007F6E RID: 32622 RVA: 0x0039E702 File Offset: 0x0039C902
		internal SPFeatureUseEntry()
		{
		}

		// Token: 0x06007F6F RID: 32623 RVA: 0x0039E70A File Offset: 0x0039C90A
		internal SPFeatureUseEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("Feature", out this.featureName);
			info.TryGetValue<string>("UserAgent", out this.userAgent);
		}

		// Token: 0x06007F70 RID: 32624 RVA: 0x0039E738 File Offset: 0x0039C938
		public SPFeatureUseEntry(object[] value)
			: base(value)
		{
			int num = 0;
			this.featureName = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.userAgent = (string)value[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x17002532 RID: 9522
		// (get) Token: 0x06007F71 RID: 32625 RVA: 0x0039E77E File Offset: 0x0039C97E
		public override Type ParentType
		{
			get
			{
				return typeof(SPFeatureUseProvider);
			}
		}

		// Token: 0x17002533 RID: 9523
		// (get) Token: 0x06007F72 RID: 32626 RVA: 0x0039E78A File Offset: 0x0039C98A
		// (set) Token: 0x06007F73 RID: 32627 RVA: 0x0039E794 File Offset: 0x0039C994
		public string FeatureName
		{
			get
			{
				return this.featureName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(4474305U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name is null.");
					throw new ArgumentNullException("value");
				}
				if (!SPFeatureUseEntry.FeatureHasApprovedHighLevelFeature(value))
				{
					ULS.SendTraceTag(4474306U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name has the unapproved high-level feature '{0}'.", new object[] { value });
					throw new ArgumentOutOfRangeException("value");
				}
				if (!SPFeatureUseEntry.FeatureHasApprovedVerb(value))
				{
					ULS.SendTraceTag(4474307U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name has the unapproved verb '{0}'.", new object[] { value });
					throw new ArgumentOutOfRangeException("value");
				}
				this.featureName = value;
			}
		}

		// Token: 0x17002534 RID: 9524
		// (get) Token: 0x06007F74 RID: 32628 RVA: 0x0039E836 File Offset: 0x0039CA36
		// (set) Token: 0x06007F75 RID: 32629 RVA: 0x0039E83E File Offset: 0x0039CA3E
		public string UserAgent
		{
			get
			{
				return this.userAgent;
			}
			set
			{
				this.userAgent = value;
			}
		}

		// Token: 0x06007F76 RID: 32630 RVA: 0x0039E847 File Offset: 0x0039CA47
		private static bool FeatureHasApprovedVerb(string featureName)
		{
			if (featureName == null)
			{
				throw new ArgumentNullException("featureName");
			}
			return SPFeatureUseEntry.EndsWithOrdinal(featureName, SPFeatureUseEntry.approvedVerbs);
		}

		// Token: 0x06007F77 RID: 32631 RVA: 0x0039E862 File Offset: 0x0039CA62
		private static bool FeatureHasApprovedHighLevelFeature(string featureName)
		{
			if (featureName == null)
			{
				throw new ArgumentNullException("featureName");
			}
			return SPFeatureUseEntry.StartsWithOrdinal(featureName, SPFeatureUseEntry.approvedHighLevelFeatures);
		}

		// Token: 0x06007F78 RID: 32632 RVA: 0x0039E880 File Offset: 0x0039CA80
		private static bool StartsWithOrdinal(string target, params string[] searches)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (searches == null)
			{
				throw new ArgumentNullException("searches");
			}
			if (searches.Length == 0)
			{
				throw new ArgumentException("searches must be nonempty.");
			}
			int num = 0;
			bool flag;
			do
			{
				flag = target.StartsWith(searches[num], StringComparison.Ordinal);
				num++;
			}
			while (!flag && num < searches.Length);
			return flag;
		}

		// Token: 0x06007F79 RID: 32633 RVA: 0x0039E8D8 File Offset: 0x0039CAD8
		private static bool EndsWithOrdinal(string target, params string[] searches)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			if (searches == null)
			{
				throw new ArgumentNullException("searches");
			}
			if (searches.Length == 0)
			{
				throw new ArgumentException("searches must be nonempty.");
			}
			int num = 0;
			bool flag;
			do
			{
				flag = target.EndsWith(searches[num], StringComparison.Ordinal);
				num++;
			}
			while (!flag && num < searches.Length);
			return flag;
		}

		// Token: 0x06007F7A RID: 32634 RVA: 0x0039E92E File Offset: 0x0039CB2E
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("Feature", this.featureName);
			info.AddValue("UserAgent", this.userAgent);
		}

		// Token: 0x040047FE RID: 18430
		private static readonly string[] approvedHighLevelFeatures = new string[]
		{
			"Administration.Monitoring.", "Administration.Server.", "Administration.Tenant.", "Administration.Upgrade.", "Apps.Catalog.", "Apps.Custom.", "Apps.Marketplace.", "Business Intelligence.Excel Services.", "Business Solutions.Access Services.", "Business Solutions.Business Connectivity (BCS).",
			"Business Solutions.Form-based Application.", "Business Solutions.PowerPoint Services.", "Business Solutions.Project Services.", "Business Solutions.Visio Services.", "Business Solutions.Workflows.", "Collaboration.People.", "Collaboration.Sharing.", "Collaboration.Sites.", "Collaboration.Social.", "Collaboration.Work management.",
			"Content Management.Analytics.", "Content Management.Audit.", "Content Management.Compliance.", "Content Management.Content.", "Content Management.EDiscovery.", "Content Management.Record Management.", "Search.Enterprise.", "Search.Standard.", "Service.Authentication.", "Service.Authorization.",
			"Service.Availability.", "Service.Health.", "Service.Hosting.", "Service.Monitoring.", "Service.Server.", "Service.Upgrade."
		};

		// Token: 0x040047FF RID: 18431
		private static readonly string[] approvedVerbs = new string[]
		{
			".Add", ".Clear", ".Close", ".Copy", ".Enter", ".Exit", ".Find", ".Format", ".Get", ".Hide",
			".Join", ".Lock", ".Move", ".New", ".Open", ".Optimize", ".Pop", ".Push", ".Redo", ".Remove",
			".Rename", ".Reset", ".Resize", ".Search", ".Select", ".Set", ".Show", ".Skip", ".Split", ".Step",
			".Switch", ".Undo", ".Unlock", ".Watch", ".Connect", ".Disconnect", ".Read", ".Receive", ".Send", ".Write",
			".Backup", ".Checkpoint", ".Compare", ".Compress", ".Convert", ".ConvertFrom", ".ConvertTo", ".Dismount", ".Edit", ".Expand",
			".Export", ".Group", ".Import", ".Initialize", ".Limit", ".Merge", ".Mount", ".Out", ".Publish", ".Restore",
			".Save", ".Sync", ".Unpublish", ".Update", ".Debug", ".Measure", ".Ping", ".Repair", ".Resolve", ".Test",
			".Trace", ".Approve", ".Assert", ".Complete", ".Confirm", ".Deny", ".Disable", ".Enable", ".Install", ".Invoke",
			".Register", ".Request", ".Restart", ".Resume", ".Start", ".Stop", ".Submit", ".Suspend", ".Uninstall", ".Unregister",
			".Wait", ".Block", ".Grant", ".Protect", ".Revoke", ".Unblock", ".Unprotect", ".Use"
		};

		// Token: 0x04004800 RID: 18432
		private string featureName;

		// Token: 0x04004801 RID: 18433
		private string userAgent;
	}
}
