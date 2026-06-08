using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionMetaInformationIwDeployed : SolutionMetaInformation
{
	internal override SolutionDeploymentModel DeploymentModel
	{
		get
		{
			if (base.Name == null)
			{
				return SolutionDeploymentModel.None;
			}
			if (base.IsWorkflow)
			{
				return SolutionDeploymentModel.IW;
			}
			FormsService local = FormsService.GetLocal();
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			SPServiceContext context = SPServiceContext.GetContext(val);
			if (local.IsUserFormBrowserRenderingAllowed(context, val.SiteSubscription))
			{
				return SolutionDeploymentModel.IW;
			}
			return SolutionDeploymentModel.None;
		}
	}

	internal SolutionMetaInformationIwDeployed(SPFile file)
		: base(file)
	{
	}
}
