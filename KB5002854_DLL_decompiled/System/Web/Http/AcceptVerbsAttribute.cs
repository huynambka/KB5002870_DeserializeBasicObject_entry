using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class AcceptVerbsAttribute : Attribute, IActionHttpMethodProvider
{
	private readonly Collection<HttpMethod> _httpMethods;

	public Collection<HttpMethod> HttpMethods => _httpMethods;

	public AcceptVerbsAttribute(string method)
		: this(new string[1] { method })
	{
	}

	public AcceptVerbsAttribute(params string[] methods)
	{
		_httpMethods = ((methods != null) ? new Collection<HttpMethod>(methods.Select((string method) => HttpMethodHelper.GetHttpMethod(method)).ToArray()) : new Collection<HttpMethod>(new HttpMethod[0]));
	}

	internal AcceptVerbsAttribute(params HttpMethod[] methods)
	{
		_httpMethods = new Collection<HttpMethod>(methods);
	}
}
