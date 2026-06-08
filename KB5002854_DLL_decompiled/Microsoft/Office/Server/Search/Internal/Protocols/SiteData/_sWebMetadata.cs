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
public class _sWebMetadata
{
	private string webIDField;

	private string titleField;

	private string descriptionField;

	private string authorField;

	private uint languageField;

	private DateTime lastModifiedField;

	private DateTime lastModifiedForceRecrawlField;

	private string noIndexField;

	private bool validSecurityInfoField;

	private bool inheritedSecurityField;

	private bool allowAnonymousAccessField;

	private bool anonymousViewListItemsField;

	private string permissionsField;

	private bool externalSecurityField;

	private string categoryIdField;

	private string categoryNameField;

	private string categoryIdPathField;

	private bool isBucketWebField;

	private bool usedInAutocatField;

	private string categoryBucketIDField;

	public string WebID
	{
		get
		{
			return webIDField;
		}
		set
		{
			webIDField = value;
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

	public uint Language
	{
		get
		{
			return languageField;
		}
		set
		{
			languageField = value;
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

	public string NoIndex
	{
		get
		{
			return noIndexField;
		}
		set
		{
			noIndexField = value;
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

	public bool ExternalSecurity
	{
		get
		{
			return externalSecurityField;
		}
		set
		{
			externalSecurityField = value;
		}
	}

	public string CategoryId
	{
		get
		{
			return categoryIdField;
		}
		set
		{
			categoryIdField = value;
		}
	}

	public string CategoryName
	{
		get
		{
			return categoryNameField;
		}
		set
		{
			categoryNameField = value;
		}
	}

	public string CategoryIdPath
	{
		get
		{
			return categoryIdPathField;
		}
		set
		{
			categoryIdPathField = value;
		}
	}

	public bool IsBucketWeb
	{
		get
		{
			return isBucketWebField;
		}
		set
		{
			isBucketWebField = value;
		}
	}

	public bool UsedInAutocat
	{
		get
		{
			return usedInAutocatField;
		}
		set
		{
			usedInAutocatField = value;
		}
	}

	public string CategoryBucketID
	{
		get
		{
			return categoryBucketIDField;
		}
		set
		{
			categoryBucketIDField = value;
		}
	}
}
