using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SuppressUnmanagedCodeSecurity]
internal class NativeDigitalSignatureWrapper
{
	internal static class NativeMethods
	{
		[DllImport("offxml.dll")]
		public unsafe static extern uint DllXmlDSigVerify([MarshalAs(UnmanagedType.LPWStr)] string bstrDocument, [MarshalAs(UnmanagedType.LPWStr)] string bstrSignatureXPath, [MarshalAs(UnmanagedType.LPWStr)] string bstrNamespaces, int* fSuccessful);
	}

	private static IntPtr s_hOffxmlDll = (IntPtr)0;

	private NativeDigitalSignatureWrapper()
	{
	}

	public unsafe static bool XmlDSigVerify(XmlNode signatureNode)
	{
		int num = 0;
		EnsureOffxmlDllHasBeenLoaded();
		string documentAsString = GetDocumentAsString(signatureNode);
		string nodeXPath = GetNodeXPath(signatureNode);
		if (NativeMethods.DllXmlDSigVerify(documentAsString, nodeXPath, null, &num) == 0)
		{
			return num != 0;
		}
		return false;
	}

	private static string GetDocumentAsString(XmlNode signatureNode)
	{
		XmlDocument ownerDocument = signatureNode.OwnerDocument;
		return ownerDocument.OuterXml;
	}

	private static string GetNodeXPath(XmlNode signatureNode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		BuildNodeXPath(signatureNode, stringBuilder);
		return stringBuilder.ToString();
	}

	private static void BuildNodeXPath(XmlNode currentNode, StringBuilder xpathBuffer)
	{
		XmlNode parentNode = currentNode.ParentNode;
		if (parentNode != null && !(parentNode is XmlDocument))
		{
			BuildNodeXPath(parentNode, xpathBuffer);
		}
		if (currentNode.NamespaceURI != null && currentNode.NamespaceURI != "")
		{
			xpathBuffer.Append("/*[local-name()=\"");
			xpathBuffer.Append(currentNode.LocalName);
			xpathBuffer.Append("\" and namespace-uri()=\"");
			xpathBuffer.Append(currentNode.NamespaceURI);
			xpathBuffer.Append("\"]");
		}
		else
		{
			xpathBuffer.Append("/");
			xpathBuffer.Append(currentNode.LocalName);
		}
	}

	private static void EnsureOffxmlDllHasBeenLoaded()
	{
		if (s_hOffxmlDll == (IntPtr)0)
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("bin\\offxml.dll");
			s_hOffxmlDll = Kernel.LoadLibrary(currentGenericSetupPath);
		}
	}
}
