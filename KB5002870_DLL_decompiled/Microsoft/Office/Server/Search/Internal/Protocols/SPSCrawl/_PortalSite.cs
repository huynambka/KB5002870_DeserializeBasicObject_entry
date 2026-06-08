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
public class _PortalSite
{
	private string strSiteIdField;

	private string strPortalUrlField;

	private string strPortalUrlLastModifiedField;

	private int iLocaleField;

	private string strSiteNameField;

	private string strApplicationIdField;

	private string strPartitionIdField;

	public string strSiteId
	{
		get
		{
			return strSiteIdField;
		}
		set
		{
			strSiteIdField = value;
		}
	}

	public string strPortalUrl
	{
		get
		{
			return strPortalUrlField;
		}
		set
		{
			strPortalUrlField = value;
		}
	}

	public string strPortalUrlLastModified
	{
		get
		{
			return strPortalUrlLastModifiedField;
		}
		set
		{
			strPortalUrlLastModifiedField = value;
		}
	}

	public int iLocale
	{
		get
		{
			return iLocaleField;
		}
		set
		{
			iLocaleField = value;
		}
	}

	public string strSiteName
	{
		get
		{
			return strSiteNameField;
		}
		set
		{
			strSiteNameField = value;
		}
	}

	public string strApplicationId
	{
		get
		{
			return strApplicationIdField;
		}
		set
		{
			strApplicationIdField = value;
		}
	}

	public string strPartitionId
	{
		get
		{
			return strPartitionIdField;
		}
		set
		{
			strPartitionIdField = value;
		}
	}
}
