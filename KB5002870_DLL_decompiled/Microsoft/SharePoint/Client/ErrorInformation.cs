using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.Client;

[Serializable]
public sealed class ErrorInformation
{
	public int ErrorCode { get; set; }

	public string ErrorValue { get; set; }

	public string Message { get; set; }

	public string ErrorTypeName { get; set; }

	public HttpStatusCode? HttpStatusCode { get; set; }

	public string HttpStatusDescriptionOverride { get; set; }

	public NameValueCollection AdditionalHeaders { get; set; }

	public string RESTfulErrorCode { get; set; }

	public IEnumerable<ErrorInstanceAnnotation> InstanceAnnotations { get; set; }
}
