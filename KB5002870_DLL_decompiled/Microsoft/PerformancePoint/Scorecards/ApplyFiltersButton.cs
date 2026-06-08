using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ApplyFiltersButton : Filter
{
	public ApplyFiltersButton()
	{
		RepositoryLocation repositoryLocation = new RepositoryLocation(Constants.ApplyFiltersButtonID);
		Location = repositoryLocation;
		Name.Text = ClientResources.GetString("ApplyFiltersButtonText");
		base.Visualization = FilterVisualization.SingleSelectList.ToString();
		base.SelectionMode = FilterSelectionMode.SingleSelect;
		base.EndPoints.Clear();
	}
}
