using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters.FileUpload;

[DataContract]
public class ClientCreateNewAuthToken
{
	[DataMember]
	public HttpStatusCode StatusCode { get; set; }

	[DataMember]
	public string Token { get; set; }

	[DataMember]
	public double? TokenTtl { get; set; }

	public ClientCreateNewAuthToken(HttpStatusCode statusCode, string token = null, double? tokenTtl = null)
	{
		StatusCode = statusCode;
		Token = token;
		TokenTtl = tokenTtl;
	}
}
