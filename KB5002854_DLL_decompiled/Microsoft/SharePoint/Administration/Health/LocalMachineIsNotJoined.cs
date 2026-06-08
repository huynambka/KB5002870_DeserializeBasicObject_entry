using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class LocalMachineIsNotJoined : SPHealthAnalysisRule
{
	public override string Summary => SPResource.GetString("HealthRule_Summary_LocalMachineIsNotJoined", new object[0]);

	public override string Explanation => SPResource.GetString("HealthRule_Explanation_LocalMachineIsNotJoined", new object[0]);

	public override string Remedy => SPResource.GetString("HealthRule_Remedy_LocalMachineIsNotJoined", new object[0]);

	public override SPHealthCategory Category => (SPHealthCategory)0;

	public override SPHealthCheckErrorLevel ErrorLevel => (SPHealthCheckErrorLevel)1;

	public override long KnowledgeBaseArticleId => 142691L;

	public override SPHealthCheckStatus Check()
	{
		if (SPConfigurationDatabase.RegistryConnectionString != null)
		{
			return (SPHealthCheckStatus)0;
		}
		return (SPHealthCheckStatus)1;
	}
}
