using System;
using System.Drawing;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards;

public interface IDataModel
{
	Bitmap GetIndicatorSetBitmap(Indicator indicator);

	DataSource GetDataSource(Guid guid);

	Indicator GetIndicator(Guid guid, bool includeBuiltinIndicatorsFlag);
}
