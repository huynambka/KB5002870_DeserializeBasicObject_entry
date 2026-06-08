using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class CustomReportView : ReportView, IDiffable
{
	private string customType;

	private string data;

	[XmlAttribute]
	public string CustomType
	{
		get
		{
			return customType;
		}
		set
		{
			customType = value;
		}
	}

	[XmlAttribute]
	public string Data
	{
		get
		{
			return data;
		}
		set
		{
			data = value;
		}
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is CustomReportView customReportView)
		{
			Data = customReportView.Data;
			CustomType = customReportView.CustomType;
		}
	}

	public override object Clone()
	{
		CustomReportView customReportView = new CustomReportView();
		customReportView.CopyFrom(this);
		return customReportView;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is CustomReportView customReportView))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("CustomReportView_Data_Name", Helper.GetCurrentUICulture()), Data, customReportView.Data);
		Helper.CheckDiff(diffCollection, Helper.GetString("CustomReportView_CustomType_Name", Helper.GetCurrentUICulture()), CustomType, customReportView.CustomType);
		return diffCollection;
	}
}
