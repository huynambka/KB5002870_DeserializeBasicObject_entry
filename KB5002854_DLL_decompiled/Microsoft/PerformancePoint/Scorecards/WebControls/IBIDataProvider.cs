using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public interface IBIDataProvider
{
	string DataProviderTitle { get; set; }

	string DataProviderConnectionPointName { get; set; }

	void SetConsumerParameters(ReadOnlyCollection<BIConsumerParameter> parameters);

	void GetData(BIDataCallback callback);
}
