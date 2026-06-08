using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct DATABASEITEMID
{
	[DataMember]
	public string databaseId;

	[DataMember]
	public DateTime lastModifiedTime;
}
