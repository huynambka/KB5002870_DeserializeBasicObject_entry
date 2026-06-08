using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class MeasureCollectionDiscoverer
{
	private const string PLACEHOLDER_MEASURE_EXPRESSION = "1";

	private const string DefaultMeasureAnnotation = "DefaultMeasure";

	private const string denaliMeasureRefPrefix = "Measures.";

	private const string MEASURE_VISIBILITY_BOTH = "3";

	private const string MEASURE_NAME = "MEASURE_NAME";

	private const string MEASURE_UNIQUE_NAME = "MEASURE_UNIQUE_NAME";

	private const string MEASURE_VISIBILITY = "MEASURE_VISIBILITY";

	private const string MEASUREGROUP_NAME = "MEASUREGROUP_NAME";

	private const string DESCRIPTION = "DESCRIPTION";

	private const string EXPRESSION = "EXPRESSION";

	private const string MEASURE_IS_VISIBLE = "MEASURE_IS_VISIBLE";

	private const string REQUEST_TYPE_MEASURES = "MDSCHEMA_MEASURES";

	private const string REQUEST_TYPE_KPIS = "MDSCHEMA_KPIS";

	private const string KPI_NAME = "KPI_NAME";

	private const string KPI_CAPTION = "KPI_CAPTION";

	private const string KPI_DESCRIPTION = "KPI_DESCRIPTION";

	private const string KPI_DISPLAY_FOLDER = "KPI_DISPLAY_FOLDER";

	private const string KPI_STATUS_GRAPHIC = "KPI_STATUS_GRAPHIC";

	private const string KPI_TREND_GRAPHIC = "KPI_TREND_GRAPHIC";

	private const string KPI_WEIGHT = "KPI_WEIGHT";

	internal const string KPI_VALUE = "KPI_VALUE";

	internal const string KPI_GOAL = "KPI_GOAL";

	internal const string KPI_STATUS = "KPI_STATUS";

	internal const string KPI_TREND = "KPI_TREND";

	internal const string MDSCHEMA_COLUMN_CUBE_NAME = "CUBE_NAME";

	private const string MeasureRefPattern = "\\[Measures\\]\\.\\[(?<memberName>.+?)\\]$";

	private const string GroupMemberName = "memberName";

	private MdxScript script;

	private string defaultMeasureName;

	private DataModelingSandbox sandbox;

	private DataModelingSandboxAmo sandboxImpl;

	private Dictionary<string, DataRow> measuresDict;

	private Dictionary<string, DataRow> kpisDict;

	private Dictionary<string, DataRow> kpiSupportMeasureDict;

	public MeasureCollectionDiscoverer(MdxScript script, DataModelingSandboxAmo sandboxImpl)
	{
		this.sandboxImpl = sandboxImpl;
		sandbox = sandboxImpl.Sandbox;
		defaultMeasureName = this.sandboxImpl.DefaultMeasureName;
		measuresDict = new Dictionary<string, DataRow>();
		kpisDict = new Dictionary<string, DataRow>();
		kpiSupportMeasureDict = new Dictionary<string, DataRow>();
		this.script = script;
		Refresh();
	}

	public string GetMeasureTable(string measureName)
	{
		try
		{
			return measuresDict[measureName]["MEASUREGROUP_NAME"] as string;
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
	}

	public string GetKpiTable(string measureName)
	{
		try
		{
			return kpisDict[measureName]["MEASUREGROUP_NAME"] as string;
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
	}

	public bool GetMeasureVisible(string measureName)
	{
		try
		{
			bool? flag = measuresDict[measureName]["MEASURE_IS_VISIBLE"] as bool?;
			return flag.HasValue && flag.Value;
		}
		catch (KeyNotFoundException)
		{
			return false;
		}
	}

	public string GetMeasureDescription(string measureName)
	{
		try
		{
			return measuresDict[measureName]["DESCRIPTION"] as string;
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
	}

	public string GetKpiDescription(string measureName)
	{
		try
		{
			return kpisDict[measureName]["KPI_DESCRIPTION"] as string;
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
	}

	public string GetMeasureExpression(string measureName)
	{
		try
		{
			return measuresDict[measureName]["EXPRESSION"] as string;
		}
		catch (KeyNotFoundException)
		{
			return null;
		}
	}

	public IList<string> GetMeasureNames()
	{
		List<string> list = new List<string>(measuresDict.Count);
		foreach (string key in measuresDict.Keys)
		{
			list.Add(key);
		}
		return list;
	}

	public bool HasKpi(string measureName)
	{
		return kpisDict.ContainsKey(measureName);
	}

	public IList<string> GetKPINames()
	{
		List<string> list = new List<string>(kpisDict.Count);
		foreach (string key in kpisDict.Keys)
		{
			list.Add(key);
		}
		return list;
	}

	public IList<MdxSupportMeasure> GetKPIMDXSupportMeasures(string kpiName)
	{
		List<MdxSupportMeasure> list = new List<MdxSupportMeasure>();
		list.Add(GetMDXSupportMeasure(kpiName, "KPI_GOAL"));
		list.Add(GetMDXSupportMeasure(kpiName, "KPI_STATUS"));
		return list;
	}

	public MdxSupportKpi GetKPIMDXSupportKpi(string kpiName)
	{
		MdxSupportKpi mdxSupportKpi = new MdxSupportKpi();
		mdxSupportKpi.StatusGraphic = kpisDict[kpiName]["KPI_STATUS_GRAPHIC"] as string;
		mdxSupportKpi.TrendGraphic = kpisDict[kpiName]["KPI_TREND_GRAPHIC"] as string;
		mdxSupportKpi.Goal = GetMdxSupportMeasureExpression(kpiName, "KPI_GOAL");
		mdxSupportKpi.Status = GetMdxSupportMeasureExpression(kpiName, "KPI_STATUS");
		return mdxSupportKpi;
	}

	public string GetMdxSupportMeasureDescription(string kpiName, string supportType)
	{
		return GetMdxSupportMeasureMetadata(kpiName, supportType, "DESCRIPTION");
	}

	public void Refresh()
	{
		ClearCaches();
		DiscoverMeasuresMetadata();
	}

	private void ClearCaches()
	{
		measuresDict.Clear();
		kpisDict.Clear();
		kpiSupportMeasureDict.Clear();
	}

	private void DiscoverMeasuresMetadata()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		string modelName = sandbox.ModelName;
		AdomdRestrictionCollection val = new AdomdRestrictionCollection();
		val.Add("MEASURE_VISIBILITY", (object)"3");
		val.Add("CUBE_NAME", (object)modelName);
		AdomdRestrictionCollection val2 = new AdomdRestrictionCollection();
		val2.Add("CUBE_NAME", (object)modelName);
		DataSet dataSet;
		DataSet dataSet2;
		using (new GeminiAdomdCommand())
		{
			try
			{
				dataSet = sandbox.AdomdConnectionManager.GetSchemaDataSet("MDSCHEMA_MEASURES", val);
				dataSet2 = sandbox.AdomdConnectionManager.GetSchemaDataSet("MDSCHEMA_KPIS", val2);
			}
			catch (AdomdConnectionException)
			{
				dataSet = null;
				dataSet2 = null;
			}
		}
		if (dataSet == null || dataSet.Tables == null || dataSet.Tables.Count != 1 || dataSet2 == null || dataSet2.Tables == null || dataSet2.Tables.Count != 1)
		{
			return;
		}
		DataTable dataTable = dataSet.Tables[0];
		DataTable dataTable2 = dataSet2.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			string key = row["MEASURE_NAME"] as string;
			string text = row["MEASURE_UNIQUE_NAME"] as string;
			if (!IsDefaultMeasure(row))
			{
				if (!IsKpiSupportMeasure(script, text))
				{
					measuresDict.Add(key, row);
				}
				else
				{
					kpiSupportMeasureDict.Add(text, row);
				}
			}
		}
		foreach (DataRow row2 in dataTable2.Rows)
		{
			string key2 = row2["KPI_NAME"] as string;
			kpisDict.Add(key2, row2);
		}
	}

	private MdxSupportMeasure GetMDXSupportMeasure(string kpiName, string columnName)
	{
		string mdxSupportMeasureName = GetMdxSupportMeasureName(kpiName, columnName);
		string mdxSupportMeasureExpression = GetMdxSupportMeasureExpression(kpiName, columnName);
		return new MdxSupportMeasure(mdxSupportMeasureName, mdxSupportMeasureExpression);
	}

	private string GetMdxSupportMeasureName(string kpiName, string supportType)
	{
		return GetMdxSupportMeasureMetadata(kpiName, supportType, "MEASURE_NAME");
	}

	private string GetMdxSupportMeasureExpression(string kpiName, string supportType)
	{
		return GetMdxSupportMeasureMetadata(kpiName, supportType, "EXPRESSION");
	}

	private string GetMdxSupportMeasureMetadata(string kpiName, string supportType, string fieldName)
	{
		string key = kpisDict[kpiName][supportType] as string;
		return kpiSupportMeasureDict[key][fieldName] as string;
	}

	private bool IsKpiSupportMeasure(MdxScript script, string uniqueName)
	{
		if (sandbox.ClientCompatLevel == 100)
		{
			return false;
		}
		Regex regex = new Regex("\\[Measures\\]\\.\\[(?<memberName>.+?)\\]$");
		Match match = regex.Match(uniqueName);
		string value = match.Groups["memberName"].Value;
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}]", value);
		value = SandboxNameValidators.RevertEscapedCharacters(value, ']');
		CalculationProperty calculationProperty = DMMeasureCollectionReader.GetCalculationProperty(script, text);
		if (calculationProperty == null)
		{
			text = string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Measures.", text);
			calculationProperty = DMMeasureCollectionReader.GetCalculationProperty(script, text);
		}
		if (calculationProperty != null && ((ModelComponent)calculationProperty).Annotations.Contains("Type") && ((ModelComponent)calculationProperty).Annotations["Type"].Value != null)
		{
			string value2 = ((ModelComponent)calculationProperty).Annotations["Type"].Value.Value;
			return string.CompareOrdinal(value2, "SupportMdx") == 0;
		}
		return false;
	}

	private bool IsDefaultMeasure(DataRow measureRow)
	{
		string text = measureRow["EXPRESSION"] as string;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		string strB = measureRow["MEASURE_NAME"] as string;
		if (string.CompareOrdinal(defaultMeasureName, strB) == 0)
		{
			return true;
		}
		string value = measureRow["MEASUREGROUP_NAME"] as string;
		if (string.CompareOrdinal(text, "1") == 0 && string.IsNullOrEmpty(value))
		{
			return true;
		}
		return false;
	}
}
