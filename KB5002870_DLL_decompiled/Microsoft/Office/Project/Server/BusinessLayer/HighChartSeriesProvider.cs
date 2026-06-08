using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.HighCharts;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class HighChartSeriesProvider
{
	private HighChartDataProvider _dataProvider;

	private Lazy<SeriesSummaryInfo> _seriesSummaryInfo;

	private TextConverter _textConv;

	private IDictionary<Guid, Series> _capacitySeriesByResUid;

	internal SeriesSummaryInfo SeriesSummaryInfo => _seriesSummaryInfo.Value;

	protected abstract Series[] SeriesList { get; }

	protected Series CapacitySumSeries
	{
		get
		{
			string name = PSResourceManager.PSI.GetString("CAPACITY_PLANNING_CAPACITY");
			double[] data = SeriesDataFromTimephasedData(_dataProvider.CapacitySum);
			return new Series(name, data, "line", "center", "", new DataLabels(enabled: true));
		}
	}

	protected IDictionary<Guid, Series> CapacityDataSeries
	{
		get
		{
			if (_capacitySeriesByResUid == null)
			{
				_capacitySeriesByResUid = _dataProvider.ResourceCapacities.ToDictionary((IResourceCapacity capacityData) => capacityData.ResourceUid, (IResourceCapacity capacityData) => CreateSeries(capacityData.ResourceUid, capacityData.ResourceName, capacityData));
			}
			return _capacitySeriesByResUid;
		}
	}

	protected virtual IDictionary<Guid, Series> WorkDataSeriesList => _dataProvider.WorkCollections.ToDictionary((ITimephasedWorkCollection wc) => wc.Id, (ITimephasedWorkCollection wc) => CreateSeries(wc.Id, wc.Name, wc.SelectMany((ITimephasedWork w) => w)));

	private string[] DatesSeriesData => _dataProvider.Intervals.Select((TimephasedPeriod interval) => _textConv.Date.ToString(interval.Start, DateFormatType.ShortDate)).ToArray();

	internal HighChartSeriesProvider(HighChartDataProvider dataProvider, TextConverter textConverter, bool isRightToLeftLanguage)
	{
		HighChartSeriesProvider highChartSeriesProvider = this;
		_dataProvider = dataProvider;
		_textConv = textConverter;
		Func<SeriesSummaryInfo> valueFactory = delegate
		{
			string[] array = highChartSeriesProvider.DatesSeriesData;
			Series[] seriesList = highChartSeriesProvider.SeriesList;
			if (isRightToLeftLanguage)
			{
				array = array.Reverse().ToArray();
				seriesList.Apply(delegate(Series s)
				{
					ConvertSeriesDataToRTL(s);
				});
			}
			return new SeriesSummaryInfo
			{
				XAxisCategories = new JavaScriptSerializer().Serialize(array),
				SeriesSerializedString = new JavaScriptSerializer().Serialize(seriesList)
			};
		};
		_seriesSummaryInfo = new Lazy<SeriesSummaryInfo>(valueFactory);
	}

	private static void ConvertSeriesDataToRTL(Series series)
	{
		series.data = series.data.Reverse().ToArray();
	}

	protected abstract Series CreateSeries(Guid id, string name, IEnumerable<ITimephasedIntervalData> work);

	protected double[] SeriesDataFromTimephasedData(IEnumerable<ITimephasedIntervalData> data)
	{
		double[] array = new double[_dataProvider.Intervals.Count];
		foreach (ITimephasedIntervalData datum in data)
		{
			TimephasedPeriod timephasedPeriodByDate = _dataProvider.GetTimephasedPeriodByDate(datum.Date);
			array[timephasedPeriodByDate.Index] += datum.Value;
		}
		return array;
	}
}
