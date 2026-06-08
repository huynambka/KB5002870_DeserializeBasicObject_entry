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
public class _sListMetadata
{
	private string titleField;

	private string descriptionField;

	private string baseTypeField;

	private string baseTemplateField;

	private string defaultViewUrlField;

	private DateTime lastModifiedField;

	private DateTime lastModifiedForceRecrawlField;

	private string authorField;

	private bool validSecurityInfoField;

	private bool inheritedSecurityField;

	private bool allowAnonymousAccessField;

	private bool anonymousViewListItemsField;

	private int readSecurityField;

	private string permissionsField;

	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	public string BaseType
	{
		get
		{
			return baseTypeField;
		}
		set
		{
			baseTypeField = value;
		}
	}

	public string BaseTemplate
	{
		get
		{
			return baseTemplateField;
		}
		set
		{
			baseTemplateField = value;
		}
	}

	public string DefaultViewUrl
	{
		get
		{
			return defaultViewUrlField;
		}
		set
		{
			defaultViewUrlField = value;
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

	public string Author
	{
		get
		{
			return authorField;
		}
		set
		{
			authorField = value;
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

	public bool InheritedSecurity
	{
		get
		{
			return inheritedSecurityField;
		}
		set
		{
			inheritedSecurityField = value;
		}
	}

	public bool AllowAnonymousAccess
	{
		get
		{
			return allowAnonymousAccessField;
		}
		set
		{
			allowAnonymousAccessField = value;
		}
	}

	public bool AnonymousViewListItems
	{
		get
		{
			return anonymousViewListItemsField;
		}
		set
		{
			anonymousViewListItemsField = value;
		}
	}

	public int ReadSecurity
	{
		get
		{
			return readSecurityField;
		}
		set
		{
			readSecurityField = value;
		}
	}

	public string Permissions
	{
		get
		{
			return permissionsField;
		}
		set
		{
			permissionsField = value;
		}
	}
}
