using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BAC RID: 2988
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPAdministratorActionEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007E86 RID: 32390 RVA: 0x0039B2D6 File Offset: 0x003994D6
		internal SPAdministratorActionEntry()
		{
		}

		// Token: 0x06007E87 RID: 32391 RVA: 0x0039B2DE File Offset: 0x003994DE
		internal SPAdministratorActionEntry(string action, string target, string details)
		{
			this.ActionName = action;
			this.TargetName = target;
			this.Details = details;
		}

		// Token: 0x06007E88 RID: 32392 RVA: 0x0039B2FB File Offset: 0x003994FB
		internal SPAdministratorActionEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("Action", out this.actionName);
			info.TryGetValue<string>("Target", out this.targetName);
			info.TryGetValue<string>("Details", out this.details);
		}

		// Token: 0x06007E89 RID: 32393 RVA: 0x0039B33C File Offset: 0x0039953C
		public SPAdministratorActionEntry(object[] value)
			: base(value)
		{
			int num = 0;
			this.actionName = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.targetName = (string)value[SPUsageEntry.CommonColumnCount + num++];
			this.details = (string)value[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x170024DA RID: 9434
		// (get) Token: 0x06007E8A RID: 32394 RVA: 0x0039B39A File Offset: 0x0039959A
		public override Type ParentType
		{
			get
			{
				return typeof(SPAdministratorActionProvider);
			}
		}

		// Token: 0x170024DB RID: 9435
		// (get) Token: 0x06007E8B RID: 32395 RVA: 0x0039B3A6 File Offset: 0x003995A6
		// (set) Token: 0x06007E8C RID: 32396 RVA: 0x0039B3B0 File Offset: 0x003995B0
		public string ActionName
		{
			get
			{
				return this.actionName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(19141057U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The action name is null.");
					throw new ArgumentNullException("value");
				}
				if (!SPAdministratorActionEntry.IsApprovedAction(value))
				{
					ULS.SendTraceTag(19141058U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The action name is not approved: '{0}'.", new object[] { value });
					throw new ArgumentOutOfRangeException("value");
				}
				this.actionName = value;
			}
		}

		// Token: 0x170024DC RID: 9436
		// (get) Token: 0x06007E8D RID: 32397 RVA: 0x0039B41D File Offset: 0x0039961D
		// (set) Token: 0x06007E8E RID: 32398 RVA: 0x0039B425 File Offset: 0x00399625
		public string TargetName
		{
			get
			{
				return this.targetName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = "EmptyTarget";
				}
				this.targetName = value;
			}
		}

		// Token: 0x170024DD RID: 9437
		// (get) Token: 0x06007E8F RID: 32399 RVA: 0x0039B43D File Offset: 0x0039963D
		// (set) Token: 0x06007E90 RID: 32400 RVA: 0x0039B445 File Offset: 0x00399645
		public string Details
		{
			get
			{
				return this.details;
			}
			set
			{
				this.details = value;
			}
		}

		// Token: 0x06007E91 RID: 32401 RVA: 0x0039B450 File Offset: 0x00399650
		private static bool IsApprovedAction(string action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			if (SPAdministratorActionEntry.verifiedActions.Contains(action))
			{
				return true;
			}
			bool flag = false;
			int num = 0;
			while (!flag && num < SPAdministratorActionEntry.approvedHighLevelFeatures.Length)
			{
				flag = action.StartsWith(SPAdministratorActionEntry.approvedHighLevelFeatures[num], StringComparison.Ordinal);
				num++;
			}
			if (!flag)
			{
				return false;
			}
			bool flag2 = false;
			num = 0;
			while (!flag2 && num < SPAdministratorActionEntry.approvedVerbs.Length)
			{
				flag2 = action.EndsWith(SPAdministratorActionEntry.approvedVerbs[num], StringComparison.Ordinal);
				num++;
			}
			if (!flag2)
			{
				return false;
			}
			SPAdministratorActionEntry.verifiedActions.Add(action);
			return true;
		}

		// Token: 0x06007E92 RID: 32402 RVA: 0x0039B4DD File Offset: 0x003996DD
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("Action", this.actionName);
			info.AddValue("Target", this.targetName);
			info.AddValue("Details", this.details);
		}

		// Token: 0x04004788 RID: 18312
		private static HashSet<string> verifiedActions = new HashSet<string>();

		// Token: 0x04004789 RID: 18313
		private static readonly string[] approvedHighLevelFeatures = new string[]
		{
			"Administration.Security.", "Administration.Farm.BackupRestore.", "Administration.Farm.Server.", "Administration.Farm.ConfigurationDatabase.", "Administration.SiteCollection.", "Administration.Quota.", "Administration.Feature.", "Administration.WebApplication.", "Administration.ContentDatabase.", "Administration.ServiceApplication.",
			"Administration.FormTemplate."
		};

		// Token: 0x0400478A RID: 18314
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

		// Token: 0x0400478B RID: 18315
		private string actionName;

		// Token: 0x0400478C RID: 18316
		private string targetName;

		// Token: 0x0400478D RID: 18317
		private string details;
	}
}
