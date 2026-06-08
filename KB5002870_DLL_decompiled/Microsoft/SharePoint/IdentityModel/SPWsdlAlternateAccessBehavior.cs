using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPWsdlAlternateAccessBehavior : IServiceBehavior
{
	private sealed class AlternateAccessMessageInspector : IDispatchMessageInspector
	{
		private IEnumerable<Uri> baseAddresses;

		internal AlternateAccessMessageInspector(IEnumerable<Uri> baseAddresses)
		{
			this.baseAddresses = baseAddresses;
		}

		public object AfterReceiveRequest(ref Message request, IClientChannel channel, InstanceContext instanceContext)
		{
			return SPAlternateUrl.ContextUri;
		}

		public void BeforeSendReply(ref Message reply, object correlationState)
		{
			Uri uri = (Uri)correlationState;
			if (!(null != uri))
			{
				return;
			}
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (Uri baseAddress in baseAddresses)
			{
				dictionary[baseAddress.GetLeftPart(UriPartial.Authority)] = leftPart;
			}
			reply = new TokenReplacementMessage(reply, dictionary, "http://schemas.xmlsoap.org/ws/2006/02/addressingidentity", "Upn", "someone@example.com");
		}
	}

	private sealed class TokenReplacementMessage : Message
	{
		private readonly Message inner;

		private Dictionary<string, string> tokenMap;

		private MessageProperties properties;

		private string skipElementNamespace;

		private string skipElementName;

		private string skipElementReplaceValue;

		public override MessageHeaders Headers => inner.Headers;

		public override MessageProperties Properties => properties;

		public override MessageVersion Version => inner.Version;

		public TokenReplacementMessage(Message inner, Dictionary<string, string> tokenMap, string skipElementNamespace, string skipElementName, string skipElementReplaceValue)
		{
			this.inner = inner;
			this.tokenMap = tokenMap;
			properties = new MessageProperties(inner.Properties);
			this.skipElementNamespace = skipElementNamespace;
			this.skipElementName = skipElementName;
			this.skipElementReplaceValue = skipElementReplaceValue;
		}

		protected override void OnWriteBodyContents(XmlDictionaryWriter writer)
		{
			inner.WriteBodyContents(new TokenReplacementXmlDictionaryWriter(writer, tokenMap, skipElementNamespace, skipElementName, skipElementReplaceValue));
		}
	}

	private sealed class TokenReplacementXmlDictionaryWriter : XmlDictionaryWriter
	{
		private XmlDictionaryWriter inner;

		private Dictionary<string, string> tokenMap;

		private string skipElementNamespace;

		private string skipElementName;

		private string skipElementReplaceValue;

		private int insideSkipElementLevel;

		public override WriteState WriteState => inner.WriteState;

		private bool IsInsideSkipElement => insideSkipElementLevel > 0;

		internal TokenReplacementXmlDictionaryWriter(XmlDictionaryWriter inner, Dictionary<string, string> tokenMap, string skipElementNamespace, string skipElementName, string skipElementReplaceValue)
		{
			this.inner = inner;
			this.tokenMap = tokenMap;
			this.skipElementNamespace = skipElementNamespace;
			this.skipElementName = skipElementName;
			this.skipElementReplaceValue = skipElementReplaceValue;
		}

		private string ReplaceTokens(string value)
		{
			foreach (string key in tokenMap.Keys)
			{
				value = value.Replace(key, tokenMap[key]);
			}
			return value;
		}

		public override void Close()
		{
			inner.Close();
		}

		public override void Flush()
		{
			inner.Flush();
		}

		public override string LookupPrefix(string ns)
		{
			return inner.LookupPrefix(ns);
		}

		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteBase64(buffer, index, count);
			}
		}

		public override void WriteCData(string text)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteCData(text);
			}
		}

		public override void WriteCharEntity(char ch)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteCharEntity(ch);
			}
		}

		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteChars(buffer, index, count);
			}
		}

		public override void WriteComment(string text)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteComment(text);
			}
		}

		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			inner.WriteDocType(name, pubid, sysid, subset);
		}

		public override void WriteEndAttribute()
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteEndAttribute();
			}
		}

		public override void WriteEndDocument()
		{
			inner.WriteEndDocument();
		}

		public override void WriteEndElement()
		{
			if (IsInsideSkipElement)
			{
				insideSkipElementLevel--;
			}
			if (!IsInsideSkipElement)
			{
				inner.WriteEndElement();
			}
		}

		public override void WriteEntityRef(string name)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteEntityRef(name);
			}
		}

		public override void WriteFullEndElement()
		{
			if (IsInsideSkipElement)
			{
				insideSkipElementLevel--;
			}
			if (!IsInsideSkipElement)
			{
				inner.WriteFullEndElement();
			}
		}

		public override void WriteProcessingInstruction(string name, string text)
		{
			inner.WriteProcessingInstruction(name, text);
		}

		public override void WriteRaw(string data)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteRaw(ReplaceTokens(data));
			}
		}

		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteRaw(buffer, index, count);
			}
		}

		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteStartAttribute(prefix, localName, ns);
			}
		}

		public override void WriteStartDocument(bool standalone)
		{
			inner.WriteStartDocument(standalone);
		}

		public override void WriteStartDocument()
		{
			inner.WriteStartDocument();
		}

		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (IsInsideSkipElement)
			{
				insideSkipElementLevel++;
			}
			else if (localName == skipElementName && ns == skipElementNamespace)
			{
				inner.WriteStartElement(prefix, localName, ns);
				inner.WriteString(skipElementReplaceValue);
				insideSkipElementLevel++;
			}
			else
			{
				inner.WriteStartElement(prefix, localName, ns);
			}
		}

		public override void WriteString(string text)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteString(ReplaceTokens(text));
			}
		}

		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteSurrogateCharEntity(lowChar, highChar);
			}
		}

		public override void WriteWhitespace(string ws)
		{
			if (!IsInsideSkipElement)
			{
				inner.WriteWhitespace(ws);
			}
		}
	}

	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		foreach (ChannelDispatcher channelDispatcher in serviceHostBase.ChannelDispatchers)
		{
			foreach (EndpointDispatcher endpoint in channelDispatcher.Endpoints)
			{
				if (endpoint.ContractName == "IHttpGetHelpPageAndMetadataContract" || endpoint.ContractName == "IMetadataExchange")
				{
					endpoint.DispatchRuntime.MessageInspectors.Add(new AlternateAccessMessageInspector(serviceHostBase.BaseAddresses));
				}
			}
		}
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}
}
