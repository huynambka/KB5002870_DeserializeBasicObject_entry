using System;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls.WSRPWebService;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType(Namespace = "urn:oasis:names:tc:wsrp:v1:types")]
public class Templates
{
	private string defaultTemplateField;

	private string blockingActionTemplateField;

	private string renderTemplateField;

	private string resourceTemplateField;

	private string secureDefaultTemplateField;

	private string secureBlockingActionTemplateField;

	private string secureRenderTemplateField;

	private string secureResourceTemplateField;

	private XmlElement[] extensionsField;

	[XmlElement(IsNullable = true)]
	public string defaultTemplate
	{
		get
		{
			return defaultTemplateField;
		}
		set
		{
			defaultTemplateField = value;
		}
	}

	public string blockingActionTemplate
	{
		get
		{
			return blockingActionTemplateField;
		}
		set
		{
			blockingActionTemplateField = value;
		}
	}

	public string renderTemplate
	{
		get
		{
			return renderTemplateField;
		}
		set
		{
			renderTemplateField = value;
		}
	}

	public string resourceTemplate
	{
		get
		{
			return resourceTemplateField;
		}
		set
		{
			resourceTemplateField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string secureDefaultTemplate
	{
		get
		{
			return secureDefaultTemplateField;
		}
		set
		{
			secureDefaultTemplateField = value;
		}
	}

	public string secureBlockingActionTemplate
	{
		get
		{
			return secureBlockingActionTemplateField;
		}
		set
		{
			secureBlockingActionTemplateField = value;
		}
	}

	public string secureRenderTemplate
	{
		get
		{
			return secureRenderTemplateField;
		}
		set
		{
			secureRenderTemplateField = value;
		}
	}

	public string secureResourceTemplate
	{
		get
		{
			return secureResourceTemplateField;
		}
		set
		{
			secureResourceTemplateField = value;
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
}
