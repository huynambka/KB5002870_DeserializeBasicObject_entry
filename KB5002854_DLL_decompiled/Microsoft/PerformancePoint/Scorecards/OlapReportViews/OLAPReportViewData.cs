using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.Analytics;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
[XmlRoot("OLAPReportView")]
public class OLAPReportViewData : IDiffable
{
	private RepositoryLocation _parentReportViewLoc = new RepositoryLocation();

	private static XmlSerializer OLAPReportViewDataSerializer = new XmlSerializer(typeof(OLAPReportViewData));

	[XmlAttribute]
	public string MeasureGroupName { get; set; }

	[XmlAttribute]
	public string Caption { get; set; }

	[XmlAttribute]
	public string Description { get; set; }

	[XmlElement]
	public OLAPQueryData QueryData { get; set; }

	[XmlElement]
	public QueryState QueryState { get; set; }

	[XmlElement]
	public string ReportViewData { get; set; }

	[XmlElement]
	public RepositoryLocation ParentReportViewLocation
	{
		get
		{
			return _parentReportViewLoc;
		}
		set
		{
			_parentReportViewLoc = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlIgnore]
	public DimensionCollection DimensionData { get; set; }

	[XmlAttribute]
	public string FormatDimensionUniqueName { get; set; }

	[XmlIgnore]
	public string FormatDimensionHierarchyUniqueName { get; set; }

	[XmlIgnore]
	public MemberCollection FormatDimensionMembers { get; set; }

	[XmlElement]
	public bool ShowInformationBar { get; set; }

	public static OLAPReportViewData Create(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			throw new ArgumentNullException("input");
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		using XmlReader xmlReader = XmlReader.Create(new StringReader(input), xmlReaderSettings);
		return OLAPReportViewDataSerializer.Deserialize(xmlReader) as OLAPReportViewData;
	}

	public static string Serialize(OLAPReportViewData data)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		using StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		OLAPReportViewDataSerializer.Serialize(textWriter, data);
		return stringBuilder.ToString();
	}

	protected virtual void CopyFrom(OLAPReportViewData element)
	{
		MeasureGroupName = element.MeasureGroupName;
		Caption = element.Caption;
		Description = element.Description;
		QueryData = ((element.QueryData != null) ? ((OLAPQueryData)element.QueryData.Clone()) : null);
		QueryState = ((element.QueryState != null) ? ((QueryState)element.QueryState.Clone()) : null);
		ReportViewData = element.ReportViewData;
		ParentReportViewLocation = element.ParentReportViewLocation;
		DimensionData = ((element.DimensionData != null) ? ((DimensionCollection)element.DimensionData.Clone()) : null);
		FormatDimensionUniqueName = element.FormatDimensionUniqueName;
		FormatDimensionHierarchyUniqueName = element.FormatDimensionHierarchyUniqueName;
		FormatDimensionMembers = ((element.FormatDimensionMembers != null) ? ((MemberCollection)element.FormatDimensionMembers.Clone()) : null);
		ShowInformationBar = element.ShowInformationBar;
	}

	public virtual object Clone()
	{
		OLAPReportViewData oLAPReportViewData = new OLAPReportViewData();
		oLAPReportViewData.CopyFrom(this);
		return oLAPReportViewData;
	}

	public override string ToString()
	{
		return Caption;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is OLAPReportViewData oLAPReportViewData))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPReportViewData_MeasureGroupName"), MeasureGroupName, oLAPReportViewData.MeasureGroupName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPReportViewData_Caption"), Caption, oLAPReportViewData.Caption);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPReportViewData_Description"), Description, oLAPReportViewData.Description);
		diffCollection.AddRange(QueryData.Diff(oLAPReportViewData.QueryData));
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPReportViewData_ParentReportViewLoc"), ParentReportViewLocation, oLAPReportViewData.ParentReportViewLocation);
		return diffCollection;
	}
}
