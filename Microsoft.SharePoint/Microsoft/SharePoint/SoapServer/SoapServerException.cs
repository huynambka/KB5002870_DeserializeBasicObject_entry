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

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001EFD RID: 7933
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SoapServerException : SoapException
	{
		// Token: 0x06013A9E RID: 80542 RVA: 0x007A0317 File Offset: 0x0079E517
		protected SoapServerException(XmlNode details)
			: base(null, SoapException.ServerFaultCode, SoapServerException.MyActor, details)
		{
		}

		// Token: 0x06013A9F RID: 80543 RVA: 0x007A032B File Offset: 0x0079E52B
		protected SoapServerException(string message, XmlQualifiedName code)
			: base(message, code, SoapServerException.MyActor)
		{
		}

		// Token: 0x17005F21 RID: 24353
		// (get) Token: 0x06013AA0 RID: 80544 RVA: 0x007A033A File Offset: 0x0079E53A
		public override string StackTrace
		{
			get
			{
				return "";
			}
		}

		// Token: 0x17005F22 RID: 24354
		// (get) Token: 0x06013AA1 RID: 80545 RVA: 0x007A0341 File Offset: 0x0079E541
		protected static string MyActor
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17005F23 RID: 24355
		// (get) Token: 0x06013AA2 RID: 80546 RVA: 0x007A0344 File Offset: 0x0079E544
		protected static string InfoNodeNameSpace
		{
			get
			{
				return SoapServerException.SharePointSoapNamespace;
			}
		}

		// Token: 0x17005F24 RID: 24356
		// (get) Token: 0x06013AA3 RID: 80547 RVA: 0x007A034B File Offset: 0x0079E54B
		protected static string DetailsNodeNameSpace
		{
			get
			{
				return SoapException.DetailElementName.Namespace;
			}
		}

		// Token: 0x06013AA4 RID: 80548 RVA: 0x007A0358 File Offset: 0x0079E558
		private static XmlNode MakeDetailsNode()
		{
			XmlDocument xmlDocument = new XmlDocument();
			return xmlDocument.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, SoapServerException.DetailsNodeNameSpace);
		}

		// Token: 0x06013AA5 RID: 80549 RVA: 0x007A0384 File Offset: 0x0079E584
		protected static void AddErrorString(XmlNode node, string strError)
		{
			XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorstring", SoapServerException.InfoNodeNameSpace);
			xmlNode.InnerText = strError;
			node.AppendChild(xmlNode);
		}

		// Token: 0x06013AA6 RID: 80550 RVA: 0x007A03B8 File Offset: 0x0079E5B8
		protected static void AddErrorCode(XmlNode node, int code)
		{
			XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Element, "errorcode", SoapServerException.InfoNodeNameSpace);
			xmlNode.InnerText = "0x" + code.ToString("x8");
			node.AppendChild(xmlNode);
		}

		// Token: 0x06013AA7 RID: 80551 RVA: 0x007A0400 File Offset: 0x0079E600
		protected static XmlNode MakeDetailsNode(string strError, int code)
		{
			XmlNode xmlNode = SoapServerException.MakeDetailsNode();
			SoapServerException.AddErrorString(xmlNode, strError);
			SoapServerException.AddErrorCode(xmlNode, code);
			return xmlNode;
		}

		// Token: 0x06013AA8 RID: 80552 RVA: 0x007A0424 File Offset: 0x0079E624
		protected static XmlNode MakeDetailsNode(string strError)
		{
			XmlNode xmlNode = SoapServerException.MakeDetailsNode();
			SoapServerException.AddErrorString(xmlNode, strError);
			return xmlNode;
		}

		// Token: 0x06013AA9 RID: 80553 RVA: 0x007A0440 File Offset: 0x0079E640
		protected static SoapException MakeSoapException(string strError, int strCode)
		{
			string text = SPException.RemoveNativeStackMessage(strError);
			return new SoapServerException(SoapServerException.MakeDetailsNode(text, strCode));
		}

		// Token: 0x06013AAA RID: 80554 RVA: 0x007A0464 File Offset: 0x0079E664
		protected static SoapException MakeSoapException(string strError, int strCode, Exception e)
		{
			string text = SPException.RemoveNativeStackMessage(strError);
			return new SoapServerException(SoapServerException.MakeDetailsNode(text, strCode));
		}

		// Token: 0x06013AAB RID: 80555 RVA: 0x007A0488 File Offset: 0x0079E688
		protected static SoapException MakeSoapException(string strError)
		{
			string text = SPException.RemoveNativeStackMessage(strError);
			return new SoapServerException(SoapServerException.MakeDetailsNode(text));
		}

		// Token: 0x06013AAC RID: 80556 RVA: 0x007A04AC File Offset: 0x0079E6AC
		public static SoapServerException MakeSoapException(string message, XmlQualifiedName code)
		{
			string text = SPException.RemoveNativeStackMessage(message);
			return new SoapServerException(text, code);
		}

		// Token: 0x06013AAD RID: 80557 RVA: 0x007A04C7 File Offset: 0x0079E6C7
		public static void ThrowSoapException(string strError, int strCode)
		{
			throw SoapServerException.MakeSoapException(strError, strCode);
		}

		// Token: 0x06013AAE RID: 80558 RVA: 0x007A04D0 File Offset: 0x0079E6D0
		public static void ThrowSoapException(string strError, int strCode, Exception inner)
		{
			throw SoapServerException.MakeSoapException(strError, strCode, inner);
		}

		// Token: 0x06013AAF RID: 80559 RVA: 0x007A04DC File Offset: 0x0079E6DC
		public static Exception HandleException(Exception ex)
		{
			if (ex == null)
			{
				return SoapServerException.MakeSoapException("NULL SOAP exception.");
			}
			if (ex is UnauthorizedAccessException)
			{
				return ex;
			}
			ULS.SendTraceTag(1635149432U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SOAP exception: {0}", new object[] { ex });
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
				COMException ex2 = ex.InnerException as COMException;
				if (ex2 != null)
				{
					return SoapServerException.MakeSoapException(ex2.Message, ex2.ErrorCode);
				}
				SPException ex3 = (SPException)ex;
				return SoapServerException.MakeSoapException(ex.Message, ex3.ErrorCode);
			}
			else
			{
				if (ex is OutOfMemoryException)
				{
					return SoapServerException.MakeSoapException(ex.Message, -2147024882);
				}
				if (ex is COMException)
				{
					COMException ex4 = (COMException)ex;
					return SoapServerException.MakeSoapException(ex4.Message, ex4.ErrorCode);
				}
				if (ex is SqlException)
				{
					return SoapServerException.MakeSoapException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericWebPartError", new object[0]));
				}
				return SoapServerException.MakeSoapException(ex.Message);
			}
		}

		// Token: 0x0400CCE7 RID: 52455
		private static string SharePointSoapNamespace = "http://schemas.microsoft.com/sharepoint/soap/";
	}
}
