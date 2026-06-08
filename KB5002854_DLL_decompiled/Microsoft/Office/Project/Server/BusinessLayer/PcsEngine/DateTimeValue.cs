using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class DateTimeValue : BaseValue
{
	[DataMember]
	public DateTime? data { get; internal set; }

	public DateTimeValue(DateTime? date)
	{
		data = date;
	}

	public override object GetData()
	{
		return data;
	}
}
