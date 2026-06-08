using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.SoapServer;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SoapServerException : SoapException
{
	private static string SharePointSoapNamespace = "http://schemas.microsoft.com/sharepoint/soap/";

	public override string StackTrace => "";

	protected static string MyActor => null;

	protected static string InfoNodeNameSpace => SharePointSoapNamespace;

	protected static string DetailsNodeNameSpace => SoapException.DetailElementName.Namespace;

	protected SoapServerException(XmlNode details)
		: base(null, SoapException.ServerFaultCode, MyActor, details)
	{
	}

	protected SoapServerException(string message, XmlQualifiedName code)
		: base(message, code, MyActor)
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
		xmlNode.InnerText = "0x" + code.ToString("x8");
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
		string strError2 = SPException.RemoveNativeStackMessage(strError);
		return new SoapServerException(MakeDetailsNode(strError2, strCode));
	}

	protected static SoapException MakeSoapException(string strError, int strCode, Exception e)
	{
		string strError2 = SPException.RemoveNativeStackMessage(strError);
		return new SoapServerException(MakeDetailsNode(strError2, strCode));
	}

	protected static SoapException MakeSoapException(string strError)
	{
		string strError2 = SPException.RemoveNativeStackMessage(strError);
		return new SoapServerException(MakeDetailsNode(strError2));
	}

	public static SoapServerException MakeSoapException(string message, XmlQualifiedName code)
	{
		string message2 = SPException.RemoveNativeStackMessage(message);
		return new SoapServerException(message2, code);
	}

	public static void ThrowSoapException(string strError, int strCode)
	{
		throw MakeSoapException(strError, strCode);
	}

	public static void ThrowSoapException(string strError, int strCode, Exception inner)
	{
		throw MakeSoapException(strError, strCode, inner);
	}

	public static Exception HandleException(Exception ex)
	{
		if (ex == null)
		{
			return MakeSoapException("NULL SOAP exception.");
		}
		if (ex is UnauthorizedAccessException)
		{
			return ex;
		}
		ULS.SendTraceTag(1635149432u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SOAP exception: {0}", ex);
		if (ex is SoapServerException)
		{
			return ex;
		}
		if (ex is NeedSsoCredentialsException)
		{
			return new SoapServerException(ex.Message, new XmlQualifiedName("Passthrough"));
		}
		if (ex is NeedHybridSsoCredentialsException)
		{
			return new SoapServerException(ex.Message, new XmlQualifiedName("Passthrough"));
		}
		if (ex is DataSourceControlDisabledException)
		{
			return new SoapServerException(ex.Message, new XmlQualifiedName("Passthrough"));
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
		if (ex is OutOfMemoryException)
		{
			return MakeSoapException(ex.Message, -2147024882);
		}
		if (ex is COMException)
		{
			COMException ex4 = (COMException)ex;
			return MakeSoapException(ex4.Message, ex4.ErrorCode);
		}
		if (ex is SqlException)
		{
			return MakeSoapException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericWebPartError"));
		}
		return MakeSoapException(ex.Message);
	}
}
