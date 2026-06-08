using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AmsiScannerRule : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_AmsiScannerRule", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_AmsiScannerRule", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_AmsiScannerRule", new object[0]);

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)2;

	public override SPHealthCategory Category => (SPHealthCategory)1;

	public override long KnowledgeBaseArticleId => 2241139L;

	public override SPHealthAnalysisRuleAutomaticExecutionParameters AutomaticExecutionParameters
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			SPHealthAnalysisRuleAutomaticExecutionParameters val = new SPHealthAnalysisRuleAutomaticExecutionParameters();
			val.Schedule = (SPHealthCheckSchedule)0;
			val.Scope = (SPHealthCheckScope)1;
			val.ServiceType = typeof(SPWebService);
			return val;
		}
	}

	public override SPHealthCheckStatus Check()
	{
		ULS.SendTraceTag(508436629u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)100, "SPHealthCheckStatus enter Check()");
		bool flag = AmsiScannerChecker.CheckAmsiFeatureAndScanner();
		ULS.SendTraceTag(508436628u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Health, (ULSTraceLevel)50, "SPHealthCheckStatus AmsiScannerChecker Check result:{0}", new object[1] { flag });
		if (flag)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
