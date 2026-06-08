using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.ComplianceData;

public class ComplianceItemProperties
{
	private static Type[] knownTypes = new Type[8]
	{
		typeof(ComplianceItemProperties),
		typeof(ComplianceItemRuleInfo),
		typeof(ComplianceItemActionInfo),
		typeof(IDictionary<Guid, ComplianceItemRuleInfo>),
		typeof(ComplianceUserNotificationOption),
		typeof(PolicyScenario),
		typeof(Dictionary<string, ComplianceItemActionInfo>),
		typeof(Dictionary<string, string>)
	};

	private IDictionary<Guid, ComplianceItemRuleInfo> rules = new Dictionary<Guid, ComplianceItemRuleInfo>();

	public string UniqueId { get; set; }

	public IDictionary<Guid, ComplianceItemRuleInfo> Rules
	{
		get
		{
			return rules;
		}
		set
		{
			rules = value;
		}
	}

	public ComplianceUserNotificationOption UserNotificationOption
	{
		get
		{
			ComplianceUserNotificationOption complianceUserNotificationOption = ComplianceUserNotificationOption.None;
			if (rules != null)
			{
				bool flag = rules.Any((KeyValuePair<Guid, ComplianceItemRuleInfo> rule) => rule.Value.Actions != null && rule.Value.Actions.Any((KeyValuePair<string, ComplianceItemActionInfo> action) => action.Key == "BlockAccess"));
				bool flag2 = rules.Any((KeyValuePair<Guid, ComplianceItemRuleInfo> rule) => rule.Value.Actions != null && rule.Value.Actions.Any((KeyValuePair<string, ComplianceItemActionInfo> action) => action.Key == "TagShowPolicyTip"));
				bool flag3 = rules.Any((KeyValuePair<Guid, ComplianceItemRuleInfo> rule) => rule.Value.Actions != null && rule.Value.Actions.Any((KeyValuePair<string, ComplianceItemActionInfo> action) => action.Key == "SPAccessTimeControl"));
				if (flag)
				{
					complianceUserNotificationOption |= ComplianceUserNotificationOption.Block;
				}
				if (flag3)
				{
					complianceUserNotificationOption |= ComplianceUserNotificationOption.BlockSharing;
				}
				if (flag2)
				{
					complianceUserNotificationOption |= ComplianceUserNotificationOption.Notify;
				}
			}
			return complianceUserNotificationOption;
		}
	}

	public DateTime LastPolicyEvaluatedTimeUtc { get; set; }

	[IgnoreDataMember]
	public bool IsDirty { get; set; }

	public static string Serialize(ComplianceItemProperties itemProperties)
	{
		using MemoryStream memoryStream = new MemoryStream();
		GetSerializer().WriteObject(memoryStream, itemProperties);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	public static ComplianceItemProperties Deserialize(string serializedItemProperties)
	{
		return (ComplianceItemProperties)GetSerializer().ReadObject(new MemoryStream(Encoding.UTF8.GetBytes(serializedItemProperties)));
	}

	public override string ToString()
	{
		return Serialize(this);
	}

	private static DataContractJsonSerializer GetSerializer()
	{
		return new DataContractJsonSerializer(typeof(Dictionary<string, object>), new DataContractJsonSerializerSettings
		{
			UseSimpleDictionaryFormat = true,
			KnownTypes = knownTypes
		});
	}
}
