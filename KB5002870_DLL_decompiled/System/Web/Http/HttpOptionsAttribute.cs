using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class HttpOptionsAttribute : Attribute, IActionHttpMethodProvider
{
	private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[1] { HttpMethod.Options });

	public Collection<HttpMethod> HttpMethods => _supportedMethods;
}
