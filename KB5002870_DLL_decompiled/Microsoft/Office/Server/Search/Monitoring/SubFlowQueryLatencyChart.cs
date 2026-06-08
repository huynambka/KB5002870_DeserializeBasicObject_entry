using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.Office.Server.Search.Monitoring;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SubFlowQueryLatencyChart : Microsoft.Office.Server.WebControls.Chart
{
	private bool _dataBound;

	private Dictionary<string, Series> _seriesMap = new Dictionary<string, Series>();

	private Dictionary<string, string> _subFlowToDisplayNameMap = new Dictionary<string, string>
	{
		{
			"QueryRuleConditionMatching",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_QueryBehaviorRuleConditionMatching)
		},
		{
			"QueryTransformer",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_QueryTransformation)
		},
		{
			"QueryRouter",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_QueryRouting)
		},
		{
			"ResultsMixer",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_ResultMixing)
		},
		{
			"LayoutsSelector",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_LayoutSelection)
		},
		{
			"QueryLogging",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_QueryLogging)
		},
		{
			"Parsing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_KeywordParsing)
		},
		{
			"Linguistics",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Linguistics)
		},
		{
			"SecurityPreProcessing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_SecurityTokenConstruction)
		},
		{
			"CustomSecurityTrimmingPre",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_CustomSecurityTrimming)
		},
		{
			"IndexLookupPreProcessing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Other)
		},
		{
			"ResultsRetrieval",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_MainIndexLookup)
		},
		{
			"ResultTypeCalculation",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_ResultTypeProcessing)
		},
		{
			"RefinementPostProcessing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Other)
		},
		{
			"CustomSecurityTrimmingPost",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_CustomSecurityTrimming)
		},
		{
			"SummaryGeneration",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_SummaryGeneration)
		},
		{
			"DeepLinksTrimming",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Other)
		},
		{
			"PeopleLinguistics",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Linguistics)
		},
		{
			"PeoplePreProcessing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_PeoplePreProcessing)
		},
		{
			"PeopleExpertise",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_PeoplePreProcessing)
		},
		{
			"PeoplePostProcessing",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_PeoplePreProcessing)
		},
		{
			"RecommendationsSecurityTrimming",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_RecommendationsSecurityTrimming)
		},
		{
			"Other",
			StringResourceManager.GetString(LocStringId.HealthReportFlowCategory_Other)
		}
	};

	protected override void PerformDataBinding(IEnumerable data)
	{
		base.PerformDataBinding((IEnumerable)null);
		if (_dataBound)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Series series = base.Series.FindByName(StringResourceManager.GetString(LocStringId.HealthReport_QueryRate_Label));
		DateTime? dateTime = null;
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		foreach (string value5 in _subFlowToDisplayNameMap.Values)
		{
			dictionary[value5] = 0.0;
		}
		string[] array = dictionary.Keys.ToArray();
		foreach (object datum in data)
		{
			string key = Convert.ToString(DataBinder.Eval(datum, "SubFlowName"));
			Series value = null;
			if (!_subFlowToDisplayNameMap.TryGetValue(key, out var value2))
			{
				continue;
			}
			DateTime value3 = Convert.ToDateTime(DataBinder.Eval(datum, "LogTime"));
			if (!dateTime.HasValue)
			{
				dateTime = value3;
			}
			if (dateTime != value3)
			{
				AddSeriesValuesToChart(dateTime.Value, dictionary);
				string[] array2 = array;
				foreach (string key2 in array2)
				{
					dictionary[key2] = 0.0;
				}
				dateTime = value3;
			}
			if (!_seriesMap.TryGetValue(value2, out value))
			{
				value = base.Series.FindByName(value2);
				_seriesMap[key] = value;
			}
			if (value != null)
			{
				double num = Convert.ToDouble(DataBinder.Eval(datum, "LatencyMs"));
				dictionary[value.Name] += num;
			}
			if (series != null)
			{
				double value4 = Convert.ToDouble(DataBinder.Eval(datum, "NumQueries"));
				dictionary[series.Name] = value4;
			}
		}
		if (dateTime.HasValue)
		{
			AddSeriesValuesToChart(dateTime.Value, dictionary);
		}
		_dataBound = true;
		stopwatch.Stop();
		ULS.SendTraceTag(1120211u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "HealthReport SubFlowQueryLatencyChart data binding time: {0} ms", stopwatch.ElapsedMilliseconds);
	}

	protected override void OnDataSourceViewChanged(object sender, EventArgs e)
	{
		base.OnDataSourceViewChanged(sender, e);
		_dataBound = false;
	}

	private void AddSeriesValuesToChart(DateTime logTime, Dictionary<string, double> seriesValues)
	{
		foreach (Series item in base.Series)
		{
			if (!seriesValues.TryGetValue(item.Name, out var value))
			{
				value = 0.0;
			}
			item.Points.AddXY(logTime.ToOADate(), value);
		}
	}
}
