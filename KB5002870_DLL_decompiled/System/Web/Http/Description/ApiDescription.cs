using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace System.Web.Http.Description;

public class ApiDescription
{
	public HttpMethod HttpMethod { get; set; }

	public string RelativePath { get; set; }

	public HttpActionDescriptor ActionDescriptor { get; set; }

	public IHttpRoute Route { get; set; }

	public string Documentation { get; set; }

	public Collection<MediaTypeFormatter> SupportedResponseFormatters { get; internal set; }

	public Collection<MediaTypeFormatter> SupportedRequestBodyFormatters { get; internal set; }

	public Collection<ApiParameterDescription> ParameterDescriptions { get; internal set; }

	public ResponseDescription ResponseDescription { get; internal set; }

	public string ID => ((HttpMethod != null) ? HttpMethod.Method : string.Empty) + (RelativePath ?? string.Empty);

	public ApiDescription()
	{
		SupportedRequestBodyFormatters = new Collection<MediaTypeFormatter>();
		SupportedResponseFormatters = new Collection<MediaTypeFormatter>();
		ParameterDescriptions = new Collection<ApiParameterDescription>();
	}
}
