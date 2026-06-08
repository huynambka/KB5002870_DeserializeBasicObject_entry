namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class AnalysisViewQueryInfoMissingFields : Project.ProjectQueryInfoMissingFields
{
	public AnalysisViewQueryInfoMissingFields()
	{
		UnionWith(new Project.ProjectCenterQueryInfoMissingFields());
	}
}
