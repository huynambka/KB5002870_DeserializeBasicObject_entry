using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Monitoring;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryErrorDataBuffer : DataBuffer
{
	[DataMember]
	public List<VerboseQueryErrorDataBuffer> VerboseQueryTimings = new List<VerboseQueryErrorDataBuffer>();

	public override bool IsSizeGreaterThanThreshold
	{
		get
		{
			if (VerboseQueryTimings.Count >= 1000)
			{
				return true;
			}
			return false;
		}
	}
}
