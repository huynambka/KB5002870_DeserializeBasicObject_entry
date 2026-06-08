using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.Security;
using Microsoft.SharePoint.Portal.SiteData;

namespace Microsoft.SharePoint.Portal.Search.PortalCrawl.SoapServer;

[Serializable]
internal class SoapServerException : SoapException
{
	private const int SPS_INTERNAL_ERROR = -2147211755;

	internal const int PRTH_E_OBJ_NOT_FOUND = -2147216895;

	internal const int PRTH_E_ACCESS_DENIED = -2147216891;

	public override string StackTrace => "";

	protected static string MyActor => null;

	protected static string InfoNodeNameSpace => "http://schemas.microsoft.com/sharepoint/soap/";

	protected static string DetailsNodeNameSpace => SoapException.DetailElementName.Namespace;

	protected SoapServerException(XmlNode details)
		: base(null, SoapException.ServerFaultCode, MyActor, details)
	{
	}

	protected SoapServerException(SerializationInfo si, StreamingContext sc)
		: base(si, sc)
	{
	}

	private static XmlNode MakeDetailsNode()
	{
		XmlDocument xmlDocument = new XmlDocument();
		return xmlDocument.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, DetailsNodeNameSpace);
	}

	protected static void AddErrorString(XmlNode node, string strError)
	{
		XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorstring", InfoNodeNameSpace);
		xmlNode.InnerText = strError;
		node.AppendChild(xmlNode);
	}

	protected static void AddErrorCode(XmlNode node, int code)
	{
		XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorcode", InfoNodeNameSpace);
		xmlNode.InnerText = "0x" + code.ToString("x8", CultureInfo.CurrentCulture);
		node.AppendChild(xmlNode);
	}

	protected static XmlNode MakeDetailsNode(string strError, int code)
	{
		XmlNode xmlNode = MakeDetailsNode();
		AddErrorString(xmlNode, strError);
		AddErrorCode(xmlNode, code);
		return xmlNode;
	}

	protected static XmlNode MakeDetailsNode(string strError)
	{
		XmlNode xmlNode = MakeDetailsNode();
		AddErrorString(xmlNode, strError);
		return xmlNode;
	}

	protected static SoapException MakeSoapException(string strError, int strCode)
	{
		return new SoapServerException(MakeDetailsNode(strError, strCode));
	}

	protected static SoapException MakeSoapException(string strError, int strCode, Exception e)
	{
		return new SoapServerException(MakeDetailsNode(strError, strCode));
	}

	protected static SoapException MakeSoapException(string strError)
	{
		return new SoapServerException(MakeDetailsNode(strError));
	}

	public static void ThrowSoapException(string strError, int strCode)
	{
		throw MakeSoapException(strError, strCode);
	}

	public static void ThrowSoapException(string strError, int strCode, Exception inner)
	{
		throw MakeSoapException(strError, strCode, inner);
	}

	internal static Exception HandleException(Exception ex, string strLogSource)
	{
		if (ex == null)
		{
			throw new ArgumentNullException("ex");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Critical))
		{
			PortalLog.LogStringTag(947206450u, ULSCat.msoulscat_soapserverexception_cs, strLogSource + " HandleException: " + ex.ToString());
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
			return MakeSoapException(ex.Message);
		}
		if (ex is CrawlItemNotExistException || ex is CrawlBucketNotExistException || ex is ProfileCrawlNotExistException)
		{
			return MakeSoapException(ex.Message, -2147216895);
		}
		if (ex is AccessDeniedException)
		{
			return MakeSoapException(ex.Message, -2147216891);
		}
		if (ex is COMException)
		{
			COMException ex3 = (COMException)ex;
			return MakeSoapException(ex3.Message, ex3.ErrorCode);
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Critical))
		{
			PortalLog.LogStringTag(929853306u, ULSCat.msoulscat_soapserverexception_cs, strLogSource + " Throwing SPS_INTERNAL_ERROR");
		}
		return MakeSoapException(ex.Message, -2147211755);
	}
}
