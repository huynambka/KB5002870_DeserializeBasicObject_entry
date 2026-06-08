using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.Visualization", ValueObject = true, ServerTypeId = "{e19fe976-fcf7-4e2b-a738-ae521f941767}")]
public class Visualization : ClientValueObject
{
	private VisualizationStyleSet m_defaultScreen;

	private VisualizationStyleSet m_detailView;

	private VisualizationStyleSet m_mediumScreen;

	private VisualizationStyleSet m_smallScreen;

	private VisualizationAppInfo m_visualizationAppInfo;

	private VisualizationType m_visualizationType;

	[Remote]
	public VisualizationStyleSet DefaultScreen
	{
		get
		{
			return m_defaultScreen;
		}
		set
		{
			m_defaultScreen = value;
		}
	}

	[Remote]
	public VisualizationStyleSet DetailView
	{
		get
		{
			return m_detailView;
		}
		set
		{
			m_detailView = value;
		}
	}

	[Remote]
	public VisualizationStyleSet MediumScreen
	{
		get
		{
			return m_mediumScreen;
		}
		set
		{
			m_mediumScreen = value;
		}
	}

	[Remote]
	public VisualizationStyleSet SmallScreen
	{
		get
		{
			return m_smallScreen;
		}
		set
		{
			m_smallScreen = value;
		}
	}

	[Remote]
	public VisualizationAppInfo VisualizationAppInfo
	{
		get
		{
			return m_visualizationAppInfo;
		}
		set
		{
			m_visualizationAppInfo = value;
		}
	}

	[Remote]
	public VisualizationType VisualizationType
	{
		get
		{
			return m_visualizationType;
		}
		set
		{
			m_visualizationType = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{e19fe976-fcf7-4e2b-a738-ae521f941767}";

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
		writer.WriteAttributeString("Name", "DefaultScreen");
		DataConvert.WriteValueToXmlElement(writer, (object)DefaultScreen, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DetailView");
		DataConvert.WriteValueToXmlElement(writer, (object)DetailView, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MediumScreen");
		DataConvert.WriteValueToXmlElement(writer, (object)MediumScreen, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SmallScreen");
		DataConvert.WriteValueToXmlElement(writer, (object)SmallScreen, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "VisualizationAppInfo");
		DataConvert.WriteValueToXmlElement(writer, (object)VisualizationAppInfo, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "VisualizationType");
		DataConvert.WriteValueToXmlElement(writer, (object)VisualizationType, serializationContext);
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
		case "DefaultScreen":
			flag = true;
			reader.ReadName();
			m_defaultScreen = reader.Read<VisualizationStyleSet>();
			break;
		case "DetailView":
			flag = true;
			reader.ReadName();
			m_detailView = reader.Read<VisualizationStyleSet>();
			break;
		case "MediumScreen":
			flag = true;
			reader.ReadName();
			m_mediumScreen = reader.Read<VisualizationStyleSet>();
			break;
		case "SmallScreen":
			flag = true;
			reader.ReadName();
			m_smallScreen = reader.Read<VisualizationStyleSet>();
			break;
		case "VisualizationAppInfo":
			flag = true;
			reader.ReadName();
			m_visualizationAppInfo = reader.Read<VisualizationAppInfo>();
			break;
		case "VisualizationType":
			flag = true;
			reader.ReadName();
			m_visualizationType = reader.ReadEnum<VisualizationType>();
			break;
		}
		return flag;
	}
}
