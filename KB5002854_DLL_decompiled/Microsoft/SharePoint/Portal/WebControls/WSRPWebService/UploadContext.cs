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
public class UploadContext
{
	private string mimeTypeField;

	private byte[] uploadDataField;

	private NamedString[] mimeAttributesField;

	private XmlElement[] extensionsField;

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

	[XmlElement(DataType = "base64Binary")]
	public byte[] uploadData
	{
		get
		{
			return uploadDataField;
		}
		set
		{
			uploadDataField = value;
		}
	}

	[XmlElement("mimeAttributes")]
	public NamedString[] mimeAttributes
	{
		get
		{
			return mimeAttributesField;
		}
		set
		{
			mimeAttributesField = value;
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
