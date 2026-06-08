using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health;

[Guid("D2A4AE94-9DF1-431c-AD2F-B325D940826B")]
internal class SPHealthAnalyzerSingleRuleJobDefinition : SPJobDefinition
{
	[Persisted]
	private RuleExecutionParameters m_ExecutionParameters;

	public override string DisplayName => SPResource.GetString("HealthAnalysisOnDemandJobTitle", m_ExecutionParameters.ClassName.Substring(0, m_ExecutionParameters.ClassName.IndexOf(',')));

	public override string Description => SPResource.GetString("SPHealthAnalyzerSingleRuleJobDefinitionJobDescription");

	public static void Ensure(RuleExecutionParameters ruleParams, SPHealthCheckScope scope, Type serviceType)
	{
		ULS.SendTraceTag(946238264u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating on-demand health rule ({0}) timer jobs.", ruleParams.ClassName);
		SPPersistedTypeCollection<SPService> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPService>(SPFarm.Local, serviceType);
		foreach (SPService item in sPPersistedTypeCollection)
		{
			ULS.SendTraceTag(946238305u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating on-demand job for the {0} instance of the service.", item.Name);
			new SPHealthAnalyzerSingleRuleJobDefinition(ruleParams, scope, item).Update(ensure: true);
		}
	}

	public SPHealthAnalyzerSingleRuleJobDefinition()
	{
	}

	private SPHealthAnalyzerSingleRuleJobDefinition(RuleExecutionParameters ruleParams, SPHealthCheckScope scope, SPService service)
		: base("job-health-analyzer-single-rule", service, null, (scope != SPHealthCheckScope.All) ? SPJobLockType.Job : SPJobLockType.None)
	{
		ULS.SendTraceTag(946238306u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a new on demand health analyzer job definition for {0}.", ruleParams.ClassName);
		base.Schedule = new SPOneTimeSchedule(DateTime.Now);
		Name = GenerateName(ruleParams.ClassName);
		m_ExecutionParameters = ruleParams;
	}

	public override void Execute(Guid targetInstanceId)
	{
		using SPHealthReportsList reports = SPHealthReportsList.Local;
		m_ExecutionParameters.Service = base.Service;
		SPHealthAnalyzer.ExecuteRule(m_ExecutionParameters, reports);
	}

	internal static bool JobExistsForRule(string ruleTypeName)
	{
		if (string.IsNullOrEmpty(ruleTypeName))
		{
			return true;
		}
		string value = GenerateName(ruleTypeName);
		SPPersistedTypeCollection<SPHealthAnalyzerSingleRuleJobDefinition> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPHealthAnalyzerSingleRuleJobDefinition>(SPFarm.Local);
		foreach (SPHealthAnalyzerSingleRuleJobDefinition item in sPPersistedTypeCollection)
		{
			if (item.Name.Equals(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private static string GenerateName(string ruleTypeName)
	{
		if (string.IsNullOrEmpty(ruleTypeName))
		{
			throw new ArgumentNullException("ruleTypeName");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}-on-demand-health-analysis-job", new object[1] { ruleTypeName.Substring(0, ruleTypeName.IndexOf(',')).ToLowerInvariant() });
		ULS.SendTraceTag(946238308u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The new health analyzer job definition will be named {0}.", text);
		return text;
	}
}
