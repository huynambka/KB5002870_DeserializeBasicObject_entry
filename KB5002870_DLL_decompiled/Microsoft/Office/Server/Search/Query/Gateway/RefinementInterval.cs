using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Query.Gateway;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[KnownType(typeof(DateRefinementInterval))]
[KnownType(typeof(NumericRefinementInterval))]
public abstract class RefinementInterval : ICloneable
{
	[DataMember]
	public string CustomValue { get; set; }

	[DataMember]
	public abstract IComparable Lower { get; set; }

	[DataMember]
	public abstract IComparable Upper { get; set; }

	public abstract bool Contains(RefinementInterval interval);

	public abstract object Clone();
}
