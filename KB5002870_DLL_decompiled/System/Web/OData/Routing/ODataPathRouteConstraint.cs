using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Conventions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Routing;

public class ODataPathRouteConstraint : IHttpRouteConstraint
{
	private static readonly string _escapedSlash = Uri.HexEscape('/');

	public string RouteName { get; private set; }

	public ODataPathRouteConstraint(string routeName)
	{
		if (routeName == null)
		{
			throw Error.ArgumentNull("routeName");
		}
		RouteName = routeName;
	}

	public virtual bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (values == null)
		{
			throw Error.ArgumentNull("values");
		}
		if ((int)routeDirection == 0)
		{
			if (values.TryGetValue(ODataRouteConstants.ODataPath, out var value))
			{
				string text = value as string;
				ODataPath oDataPath;
				try
				{
					string leftPart = request.RequestUri.GetLeftPart(UriPartial.Path);
					string text2 = leftPart;
					if (!string.IsNullOrEmpty(text))
					{
						text2 = RemoveODataPath(text2, text);
					}
					string text3 = leftPart.Substring(text2.Length);
					if (!string.IsNullOrEmpty(request.RequestUri.Query))
					{
						text3 += request.RequestUri.Query;
					}
					if (text2.EndsWith(_escapedSlash, StringComparison.OrdinalIgnoreCase))
					{
						text2 = text2.Substring(0, text2.Length - 3);
					}
					IServiceProvider serviceProvider = request.CreateRequestContainer(RouteName);
					IODataPathHandler requiredService = ServiceProviderServiceExtensions.GetRequiredService<IODataPathHandler>(serviceProvider);
					oDataPath = requiredService.Parse(text2, text3, serviceProvider);
				}
				catch (ODataException)
				{
					oDataPath = null;
				}
				if (oDataPath != null)
				{
					request.ODataProperties().Path = oDataPath;
					request.ODataProperties().RouteName = RouteName;
					if (!values.ContainsKey(ODataRouteConstants.Controller))
					{
						string text4 = SelectControllerName(oDataPath, request);
						if (text4 != null)
						{
							values[ODataRouteConstants.Controller] = text4;
						}
					}
					return true;
				}
			}
			request.DeleteRequestContainer(dispose: true);
			return false;
		}
		return true;
	}

	protected virtual string SelectControllerName(ODataPath path, HttpRequestMessage request)
	{
		foreach (IODataRoutingConvention routingConvention in request.GetRoutingConventions())
		{
			string text = routingConvention.SelectController(path, request);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	private static string RemoveODataPath(string uriString, string oDataPathString)
	{
		int num = uriString.Length - oDataPathString.Length - 1;
		if (num <= 0)
		{
			throw Error.InvalidOperation(SRResources.RequestUriTooShortForODataPath, uriString, oDataPathString);
		}
		string text = uriString.Substring(0, num + 1);
		string a = uriString.Substring(num + 1);
		if (string.Equals(a, oDataPathString, StringComparison.Ordinal))
		{
			return text;
		}
		do
		{
			int num2 = text.LastIndexOf('/', num - 1);
			int num3 = text.LastIndexOf(_escapedSlash, num - 1, StringComparison.OrdinalIgnoreCase);
			if (num2 > num3)
			{
				num = num2;
			}
			else
			{
				if (num3 < 0)
				{
					throw Error.InvalidOperation(SRResources.ODataPathNotFound, uriString, oDataPathString);
				}
				num = num3 + 2;
			}
			text = uriString.Substring(0, num + 1);
			a = uriString.Substring(num + 1);
			a = Uri.UnescapeDataString(a);
			if (string.Equals(a, oDataPathString, StringComparison.Ordinal))
			{
				return text;
			}
		}
		while (num != 0);
		throw Error.InvalidOperation(SRResources.ODataPathNotFound, uriString, oDataPathString);
	}
}
