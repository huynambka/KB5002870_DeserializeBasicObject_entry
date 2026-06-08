using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.ComplianceData;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

public static class RuleHashUtility
{
	[Serializable]
	private class ActionHashItem : IComparable<ActionHashItem>
	{
		public string ActionName { get; set; }

		public string RuleVersion { get; set; }

		public ActionHashItem(string actionName, string ruleVersion)
		{
			ActionName = actionName;
			RuleVersion = ruleVersion;
		}

		public int CompareTo(ActionHashItem other)
		{
			if (this == other)
			{
				return 0;
			}
			if (other == null)
			{
				return 1;
			}
			return string.Compare(ActionName, other.ActionName, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static long ComputeHashFromRuleDefinition(PolicyRule rule, RuleHashType hashType)
	{
		return ComputeHashFromRule(rule, hashType);
	}

	public static long ComputeHashFromPolicyTag(ComplianceItemRuleInfo rule, RuleHashType hashType)
	{
		return ComputeHashFromRule(rule, hashType);
	}

	internal static long ComputeHashFromRule(object rule, RuleHashType hashType)
	{
		ArgumentValidator.ThrowIfNull("rule", rule);
		if (!(rule is PolicyRule) && !(rule is ComplianceItemRuleInfo))
		{
			throw new NotSupportedException("type " + rule.GetType().Name + " is not supported!");
		}
		RuleHashTokenType ruleHashTokenType = ConvertHashTypeToTokenType(hashType);
		List<object> list = new List<object>(4);
		list.Add(ruleHashTokenType);
		List<object> list2 = list;
		if (rule is PolicyRule)
		{
			list2.Add(((PolicyRule)rule).ImmutableId);
		}
		else if (rule is ComplianceItemRuleInfo)
		{
			list2.Add(((ComplianceItemRuleInfo)rule).RuleId);
		}
		if (hashType == RuleHashType.AllActions)
		{
			List<ActionHashItem> list3 = new List<ActionHashItem>(0);
			if (rule is PolicyRule)
			{
				IEnumerable<Action> effectiveActions = PolicyUtils.GetEffectiveActions((PolicyRule)rule);
				if (effectiveActions.Any())
				{
					foreach (Action item in effectiveActions)
					{
						list3.Add(new ActionHashItem(item.Name, item.GetHashCode().ToString()));
						if (item is NotifyUserAction { ShouldShowPolicyTip: not false })
						{
							list3.Add(new ActionHashItem("TagShowPolicyTip", Action.DefaultHashCode.ToString()));
						}
					}
					list3.Add(new ActionHashItem("TagReporting", Action.DefaultHashCode.ToString()));
				}
			}
			else if (rule is ComplianceItemRuleInfo)
			{
				list3 = ((ComplianceItemRuleInfo)rule).Actions.Values.Select((ComplianceItemActionInfo p) => new ActionHashItem(p.ActionName, p.RuleVersion)).ToList();
			}
			if (list3.Any())
			{
				list3.Sort();
				list2.AddRange(((IEnumerable<ActionHashItem>)list3).Select((Func<ActionHashItem, object>)((ActionHashItem p) => p)));
			}
		}
		return ComputeHashForObjectList(list2);
	}

	internal static long ComputeHashForObjectList(List<object> inputList)
	{
		FVN1AHashAlgorithm fVN1AHashAlgorithm = new FVN1AHashAlgorithm();
		fVN1AHashAlgorithm.Initialize();
		byte[] array = CommonUtility.ObjectToBytes(inputList);
		fVN1AHashAlgorithm.TransformBlock(array, 0, array.Length, null, 0);
		return fVN1AHashAlgorithm.HashAsLong;
	}

	private static RuleHashTokenType ConvertHashTypeToTokenType(RuleHashType hashType)
	{
		switch (hashType)
		{
		case RuleHashType.AllActions:
		case RuleHashType.NoActions:
			return RuleHashTokenType.Action;
		case RuleHashType.Override:
			return RuleHashTokenType.Override;
		case RuleHashType.Rule:
			return RuleHashTokenType.Rule;
		default:
			throw new NotSupportedException(hashType.ToString() + "is not supported");
		}
	}
}
