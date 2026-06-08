using System;
using System.Net;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ODataHybridException : Exception
{
	private HttpStatusCode statusCode = HttpStatusCode.InternalServerError;

	public HttpStatusCode StatusCode => statusCode;

	public ODataHybridException()
	{
	}

	public ODataHybridException(string message)
		: base(message)
	{
	}

	public ODataHybridException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ODataHybridException(Exception innerException)
		: base(string.Empty, innerException)
	{
	}

	protected ODataHybridException(SerializationInfo si, StreamingContext ctxt)
		: base(si, ctxt)
	{
		int @int = si.GetInt32("statuscode");
		statusCode = (HttpStatusCode)@int;
	}

	internal ODataHybridException(string message, HttpStatusCode statusCode)
		: base(message)
	{
		this.statusCode = statusCode;
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		int value = (int)statusCode;
		info.AddValue("statuscode", value);
	}
}
