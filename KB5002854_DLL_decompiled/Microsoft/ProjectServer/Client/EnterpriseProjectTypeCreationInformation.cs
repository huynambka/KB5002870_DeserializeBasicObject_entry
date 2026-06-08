using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseProjectTypeCreationInformation", ValueObject = true, ServerTypeId = "{a6ab19cb-851d-4daf-b22c-dcbd221860bf}")]
public class EnterpriseProjectTypeCreationInformation : ClientValueObject
{
	private string m_description;

	private Guid m_id;

	private string m_imageUrl;

	private bool m_isDefault;

	private bool m_isManaged;

	private string m_name;

	private int m_order;

	private bool m_permissionSyncEnable;

	private IEnumerable<ProjectDetailPageCreationInformation> m_projectDetailPages;

	private int m_projectIdMinDigit;

	private string m_projectIdPostfix;

	private string m_projectIdPrefix;

	private int m_projectIdSeed;

	private Guid m_projectPlanTemplateId;

	private EnterpriseProjectTypeSiteCreationOptions m_siteCreationOption;

	private string m_siteCreationURL;

	private bool m_taskListSyncEnable;

	private Guid m_workflowAssociationId;

	private string m_workflowAssociationName;

	private uint m_workspaceTemplateLCID;

	private string m_workspaceTemplateName;

	[Remote]
	public string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[Remote]
	public string ImageUrl
	{
		get
		{
			return m_imageUrl;
		}
		set
		{
			m_imageUrl = value;
		}
	}

	[Remote]
	public bool IsDefault
	{
		get
		{
			return m_isDefault;
		}
		set
		{
			m_isDefault = value;
		}
	}

	[Remote]
	public bool IsManaged
	{
		get
		{
			return m_isManaged;
		}
		set
		{
			m_isManaged = value;
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[Remote]
	public int Order
	{
		get
		{
			return m_order;
		}
		set
		{
			m_order = value;
		}
	}

	[Remote]
	public bool PermissionSyncEnable
	{
		get
		{
			return m_permissionSyncEnable;
		}
		set
		{
			m_permissionSyncEnable = value;
		}
	}

	[Remote]
	public IEnumerable<ProjectDetailPageCreationInformation> ProjectDetailPages
	{
		get
		{
			return m_projectDetailPages;
		}
		set
		{
			m_projectDetailPages = value;
		}
	}

	[Remote]
	public int ProjectIdMinDigit
	{
		get
		{
			return m_projectIdMinDigit;
		}
		set
		{
			m_projectIdMinDigit = value;
		}
	}

	[Remote]
	public string ProjectIdPostfix
	{
		get
		{
			return m_projectIdPostfix;
		}
		set
		{
			m_projectIdPostfix = value;
		}
	}

	[Remote]
	public string ProjectIdPrefix
	{
		get
		{
			return m_projectIdPrefix;
		}
		set
		{
			m_projectIdPrefix = value;
		}
	}

	[Remote]
	public int ProjectIdSeed
	{
		get
		{
			return m_projectIdSeed;
		}
		set
		{
			m_projectIdSeed = value;
		}
	}

	[Remote]
	public Guid ProjectPlanTemplateId
	{
		get
		{
			return m_projectPlanTemplateId;
		}
		set
		{
			m_projectPlanTemplateId = value;
		}
	}

	[Remote]
	public EnterpriseProjectTypeSiteCreationOptions SiteCreationOption
	{
		get
		{
			return m_siteCreationOption;
		}
		set
		{
			m_siteCreationOption = value;
		}
	}

	[Remote]
	public string SiteCreationURL
	{
		get
		{
			return m_siteCreationURL;
		}
		set
		{
			m_siteCreationURL = value;
		}
	}

	[Remote]
	public bool TaskListSyncEnable
	{
		get
		{
			return m_taskListSyncEnable;
		}
		set
		{
			m_taskListSyncEnable = value;
		}
	}

	[Remote]
	public Guid WorkflowAssociationId
	{
		get
		{
			return m_workflowAssociationId;
		}
		set
		{
			m_workflowAssociationId = value;
		}
	}

	[Remote]
	public string WorkflowAssociationName
	{
		get
		{
			return m_workflowAssociationName;
		}
		set
		{
			m_workflowAssociationName = value;
		}
	}

	[Remote]
	public uint WorkspaceTemplateLCID
	{
		get
		{
			return m_workspaceTemplateLCID;
		}
		set
		{
			m_workspaceTemplateLCID = value;
		}
	}

	[Remote]
	public string WorkspaceTemplateName
	{
		get
		{
			return m_workspaceTemplateName;
		}
		set
		{
			m_workspaceTemplateName = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{a6ab19cb-851d-4daf-b22c-dcbd221860bf}";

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
		writer.WriteAttributeString("Name", "Description");
		DataConvert.WriteValueToXmlElement(writer, (object)Description, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Id");
		DataConvert.WriteValueToXmlElement(writer, (object)Id, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ImageUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)ImageUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsDefault");
		DataConvert.WriteValueToXmlElement(writer, (object)IsDefault, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsManaged");
		DataConvert.WriteValueToXmlElement(writer, (object)IsManaged, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Name");
		DataConvert.WriteValueToXmlElement(writer, (object)Name, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Order");
		DataConvert.WriteValueToXmlElement(writer, (object)Order, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "PermissionSyncEnable");
		DataConvert.WriteValueToXmlElement(writer, (object)PermissionSyncEnable, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectDetailPages");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectDetailPages, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectIdMinDigit");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectIdMinDigit, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectIdPostfix");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectIdPostfix, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectIdPrefix");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectIdPrefix, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectIdSeed");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectIdSeed, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ProjectPlanTemplateId");
		DataConvert.WriteValueToXmlElement(writer, (object)ProjectPlanTemplateId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SiteCreationOption");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteCreationOption, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SiteCreationURL");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteCreationURL, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "TaskListSyncEnable");
		DataConvert.WriteValueToXmlElement(writer, (object)TaskListSyncEnable, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WorkflowAssociationId");
		DataConvert.WriteValueToXmlElement(writer, (object)WorkflowAssociationId, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WorkflowAssociationName");
		DataConvert.WriteValueToXmlElement(writer, (object)WorkflowAssociationName, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WorkspaceTemplateLCID");
		DataConvert.WriteValueToXmlElement(writer, (object)WorkspaceTemplateLCID, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "WorkspaceTemplateName");
		DataConvert.WriteValueToXmlElement(writer, (object)WorkspaceTemplateName, serializationContext);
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
		case "Description":
			flag = true;
			reader.ReadName();
			m_description = reader.ReadString();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			m_id = reader.ReadGuid();
			break;
		case "ImageUrl":
			flag = true;
			reader.ReadName();
			m_imageUrl = reader.ReadString();
			break;
		case "IsDefault":
			flag = true;
			reader.ReadName();
			m_isDefault = reader.ReadBoolean();
			break;
		case "IsManaged":
			flag = true;
			reader.ReadName();
			m_isManaged = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			m_name = reader.ReadString();
			break;
		case "Order":
			flag = true;
			reader.ReadName();
			m_order = reader.ReadInt32();
			break;
		case "PermissionSyncEnable":
			flag = true;
			reader.ReadName();
			m_permissionSyncEnable = reader.ReadBoolean();
			break;
		case "ProjectDetailPages":
			flag = true;
			reader.ReadName();
			m_projectDetailPages = reader.ReadList<ProjectDetailPageCreationInformation>();
			break;
		case "ProjectIdMinDigit":
			flag = true;
			reader.ReadName();
			m_projectIdMinDigit = reader.ReadInt32();
			break;
		case "ProjectIdPostfix":
			flag = true;
			reader.ReadName();
			m_projectIdPostfix = reader.ReadString();
			break;
		case "ProjectIdPrefix":
			flag = true;
			reader.ReadName();
			m_projectIdPrefix = reader.ReadString();
			break;
		case "ProjectIdSeed":
			flag = true;
			reader.ReadName();
			m_projectIdSeed = reader.ReadInt32();
			break;
		case "ProjectPlanTemplateId":
			flag = true;
			reader.ReadName();
			m_projectPlanTemplateId = reader.ReadGuid();
			break;
		case "SiteCreationOption":
			flag = true;
			reader.ReadName();
			m_siteCreationOption = reader.ReadEnum<EnterpriseProjectTypeSiteCreationOptions>();
			break;
		case "SiteCreationURL":
			flag = true;
			reader.ReadName();
			m_siteCreationURL = reader.ReadString();
			break;
		case "TaskListSyncEnable":
			flag = true;
			reader.ReadName();
			m_taskListSyncEnable = reader.ReadBoolean();
			break;
		case "WorkflowAssociationId":
			flag = true;
			reader.ReadName();
			m_workflowAssociationId = reader.ReadGuid();
			break;
		case "WorkflowAssociationName":
			flag = true;
			reader.ReadName();
			m_workflowAssociationName = reader.ReadString();
			break;
		case "WorkspaceTemplateLCID":
			flag = true;
			reader.ReadName();
			m_workspaceTemplateLCID = reader.ReadUInt32();
			break;
		case "WorkspaceTemplateName":
			flag = true;
			reader.ReadName();
			m_workspaceTemplateName = reader.ReadString();
			break;
		}
		return flag;
	}
}
