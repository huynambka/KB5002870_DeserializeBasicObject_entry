using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.OlapReportViews;

[Serializable]
public class OlapMember : ICloneable, IDiffable
{
	private string _name;

	private string _id;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	[XmlAttribute]
	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	protected virtual void CopyFrom(OlapMember element)
	{
		Name = element.Name;
		Id = element.Id;
	}

	public virtual object Clone()
	{
		OlapMember olapMember = new OlapMember();
		olapMember.CopyFrom(this);
		return olapMember;
	}

	public override string ToString()
	{
		return Name;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is OlapMember olapMember))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartMember_Name"), Name, olapMember.Name);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("OLAPChartMember_ID"), Id, olapMember.Id);
		return diffCollection;
	}
}
