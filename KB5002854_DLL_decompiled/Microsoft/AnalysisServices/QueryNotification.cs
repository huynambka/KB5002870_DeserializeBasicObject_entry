using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("7642048A-96D8-4051-8ADE-9FC7AD74D3D6")]
public class QueryNotification : ICloneable
{
	private string query;

	[XmlElement(IsNullable = false)]
	public string Query
	{
		get
		{
			return query;
		}
		set
		{
			query = value;
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public QueryNotification()
	{
	}

	public QueryNotification(string query)
	{
		Query = query;
	}

	public QueryNotification CopyTo(QueryNotification obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Query = Query;
		return obj;
	}

	public virtual QueryNotification Clone()
	{
		return CopyTo(new QueryNotification());
	}
}
