using System;
using System.Runtime.Serialization;
using System.Web;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "ExtendedRequestUsageEvent", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class ExtendedRequestUsageEvent : ServerEvent
{
	[DataMember(Name = "RequestId")]
	public Guid RequestId { get; set; }

	[DataMember(Name = "HttpContext")]
	public HttpContext HttpContext { get; set; }

	public ExtendedRequestUsageEvent()
	{
		Name = "ExtendedRequestUsage";
		HttpContext = new HttpContext(System.Web.HttpContext.Current);
	}

	public ExtendedRequestUsageEvent(System.Web.HttpContext context)
	{
		Name = "ExtendedRequestUsage";
		HttpContext = new HttpContext(context);
	}
}
