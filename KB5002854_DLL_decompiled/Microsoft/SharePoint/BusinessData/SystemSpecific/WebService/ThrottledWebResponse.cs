using System;
using System.IO;
using System.Net;
using System.Runtime.Remoting;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.WebService;

internal class ThrottledWebResponse : WebResponse
{
	private WebResponse response;

	private ThottledStream stream;

	public override long ContentLength
	{
		get
		{
			return response.ContentLength;
		}
		set
		{
			response.ContentLength = value;
		}
	}

	public override string ContentType
	{
		get
		{
			return response.ContentType;
		}
		set
		{
			response.ContentType = value;
		}
	}

	public override WebHeaderCollection Headers => response.Headers;

	public override bool IsFromCache => response.IsFromCache;

	public override bool IsMutuallyAuthenticated => response.IsMutuallyAuthenticated;

	public override Uri ResponseUri => response.ResponseUri;

	public ThrottledWebResponse(WebResponse response, ILobSystemInstance lobSystemInstance)
	{
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		ILoadController loadController = LoadController.GetLoadController(lobSystemInstance);
		this.response = response;
		stream = new ThottledStream(response.GetResponseStream(), loadController);
	}

	public override void Close()
	{
		response.Close();
	}

	public override ObjRef CreateObjRef(Type requestedType)
	{
		return response.CreateObjRef(requestedType);
	}

	public override bool Equals(object obj)
	{
		return response.Equals(obj);
	}

	public override int GetHashCode()
	{
		return response.GetHashCode();
	}

	public override Stream GetResponseStream()
	{
		return stream;
	}

	public override object InitializeLifetimeService()
	{
		return response.InitializeLifetimeService();
	}

	public override string ToString()
	{
		return response.ToString();
	}
}
