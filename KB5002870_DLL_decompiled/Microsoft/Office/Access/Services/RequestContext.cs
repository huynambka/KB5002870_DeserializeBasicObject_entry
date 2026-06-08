using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services;

[DataContract]
internal sealed class RequestContext
{
	[DataMember]
	private string RequestUrlString;

	[DataMember(IsRequired = true)]
	public RequestApplication RequestApplication { get; private set; }

	[DataMember(IsRequired = true)]
	public RequestUser RequestUser { get; private set; }

	public Uri RequestUrl
	{
		get
		{
			return new Uri(RequestUrlString);
		}
		private set
		{
			RequestUrlString = value.AbsoluteUri;
		}
	}

	public RequestContext(Uri requestUrl, RequestApplication requestApplication, RequestUser requestUser)
	{
		if (requestUrl == null)
		{
			throw new ArgumentNullException("requestUrl");
		}
		RequestUrl = requestUrl;
		RequestApplication = requestApplication;
		RequestUser = requestUser;
	}
}
