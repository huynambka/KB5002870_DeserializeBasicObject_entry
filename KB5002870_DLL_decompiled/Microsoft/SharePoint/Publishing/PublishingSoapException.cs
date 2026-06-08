using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.SharePoint.Publishing;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingSoapException : SoapException
{
	private const string PublishingSoapNamespace = "http://schemas.microsoft.com/CmsPublishing/soap/";

	private const string ErrorNodeName = "Error";

	public override string StackTrace
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return string.Empty;
		}
	}

	internal static string MyActor => null;

	internal static string InfoNodeNameSpace => "http://schemas.microsoft.com/CmsPublishing/soap/";

	internal static string DetailsNodeNameSpace => SoapException.DetailElementName.Namespace;

	internal PublishingSoapException(string message, XmlNode details)
		: base(message, SoapException.ServerFaultCode, MyActor, details)
	{
	}

	internal PublishingSoapException(string message, XmlQualifiedName code)
		: base(message, code, MyActor)
	{
	}

	private PublishingSoapException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal static XmlNode MakeDetailsNode()
	{
		XmlDocument xmlDocument = new XmlDocument();
		return xmlDocument.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, DetailsNodeNameSpace);
	}

	internal static void AddErrorMessage(XmlNode node, string errorMessage)
	{
		XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorstring", InfoNodeNameSpace);
		xmlNode.InnerText = errorMessage;
		node.AppendChild(xmlNode);
	}

	internal static void AddErrorCode(XmlNode node, int errorCode)
	{
		XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorcode", InfoNodeNameSpace);
		xmlNode.InnerText = errorCode.ToString(NumberFormatInfo.InvariantInfo);
		node.AppendChild(xmlNode);
	}

	internal static XmlNode MakeDetailsNode(string errorMessage, int errorCode)
	{
		XmlNode xmlNode = MakeDetailsNode();
		AddErrorMessage(xmlNode, errorMessage);
		AddErrorCode(xmlNode, errorCode);
		return xmlNode;
	}

	internal static XmlNode MakeDetailsNode(string errorMessage)
	{
		XmlNode xmlNode = MakeDetailsNode();
		AddErrorMessage(xmlNode, errorMessage);
		return xmlNode;
	}

	internal static SoapException MakeSoapException(string errorMessage, int errorCode)
	{
		return new PublishingSoapException(errorMessage, MakeDetailsNode(errorMessage, errorCode));
	}

	internal static SoapException MakeSoapException(string errorMessage)
	{
		return new PublishingSoapException(errorMessage, MakeDetailsNode(errorMessage));
	}

	internal static void ThrowSoapExceptionIfNullorEmpty(string param, string paramName)
	{
		if (string.IsNullOrEmpty(param))
		{
			ULS.SendTraceTag(901128u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "{0} is null or empty.", paramName);
			string formattedString = Resources.GetFormattedString("PublishingWebServiceArgumentNullOrEmpty", paramName);
			SoapException ex = MakeSoapException(formattedString);
			throw ex;
		}
	}

	internal static void ThrowSoapExceptionIfNull(object obj, string paramName)
	{
		if (obj == null)
		{
			ULS.SendTraceTag(901129u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "{0} is null.", paramName);
			string formattedString = Resources.GetFormattedString("PublishingWebServiceArgumentNull", paramName);
			SoapException ex = MakeSoapException(formattedString);
			throw ex;
		}
	}

	internal static SoapException MakeSoapException(Exception ex)
	{
		ULS.SendTraceTag(901130u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "The following exception was thrown : {0} .", ex.ToString());
		string formattedString = Resources.GetFormattedString("PublishingWebServiceUnknownException");
		SoapException ex2 = MakeSoapException(formattedString);
		throw ex2;
	}

	public static PublishingSoapException MakeSoapException(string message, XmlQualifiedName code)
	{
		return new PublishingSoapException(message, code);
	}

	public static void ThrowSoapException(string errorMessage, int errorCode)
	{
		throw MakeSoapException(errorMessage, errorCode);
	}

	internal static Exception HandleException(Exception ex)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		ULS.SendTraceTag(959736438u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "PublishingSoapException.HandleException() Exception: {0}", ex.ToString());
		if (ex == null)
		{
			throw new ArgumentNullException("ex");
		}
		if (ex is UnauthorizedAccessException)
		{
			return ex;
		}
		if (ex is SoapServerException)
		{
			return ex;
		}
		if (ex is SPException)
		{
			if (ex.InnerException is COMException ex2)
			{
				return MakeSoapException(ex2.Message, ex2.ErrorCode);
			}
			SPException ex3 = (SPException)ex;
			return MakeSoapException(ex.Message, ex3.ErrorCode);
		}
		if (ex is COMException)
		{
			COMException ex4 = (COMException)ex;
			return MakeSoapException(ex4.Message, ex4.ErrorCode);
		}
		return MakeSoapException(ex.Message);
	}
}
