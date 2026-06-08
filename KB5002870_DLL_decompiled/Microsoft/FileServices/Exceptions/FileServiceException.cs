using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices.Exceptions;

[Serializable]
internal abstract class FileServiceException : ClientServiceException
{
	protected List<ErrorInstanceAnnotation> InstanceAnnotations { get; private set; }

	protected NameValueCollection AdditionalHeaders => base.ErrorInformation.AdditionalHeaders;

	public bool IsExpected { get; private set; }

	public uint Tag { get; private set; }

	protected abstract string BaseErrorCode { get; }

	protected abstract string DefaultMessage { get; }

	protected abstract string SpecificErrorCode { get; }

	protected abstract HttpStatusCode StatusCode { get; }

	protected FileServiceException(string message, bool isExpected, bool exposeMessageToClient, Exception innerException, uint tag, string errorResolutionUrl = null)
		: base(message, innerException)
	{
		InstanceAnnotations = new List<ErrorInstanceAnnotation>();
		if (errorResolutionUrl != null)
		{
			InstanceAnnotations.Add(new ErrorInstanceAnnotation("error", "fixItUrl", errorResolutionUrl));
		}
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = StatusCode,
			Message = (exposeMessageToClient ? message : DefaultMessage),
			RESTfulErrorCode = BaseErrorCode,
			InstanceAnnotations = InstanceAnnotations,
			AdditionalHeaders = new WebHeaderCollection()
		};
		IsExpected = isExpected;
		Tag = tag;
	}

	protected FileServiceException(SerializationInfo si, StreamingContext ctx)
		: base(si, ctx)
	{
	}

	protected void AddHeader(string name, string value)
	{
		AdditionalHeaders.Add(name, value);
	}

	public void AddInstanceAnnotation(ErrorInstanceAnnotation annotation)
	{
		InstanceAnnotations.Add(annotation);
	}

	public abstract uint GetTag(MonitoringData apiMonitoringData);
}
