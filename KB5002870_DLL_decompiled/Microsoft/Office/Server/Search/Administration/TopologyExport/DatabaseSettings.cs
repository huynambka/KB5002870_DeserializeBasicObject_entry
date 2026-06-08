using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class DatabaseSettings
{
	private TopologyComponentState componenetState = TopologyComponentState.New;

	private string server;

	private string name;

	private string username;

	private string password;

	private string failoverInstance;

	private bool isValid;

	private Guid databaseId;

	internal TopologyComponentState State
	{
		get
		{
			return componenetState;
		}
		set
		{
			componenetState = value;
		}
	}

	public string Server
	{
		get
		{
			return server;
		}
		set
		{
			server = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string FullName
	{
		get
		{
			if (string.IsNullOrEmpty(Server))
			{
				return Name;
			}
			return Server + "\\" + Name;
		}
	}

	public string Username
	{
		get
		{
			return username;
		}
		set
		{
			username = value;
		}
	}

	public string Password
	{
		get
		{
			return password;
		}
		set
		{
			password = value;
		}
	}

	public string FailoverInstance
	{
		get
		{
			return failoverInstance;
		}
		set
		{
			failoverInstance = value;
		}
	}

	public bool IsValid
	{
		get
		{
			return isValid;
		}
		set
		{
			isValid = value;
		}
	}

	public Guid DatabaseId
	{
		get
		{
			return databaseId;
		}
		set
		{
			databaseId = value;
		}
	}

	internal SPDatabaseParameters ToDatabaseParameters()
	{
		return SPDatabaseParameters.CreateParameters(Name, Server, Username, Password, FailoverInstance, (SPDatabaseParameterOptions)0);
	}

	internal void CopyFrom(SPDatabaseParameters database)
	{
		Server = database.Server;
		Name = database.Database;
		Username = database.Username;
		Password = database.Password;
		FailoverInstance = database.FailoverPartner;
		State = TopologyComponentState.Updated;
	}

	internal void CopyFrom(SPDatabase database)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(database.DatabaseConnectionString);
		Server = sqlConnectionStringBuilder.DataSource;
		Name = sqlConnectionStringBuilder.InitialCatalog;
		Username = database.Username;
		Password = database.Password;
		FailoverInstance = sqlConnectionStringBuilder.FailoverPartner;
		DatabaseId = ((SPPersistedObject)database).Id;
		State = TopologyComponentState.NoChanges;
	}

	internal void FromXml(XmlNode xmlNode)
	{
		XmlNode xmlNode2 = xmlNode["Server"];
		if (xmlNode2 == null)
		{
			throw TopologySettingsFormatException.MissingTag("Server", xmlNode);
		}
		Server = xmlNode2.InnerText;
		XmlNode xmlNode3 = xmlNode["Name"];
		if (xmlNode3 == null)
		{
			throw TopologySettingsFormatException.MissingTag("Name", xmlNode);
		}
		Name = xmlNode3.InnerText;
		XmlNode xmlNode4 = xmlNode["Username"];
		if (xmlNode4 != null)
		{
			Username = xmlNode4.InnerText;
		}
		else
		{
			Username = null;
		}
		XmlNode xmlNode5 = xmlNode["Password"];
		if (xmlNode5 != null)
		{
			Password = xmlNode5.InnerText;
		}
		else
		{
			Password = null;
		}
		XmlNode xmlNode6 = xmlNode["FailoverInstance"];
		if (xmlNode6 != null)
		{
			FailoverInstance = xmlNode6.InnerText;
		}
		else
		{
			FailoverInstance = null;
		}
		XmlNode xmlNode7 = xmlNode["DatabaseId"];
		if (xmlNode7 != null)
		{
			DatabaseId = new Guid(xmlNode7.InnerText);
		}
		else
		{
			DatabaseId = Guid.Empty;
		}
		XmlNode xmlNode8 = xmlNode["IsValid"];
		if (xmlNode8 != null)
		{
			IsValid = bool.Parse(xmlNode8.InnerText);
		}
		else
		{
			IsValid = false;
		}
		XmlNode xmlNode9 = xmlNode["State"];
		if (xmlNode9 != null)
		{
			State = (TopologyComponentState)Enum.Parse(typeof(TopologyComponentState), xmlNode9.InnerText);
		}
		else
		{
			State = TopologyComponentState.NoChanges;
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteElementString("Server", Server);
		writer.WriteElementString("Name", Name);
		if (!string.IsNullOrEmpty(Username))
		{
			writer.WriteElementString("Username", Username);
		}
		if (!string.IsNullOrEmpty(Password))
		{
			writer.WriteElementString("Password", Password);
		}
		if (!string.IsNullOrEmpty(FailoverInstance))
		{
			writer.WriteElementString("FailoverInstance", FailoverInstance);
		}
		if (Guid.Empty != DatabaseId && (options & TopologySettingsXmlOptions.WriteComponentIds) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("DatabaseId", DatabaseId.ToString());
		}
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("IsValid", IsValid.ToString());
			writer.WriteElementString("State", State.ToString());
		}
	}
}
