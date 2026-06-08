using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public interface ITransformableBIDataProvider
{
	string TransformableDataProviderTitle { get; set; }

	string TransformableDataProviderConnectionPointName { get; set; }

	ReadOnlyCollection<BIProviderParameter> ProviderParameters { get; }

	DataTable VisibilitySet { get; }

	IList<string> VisibilitySelections { get; }

	bool IsVisibilityDefined { get; }

	string VisibilityKeyColumn { get; }

	string VisibilityDisplayColumn { get; }

	void GetResultData(BIDataResultCallback callback, ReadOnlyCollection<BIDataRequest> dataRequest, bool isLegacyConnection);
}
