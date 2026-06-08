using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public interface IBIVisibilityTransformer
{
	bool IsDefaultVisibility { get; }

	bool IsVisibilityDefined { get; }

	string ProviderParameterName { get; }

	List<string> VisibilitySelections { get; }

	bool IsVisible { get; }
}
