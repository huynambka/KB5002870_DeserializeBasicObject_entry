using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Services;
using System.IO;
using System.Reflection;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataCustomHost : IDataServiceHost
{
	private static readonly HashSet<string> UNSUPPORTED_OPTIONS = new HashSet<string>(new string[1] { "$expand" });

	private Uri serviceUri;

	private Uri absoluteUri;

	private string requestMethod;

	private IODataContext context;

	private NameValueCollection queryItems;

	private Dictionary<string, string> requestHeaders;

	private string responseDataServiceVersion = string.Empty;

	private string responseCacheControl = string.Empty;

	private int responseStatusCode = 200;

	private string responseContentType = string.Empty;

	private string responseLocation = string.Empty;

	private string responseETag = string.Empty;

	public bool HasErrors { get; private set; }

	public Uri AbsoluteRequestUri => absoluteUri;

	public Uri AbsoluteServiceUri => serviceUri;

	public string RequestAccept => GetRequestHeaderValue("Accept");

	public string RequestAcceptCharSet => GetRequestHeaderValue("Accept-Charset");

	public string RequestContentType => GetRequestHeaderValue("Content-Type");

	public string RequestIfMatch => GetRequestHeaderValue("If-Match");

	public string RequestIfNoneMatch => GetRequestHeaderValue("If-None-Match");

	public string RequestMaxVersion => GetRequestHeaderValue("MaxDataServiceVersion");

	public string RequestVersion => GetRequestHeaderValue("DataServiceVersion");

	public string RequestHttpMethod
	{
		get
		{
			string requestHeaderValue = GetRequestHeaderValue("X-HTTP-Method");
			if (string.IsNullOrEmpty(requestHeaderValue))
			{
				requestHeaderValue = requestMethod;
			}
			else
			{
				requestHeaderValue = requestHeaderValue.ToLowerInvariant();
				if (!requestMethod.Equals("post", StringComparison.Ordinal))
				{
					throw new InvalidOperationException("HTTP method tunneling can only be done through POST requests");
				}
				if (!requestHeaderValue.Equals("put", StringComparison.Ordinal) && !requestHeaderValue.Equals("delete", StringComparison.Ordinal) && !requestHeaderValue.Equals("merge", StringComparison.Ordinal))
				{
					throw new InvalidOperationException("HTTP method tunneling can only be done for PUT, DELETE and MERGE requests");
				}
			}
			return requestHeaderValue;
		}
	}

	public string ResponseCacheControl
	{
		get
		{
			return responseCacheControl;
		}
		set
		{
			responseCacheControl = value;
		}
	}

	public string ResponseContentType
	{
		get
		{
			return responseContentType;
		}
		set
		{
			responseContentType = value;
		}
	}

	public string ResponseETag
	{
		get
		{
			return responseETag;
		}
		set
		{
			responseETag = value;
		}
	}

	public string ResponseLocation
	{
		get
		{
			return responseLocation;
		}
		set
		{
			responseLocation = value;
		}
	}

	public int ResponseStatusCode
	{
		get
		{
			return responseStatusCode;
		}
		set
		{
			responseStatusCode = value;
		}
	}

	public string ResponseVersion
	{
		get
		{
			return responseDataServiceVersion;
		}
		set
		{
			responseDataServiceVersion = value;
		}
	}

	public Stream ResponseStream
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public Stream RequestStream
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	protected OdataCustomHost(Uri serviceUrl, Uri requestUrl, Dictionary<string, string> requestHeaders, string requestMethod, IODataContext context)
	{
		this.context = context;
		serviceUri = serviceUrl;
		absoluteUri = requestUrl;
		this.requestHeaders = requestHeaders;
		this.requestMethod = requestMethod;
		queryItems = HttpUtility.ParseQueryString(absoluteUri.Query);
	}

	public static OdataCustomHost GetInstance(Uri serviceUri, Uri requestUri, Dictionary<string, string> requestHeaders, string requestMethod, IODataContext context)
	{
		if (context == null)
		{
			ULS.SendTraceTag(82576u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA context cannot be null");
			throw new ArgumentNullException("context");
		}
		if (serviceUri == null)
		{
			context.Error.SendTraceTag(82577u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA service uri cannot be null!");
			throw new ArgumentNullException("serviceUri");
		}
		if (requestUri == null)
		{
			context.Error.SendTraceTag(82578u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA request uri cannot be null!");
			throw new ArgumentNullException("requestUri");
		}
		if (requestHeaders == null)
		{
			context.Error.SendTraceTag(82579u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA request headers collection cannot be null!");
			throw new ArgumentNullException("requestHeaders");
		}
		if (string.IsNullOrWhiteSpace(requestMethod))
		{
			context.Error.SendTraceTag(82580u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "The ODATA request method must be specified!");
			throw new ArgumentException("requestMethod must not be null or empty string");
		}
		context.Error.SendTraceTag(82581u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Instantiating custom ODATA host for: Request={0}, Method={0}", requestUri, requestMethod);
		OdataCustomHost result = new OdataCustomHost(serviceUri, requestUri, requestHeaders, requestMethod, context);
		context.Error.SendTraceTag(82582u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully instantiated custom ODATA host");
		return result;
	}

	public string GetQueryStringItem(string item)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		string text = queryItems[item];
		if (UNSUPPORTED_OPTIONS.Contains(item) && !string.IsNullOrWhiteSpace(text))
		{
			throw new DataServiceException(400, string.Empty, string.Format(PSResourceManager.PSI.GetString("ODATA_UNSUPPORTED_QUERY_OPTION", context.LanguageCulture), item), context.LanguageCulture.Name, (Exception)null);
		}
		return text;
	}

	public void ProcessException(HandleExceptionArgs args)
	{
		if (args.Exception is TargetInvocationException { InnerException: not null } ex)
		{
			args.Exception = ex.InnerException;
		}
		HasErrors = true;
		context.Error.SendTraceTag(82584u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Exception while handling ODATA request: {0}", args.Exception);
	}

	protected string GetRequestHeaderValue(string headerName)
	{
		if (!requestHeaders.TryGetValue(headerName.ToLowerInvariant(), out var value))
		{
			return string.Empty;
		}
		return value;
	}
}
