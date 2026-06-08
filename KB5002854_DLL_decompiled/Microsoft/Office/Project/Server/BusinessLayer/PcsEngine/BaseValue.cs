using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
[KnownType(typeof(AssignedResourcesValue))]
[KnownType(typeof(BooleanValue))]
[KnownType(typeof(CreateAssignmentValue))]
[KnownType(typeof(CreateLinkValue))]
[KnownType(typeof(CreateResourceValue))]
[KnownType(typeof(CreateTaskValue))]
[KnownType(typeof(DateTimeValue))]
[KnownType(typeof(DateValue))]
[KnownType(typeof(DeleteEntityValue))]
[KnownType(typeof(DoubleValue))]
[KnownType(typeof(DurationValue))]
[KnownType(typeof(FreeformDateTimeValue))]
[KnownType(typeof(FreeformSecondsValue))]
[KnownType(typeof(FreeformValue))]
[KnownType(typeof(GuidValue))]
[KnownType(typeof(LinkValue))]
[KnownType(typeof(LongValue))]
[KnownType(typeof(LookUpTableValue))]
[KnownType(typeof(MoteTaskValue))]
[KnownType(typeof(PeriodValue))]
[KnownType(typeof(SecondsValue))]
[KnownType(typeof(StringValue))]
public class BaseValue
{
	public virtual bool Simple => true;

	public virtual object GetData()
	{
		return null;
	}
}
