namespace Microsoft.Office.Project.Server.Administration;

internal interface IProjectFarmLevelTimerJob : IProjectServerTimerJob
{
	void Execute(PsiServiceApplication psi);
}
