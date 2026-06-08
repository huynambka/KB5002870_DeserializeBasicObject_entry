using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Router;

internal static class MessageUtilities
{
	private enum SoapVersion
	{
		Soap11,
		Soap12
	}

	private enum FaultMember
	{
		Code,
		Reason
	}

	private static readonly XName executionFaultName = XName.Get("ServerExecutionFault", "http://Microsoft.Office.Project.Interfaces/");

	private static readonly XName exceptionDetailsName = XName.Get("ExceptionDetails", "http://Microsoft.Office.Project.Interfaces/");

	private static readonly XName errInfoName = XName.Get("errinfo", "");

	private static readonly XName lastErrorName = XName.Get("LastError", "http://Microsoft.Office.Project.Interfaces/");

	private static readonly string legacyFaultReasonFormat = "ProjectServerError(s) LastError={0} Instructions: Pass this into PSClientError constructor to access all error information";

	private static readonly XName[,] faultNames = new XName[2, 2]
	{
		{
			XName.Get("faultcode", ""),
			XName.Get("Code", "http://www.w3.org/2003/05/soap-envelope")
		},
		{
			XName.Get("faultstring", ""),
			XName.Get("Reason", "http://www.w3.org/2003/05/soap-envelope")
		}
	};

	private static string[] standardHeaderNames = new string[9] { "Action", "FaultTo", "From", "MessageID", "MessageVersion", "RelatesTo", "ReplyTo", "To", "Security" };

	private static StringCollection ignoreHeaders = new StringCollection();

	internal static T GetMessageHeaderContent<T>(ref Message message, string messageHeaderName, string messageHeaderNamespace)
	{
		return GetMessageHeaderContent<T>(message.Headers, messageHeaderName, messageHeaderNamespace, throwIfHeaderNotFound: false);
	}

	internal static T GetMessageHeaderContent<T>(ref Message message, string messageHeaderName, string messageHeaderNamespace, bool throwIfHeaderNotFound)
	{
		return GetMessageHeaderContent<T>(message.Headers, messageHeaderName, messageHeaderNamespace, throwIfHeaderNotFound);
	}

	internal static T GetMessageHeaderContent<T>(MessageHeaders messageHeaderCollection, string messageHeaderName, string messageHeaderNamespace, bool throwIfHeaderNotFound)
	{
		if (messageHeaderCollection == null)
		{
			throw new ArgumentNullException("messageHeaderCollection");
		}
		if (string.IsNullOrEmpty(messageHeaderName))
		{
			throw new ArgumentNullException("messageHeaderName");
		}
		int num = messageHeaderCollection.FindHeader(messageHeaderName, messageHeaderNamespace);
		if (-1 == num && !throwIfHeaderNotFound)
		{
			return default(T);
		}
		if (-1 == num)
		{
			throw new MessageHeaderNotFoundException(messageHeaderName);
		}
		try
		{
			return messageHeaderCollection.GetHeader<T>(messageHeaderName, messageHeaderNamespace);
		}
		catch (InvalidOperationException innerException)
		{
			throw new MessageHeaderInvalidException(messageHeaderName, innerException);
		}
		catch (XmlException innerException2)
		{
			throw new MessageHeaderInvalidException(messageHeaderName, innerException2);
		}
		catch (ArgumentNullException innerException3)
		{
			throw new MessageHeaderInvalidException(string.Empty, innerException3);
		}
	}

	internal static bool TryGetMessageHeaderValue<T>(string headerName, string headerNamespace, Message message, out T value)
	{
		value = default(T);
		int num = message.Headers.FindHeader(headerName, headerNamespace);
		if (num == -1)
		{
			return false;
		}
		try
		{
			value = message.Headers.GetHeader<T>(num);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1091811u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "Exception when retreiving message header value. Ignored, considering the header does not have a value!");
			return false;
		}
		return true;
	}

	internal static MessageHeader CreateMessageHeader<T>(string headerName, T value)
	{
		return CreateMessageHeader(headerName, "http://Microsoft.Office.Project.Server", value);
	}

	internal static MessageHeader CreateMessageHeader<T>(string headerName, string headerNamespace, T value)
	{
		return MessageHeader.CreateHeader(headerName, headerNamespace, value);
	}

	internal static Message CopyMessageBodyContents(Message message)
	{
		return CopyMessageBodyContents(message, null, routedCall: false);
	}

	internal static Message CopyMessageBodyContents(Message message, MessageVersion messageVersion)
	{
		return CopyMessageBodyContents(message, messageVersion, routedCall: false);
	}

	internal static Message CopyMessageBodyContents(Message message, MessageVersion messageVersion, bool routedCall)
	{
		MessageVersion messageVersion2 = messageVersion;
		if (messageVersion2 == null)
		{
			messageVersion2 = message.Headers.MessageVersion;
		}
		if (!message.IsFault)
		{
			string text = message.Headers.Action;
			XmlDictionaryReader readerAtBodyContents = message.GetReaderAtBodyContents();
			if (string.IsNullOrEmpty(text))
			{
				text = readerAtBodyContents.NamespaceURI.TrimEnd('/') + '/' + readerAtBodyContents.LocalName;
			}
			XDocument xDocument = new XDocument();
			using (XmlWriter writer = xDocument.CreateWriter())
			{
				using XmlDictionaryWriter writer2 = XmlDictionaryWriter.CreateDictionaryWriter(writer);
				message.WriteStartEnvelope(writer2);
				message.WriteStartBody(writer2);
			}
			MessageReader body = new MessageReader(readerAtBodyContents, xDocument);
			return Message.CreateMessage(messageVersion2, text, body);
		}
		string faultCode = null;
		int lastError;
		XElement faultInformation = GetFaultInformation(message, messageVersion, routedCall, out lastError, out faultCode);
		Message message2 = null;
		FaultCode faultCode2 = null;
		string reason = string.Format(CultureInfo.InvariantCulture, legacyFaultReasonFormat, new object[1] { (PSErrorID)lastError });
		if (routedCall)
		{
			faultCode2 = new FaultCode("Server");
			reason = string.Format(CultureInfo.InvariantCulture, legacyFaultReasonFormat, new object[1] { (PSErrorID)lastError });
		}
		else
		{
			faultCode2 = new FaultCode(faultCode);
		}
		return Message.CreateMessage(messageVersion2, faultCode2, reason, faultInformation, message.Headers.Action);
	}

	private static string GetFaultElementString(EnvelopeVersion envelopeVersion, XElement detail, FaultMember faultMember)
	{
		try
		{
			IEnumerable<XElement> source = detail.Descendants(GetSoapFaultMemberName(envelopeVersion, faultMember));
			if (envelopeVersion == EnvelopeVersion.Soap12)
			{
				source = source.Take(1).Descendants();
			}
			return ((string)source.FirstOrDefault()) ?? string.Empty;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2426569u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "GetFaultElementString: Exception parsing and forwarding the fault element.");
			throw;
		}
	}

	private static XName GetSoapFaultMemberName(EnvelopeVersion envelopeVersion, FaultMember faultMember)
	{
		SoapVersion soapVersion = SoapVersion.Soap12;
		if (envelopeVersion == EnvelopeVersion.Soap11)
		{
			soapVersion = SoapVersion.Soap11;
		}
		return faultNames[(int)faultMember, (int)soapVersion];
	}

	private static XElement GetFaultExecutionDetails(EnvelopeVersion envelopeVersion, XElement detail)
	{
		try
		{
			XElement xElement = null;
			xElement = ((envelopeVersion != EnvelopeVersion.Soap12) ? detail.Descendants(exceptionDetailsName).Descendants().FirstOrDefault() : detail.Descendants(executionFaultName).FirstOrDefault());
			return xElement ?? detail;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2426570u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex, "GetFaultExecutionDetails: Exception parsing and forwarding the fault execution details.");
			throw;
		}
	}

	private static XElement GetFaultVersionDetails(EnvelopeVersion targetEnvelopeVersion, EnvelopeVersion currentEnvelopeVersion, XElement detail)
	{
		if (targetEnvelopeVersion == currentEnvelopeVersion)
		{
			return detail;
		}
		if (targetEnvelopeVersion == EnvelopeVersion.Soap11)
		{
			XElement xElement = detail.Descendants(errInfoName).FirstOrDefault();
			if (xElement == null)
			{
				xElement = detail;
			}
			return xElement;
		}
		return detail;
	}

	private static int GetLastError(XElement detail)
	{
		if (detail == null)
		{
			throw new ArgumentNullException("detail");
		}
		XElement xElement = detail.Descendants(lastErrorName).FirstOrDefault();
		int result = 42;
		if (xElement != null)
		{
			int.TryParse(xElement.Value, out result);
		}
		return result;
	}

	internal static XElement GetFaultInformation(Message message, MessageVersion targetMessageVersion, bool isRoutedCall, out int lastError, out string faultCode)
	{
		if (message == null)
		{
			throw new ArgumentNullException("message");
		}
		if (targetMessageVersion == null)
		{
			throw new ArgumentNullException("targetMessageVersion");
		}
		if (message.IsEmpty)
		{
			throw new InvalidOperationException("message is empty");
		}
		if (!message.IsFault)
		{
			throw new InvalidOperationException("message is not a fault message");
		}
		MemoryStream messageBodyContents = GetMessageBodyContents(message);
		if (messageBodyContents == null || messageBodyContents.Length == 0)
		{
			throw new InvalidOperationException("Could not read the message body contents");
		}
		messageBodyContents.Position = 0L;
		EnvelopeVersion envelope = message.Version.Envelope;
		GetSoapFaultMemberName(envelope, FaultMember.Code);
		GetSoapFaultMemberName(envelope, FaultMember.Reason);
		using XmlReader reader = XmlReader.Create(messageBodyContents);
		XElement detail = XElement.Load(reader);
		string faultElementString = GetFaultElementString(envelope, detail, FaultMember.Code);
		faultCode = faultElementString.Substring(faultElementString.IndexOf(":") + 1);
		lastError = GetLastError(detail);
		if (!isRoutedCall)
		{
			return GetFaultExecutionDetails(envelope, detail);
		}
		return GetFaultVersionDetails(targetMessageVersion.Envelope, envelope, detail);
	}

	private static MemoryStream GetMessageBodyContents(Message message)
	{
		MemoryStream memoryStream = new MemoryStream();
		using XmlWriter writer = XmlWriter.Create(memoryStream);
		message.WriteBody(writer);
		return memoryStream;
	}

	internal static void CopyMessageHeaders(Message sourceMessage, Message targetMessage)
	{
		if (sourceMessage == null)
		{
			throw new ArgumentNullException("sourceMessage");
		}
		if (targetMessage == null)
		{
			throw new ArgumentNullException("targetMessage");
		}
		if (ignoreHeaders.Count == 0)
		{
			ignoreHeaders.AddRange(standardHeaderNames);
		}
		MessageHeaders headers = sourceMessage.Headers;
		for (int i = 0; i < headers.Count; i++)
		{
			if (!ignoreHeaders.Contains(headers[i].Name))
			{
				targetMessage.Headers.CopyHeaderFrom(sourceMessage, i);
			}
		}
	}

	internal static Guid GetMessageIdFromMessageHeaders(MessageHeaders headers)
	{
		if (!headers.MessageId.TryGetGuid(out var guid))
		{
			throw new InvalidOperationException("Missing MessageId header on message");
		}
		return guid;
	}

	internal static Guid GetRelatesToFromMessageHeaders(MessageHeaders headers)
	{
		if (!headers.RelatesTo.TryGetGuid(out var guid))
		{
			throw new InvalidOperationException("Missing RelatesTo header on message");
		}
		return guid;
	}
}
