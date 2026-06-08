using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class FreeformDateTimeValue : BaseValue
{
	[DataMember]
	public DateTime? data { get; internal set; }

	[DataMember]
	public string text { get; internal set; }

	public override bool Simple => false;

	public FreeformDateTimeValue(DateTime? date, string text)
	{
		data = date;
		this.text = text;
	}
}
