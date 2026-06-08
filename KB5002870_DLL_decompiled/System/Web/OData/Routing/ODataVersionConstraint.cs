using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using Microsoft.OData;

namespace System.Web.OData.Routing;

public class ODataVersionConstraint : IHttpRouteConstraint
{
	private const string PreviousODataVersionHeaderName = "DataServiceVersion";

	private const string PreviousODataMaxVersionHeaderName = "MaxDataServiceVersion";

	private const string PreviousODataMinVersionHeaderName = "MinDataServiceVersion";

	public ODataVersion Version { get; private set; }

	public bool IsRelaxedMatch { get; set; }

	public ODataVersionConstraint()
	{
		Version = (ODataVersion)0;
		IsRelaxedMatch = true;
	}

	public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if ((int)routeDirection == 1)
		{
			return true;
		}
		if (!ValidateVersionHeaders(request))
		{
			return false;
		}
		ODataVersion? version = GetVersion(request);
		if (version.HasValue)
		{
			return version.Value == Version;
		}
		return false;
	}

	private bool ValidateVersionHeaders(HttpRequestMessage request)
	{
		bool flag = request.Headers.Contains("DataServiceVersion") || request.Headers.Contains("MinDataServiceVersion") || request.Headers.Contains("MaxDataServiceVersion");
		bool result = request.Headers.Contains("MaxDataServiceVersion") && !request.Headers.Contains("DataServiceVersion") && !request.Headers.Contains("MinDataServiceVersion");
		bool flag2 = request.Headers.Contains("OData-MaxVersion");
		if (!IsRelaxedMatch)
		{
			return !flag;
		}
		if (flag)
		{
			if (flag2)
			{
				return result;
			}
			return false;
		}
		return true;
	}

	private ODataVersion? GetVersion(HttpRequestMessage request)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int headerCount = GetHeaderCount("OData-Version", request);
		int headerCount2 = GetHeaderCount("OData-MaxVersion", request);
		if (headerCount == 1 && request.ODataProperties().ODataServiceVersion.HasValue)
		{
			return request.ODataProperties().ODataServiceVersion;
		}
		if (headerCount == 0 && headerCount2 == 1 && request.ODataProperties().ODataMaxServiceVersion.HasValue)
		{
			return request.ODataProperties().ODataMaxServiceVersion;
		}
		if (headerCount == 0 && headerCount2 == 0)
		{
			return Version;
		}
		return null;
	}

	private static int GetHeaderCount(string headerName, HttpRequestMessage request)
	{
		if (request.Headers.TryGetValues(headerName, out var values))
		{
			return values.Count();
		}
		return 0;
	}
}
