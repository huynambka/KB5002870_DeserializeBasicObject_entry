using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class IncrementalAttribute<T> : IncrementalAttributeBase
{
	[DataMember]
	public T Value { get; set; }

	[DataMember]
	public override bool Changed { get; protected set; }

	public IncrementalAttribute()
	{
		Changed = false;
	}

	public IncrementalAttribute(T value)
	{
		Changed = true;
		Value = value;
	}

	public override object GetObjectValue()
	{
		if (!Changed)
		{
			throw new InvalidOperationException("Incremental value not present");
		}
		return Value;
	}
}
