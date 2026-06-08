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
public class _sList
{
	private string internalNameField;

	private string titleField;

	private string descriptionField;

	private string baseTypeField;

	private string baseTemplateField;

	private string defaultViewUrlField;

	private string lastModifiedField;

	private string permIdField;

	private bool inheritedSecurityField;

	private bool allowAnonymousAccessField;

	private bool anonymousViewListItemsField;

	private int readSecurityField;

	public string InternalName
	{
		get
		{
			return internalNameField;
		}
		set
		{
			internalNameField = value;
		}
	}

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

	public string LastModified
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

	public string PermId
	{
		get
		{
			return permIdField;
		}
		set
		{
			permIdField = value;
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
}
