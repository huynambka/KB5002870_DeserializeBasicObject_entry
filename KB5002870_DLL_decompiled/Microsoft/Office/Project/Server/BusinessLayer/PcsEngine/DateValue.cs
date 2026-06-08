using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class DateValue : FreeformValue
{
	public DateValue(string text, long data)
		: base(text, data)
	{
	}
}
