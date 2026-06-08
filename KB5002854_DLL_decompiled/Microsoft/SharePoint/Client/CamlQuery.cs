using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CamlQuery", ValueObject = true, ServerTypeId = "{3d248d7b-fc86-40a3-aa97-02a75d69fb8a}")]
public class CamlQuery : ClientValueObject
{
	private bool m_allowIncrementalResults;

	private bool m_datesInUtc;

	private ResourcePath m_folderServerRelativePath;

	private string m_folderServerRelativeUrl;

	private ListItemCollectionPosition m_listItemCollectionPosition;

	private string m_viewXml;

	[Remote]
	public bool AllowIncrementalResults
	{
		get
		{
			return m_allowIncrementalResults;
		}
		set
		{
			m_allowIncrementalResults = value;
		}
	}

	[Remote]
	public bool DatesInUtc
	{
		get
		{
			return m_datesInUtc;
		}
		set
		{
			m_datesInUtc = value;
		}
	}

	[Remote]
	public ResourcePath FolderServerRelativePath
	{
		get
		{
			return m_folderServerRelativePath;
		}
		set
		{
			m_folderServerRelativePath = value;
		}
	}

	[Remote]
	public string FolderServerRelativeUrl
	{
		get
		{
			return m_folderServerRelativeUrl;
		}
		set
		{
			m_folderServerRelativeUrl = value;
		}
	}

	[Remote]
	public ListItemCollectionPosition ListItemCollectionPosition
	{
		get
		{
			return m_listItemCollectionPosition;
		}
		set
		{
			m_listItemCollectionPosition = value;
		}
	}

	[Remote]
	public string ViewXml
	{
		get
		{
			return m_viewXml;
		}
		set
		{
			m_viewXml = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{3d248d7b-fc86-40a3-aa97-02a75d69fb8a}";

	public CamlQuery()
	{
		m_datesInUtc = true;
	}

	public static CamlQuery CreateAllItemsQuery()
	{
		CamlQuery camlQuery = new CamlQuery();
		camlQuery.ViewXml = "<View Scope=\"RecursiveAll\">\r\n    <Query>\r\n    </Query>\r\n</View>";
		return camlQuery;
	}

	public static CamlQuery CreateAllItemsQuery(int rowLimit, params string[] viewFields)
	{
		if (rowLimit <= 0)
		{
			throw new ArgumentOutOfRangeException("rowLimit");
		}
		if (viewFields == null)
		{
			throw new ArgumentNullException("viewFields");
		}
		CamlQuery camlQuery = new CamlQuery();
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings);
		xmlWriter.WriteStartElement("View");
		xmlWriter.WriteAttributeString("Scope", "RecursiveAll");
		if (viewFields.Length > 0)
		{
			xmlWriter.WriteStartElement("ViewFields");
			foreach (string value in viewFields)
			{
				if (!string.IsNullOrEmpty(value))
				{
					xmlWriter.WriteStartElement("FieldRef");
					xmlWriter.WriteAttributeString("Name", value);
					xmlWriter.WriteEndElement();
				}
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteElementString("RowLimit", rowLimit.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteEndElement();
		xmlWriter.Close();
		camlQuery.ViewXml = stringBuilder.ToString();
		return camlQuery;
	}

	public static CamlQuery CreateAllFoldersQuery()
	{
		CamlQuery camlQuery = new CamlQuery();
		camlQuery.ViewXml = "<View Scope=\"RecursiveAll\">\r\n    <Query>\r\n        <Where>\r\n            <Eq>\r\n                <FieldRef Name=\"FSObjType\" />\r\n                <Value Type=\"Integer\">1</Value>\r\n            </Eq>\r\n        </Where>\r\n    </Query>\r\n</View>";
		return camlQuery;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AllowIncrementalResults");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowIncrementalResults, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DatesInUtc");
		DataConvert.WriteValueToXmlElement(writer, (object)DatesInUtc, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FolderServerRelativePath");
		DataConvert.WriteValueToXmlElement(writer, (object)FolderServerRelativePath, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FolderServerRelativeUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)FolderServerRelativeUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ListItemCollectionPosition");
		DataConvert.WriteValueToXmlElement(writer, (object)ListItemCollectionPosition, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewXml");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewXml, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AllowIncrementalResults":
			flag = true;
			reader.ReadName();
			m_allowIncrementalResults = reader.ReadBoolean();
			break;
		case "DatesInUtc":
			flag = true;
			reader.ReadName();
			m_datesInUtc = reader.ReadBoolean();
			break;
		case "FolderServerRelativePath":
			flag = true;
			reader.ReadName();
			m_folderServerRelativePath = reader.Read<ResourcePath>();
			break;
		case "FolderServerRelativeUrl":
			flag = true;
			reader.ReadName();
			m_folderServerRelativeUrl = reader.ReadString();
			break;
		case "ListItemCollectionPosition":
			flag = true;
			reader.ReadName();
			m_listItemCollectionPosition = reader.Read<ListItemCollectionPosition>();
			break;
		case "ViewXml":
			flag = true;
			reader.ReadName();
			m_viewXml = reader.ReadString();
			break;
		}
		return flag;
	}
}
