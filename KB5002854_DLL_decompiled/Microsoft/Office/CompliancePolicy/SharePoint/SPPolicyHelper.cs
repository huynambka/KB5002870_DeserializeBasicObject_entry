using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

public class SPPolicyHelper
{
	private static Lazy<RuleParser> ruleParser = new Lazy<RuleParser>(() => new RuleParser(new SPPolicyParserFactory(), SPPolicyParserFactory.HighestHonoredVersion), LazyThreadSafetyMode.PublicationOnly);

	private static Lazy<SPWorkloadExtensibility> workloadExtensiblity = new Lazy<SPWorkloadExtensibility>(() => new SPWorkloadExtensibility(new SPExecutionLog()), LazyThreadSafetyMode.PublicationOnly);

	private static Lazy<SPWorkloadExtensibility> workloadExtensiblitySide = new Lazy<SPWorkloadExtensibility>(() => new SPWorkloadExtensibility(new SPExecutionLog()), LazyThreadSafetyMode.PublicationOnly);

	private static Lazy<SPRuleCreator> ruleCreator = new Lazy<SPRuleCreator>(() => new SPRuleCreator(workloadExtensiblity.Value), LazyThreadSafetyMode.PublicationOnly);

	private static Lazy<SPRuleCreator> ruleCreatorSide = new Lazy<SPRuleCreator>(() => new SPRuleCreator(workloadExtensiblitySide.Value), LazyThreadSafetyMode.PublicationOnly);

	public static bool IsFlightEnabled(ExpFeatureId flightId)
	{
		bool flag = false;
		try
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(flightId, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18166659u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Check for {0} flight failed. Exception: {1}", flightId.ToString(), ex);
		}
		ULS.SendTraceTag(18166660u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Determine if {0} flight is enabled : {1}", flightId.ToString(), flag);
		return flag;
	}

	public static RuleParser GetRuleParser()
	{
		return null;
	}

	public static RuleCreator GetRuleCreator()
	{
		return ruleCreator.Value;
	}

	public static IWorkloadExtensibility GetWorkloadExtensiblity()
	{
		return workloadExtensiblity.Value;
	}
}
