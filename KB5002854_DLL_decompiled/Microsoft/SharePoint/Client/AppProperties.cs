using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppProperties", ValueObject = true, ServerTypeId = "{45493869-65a1-4b1e-a159-c7b32eb57794}")]
public class AppProperties : ClientValueObject
{
	private bool m_appSettingsEnabled;

	private string m_description;

	private string m_eulaUrl;

	private bool m_isAnonymous;

	private bool m_isDisabled;

	private bool m_managedDeploymentEnabled;

	private bool m_managePermissionsEnabled;

	private bool m_manageSeatsEnabled;

	private bool m_monitoringEnabled;

	private string m_publisher;

	private bool m_removeEnabled;

	private bool m_sideLoadEnabled;

	private string m_supportUrl;

	private bool m_viewInMarketPlaceEnabled;

	[Remote]
	public bool AppSettingsEnabled => m_appSettingsEnabled;

	[Remote]
	public string Description => m_description;

	[Remote]
	public string EulaUrl => m_eulaUrl;

	[Remote]
	public bool IsAnonymous => m_isAnonymous;

	[Remote]
	public bool IsDisabled => m_isDisabled;

	[Remote]
	public bool ManagedDeploymentEnabled => m_managedDeploymentEnabled;

	[Remote]
	public bool ManagePermissionsEnabled => m_managePermissionsEnabled;

	[Remote]
	public bool ManageSeatsEnabled => m_manageSeatsEnabled;

	[Remote]
	public bool MonitoringEnabled => m_monitoringEnabled;

	[Remote]
	public string Publisher => m_publisher;

	[Remote]
	public bool RemoveEnabled => m_removeEnabled;

	[Remote]
	public bool SideLoadEnabled => m_sideLoadEnabled;

	[Remote]
	public string SupportUrl => m_supportUrl;

	[Remote]
	public bool ViewInMarketPlaceEnabled => m_viewInMarketPlaceEnabled;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{45493869-65a1-4b1e-a159-c7b32eb57794}";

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
		writer.WriteAttributeString("Name", "AppSettingsEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)AppSettingsEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EulaUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)EulaUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsAnonymous");
		DataConvert.WriteValueToXmlElement(writer, (object)IsAnonymous, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsDisabled");
		DataConvert.WriteValueToXmlElement(writer, (object)IsDisabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ManagedDeploymentEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)ManagedDeploymentEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ManagePermissionsEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)ManagePermissionsEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ManageSeatsEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)ManageSeatsEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "MonitoringEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)MonitoringEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Publisher");
		DataConvert.WriteValueToXmlElement(writer, (object)Publisher, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RemoveEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)RemoveEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SideLoadEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)SideLoadEnabled, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SupportUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)SupportUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ViewInMarketPlaceEnabled");
		DataConvert.WriteValueToXmlElement(writer, (object)ViewInMarketPlaceEnabled, serializationContext);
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
		case "AppSettingsEnabled":
			flag = true;
			reader.ReadName();
			m_appSettingsEnabled = reader.ReadBoolean();
			break;
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "EulaUrl":
			flag = true;
			reader.ReadName();
			m_eulaUrl = reader.ReadString();
			break;
		case "IsAnonymous":
			flag = true;
			reader.ReadName();
			m_isAnonymous = reader.ReadBoolean();
			break;
		case "IsDisabled":
			flag = true;
			reader.ReadName();
			m_isDisabled = reader.ReadBoolean();
			break;
		case "ManagedDeploymentEnabled":
			flag = true;
			reader.ReadName();
			m_managedDeploymentEnabled = reader.ReadBoolean();
			break;
		case "ManagePermissionsEnabled":
			flag = true;
			reader.ReadName();
			m_managePermissionsEnabled = reader.ReadBoolean();
			break;
		case "ManageSeatsEnabled":
			flag = true;
			reader.ReadName();
			m_manageSeatsEnabled = reader.ReadBoolean();
			break;
		case "MonitoringEnabled":
			flag = true;
			reader.ReadName();
			m_monitoringEnabled = reader.ReadBoolean();
			break;
		case "Publisher":
			flag = true;
			reader.ReadName();
			m_publisher = reader.ReadString();
			break;
		case "RemoveEnabled":
			flag = true;
			reader.ReadName();
			m_removeEnabled = reader.ReadBoolean();
			break;
		case "SideLoadEnabled":
			flag = true;
			reader.ReadName();
			m_sideLoadEnabled = reader.ReadBoolean();
			break;
		case "SupportUrl":
			flag = true;
			reader.ReadName();
			m_supportUrl = reader.ReadString();
			break;
		case "ViewInMarketPlaceEnabled":
			flag = true;
			reader.ReadName();
			m_viewInMarketPlaceEnabled = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
