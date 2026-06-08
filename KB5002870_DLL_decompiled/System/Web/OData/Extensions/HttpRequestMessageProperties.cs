using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.OData.Routing;
using Microsoft.OData;
using Microsoft.OData.UriParser;
using Microsoft.OData.UriParser.Aggregation;

namespace System.Web.OData.Extensions;

public class HttpRequestMessageProperties
{
	private const string NextLinkKey = "System.Web.OData.NextLink";

	private const string PathKey = "System.Web.OData.Path";

	private const string RouteNameKey = "System.Web.OData.RouteName";

	private const string RoutingConventionsStoreKey = "System.Web.OData.RoutingConventionsStore";

	private const string RoutingConventionsKey = "System.Web.OData.RoutingConventions";

	private const string SelectExpandClauseKey = "System.Web.OData.SelectExpandClause";

	private const string ApplyClauseKey = "System.Web.OData.ApplyClause";

	private const string TotalCountKey = "System.Web.OData.TotalCount";

	private const string TotalCountFuncKey = "System.Web.OData.TotalCountFunc";

	internal const string ODataServiceVersionHeader = "OData-Version";

	internal const string ODataMaxServiceVersionHeader = "OData-MaxVersion";

	internal const ODataVersion DefaultODataVersion = (ODataVersion)0;

	private HttpRequestMessage _request;

	internal Func<long> TotalCountFunc
	{
		get
		{
			if (_request.Properties.TryGetValue("System.Web.OData.TotalCountFunc", out var value))
			{
				return (Func<long>)value;
			}
			return null;
		}
		set
		{
			_request.Properties["System.Web.OData.TotalCountFunc"] = value;
		}
	}

	public string RouteName
	{
		get
		{
			return GetValueOrNull<string>("System.Web.OData.RouteName");
		}
		set
		{
			_request.Properties["System.Web.OData.RouteName"] = value;
		}
	}

	public ODataPath Path
	{
		get
		{
			return GetValueOrNull<ODataPath>("System.Web.OData.Path");
		}
		set
		{
			_request.Properties["System.Web.OData.Path"] = value;
		}
	}

	public long? TotalCount
	{
		get
		{
			if (_request.Properties.TryGetValue("System.Web.OData.TotalCount", out var value))
			{
				return (long)value;
			}
			if (TotalCountFunc != null)
			{
				long num = TotalCountFunc();
				_request.Properties["System.Web.OData.TotalCount"] = num;
				return num;
			}
			return null;
		}
		set
		{
			if (!value.HasValue)
			{
				throw Error.ArgumentNull("value");
			}
			_request.Properties["System.Web.OData.TotalCount"] = value;
		}
	}

	public Uri NextLink
	{
		get
		{
			return GetValueOrNull<Uri>("System.Web.OData.NextLink");
		}
		set
		{
			_request.Properties["System.Web.OData.NextLink"] = value;
		}
	}

	public SelectExpandClause SelectExpandClause
	{
		get
		{
			return GetValueOrNull<SelectExpandClause>("System.Web.OData.SelectExpandClause");
		}
		set
		{
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			_request.Properties["System.Web.OData.SelectExpandClause"] = value;
		}
	}

	public ApplyClause ApplyClause
	{
		get
		{
			return GetValueOrNull<ApplyClause>("System.Web.OData.ApplyClause");
		}
		set
		{
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			_request.Properties["System.Web.OData.ApplyClause"] = value;
		}
	}

	public IDictionary<string, object> RoutingConventionsStore
	{
		get
		{
			IDictionary<string, object> dictionary = GetValueOrNull<IDictionary<string, object>>("System.Web.OData.RoutingConventionsStore");
			if (dictionary == null)
			{
				dictionary = (RoutingConventionsStore = new Dictionary<string, object>());
			}
			return dictionary;
		}
		private set
		{
			_request.Properties["System.Web.OData.RoutingConventionsStore"] = value;
		}
	}

	internal ODataVersion? ODataServiceVersion => GetODataVersionFromHeader(_request.Headers, "OData-Version");

	internal ODataVersion? ODataMaxServiceVersion => GetODataVersionFromHeader(_request.Headers, "OData-MaxVersion");

	internal HttpRequestMessageProperties(HttpRequestMessage request)
	{
		_request = request;
	}

	private static ODataVersion? GetODataVersionFromHeader(HttpHeaders headers, string headerName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (headers.TryGetValues(headerName, out var values))
		{
			string text = values.FirstOrDefault();
			if (text != null)
			{
				string text2 = text.Trim(' ', ';');
				try
				{
					return ODataUtils.StringToODataVersion(text2);
				}
				catch (ODataException)
				{
				}
			}
		}
		return null;
	}

	private T GetValueOrNull<T>(string propertyName) where T : class
	{
		if (_request.Properties.TryGetValue(propertyName, out var value))
		{
			return (T)value;
		}
		return null;
	}
}
