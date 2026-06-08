using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public sealed class SPEqualPredicate : EqualPredicate
{
	public static readonly string SPAccessScopeExternalPredicateKql = "size>=0";

	public SPEqualPredicate(Property property, List<string> entries)
		: base(property, entries)
	{
		if (!Property.IsEquatableType)
		{
			throw new CompliancePolicyValidationException(string.Format(CultureInfo.InvariantCulture, "Type {0} is not supported by Predicate '{1}'", new object[2] { Property.Type, Name }));
		}
	}

	public SPEqualPredicate(ConditionData conditionData, CreationContext creationContext, Loader loader)
		: this(Property.CreateProperty(conditionData, creationContext), conditionData.TextEntries)
	{
	}

	public new static EqualPredicate Create(ConditionData conditionData, CreationContext creationContext, Loader loader)
	{
		SPEqualPredicate sPEqualPredicate = new SPEqualPredicate(conditionData, creationContext, loader);
		if (ShouldApplyAccessScopeWorkaround(sPEqualPredicate))
		{
			ULS.SendTraceTag(21288524u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Should apply workaround for access scope external predicate[Name={0}, Value.ParsedValue={1}].", sPEqualPredicate.Property.Name, sPEqualPredicate.Value.ParsedValue.ToString());
			return sPEqualPredicate;
		}
		return EqualPredicate.Create(conditionData, creationContext, loader);
	}

	public static bool GetAccessScopeExternalKql(Condition condition, out string kql)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetAccessScopeExternalKql", TaggingUtilities.ReserveTag(21288525u), TaggingUtilities.ReserveTag(21288526u), TaggingUtilities.ReserveTag(21288527u), string.Empty, Guid.Empty, null, null, (SPLogType)1);
		kql = string.Empty;
		if (condition is SPEqualPredicate)
		{
			PredicateCondition predicate = condition as PredicateCondition;
			if (ShouldApplyAccessScopeWorkaround(predicate))
			{
				kql = SPAccessScopeExternalPredicateKql;
				ULS.SendTraceTag(21288528u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "GetAccessScopeExternalKql is applying the AccessScopeExternal kql workaround.[kql={0}]", kql);
				sPReliabilityMonitor.Success();
				return true;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21288529u), "AccessScope change is not enabled.");
			return false;
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21288530u), $"Condition[Type={condition.ConditionType}] is not an SPEqualPredicate condition.");
		return false;
	}

	public override bool OnEvaluate(PolicyEvaluationContext context)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPEqualPredicate::OnEvaluate", TaggingUtilities.ReserveTag(21288531u), TaggingUtilities.ReserveTag(21288532u), TaggingUtilities.ReserveTag(21288533u), string.Empty, Guid.Empty, null, null, (SPLogType)1);
		if (context == null)
		{
			throw new ArgumentNullException("SPAccessScopeExternalPredicate::OnEvaluate - Invalid PolicyEvaluationContext.");
		}
		bool flag = CompareEquatablePropertyAndValue(context);
		if (flag)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "OnEvaluate returned true because CompareEquatablePropertyAndValue[{0}].", new object[1] { flag });
			ULS.SendTraceTag(21288534u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, output);
			sPReliabilityMonitor.Success();
			return true;
		}
		SPListItem spItem;
		SPWeb spWeb = SPComplianceUtility.GetSpWeb(context, out spItem);
		SPDlpAccessScope accessScopeForItem = SPPolicyStoreProxy.GetAccessScopeForItem((SPSecurableObject)(object)spItem, spWeb);
		if (accessScopeForItem.HasFlag(SPDlpAccessScope.IncludeExternalUsers))
		{
			ULS.SendTraceTag(21288535u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "OnEvaluate accessScope has Flag SPDlpAccessScope.IncludeExternalUsers for item[{0}].", SPDlpUtilities.LogListItem(spItem));
			sPReliabilityMonitor.Success();
			return true;
		}
		bool result = SPHasPendingInvitationPredicate.HasPendingInvitationOrAnonymousLinks(spItem, SPComplianceUtility.GetTenantId(context.TenantId));
		sPReliabilityMonitor.Success();
		return result;
	}

	public static bool ShouldApplyAccessScopeWorkaround(PredicateCondition predicate)
	{
		if (SPGlobal.IsSPO && predicate is SPEqualPredicate && SPComplianceUtility.IsIPDLPAccessScopeExternalWorkaroundFlightEnabled() && SPLogicForExternalAccessScopeExists(predicate))
		{
			return true;
		}
		return false;
	}

	private static bool SPLogicForExternalAccessScopeExists(PredicateCondition predicate)
	{
		if (predicate != null && predicate.Property.Name.Equals("Item.AccessScope", StringComparison.OrdinalIgnoreCase) && predicate.Value.ParsedValue.ToString().Equals(AccessScope.IncludeExternalUsers.ToString(), StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(21288536u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPLogicForExternalAccessScopeExists is true for predicate[Name={0}, Value.ParsedValue={1}].", predicate.Property.Name, predicate.Value.ParsedValue.ToString());
			return true;
		}
		ULS.SendTraceTag(21288537u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPLogicForExternalAccessScopeExists is false for predicate[Name={0}, Value.ParsedValue={1}].", predicate.Property.Name, predicate.Value.ParsedValue.ToString());
		return false;
	}
}
