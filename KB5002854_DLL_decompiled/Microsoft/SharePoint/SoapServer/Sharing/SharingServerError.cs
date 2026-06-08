using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SharingServerError", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SharingServerError
{
	[DataMember(IsRequired = true)]
	public int ErrorCode { get; set; }

	[DataMember(IsRequired = false)]
	public string ServerData { get; set; }

	[DataMember(IsRequired = false)]
	public string MachineName { get; set; }

	public SharingServerError(int code)
	{
		ErrorCode = code;
		MachineName = Environment.MachineName;
	}
}
