using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using Microsoft.OData.Edm;

namespace System.Web.OData;

public class ResourceSetContext
{
	public HttpRequestMessage Request { get; set; }

	public HttpRequestContext RequestContext { get; set; }

	public IEdmEntitySetBase EntitySetBase { get; set; }

	public UrlHelper Url { get; set; }

	public object ResourceSetInstance { get; set; }

	public IEdmModel EdmModel => Request.GetModel();
}
