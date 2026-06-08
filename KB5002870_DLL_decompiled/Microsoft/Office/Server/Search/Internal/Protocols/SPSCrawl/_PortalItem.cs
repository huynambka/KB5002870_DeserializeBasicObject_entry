using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[Serializable]
[XmlType(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/PortalCrawl/")]
public class _PortalItem
{
	private string idField;

	private DateTime lastModifiedField;

	public string ID
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	public DateTime LastModified
	{
		get
		{
			return lastModifiedField;
		}
		set
		{
			lastModifiedField = value;
		}
	}
}
