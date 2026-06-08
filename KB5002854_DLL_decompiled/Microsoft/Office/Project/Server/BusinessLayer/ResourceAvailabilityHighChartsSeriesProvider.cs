using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceAvailabilityHighChartsSeriesProvider : ResourceCentricHighChartsSeriesProvider
{
	protected override IDictionary<Guid, Series> WorkDataSeriesList
	{
		get
		{
			IDictionary<Guid, Series> workDict = base.WorkDataSeriesList;
			return base.CapacityDataSeries.ToDictionary((KeyValuePair<Guid, Series> kvp) => kvp.Key, delegate(KeyValuePair<Guid, Series> kvp)
			{
				Series series = kvp.Value.Clone();
				if (workDict.TryGetValue(kvp.Key, out var value))
				{
					double[] data = value.data;
					for (int i = 0; i < series.data.Length; i++)
					{
						series.data[i] -= data[i];
					}
				}
				return series;
			});
		}
	}

	internal ResourceAvailabilityHighChartsSeriesProvider(HighChartDataProvider dataProvider, TextConverter textConverter, bool isRightToLeftLanguage)
		: base(dataProvider, textConverter, isRightToLeftLanguage)
	{
	}
}
