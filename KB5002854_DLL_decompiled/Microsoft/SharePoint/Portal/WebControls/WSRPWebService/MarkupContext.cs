using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class MarkupContext
{
	private bool useCachedMarkupField;

	private string mimeTypeField;

	private string markupStringField;

	private byte[] markupBinaryField;

	private string localeField;

	private bool requiresUrlRewritingField;

	private CacheControl cacheControlField;

	private string preferredTitleField;

	private XmlElement[] extensionsField;

	[DefaultValue(false)]
	public bool useCachedMarkup
	{
		get
		{
			return useCachedMarkupField;
		}
		set
		{
			useCachedMarkupField = value;
		}
	}

	public string mimeType
	{
		get
		{
			return mimeTypeField;
		}
		set
		{
			mimeTypeField = value;
		}
	}

	public string markupString
	{
		get
		{
			return markupStringField;
		}
		set
		{
			markupStringField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] markupBinary
	{
		get
		{
			return markupBinaryField;
		}
		set
		{
			markupBinaryField = value;
		}
	}

	public string locale
	{
		get
		{
			return localeField;
		}
		set
		{
			localeField = value;
		}
	}

	[DefaultValue(false)]
	public bool requiresUrlRewriting
	{
		get
		{
			return requiresUrlRewritingField;
		}
		set
		{
			requiresUrlRewritingField = value;
		}
	}

	public CacheControl cacheControl
	{
		get
		{
			return cacheControlField;
		}
		set
		{
			cacheControlField = value;
		}
	}

	public string preferredTitle
	{
		get
		{
			return preferredTitleField;
		}
		set
		{
			preferredTitleField = value;
		}
	}

	[XmlElement("extensions")]
	public XmlElement[] extensions
	{
		get
		{
			return extensionsField;
		}
		set
		{
			extensionsField = value;
		}
	}

	public MarkupContext()
	{
		useCachedMarkupField = false;
		requiresUrlRewritingField = false;
	}
}
