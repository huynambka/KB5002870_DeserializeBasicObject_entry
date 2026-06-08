using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[DataContract]
internal struct TermReference
{
	[DataMember]
	internal Guid Id;

	internal TermReference(Guid id)
	{
		Id = id;
	}
}
