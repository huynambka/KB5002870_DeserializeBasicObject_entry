using Microsoft.Office.InfoPath.Server.Administration;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionMetaInformationAdminDeployed : SolutionMetaInformation
{
	private bool _globallyAvailable;

	internal override SolutionDeploymentModel DeploymentModel
	{
		get
		{
			FormsService local = FormsService.GetLocal();
			if (local.Enabled)
			{
				return SolutionDeploymentModel.Admin;
			}
			return SolutionDeploymentModel.None;
		}
	}

	internal override bool GloballyAvailable => _globallyAvailable;

	internal SolutionMetaInformationAdminDeployed(FormTemplate formTemplate)
		: base(formTemplate)
	{
		_globallyAvailable = formTemplate.WorkflowEnabled;
	}
}
