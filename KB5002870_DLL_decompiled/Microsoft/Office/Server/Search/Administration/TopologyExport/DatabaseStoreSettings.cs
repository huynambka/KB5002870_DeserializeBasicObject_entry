using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public abstract class DatabaseStoreSettings
{
	private string id;

	private DatabaseSettings database;

	internal string Id
	{
		get
		{
			if (id == null)
			{
				id = Database.Server + "-" + Database.Name;
			}
			return id;
		}
	}

	public DatabaseSettings Database
	{
		get
		{
			if (database == null)
			{
				database = new DatabaseSettings();
			}
			return database;
		}
		set
		{
			database = value;
		}
	}

	internal TopologyComponentState State
	{
		get
		{
			return database.State;
		}
		set
		{
			database.State = value;
		}
	}

	internal virtual void FromXml(XmlNode xmlNode)
	{
		XmlNode xmlNode2 = xmlNode["Id"];
		if (xmlNode2 == null)
		{
			throw TopologySettingsFormatException.MissingTag("Id", xmlNode);
		}
		id = xmlNode2.InnerText;
		XmlNode xmlNode3 = xmlNode["Database"];
		if (xmlNode3 == null)
		{
			throw TopologySettingsFormatException.MissingTag("Database", xmlNode);
		}
		database = new DatabaseSettings();
		database.FromXml(xmlNode3);
	}

	internal virtual void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteElementString("Id", Id);
		writer.WriteStartElement("Database");
		Database.WriteXml(writer, options);
		writer.WriteEndElement();
	}
}
