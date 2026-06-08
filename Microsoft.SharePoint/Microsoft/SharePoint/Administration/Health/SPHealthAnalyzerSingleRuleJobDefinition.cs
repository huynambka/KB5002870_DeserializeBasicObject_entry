using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000ADF RID: 2783
	[Guid("D2A4AE94-9DF1-431c-AD2F-B325D940826B")]
	internal class SPHealthAnalyzerSingleRuleJobDefinition : SPJobDefinition
	{
		// Token: 0x06007563 RID: 30051 RVA: 0x0036053C File Offset: 0x0035E73C
		public static void Ensure(RuleExecutionParameters ruleParams, SPHealthCheckScope scope, Type serviceType)
		{
			ULS.SendTraceTag(946238264U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating on-demand health rule ({0}) timer jobs.", new object[] { ruleParams.ClassName });
			SPPersistedTypeCollection<SPService> sppersistedTypeCollection = new SPPersistedTypeCollection<SPService>(SPFarm.Local, serviceType);
			foreach (SPService spservice in sppersistedTypeCollection)
			{
				ULS.SendTraceTag(946238305U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating on-demand job for the {0} instance of the service.", new object[] { spservice.Name });
				new SPHealthAnalyzerSingleRuleJobDefinition(ruleParams, scope, spservice).Update(true);
			}
		}

		// Token: 0x06007564 RID: 30052 RVA: 0x003605E8 File Offset: 0x0035E7E8
		public SPHealthAnalyzerSingleRuleJobDefinition()
		{
		}

		// Token: 0x06007565 RID: 30053 RVA: 0x003605F0 File Offset: 0x0035E7F0
		private SPHealthAnalyzerSingleRuleJobDefinition(RuleExecutionParameters ruleParams, SPHealthCheckScope scope, SPService service)
			: base("job-health-analyzer-single-rule", service, null, (scope == SPHealthCheckScope.All) ? SPJobLockType.None : SPJobLockType.Job)
		{
			ULS.SendTraceTag(946238306U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "Creating a new on demand health analyzer job definition for {0}.", new object[] { ruleParams.ClassName });
			base.Schedule = new SPOneTimeSchedule(DateTime.Now);
			this.Name = SPHealthAnalyzerSingleRuleJobDefinition.GenerateName(ruleParams.ClassName);
			this.m_ExecutionParameters = ruleParams;
		}

		// Token: 0x17002209 RID: 8713
		// (get) Token: 0x06007566 RID: 30054 RVA: 0x00360664 File Offset: 0x0035E864
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("HealthAnalysisOnDemandJobTitle", new object[] { this.m_ExecutionParameters.ClassName.Substring(0, this.m_ExecutionParameters.ClassName.IndexOf(',')) });
			}
		}

		// Token: 0x1700220A RID: 8714
		// (get) Token: 0x06007567 RID: 30055 RVA: 0x003606A9 File Offset: 0x0035E8A9
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPHealthAnalyzerSingleRuleJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x06007568 RID: 30056 RVA: 0x003606BC File Offset: 0x0035E8BC
		public override void Execute(Guid targetInstanceId)
		{
			using (SPHealthReportsList local = SPHealthReportsList.Local)
			{
				this.m_ExecutionParameters.Service = base.Service;
				SPHealthAnalyzer.ExecuteRule(this.m_ExecutionParameters, local);
			}
		}

		// Token: 0x06007569 RID: 30057 RVA: 0x00360708 File Offset: 0x0035E908
		internal static bool JobExistsForRule(string ruleTypeName)
		{
			if (string.IsNullOrEmpty(ruleTypeName))
			{
				return true;
			}
			string text = SPHealthAnalyzerSingleRuleJobDefinition.GenerateName(ruleTypeName);
			SPPersistedTypeCollection<SPHealthAnalyzerSingleRuleJobDefinition> sppersistedTypeCollection = new SPPersistedTypeCollection<SPHealthAnalyzerSingleRuleJobDefinition>(SPFarm.Local);
			foreach (SPHealthAnalyzerSingleRuleJobDefinition sphealthAnalyzerSingleRuleJobDefinition in sppersistedTypeCollection)
			{
				if (sphealthAnalyzerSingleRuleJobDefinition.Name.Equals(text, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600756A RID: 30058 RVA: 0x00360780 File Offset: 0x0035E980
		private static string GenerateName(string ruleTypeName)
		{
			if (string.IsNullOrEmpty(ruleTypeName))
			{
				throw new ArgumentNullException("ruleTypeName");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}-on-demand-health-analysis-job", new object[] { ruleTypeName.Substring(0, ruleTypeName.IndexOf(',')).ToLowerInvariant() });
			ULS.SendTraceTag(946238308U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "The new health analyzer job definition will be named {0}.", new object[] { text });
			return text;
		}

		// Token: 0x040043C0 RID: 17344
		[Persisted]
		private RuleExecutionParameters m_ExecutionParameters;
	}
}
