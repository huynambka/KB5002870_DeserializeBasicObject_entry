using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPEdgeHeaderContext
{
	private readonly HttpContext _context;

	public SPEdgeHeaderContext()
	{
		_context = HttpContext.Current;
	}

	public SPEdgeHeaderContext(HttpContext thisContext)
	{
		_context = thisContext;
	}

	internal string GetRequestHeader(string headerName)
	{
		if (_context != null)
		{
			return _context.Request.Headers[headerName];
		}
		return null;
	}

	internal Uri GetRequestUrl()
	{
		if (_context != null)
		{
			return _context.Request.Url;
		}
		return null;
	}

	internal string GetResponseHeader(string headerName)
	{
		try
		{
			if (_context != null)
			{
				return _context.Response.Headers[headerName];
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256030u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error getting header {0}. Exception:{1}", headerName, ex);
		}
		return null;
	}

	internal void AddResponseHeader(string headerName, string stringValue)
	{
		try
		{
			if (_context != null)
			{
				_context.Response.AddHeader(headerName, stringValue);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20256031u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error getting header {0}. value {1}. Exception:{2}", headerName, stringValue, ex);
		}
	}
}
