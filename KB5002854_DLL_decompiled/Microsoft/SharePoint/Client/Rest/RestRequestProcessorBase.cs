using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.Client.Rest;

internal abstract class RestRequestProcessorBase : RESTfulRequestProcessor, IDisposable
{
	private AggregatedEdmModel m_edmModel;

	public RestRequestProcessorBase(ClientServiceHost serviceHost, ProxyContext proxyContext)
		: base(serviceHost, proxyContext)
	{
		base.ProxyContext.ODataSerializer = new ODataSerializer();
	}

	protected IEdmModel GetEdmModel(object target)
	{
		if (m_edmModel != null)
		{
			if (m_edmModel.Target != target)
			{
				base.ServiceHost.SendTraceTag(5890590u, TraceLevel.Warning, "The old EdmModel target {0} is differnt than the new one {1}", m_edmModel.Target, target);
				m_edmModel = new AggregatedEdmModel(base.ProxyContext, EdmModelUsage.Default, target);
			}
		}
		else
		{
			m_edmModel = new AggregatedEdmModel(base.ProxyContext, EdmModelUsage.Default, target);
		}
		return (IEdmModel)(object)m_edmModel;
	}

	protected ODataMessageReader CreateODataMessageReader(Stream inputStream, IDictionary<string, string> headers, string httpMethod, object target = null)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		int maxParseMessageSizeOrDefault = base.ServiceHost.ClientRequestServiceSettings.MaxParseMessageSizeOrDefault;
		RestRequestMessage restRequestMessage = new RestRequestMessage(new MaxSizeRequestStream(inputStream, maxParseMessageSizeOrDefault), headers, httpMethod);
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		val.BaseUri = base.ServiceHost.ServiceBaseUriWithPathPartition;
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		((ODataMessageReaderSettingsBase)val).ShouldIncludeAnnotation = (string x) => true;
		ODataMessageReaderSettings val2 = val;
		return new ODataMessageReader((IODataRequestMessage)(object)restRequestMessage, val2, GetEdmModel(target));
	}
}
