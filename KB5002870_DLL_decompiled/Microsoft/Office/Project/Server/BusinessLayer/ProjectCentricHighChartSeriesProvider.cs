using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectCentricHighChartSeriesProvider : HighChartSeriesProvider
{
	protected override Series[] SeriesList => new Series[1] { base.CapacitySumSeries }.Concat(WorkDataSeriesList.Values).ToArray();

	internal ProjectCentricHighChartSeriesProvider(HighChartDataProvider dataProvider, TextConverter textConverter, bool isRightToLeftLanguage)
		: base(dataProvider, textConverter, isRightToLeftLanguage)
	{
	}

	protected override Series CreateSeries(Guid id, string name, IEnumerable<ITimephasedIntervalData> work)
	{
		return new Series(name, SeriesDataFromTimephasedData(work), "column", string.Empty, "stack1", new DataLabels(enabled: false));
	}
}
