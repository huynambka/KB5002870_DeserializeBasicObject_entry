using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPOAuthException : SPException
{
	private const string CategoryPrpertyName = "Category";

	private const string HttpStatusCodePropertyName = "HttpStatusCode";

	private const string DescriptionPropertyName = "Description";

	public string Category { get; set; }

	public int HttpStatusCode { get; set; }

	public string Description => Message;

	public SPOAuthException()
	{
	}

	public SPOAuthException(string errorMessage)
		: base(errorMessage)
	{
	}

	public SPOAuthException(string errorMessage, Exception innerException)
		: base(errorMessage, innerException)
	{
	}

	public SPOAuthException(string category, SPOAuthErrorCode errorCode, string description, int httpStatusCode)
		: this(category, errorCode, description, httpStatusCode, null)
	{
	}

	public SPOAuthException(SPOAuthErrorCode errorCode, string description, int httpStatusCode)
		: this(errorCode, description, httpStatusCode, null)
	{
	}

	public SPOAuthException(SPOAuthErrorCode errorCode, string description, int httpStatusCode, Exception innerException)
		: this(string.Empty, errorCode, description, httpStatusCode, innerException)
	{
	}

	public SPOAuthException(string category, SPOAuthErrorCode errorCode, string description, int httpStatusCode, Exception innerException)
		: base(description, innerException)
	{
		Category = category;
		base.ErrorCode = (int)errorCode;
		HttpStatusCode = httpStatusCode;
	}

	protected SPOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	public override void GetObjectData(SerializationInfo si, StreamingContext context)
	{
		base.GetObjectData(si, context);
		if (si == null)
		{
			throw new ArgumentNullException("si");
		}
		si.AddValue("Category", Category);
		si.AddValue("HttpStatusCode", HttpStatusCode);
		si.AddValue("Description", Description);
	}

	public virtual SPOAuthExceptionSerializationData GetSerializationData()
	{
		SPOAuthExceptionSerializationData sPOAuthExceptionSerializationData = new SPOAuthExceptionSerializationData();
		Exception ex = this;
		if (base.InnerException != null)
		{
			ex = base.InnerException;
		}
		SPOAuthErrorResponseBody graph = new SPOAuthErrorResponseBody(ex);
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPOAuthErrorResponseBody));
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, graph);
			sPOAuthExceptionSerializationData.ErrorResponseBody = Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2360605u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while serializing ExceptionData.  Exception: {0}", ex2.ToString());
			throw;
		}
		SPOAuthErrorDiagnosticHeader sPOAuthErrorDiagnosticHeader = new SPOAuthErrorDiagnosticHeader(this);
		sPOAuthExceptionSerializationData.DiagnosticHeader = sPOAuthErrorDiagnosticHeader.Serialize();
		return sPOAuthExceptionSerializationData;
	}
}
