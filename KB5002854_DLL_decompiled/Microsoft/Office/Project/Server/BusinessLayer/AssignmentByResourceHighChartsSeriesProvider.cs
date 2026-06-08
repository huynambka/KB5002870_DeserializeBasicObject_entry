using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AssignmentByResourceHighChartsSeriesProvider : ResourceCentricHighChartsSeriesProvider
{
	protected override Series[] SeriesList => new Series[1] { base.CapacitySumSeries }.Concat(base.SeriesList).ToArray();

	internal AssignmentByResourceHighChartsSeriesProvider(HighChartDataProvider dataProvider, TextConverter textConverter, bool isRightToLeftLanguage)
		: base(dataProvider, textConverter, isRightToLeftLanguage)
	{
	}

	protected override Series CreateSeries(Guid id, string name, IEnumerable<ITimephasedIntervalData> work)
	{
		Series series = base.CreateSeries(id, name, work);
		series.stack = "stack1";
		return series;
	}
}
