using System;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public abstract class ComponentSettings
{
	private TopologyComponentState componenetState = TopologyComponentState.New;

	private string serverName;

	private string indexLocation;

	private Guid componentId;

	private bool isValid;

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

	public string ServerName
	{
		get
		{
			return serverName;
		}
		set
		{
			serverName = value;
		}
	}

	public string IndexLocation
	{
		get
		{
			return indexLocation;
		}
		set
		{
			indexLocation = value;
		}
	}

	public Guid ComponentId
	{
		get
		{
			return componentId;
		}
		set
		{
			componentId = value;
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

	internal virtual void FromXml(XmlNode xmlNode)
	{
		XmlNode xmlNode2 = xmlNode["ServerName"];
		if (xmlNode2 == null)
		{
			throw TopologySettingsFormatException.MissingTag("ServerName", xmlNode);
		}
		ServerName = xmlNode2.InnerText;
		XmlNode xmlNode3 = xmlNode["IndexLocation"];
		if (xmlNode3 == null)
		{
			throw TopologySettingsFormatException.MissingTag("IndexLocation", xmlNode);
		}
		IndexLocation = xmlNode3.InnerText;
		XmlNode xmlNode4 = xmlNode["ComponentId"];
		if (xmlNode4 != null)
		{
			ComponentId = new Guid(xmlNode4.InnerText);
		}
		else
		{
			ComponentId = Guid.Empty;
		}
		XmlNode xmlNode5 = xmlNode["IsValid"];
		if (xmlNode5 != null)
		{
			IsValid = bool.Parse(xmlNode5.InnerText);
		}
		else
		{
			IsValid = false;
		}
		XmlNode xmlNode6 = xmlNode["State"];
		if (xmlNode6 != null)
		{
			State = (TopologyComponentState)Enum.Parse(typeof(TopologyComponentState), xmlNode6.InnerText);
		}
		else
		{
			State = TopologyComponentState.NoChanges;
		}
	}

	internal virtual void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteElementString("ServerName", ServerName);
		writer.WriteElementString("IndexLocation", IndexLocation);
		if ((options & TopologySettingsXmlOptions.WriteComponentIds) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("ComponentId", ComponentId.ToString());
		}
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("IsValid", IsValid.ToString());
			writer.WriteElementString("State", State.ToString());
		}
	}
}
