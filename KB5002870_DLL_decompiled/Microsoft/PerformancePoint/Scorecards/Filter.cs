using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Filter : FirstClassElement, ICloneable, IDiffable, IEquatable<Filter>, IParameterPoint, IWebPluggableView, ICustomizableFCO
{
	private static readonly string DataSourceTypeId;

	public static readonly string UniqueDataSourceTypeId;

	private static Dictionary<string, string> nativeFiltersRenderers;

	private static List<string> nativeFilters;

	private ParameterDefinitionCollection beginPoints = new ParameterDefinitionCollection();

	private RepositoryLocation dataSourceLocation = new RepositoryLocation();

	private EndPointCollection endPoints = new EndPointCollection();

	private bool readOnly;

	private FilterSelectionMode selectionMode;

	private string visualization;

	private string rendererClassName;

	[XmlArray]
	public ParameterDefinitionCollection BeginPoints => beginPoints;

	[XmlElement]
	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return dataSourceLocation;
		}
		set
		{
			dataSourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement]
	public virtual string CustomData { get; set; }

	[XmlAttribute]
	public virtual string SubTypeId
	{
		get
		{
			if (Properties[UniqueDataSourceTypeId] != null)
			{
				return ((BpmPropertyText)Properties[UniqueDataSourceTypeId]).Text;
			}
			return string.Empty;
		}
		set
		{
			if (Properties[UniqueDataSourceTypeId] == null)
			{
				BpmPropertyText bpmPropertyText = new BpmPropertyText();
				bpmPropertyText.UniqueName = UniqueDataSourceTypeId;
				Properties.Add(bpmPropertyText);
			}
			((BpmPropertyText)Properties[UniqueDataSourceTypeId]).Text = value;
		}
	}

	[XmlArray]
	public EndPointCollection EndPoints => endPoints;

	[XmlAttribute]
	public bool ReadOnly
	{
		get
		{
			return readOnly;
		}
		set
		{
			readOnly = value;
		}
	}

	[XmlAttribute]
	public FilterSelectionMode SelectionMode
	{
		get
		{
			return selectionMode;
		}
		set
		{
			selectionMode = value;
		}
	}

	[XmlAttribute]
	public string Visualization
	{
		get
		{
			return visualization;
		}
		set
		{
			visualization = value;
		}
	}

	[XmlAttribute]
	public virtual string RendererClassName
	{
		get
		{
			if (IsNativeFCO(SubTypeId))
			{
				return nativeFiltersRenderers[Visualization];
			}
			return rendererClassName;
		}
		set
		{
			rendererClassName = value;
		}
	}

	static Filter()
	{
		DataSourceTypeId = "DataSourceType";
		UniqueDataSourceTypeId = BpmProperty.CreateInternalPropertyUniqueName(DataSourceTypeId);
		nativeFiltersRenderers = new Dictionary<string, string>();
		nativeFilters = new List<string>();
		nativeFilters.Add("FixedValues");
		nativeFilters.Add("MDXQuery");
		nativeFilters.Add("MemberSelection");
		nativeFilters.Add("NamedSets");
		nativeFilters.Add("TimeIntelligence");
		nativeFilters.Add("TimeIntelligencePostFormula");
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
		string format = "Microsoft.PerformancePoint.Scorecards.ServerRendering.{0}, {1}";
		nativeFiltersRenderers.Add(FilterVisualization.SingleSelectList.ToString(), string.Format(CultureInfo.InvariantCulture, format, new object[2] { "SingleSelectDropDownControl", text2 }));
		nativeFiltersRenderers.Add(FilterVisualization.SingleSelectTree.ToString(), string.Format(CultureInfo.InvariantCulture, format, new object[2] { "SingleSelectTreeViewControl", text2 }));
		nativeFiltersRenderers.Add(FilterVisualization.MultiSelectTree.ToString(), string.Format(CultureInfo.InvariantCulture, format, new object[2] { "MultiSelectTreeViewControl", text2 }));
		nativeFiltersRenderers.Add(FilterVisualization.TimeIntelligenceCalendar.ToString(), string.Format(CultureInfo.InvariantCulture, format, new object[2] { "TimeIntelligenceCalendarControl", text2 }));
	}

	public Filter()
	{
		base.ContentType = FCOContentType.PpsFilter;
	}

	public virtual void InitBeginPoints()
	{
		beginPoints.Clear();
	}

	public virtual void InitEndPoints()
	{
		endPoints.Clear();
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		if (!RepositoryLocation.IsNullOrEmpty(dataSourceLocation))
		{
			list.Add(dataSourceLocation);
		}
		return list;
	}

	public static Filter CreateNew()
	{
		return new Filter();
	}

	public static bool IsNativeFCO(string subTypeId)
	{
		if (!string.IsNullOrEmpty(subTypeId))
		{
			return nativeFilters.Contains(subTypeId);
		}
		return true;
	}

	public static string GetRendererClassForNativeFCO(string subTypeId)
	{
		if (IsNativeFCO(subTypeId))
		{
			return nativeFiltersRenderers[FilterVisualization.SingleSelectList.ToString()];
		}
		throw new ArgumentException(string.Format(Helper.GetCurrentUICulture(), ClientResources.GetString("CustomizableFCO_SubTypeIsNotANativeFCO"), new object[1] { subTypeId }));
	}

	public override object Clone()
	{
		Filter filter = new Filter();
		filter.CopyFrom(this);
		return filter;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Filter filter)
		{
			beginPoints = (ParameterDefinitionCollection)filter.BeginPoints.Clone();
			dataSourceLocation = filter.dataSourceLocation;
			endPoints = (EndPointCollection)filter.EndPoints.Clone();
			readOnly = filter.readOnly;
			selectionMode = filter.selectionMode;
			CustomData = filter.CustomData;
			SubTypeId = filter.SubTypeId;
			RendererClassName = filter.RendererClassName;
			visualization = filter.visualization;
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (oldValue == null)
		{
			return new DiffCollection();
		}
		if (!(oldValue is Filter))
		{
			throw new NotSupportedException();
		}
		if (!(oldValue is Filter filter))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_ReadOnly", Helper.GetCurrentUICulture()), ReadOnly, filter.ReadOnly);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_SelectionMode", Helper.GetCurrentUICulture()), SelectionMode, filter.SelectionMode);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_Visualization", Helper.GetCurrentUICulture()), Visualization, filter.Visualization);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_SubTypeId", Helper.GetCurrentUICulture()), SubTypeId, filter.SubTypeId);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_CustomData", Helper.GetCurrentUICulture()), CustomData, filter.CustomData);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_RendererClassName", Helper.GetCurrentUICulture()), RendererClassName, filter.RendererClassName);
		Helper.CheckDiff(diffCollection, Helper.GetString("ParameterUIElement_DataSourceLocation", Helper.GetCurrentUICulture()), DataSourceLocation, filter.DataSourceLocation);
		diffCollection.AddRange(BeginPoints.Diff(filter.BeginPoints));
		return diffCollection;
	}

	public bool Equals(Filter other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}
}
