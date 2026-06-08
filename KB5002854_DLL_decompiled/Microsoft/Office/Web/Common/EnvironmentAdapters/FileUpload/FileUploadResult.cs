using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

[DataContract]
public class FileUploadResult
{
	[DataMember]
	public FileUploadState State { get; set; }

	[DataMember]
	public HttpStatusCode StatusCode { get; set; }

	[DataMember]
	public string ExtraInfo { get; set; }

	[DataMember]
	public bool SetByHost { get; set; }

	[DataMember]
	public string NewDocumentUrl { get; private set; }

	public FileUploadResult(FileUploadState state, HttpStatusCode statusCode, string extraInfo = null, bool setByHost = false, string newDocumentUrl = null)
	{
		State = state;
		StatusCode = statusCode;
		ExtraInfo = extraInfo;
		SetByHost = setByHost;
		NewDocumentUrl = newDocumentUrl;
	}
}
