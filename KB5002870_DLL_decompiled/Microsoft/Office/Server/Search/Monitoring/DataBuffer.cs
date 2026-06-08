using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DataBuffer
{
	internal const int QueryBufferSizeThreshold = 1000;

	[DataMember]
	public DateTime EventTime { get; set; }

	[DataMember]
	public Guid ApplicationId { get; set; }

	[DataMember]
	public string MachineName { get; set; }

	public virtual bool IsSizeGreaterThanThreshold => false;

	public DataBuffer()
	{
		EventTime = DateTime.UtcNow;
	}
}
