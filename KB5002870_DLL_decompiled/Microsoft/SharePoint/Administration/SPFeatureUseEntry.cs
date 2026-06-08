using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUseEntry : SPUsageEntry, ISerializableUsageEntry
{
	private static readonly string[] approvedHighLevelFeatures = new string[36]
	{
		"Administration.Monitoring.", "Administration.Server.", "Administration.Tenant.", "Administration.Upgrade.", "Apps.Catalog.", "Apps.Custom.", "Apps.Marketplace.", "Business Intelligence.Excel Services.", "Business Solutions.Access Services.", "Business Solutions.Business Connectivity (BCS).",
		"Business Solutions.Form-based Application.", "Business Solutions.PowerPoint Services.", "Business Solutions.Project Services.", "Business Solutions.Visio Services.", "Business Solutions.Workflows.", "Collaboration.People.", "Collaboration.Sharing.", "Collaboration.Sites.", "Collaboration.Social.", "Collaboration.Work management.",
		"Content Management.Analytics.", "Content Management.Audit.", "Content Management.Compliance.", "Content Management.Content.", "Content Management.EDiscovery.", "Content Management.Record Management.", "Search.Enterprise.", "Search.Standard.", "Service.Authentication.", "Service.Authorization.",
		"Service.Availability.", "Service.Health.", "Service.Hosting.", "Service.Monitoring.", "Service.Server.", "Service.Upgrade."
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

	private string featureName;

	private string userAgent;

	public override Type ParentType => typeof(SPFeatureUseProvider);

	public string FeatureName
	{
		get
		{
			return featureName;
		}
		set
		{
			if (value == null)
			{
				ULS.SendTraceTag(4474305u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name is null.");
				throw new ArgumentNullException("value");
			}
			if (!FeatureHasApprovedHighLevelFeature(value))
			{
				ULS.SendTraceTag(4474306u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name has the unapproved high-level feature '{0}'.", value);
				throw new ArgumentOutOfRangeException("value");
			}
			if (!FeatureHasApprovedVerb(value))
			{
				ULS.SendTraceTag(4474307u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The feature name has the unapproved verb '{0}'.", value);
				throw new ArgumentOutOfRangeException("value");
			}
			featureName = value;
		}
	}

	public string UserAgent
	{
		get
		{
			return userAgent;
		}
		set
		{
			userAgent = value;
		}
	}

	internal SPFeatureUseEntry()
	{
	}

	internal SPFeatureUseEntry(SPKeyValuePairSerializationInfo info)
		: base(info)
	{
		info.TryGetValue<string>("Feature", out featureName);
		info.TryGetValue<string>("UserAgent", out userAgent);
	}

	public SPFeatureUseEntry(object[] value)
		: base(value)
	{
		int num = 0;
		featureName = (string)value[SPUsageEntry.CommonColumnCount + num++];
		userAgent = (string)value[SPUsageEntry.CommonColumnCount + num++];
	}

	private static bool FeatureHasApprovedVerb(string featureName)
	{
		if (featureName == null)
		{
			throw new ArgumentNullException("featureName");
		}
		return EndsWithOrdinal(featureName, approvedVerbs);
	}

	private static bool FeatureHasApprovedHighLevelFeature(string featureName)
	{
		if (featureName == null)
		{
			throw new ArgumentNullException("featureName");
		}
		return StartsWithOrdinal(featureName, approvedHighLevelFeatures);
	}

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
		bool flag = false;
		int num = 0;
		do
		{
			flag = target.StartsWith(searches[num], StringComparison.Ordinal);
			num++;
		}
		while (!flag && num < searches.Length);
		return flag;
	}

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
		bool flag = false;
		int num = 0;
		do
		{
			flag = target.EndsWith(searches[num], StringComparison.Ordinal);
			num++;
		}
		while (!flag && num < searches.Length);
		return flag;
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("Feature", featureName);
		info.AddValue("UserAgent", userAgent);
	}
}
