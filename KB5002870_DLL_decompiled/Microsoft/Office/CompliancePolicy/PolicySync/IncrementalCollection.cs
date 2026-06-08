using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

[DataContract]
public sealed class IncrementalCollection<T> : IncrementalAttributeBase
{
	[DataMember]
	public IEnumerable<T> ChangedValues { get; set; }

	[DataMember]
	public IEnumerable<T> RemovedValues { get; set; }

	[DataMember]
	public override bool Changed { get; protected set; }

	public IncrementalCollection()
	{
		Changed = false;
	}

	public IncrementalCollection(IEnumerable<T> changedValues, IEnumerable<T> removedValues)
	{
		Changed = true;
		ChangedValues = changedValues;
		RemovedValues = removedValues;
	}

	public override object GetObjectValue()
	{
		if (!Changed)
		{
			throw new InvalidOperationException("Incremental value not present");
		}
		return ChangedValues;
	}
}
