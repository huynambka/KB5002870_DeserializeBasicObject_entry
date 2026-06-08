using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.OlapReportViews;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ReportView : FirstClassElement, IParameterPoint, ICloneable, IDiffable, IEquatable<ReportView>, IWebPluggableView, ICustomizableFCO
{
	private static Dictionary<string, string> nativeReportViews;

	private bool renderClientSide = true;

	private RepositoryLocation scorecardLocation = new RepositoryLocation();

	private Guid configuredViewId;

	private readonly EndPointCollection endPoints = new EndPointCollection();

	private readonly ParameterDefinitionCollection beginPoints = new ParameterDefinitionCollection();

	private string rendererClassName;

	[XmlAttribute]
	public string TypeName { get; set; }

	[XmlAttribute]
	public bool RenderClientSide
	{
		get
		{
			return renderClientSide;
		}
		set
		{
			renderClientSide = value;
		}
	}

	[XmlElement]
	public RepositoryLocation ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			scorecardLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public Guid ConfiguredViewId
	{
		get
		{
			return configuredViewId;
		}
		set
		{
			configuredViewId = value;
		}
	}

	[XmlElement]
	public virtual string CustomData { get; set; }

	[XmlAttribute]
	public virtual string SubTypeId
	{
		get
		{
			return TypeName;
		}
		set
		{
			TypeName = value;
		}
	}

	[XmlArray]
	public EndPointCollection EndPoints => endPoints;

	[XmlArray]
	public ParameterDefinitionCollection BeginPoints => beginPoints;

	[XmlAttribute]
	public virtual string RendererClassName
	{
		get
		{
			if (IsNativeFCO(SubTypeId))
			{
				return nativeReportViews[SubTypeId];
			}
			return rendererClassName;
		}
		set
		{
			rendererClassName = value;
		}
	}

	static ReportView()
	{
		nativeReportViews = new Dictionary<string, string>();
		AssemblyName name = typeof(ReportView).Assembly.GetName();
		string text = name.Version.ToString();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] publicKeyToken = name.GetPublicKeyToken();
		byte[] array = publicKeyToken;
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "Microsoft.PerformancePoint.Scorecards.ServerRendering, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
		{
			text,
			stringBuilder.ToString()
		});
		string format = "Microsoft.PerformancePoint.{0}, {1}";
		nativeReportViews.Add("DecompositionTree", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Analytics.ServerRendering.Reports.Analytics.AnalyticDecomp.AnalyticDecompCtrl", text2 }));
		nativeReportViews.Add("AnalyticChart", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Analytics.ServerRendering.Reports.Analytics.AnalyticChart.AnalyticChartViewCtrl", text2 }));
		nativeReportViews.Add("OLAPGrid", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Analytics.ServerRendering.OlapGridWebControl", text2 }));
		nativeReportViews.Add("OlapMetadata", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Analytics.ServerRendering.OlapCubeMetadata", text2 }));
		nativeReportViews.Add("OLAPDrillThrough", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Analytics.ServerRendering.OlapDrillThroughCtrl", text2 }));
		nativeReportViews.Add("PivotChart", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("PivotTable", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("Spreadsheet", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("SqlReport", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("StrategyMap", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("TrendAnalysisChart", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("Url", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("PasPage", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ReportViewControl", text2 }));
		nativeReportViews.Add("ExcelServices", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.ExcelServicesReportView", text2 }));
		nativeReportViews.Add("KpiDetails", string.Format(CultureInfo.InvariantCulture, format, new object[2] { "Scorecards.ServerRendering.KpiDetailsCtrl", text2 }));
	}

	public ReportView()
	{
		base.ContentType = FCOContentType.PpsReportView;
	}

	public static ReportView CreateNew()
	{
		return new ReportView();
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is ReportView reportView)
		{
			TypeName = reportView.TypeName;
			RenderClientSide = reportView.RenderClientSide;
			ScorecardLocation = reportView.ScorecardLocation;
			ConfiguredViewId = reportView.ConfiguredViewId;
			CustomData = reportView.CustomData;
			RendererClassName = reportView.RendererClassName;
			EndPoints.Clear();
			EndPoints.AddRange(reportView.EndPoints.Clone() as EndPointCollection);
			BeginPoints.Clear();
			beginPoints.AddRange(reportView.BeginPoints.Clone() as ParameterDefinitionCollection);
		}
	}

	public override object Clone()
	{
		ReportView reportView = new ReportView();
		reportView.CopyFrom(this);
		return reportView;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ReportView reportView))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_TypeName"), TypeName, reportView.TypeName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_RenderClientSide"), RenderClientSide, reportView.RenderClientSide);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_ScorecardLocation"), ScorecardLocation, reportView.ScorecardLocation);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_ConfiguredViewId"), ConfiguredViewId, reportView.ConfiguredViewId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_RendererClassName"), RendererClassName, reportView.RendererClassName);
		string text = CustomData;
		string text2 = reportView.CustomData;
		if (TypeName == "StrategyMap")
		{
			text = ((CustomData == null) ? null : CustomData.Replace("\r\n", string.Empty));
			text2 = ((reportView.CustomData == null) ? null : reportView.CustomData.Replace("\r\n", string.Empty));
			if (text != null)
			{
				string text3 = text.Replace("\n", string.Empty);
				text = text3;
			}
			if (text2 != null)
			{
				string text4 = text2.Replace("\n", string.Empty);
				text2 = text4;
			}
		}
		if (text != null && text2 != null && !string.Equals(text, text2))
		{
			text = ((CustomData == null) ? null : CustomData.Replace("\r", string.Empty));
			Helper.CheckDiff(diffCollection, ClientResources.GetString("ReportView_CustomData"), text, text2);
		}
		else if (text != null && text2 == null)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("ReportView_CustomData"), ClientResources.GetString("ReportView_CustomData_Description"), ClientResources.GetString("NewValueMissing")));
		}
		else if (text == null && text2 != null)
		{
			diffCollection.Add(new Diff(ClientResources.GetString("ReportView_CustomData"), ClientResources.GetString("OldValueMissing"), ClientResources.GetString("ReportView_CustomData_Description")));
		}
		if (BeginPoints != null && reportView.BeginPoints != null)
		{
			diffCollection.AddRange(BeginPoints.Diff(reportView.BeginPoints));
		}
		if (EndPoints != null && reportView.EndPoints != null)
		{
			diffCollection.AddRange(EndPoints.Diff(reportView.EndPoints));
		}
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		if (IsAnalyticReport())
		{
			ValidateAnalyticReport();
		}
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		if (IsAnalyticReport())
		{
			OLAPReportViewData olapReportViewData = GetOlapReportViewData();
			if (olapReportViewData != null)
			{
				RepositoryLocation item = null;
				if (olapReportViewData.QueryState != null && olapReportViewData.QueryState.IsEnabled)
				{
					item = olapReportViewData.QueryState.DataSourceLocation;
				}
				else if (olapReportViewData.QueryData != null)
				{
					item = olapReportViewData.QueryData.DataSourceLocation;
				}
				if (!RepositoryLocation.IsNullOrEmpty(item) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		else if (IsStrategyMapReport() && !RepositoryLocation.IsNullOrEmpty(scorecardLocation))
		{
			list.Add(scorecardLocation);
		}
		return list;
	}

	public virtual void InitBeginPoints()
	{
		beginPoints.Clear();
	}

	public virtual void InitEndPoints()
	{
		InitEndPoints(null);
	}

	public virtual void InitEndPoints(Cube cubeMetaData)
	{
		endPoints.Clear();
		if (TypeName == "KpiDetails")
		{
			endPoints.Add(new EndPoint(Constants.EndPoint_ScorecardCell, ClientResources.GetString("EndPoint_ScorecardCell")));
		}
		else if (TypeName == "Url")
		{
			endPoints.Add(new EndPoint(Constants.EndPoint_URL, ClientResources.GetString("EndPoint_URL"), acceptsMultipleFilterLinks: true));
		}
		else if (IsStrategyMapReport())
		{
			endPoints.Add(new EndPoint(Constants.EndPoint_Page, ClientResources.GetString("EndPoint_Page"), acceptsMultipleFilterLinks: true));
		}
		else if (IsAnalyticReport())
		{
			if (!HasCustomData())
			{
				return;
			}
			OLAPReportViewData olapReportViewData = GetOlapReportViewData();
			if (olapReportViewData.QueryState != null && olapReportViewData.QueryState.IsEnabled)
			{
				string[] array = new string[olapReportViewData.QueryState.HierarchyCount];
				olapReportViewData.QueryState.Hierarchies(array);
				string[] array2 = array;
				foreach (string text in array2)
				{
					string displayName = text;
					if (cubeMetaData != null)
					{
						Hierarchy hierarchy = cubeMetaData.GetHierarchy(text);
						if (hierarchy != null)
						{
							Dimension dimension = cubeMetaData.Dimensions[hierarchy.DimensionUniqueName];
							displayName = ((dimension == null) ? hierarchy.DisplayName : Helper.GenerateHierarchyCaption(dimension.DisplayName, hierarchy.DisplayName, genShort: false));
						}
					}
					endPoints.Add(new EndPoint(text, displayName));
				}
			}
			else if (olapReportViewData.QueryData != null)
			{
				olapReportViewData.QueryData.Parameters.ForEach(delegate(OlapQueryParameter parameter)
				{
					endPoints.Add(new EndPoint(parameter.Name, parameter.Name));
				});
			}
		}
		else if (TypeName == "PasPage")
		{
			endPoints.Add(new EndPoint(Constants.EndPoint_PASParameter, ClientResources.GetString("EndPoint_PASParameter"), acceptsMultipleFilterLinks: true));
		}
		else
		{
			if (!(TypeName == "ExcelServices") || !HasCustomData())
			{
				return;
			}
			endPoints.Clear();
			endPoints.Add(new EndPoint(Constants.EndPoint_ItemName, Helper.GetString("ItemName", Helper.GetCurrentUICulture())));
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(ExcelServicesData));
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			ExcelServicesData excelServicesData;
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(CustomData), xmlReaderSettings))
			{
				excelServicesData = (ExcelServicesData)xmlSerializer.Deserialize(xmlReader);
			}
			foreach (string key in excelServicesData.WorkbookParameters.Keys)
			{
				endPoints.Add(new EndPoint(key, key));
			}
		}
	}

	public bool Equals(ReportView other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}

	public bool HasCustomData()
	{
		return !string.IsNullOrEmpty(CustomData);
	}

	public bool IsAnalyticReport()
	{
		if (!string.Equals(TypeName, "OLAPGrid", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(TypeName, "AnalyticChart", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public bool IsAnalyticChartReport()
	{
		return string.Equals(TypeName, "AnalyticChart", StringComparison.OrdinalIgnoreCase);
	}

	public bool IsStrategyMapReport()
	{
		return string.Equals(TypeName, "StrategyMap", StringComparison.OrdinalIgnoreCase);
	}

	public OLAPReportViewData GetOlapReportViewData()
	{
		OLAPReportViewData result = null;
		if (HasCustomData())
		{
			result = OLAPReportViewData.Create(CustomData);
		}
		return result;
	}

	public void SetOlapReportViewData(OLAPReportViewData data)
	{
		CustomData = OLAPReportViewData.Serialize(data);
	}

	public StrategyMapViewData GetStrategyMapViewData()
	{
		StrategyMapViewData result = null;
		if (HasCustomData())
		{
			result = StrategyMapViewData.Create(CustomData);
		}
		return result;
	}

	public void SetStrategyMapViewData(StrategyMapViewData data)
	{
		CustomData = StrategyMapViewData.Serialize(data);
	}

	public void SetAnalyticReportCaption(string caption)
	{
		if (string.IsNullOrEmpty(caption))
		{
			throw new ArgumentNullException("caption");
		}
		OLAPReportViewData olapReportViewData = GetOlapReportViewData();
		if (olapReportViewData != null)
		{
			if (string.Equals(olapReportViewData.Caption, caption, StringComparison.Ordinal))
			{
				olapReportViewData.Caption = caption;
			}
			SetOlapReportViewData(olapReportViewData);
		}
	}

	public void SetAnalyticReportParentId(RepositoryLocation parentLocation)
	{
		if (parentLocation == null)
		{
			throw new ArgumentNullException("parentLocation");
		}
		OLAPReportViewData olapReportViewData = GetOlapReportViewData();
		if (olapReportViewData != null)
		{
			olapReportViewData.ParentReportViewLocation = parentLocation;
			SetOlapReportViewData(olapReportViewData);
		}
	}

	public string GetTypeDisplayName()
	{
		return TypeName switch
		{
			"StrategyMap" => ClientResources.GetString("StrategyMapReportView_Name"), 
			"Url" => ClientResources.GetString("UrlReportView_Name"), 
			"SqlReport" => ClientResources.GetString("SqlReportView_Name"), 
			"AnalyticChart" => ClientResources.GetString("OlapChartReportView_Name"), 
			"OLAPGrid" => ClientResources.GetString("OlapGridReportView_Name"), 
			"PasPage" => ClientResources.GetString("PasReportView_Name"), 
			"ExcelServices" => ClientResources.GetString("ExcelServicesReportView_Name"), 
			"KpiDetails" => ClientResources.GetString("KPIDetails_Name"), 
			_ => ClientResources.GetString("CustomReportView_Name"), 
		};
	}

	private void ValidateAnalyticReport()
	{
		try
		{
			OLAPReportViewData olapReportViewData = GetOlapReportViewData();
			if (olapReportViewData.QueryData == null)
			{
				throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), new object[3]
				{
					"QueryData",
					GetType(),
					Location
				}), ErrorCode.InvalidReportView);
			}
			if (olapReportViewData.QueryData.TokenizedMDX != null)
			{
				Helper.ValidateStringFieldLength(olapReportViewData.QueryData.TokenizedMDX, "TokenizedMDX", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), ErrorCode.InvalidReportView, Constants.ReallyLongTextLength);
			}
			if (olapReportViewData.QueryData.Parameters != null && olapReportViewData.QueryData.Parameters.Count > 0)
			{
				Helper.ValidateIntField(olapReportViewData.QueryData.Parameters.Count, 0, 0, Constants.MaxAnalyticMdxParameters, "MDX Parameter Count", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), ErrorCode.InvalidReportView);
				foreach (OlapQueryParameter parameter in olapReportViewData.QueryData.Parameters)
				{
					Helper.ValidateStringFieldLength(parameter.Name, "MDX Parameter", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), ErrorCode.InvalidReportView, Constants.TextLength);
					Helper.ValidateStringFieldLength(parameter.DefaultValue, "MDX Parameter", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), ErrorCode.InvalidReportView, Constants.TextLength);
				}
			}
			if (IsAnalyticChartReport())
			{
				if (olapReportViewData.ReportViewData == null)
				{
					throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), new object[3]
					{
						"ReportViewData",
						GetType(),
						Location
					}), ErrorCode.InvalidReportView);
				}
				XmlSerializer serializer = new XmlSerializer(typeof(AnalyticChartReportViewData));
				AnalyticChartReportViewData analyticChartReportViewData = (AnalyticChartReportViewData)DeserializeFromString(serializer, olapReportViewData.ReportViewData);
				if (analyticChartReportViewData == null)
				{
					throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), new object[3]
					{
						"AnalyticChartViewCtrl",
						GetType(),
						Location
					}), ErrorCode.InvalidReportView);
				}
			}
			else if ("OLAPGrid" == TypeName && olapReportViewData.ReportViewData != null)
			{
				XmlSerializer serializer2 = new XmlSerializer(typeof(AnalyticGridReportViewData));
				AnalyticGridReportViewData analyticGridReportViewData = (AnalyticGridReportViewData)DeserializeFromString(serializer2, olapReportViewData.ReportViewData);
				if (analyticGridReportViewData == null)
				{
					throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidFirstClassElementField"), new object[3]
					{
						"OLAPGridView",
						GetType(),
						Location
					}), ErrorCode.InvalidReportView);
				}
			}
		}
		catch (BpmException)
		{
			throw;
		}
		catch (Exception)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidFirstClassElement"), new object[2]
			{
				GetType(),
				Location
			}), ErrorCode.InvalidReportView);
		}
	}

	public static bool IsNativeFCO(string subTypeId)
	{
		if (!string.IsNullOrEmpty(subTypeId))
		{
			return nativeReportViews.ContainsKey(subTypeId);
		}
		return false;
	}

	public static string GetRendererClassForNativeFCO(string subTypeId)
	{
		if (IsNativeFCO(subTypeId))
		{
			return nativeReportViews[subTypeId];
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("CustomizableFCO_SubTypeIsNotANativeFCO"), new object[1] { subTypeId }));
	}

	private static object DeserializeFromString(XmlSerializer serializer, string xmlString)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString), xmlReaderSettings);
		return serializer.Deserialize(xmlReader);
	}
}
