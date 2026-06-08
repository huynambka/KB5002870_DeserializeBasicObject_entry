using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC;

public class SerializedAttachment
{
	private string entityName;

	private string entityNamespace;

	private string entityInstanceId;

	[XmlAttribute("N")]
	public string EntityName
	{
		get
		{
			return entityName;
		}
		set
		{
			entityName = value;
		}
	}

	[XmlAttribute("NS")]
	public string EntityNamespace
	{
		get
		{
			return entityNamespace;
		}
		set
		{
			entityNamespace = value;
		}
	}

	[XmlAttribute("ID")]
	public string EntityInstanceId
	{
		get
		{
			return entityInstanceId;
		}
		set
		{
			entityInstanceId = value;
		}
	}

	public SerializedAttachment()
	{
	}

	internal SerializedAttachment(InlineEntityAttachment attachment)
	{
		Util.EnsureNotNull("attachment", attachment);
		entityInstanceId = attachment.EntityInstanceId;
		entityName = attachment.EntityName;
		entityNamespace = attachment.EntityNamespace;
	}
}
