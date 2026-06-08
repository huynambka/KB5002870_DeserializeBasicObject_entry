using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceCentricHighChartsSeriesProvider : HighChartSeriesProvider
{
	protected override Series[] SeriesList
	{
		get
		{
			IDictionary<Guid, Series> workSeriesList = WorkDataSeriesList;
			return workSeriesList.Values.Concat(from kvp in base.CapacityDataSeries
				where !workSeriesList.ContainsKey(kvp.Key)
				select new Series(kvp.Value.name, new double[kvp.Value.data.Length], kvp.Value.type, kvp.Value.step, kvp.Value.stack, kvp.Value.dataLabels)).ToArray();
		}
	}

	internal ResourceCentricHighChartsSeriesProvider(HighChartDataProvider dataProvider, TextConverter textConverter, bool isRightToLeftLanguage)
		: base(dataProvider, textConverter, isRightToLeftLanguage)
	{
	}

	protected override Series CreateSeries(Guid id, string name, IEnumerable<ITimephasedIntervalData> work)
	{
		return new Series(name, SeriesDataFromTimephasedData(work), "column", string.Empty, id.ToString(), new DataLabels(enabled: false));
	}
}
