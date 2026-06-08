using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[DataContract]
internal struct SiteCollectionReference
{
	[DataMember]
	internal Guid Id;

	internal SiteCollectionReference(Guid id)
	{
		Id = id;
	}
}
