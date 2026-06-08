using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAdministratorActionEntry : SPUsageEntry, ISerializableUsageEntry
{
	private static HashSet<string> verifiedActions = new HashSet<string>();

	private static readonly string[] approvedHighLevelFeatures = new string[11]
	{
		"Administration.Security.", "Administration.Farm.BackupRestore.", "Administration.Farm.Server.", "Administration.Farm.ConfigurationDatabase.", "Administration.SiteCollection.", "Administration.Quota.", "Administration.Feature.", "Administration.WebApplication.", "Administration.ContentDatabase.", "Administration.ServiceApplication.",
		"Administration.FormTemplate."
	};

	private static readonly string[] approvedVerbs = new string[98]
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

	private string actionName;

	private string targetName;

	private string details;

	public override Type ParentType => typeof(SPAdministratorActionProvider);

	public string ActionName
	{
		get
		{
			return actionName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(19141057u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The action name is null.");
				throw new ArgumentNullException("value");
			}
			if (!IsApprovedAction(value))
			{
				ULS.SendTraceTag(19141058u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The action name is not approved: '{0}'.", value);
				throw new ArgumentOutOfRangeException("value");
			}
			actionName = value;
		}
	}

	public string TargetName
	{
		get
		{
			return targetName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				value = "EmptyTarget";
			}
			targetName = value;
		}
	}

	public string Details
	{
		get
		{
			return details;
		}
		set
		{
			details = value;
		}
	}

	internal SPAdministratorActionEntry()
	{
	}

	internal SPAdministratorActionEntry(string action, string target, string details)
	{
		ActionName = action;
		TargetName = target;
		Details = details;
	}

	internal SPAdministratorActionEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("Action", out actionName);
		info.TryGetValue<string>("Target", out targetName);
		info.TryGetValue<string>("Details", out details);
	}

	public SPAdministratorActionEntry(object[] value)
		: base(value)
	{
		int num = 0;
		actionName = (string)value[SPUsageEntry.CommonColumnCount + num++];
		targetName = (string)value[SPUsageEntry.CommonColumnCount + num++];
		details = (string)value[SPUsageEntry.CommonColumnCount + num++];
	}

	private static bool IsApprovedAction(string action)
	{
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		if (verifiedActions.Contains(action))
		{
			return true;
		}
		bool flag = false;
		int num = 0;
		while (!flag && num < approvedHighLevelFeatures.Length)
		{
			flag = action.StartsWith(approvedHighLevelFeatures[num], StringComparison.Ordinal);
			num++;
		}
		if (!flag)
		{
			return false;
		}
		bool flag2 = false;
		num = 0;
		while (!flag2 && num < approvedVerbs.Length)
		{
			flag2 = action.EndsWith(approvedVerbs[num], StringComparison.Ordinal);
			num++;
		}
		if (!flag2)
		{
			return false;
		}
		verifiedActions.Add(action);
		return true;
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Action", actionName);
		info.AddValue("Target", targetName);
		info.AddValue("Details", details);
	}
}
