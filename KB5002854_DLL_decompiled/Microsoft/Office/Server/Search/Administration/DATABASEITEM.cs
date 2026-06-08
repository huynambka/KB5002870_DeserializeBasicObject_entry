using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct DATABASEITEM
{
	[DataMember]
	public string databaseId;

	[DataMember]
	public DateTime lastModifiedTime;

	[DataMember]
	public string displayUrl;

	[DataMember]
	public SecurityDescriptor securityDesc;
}
