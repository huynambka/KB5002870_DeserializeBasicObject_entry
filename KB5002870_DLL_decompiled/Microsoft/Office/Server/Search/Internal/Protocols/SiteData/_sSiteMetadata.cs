using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class _sSiteMetadata
{
	private DateTime lastModifiedField;

	private DateTime lastModifiedForceRecrawlField;

	private bool smallSiteField;

	private string portalUrlField;

	private string userProfileGUIDField;

	private bool validSecurityInfoField;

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

	public DateTime LastModifiedForceRecrawl
	{
		get
		{
			return lastModifiedForceRecrawlField;
		}
		set
		{
			lastModifiedForceRecrawlField = value;
		}
	}

	public bool SmallSite
	{
		get
		{
			return smallSiteField;
		}
		set
		{
			smallSiteField = value;
		}
	}

	public string PortalUrl
	{
		get
		{
			return portalUrlField;
		}
		set
		{
			portalUrlField = value;
		}
	}

	public string UserProfileGUID
	{
		get
		{
			return userProfileGUIDField;
		}
		set
		{
			userProfileGUIDField = value;
		}
	}

	public bool ValidSecurityInfo
	{
		get
		{
			return validSecurityInfoField;
		}
		set
		{
			validSecurityInfoField = value;
		}
	}
}
