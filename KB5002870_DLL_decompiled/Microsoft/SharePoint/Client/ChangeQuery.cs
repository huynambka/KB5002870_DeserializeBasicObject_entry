using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ChangeQuery", ValueObject = true, ServerTypeId = "{887a7218-1232-4cfc-b78f-88d54e9d8ec7}")]
public sealed class ChangeQuery : ClientValueObject
{
	private bool m_activity;

	private bool m_add;

	private bool m_alert;

	private ChangeToken m_changeTokenEnd;

	private ChangeToken m_changeTokenStart;

	private bool m_contentType;

	private bool m_deleteObject;

	private long m_fetchLimit = 1000L;

	private bool m_field;

	private bool m_file;

	private bool m_folder;

	private bool m_group;

	private bool m_groupMembershipAdd;

	private bool m_groupMembershipDelete;

	private bool m_item;

	private bool m_latestFirst;

	private bool m_list;

	private bool m_move;

	private bool m_navigation;

	private bool m_recursiveAll;

	private bool m_rename;

	private bool m_requireSecurityTrim;

	private bool m_restore;

	private bool m_roleAssignmentAdd;

	private bool m_roleAssignmentDelete;

	private bool m_roleDefinitionAdd;

	private bool m_roleDefinitionDelete;

	private bool m_roleDefinitionUpdate;

	private bool m_securityPolicy;

	private bool m_site;

	private bool m_systemUpdate;

	private bool m_update;

	private bool m_user;

	private bool m_view;

	private bool m_web;

	[Remote]
	public bool Activity
	{
		get
		{
			return m_activity;
		}
		set
		{
			m_activity = value;
		}
	}

	[Remote]
	public bool Add
	{
		get
		{
			return m_add;
		}
		set
		{
			m_add = value;
		}
	}

	[Remote]
	public bool Alert
	{
		get
		{
			return m_alert;
		}
		set
		{
			m_alert = value;
		}
	}

	[Remote]
	public ChangeToken ChangeTokenEnd
	{
		get
		{
			return m_changeTokenEnd;
		}
		set
		{
			m_changeTokenEnd = value;
		}
	}

	[Remote]
	public ChangeToken ChangeTokenStart
	{
		get
		{
			return m_changeTokenStart;
		}
		set
		{
			m_changeTokenStart = value;
		}
	}

	[Remote]
	public bool ContentType
	{
		get
		{
			return m_contentType;
		}
		set
		{
			m_contentType = value;
		}
	}

	[Remote]
	public bool DeleteObject
	{
		get
		{
			return m_deleteObject;
		}
		set
		{
			m_deleteObject = value;
		}
	}

	[Remote]
	public long FetchLimit
	{
		get
		{
			return m_fetchLimit;
		}
		set
		{
			m_fetchLimit = value;
		}
	}

	[Remote]
	public bool Field
	{
		get
		{
			return m_field;
		}
		set
		{
			m_field = value;
		}
	}

	[Remote]
	public bool File
	{
		get
		{
			return m_file;
		}
		set
		{
			m_file = value;
		}
	}

	[Remote]
	public bool Folder
	{
		get
		{
			return m_folder;
		}
		set
		{
			m_folder = value;
		}
	}

	[Remote]
	public bool Group
	{
		get
		{
			return m_group;
		}
		set
		{
			m_group = value;
		}
	}

	[Remote]
	public bool GroupMembershipAdd
	{
		get
		{
			return m_groupMembershipAdd;
		}
		set
		{
			m_groupMembershipAdd = value;
		}
	}

	[Remote]
	public bool GroupMembershipDelete
	{
		get
		{
			return m_groupMembershipDelete;
		}
		set
		{
			m_groupMembershipDelete = value;
		}
	}

	[Remote]
	public bool Item
	{
		get
		{
			return m_item;
		}
		set
		{
			m_item = value;
		}
	}

	[Remote]
	public bool LatestFirst
	{
		get
		{
			return m_latestFirst;
		}
		set
		{
			m_latestFirst = value;
		}
	}

	[Remote]
	public bool List
	{
		get
		{
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	[Remote]
	public bool Move
	{
		get
		{
			return m_move;
		}
		set
		{
			m_move = value;
		}
	}

	[Remote]
	public bool Navigation
	{
		get
		{
			return m_navigation;
		}
		set
		{
			m_navigation = value;
		}
	}

	[Remote]
	public bool RecursiveAll
	{
		get
		{
			return m_recursiveAll;
		}
		set
		{
			m_recursiveAll = value;
		}
	}

	[Remote]
	public bool Rename
	{
		get
		{
			return m_rename;
		}
		set
		{
			m_rename = value;
		}
	}

	[Remote]
	public bool RequireSecurityTrim
	{
		get
		{
			return m_requireSecurityTrim;
		}
		set
		{
			m_requireSecurityTrim = value;
		}
	}

	[Remote]
	public bool Restore
	{
		get
		{
			return m_restore;
		}
		set
		{
			m_restore = value;
		}
	}

	[Remote]
	public bool RoleAssignmentAdd
	{
		get
		{
			return m_roleAssignmentAdd;
		}
		set
		{
			m_roleAssignmentAdd = value;
		}
	}

	[Remote]
	public bool RoleAssignmentDelete
	{
		get
		{
			return m_roleAssignmentDelete;
		}
		set
		{
			m_roleAssignmentDelete = value;
		}
	}

	[Remote]
	public bool RoleDefinitionAdd
	{
		get
		{
			return m_roleDefinitionAdd;
		}
		set
		{
			m_roleDefinitionAdd = value;
		}
	}

	[Remote]
	public bool RoleDefinitionDelete
	{
		get
		{
			return m_roleDefinitionDelete;
		}
		set
		{
			m_roleDefinitionDelete = value;
		}
	}

	[Remote]
	public bool RoleDefinitionUpdate
	{
		get
		{
			return m_roleDefinitionUpdate;
		}
		set
		{
			m_roleDefinitionUpdate = value;
		}
	}

	[Remote]
	public bool SecurityPolicy
	{
		get
		{
			return m_securityPolicy;
		}
		set
		{
			m_securityPolicy = value;
		}
	}

	[Remote]
	public bool Site
	{
		get
		{
			return m_site;
		}
		set
		{
			m_site = value;
		}
	}

	[Remote]
	public bool SystemUpdate
	{
		get
		{
			return m_systemUpdate;
		}
		set
		{
			m_systemUpdate = value;
		}
	}

	[Remote]
	public bool Update
	{
		get
		{
			return m_update;
		}
		set
		{
			m_update = value;
		}
	}

	[Remote]
	public bool User
	{
		get
		{
			return m_user;
		}
		set
		{
			m_user = value;
		}
	}

	[Remote]
	public bool View
	{
		get
		{
			return m_view;
		}
		set
		{
			m_view = value;
		}
	}

	[Remote]
	public bool Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{887a7218-1232-4cfc-b78f-88d54e9d8ec7}";

	private void InitQuery(bool allChangeObjectTypes, bool allChangeTypes)
	{
		if (allChangeObjectTypes)
		{
			m_item = true;
			m_list = true;
			m_web = true;
			m_site = true;
			m_file = true;
			m_folder = true;
			m_alert = true;
			m_user = true;
			m_group = true;
			m_contentType = true;
			m_field = true;
			m_securityPolicy = true;
			m_view = true;
		}
		if (allChangeTypes)
		{
			m_add = true;
			m_update = true;
			m_deleteObject = true;
			m_rename = true;
			m_move = true;
			m_restore = true;
			m_roleDefinitionAdd = true;
			m_roleDefinitionDelete = true;
			m_roleDefinitionUpdate = true;
			m_roleAssignmentAdd = true;
			m_roleAssignmentDelete = true;
			m_groupMembershipAdd = true;
			m_groupMembershipDelete = true;
			m_systemUpdate = true;
			m_navigation = true;
		}
	}

	public ChangeQuery()
	{
	}

	public ChangeQuery(bool allChangeObjectTypes, bool allChangeTypes)
	{
		InitQuery(allChangeObjectTypes, allChangeTypes);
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
		writer.WriteAttributeString("Name", "Activity");
		DataConvert.WriteValueToXmlElement(writer, (object)Activity, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Add");
		DataConvert.WriteValueToXmlElement(writer, (object)Add, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Alert");
		DataConvert.WriteValueToXmlElement(writer, (object)Alert, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ChangeTokenEnd");
		DataConvert.WriteValueToXmlElement(writer, (object)ChangeTokenEnd, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ChangeTokenStart");
		DataConvert.WriteValueToXmlElement(writer, (object)ChangeTokenStart, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ContentType");
		DataConvert.WriteValueToXmlElement(writer, (object)ContentType, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "DeleteObject");
		DataConvert.WriteValueToXmlElement(writer, (object)DeleteObject, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "FetchLimit");
		DataConvert.WriteValueToXmlElement(writer, (object)FetchLimit, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Field");
		DataConvert.WriteValueToXmlElement(writer, (object)Field, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "File");
		DataConvert.WriteValueToXmlElement(writer, (object)File, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Folder");
		DataConvert.WriteValueToXmlElement(writer, (object)Folder, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Group");
		DataConvert.WriteValueToXmlElement(writer, (object)Group, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "GroupMembershipAdd");
		DataConvert.WriteValueToXmlElement(writer, (object)GroupMembershipAdd, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "GroupMembershipDelete");
		DataConvert.WriteValueToXmlElement(writer, (object)GroupMembershipDelete, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Item");
		DataConvert.WriteValueToXmlElement(writer, (object)Item, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "LatestFirst");
		DataConvert.WriteValueToXmlElement(writer, (object)LatestFirst, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "List");
		DataConvert.WriteValueToXmlElement(writer, (object)List, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Move");
		DataConvert.WriteValueToXmlElement(writer, (object)Move, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Navigation");
		DataConvert.WriteValueToXmlElement(writer, (object)Navigation, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RecursiveAll");
		DataConvert.WriteValueToXmlElement(writer, (object)RecursiveAll, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Rename");
		DataConvert.WriteValueToXmlElement(writer, (object)Rename, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RequireSecurityTrim");
		DataConvert.WriteValueToXmlElement(writer, (object)RequireSecurityTrim, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Restore");
		DataConvert.WriteValueToXmlElement(writer, (object)Restore, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RoleAssignmentAdd");
		DataConvert.WriteValueToXmlElement(writer, (object)RoleAssignmentAdd, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RoleAssignmentDelete");
		DataConvert.WriteValueToXmlElement(writer, (object)RoleAssignmentDelete, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RoleDefinitionAdd");
		DataConvert.WriteValueToXmlElement(writer, (object)RoleDefinitionAdd, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RoleDefinitionDelete");
		DataConvert.WriteValueToXmlElement(writer, (object)RoleDefinitionDelete, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "RoleDefinitionUpdate");
		DataConvert.WriteValueToXmlElement(writer, (object)RoleDefinitionUpdate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SecurityPolicy");
		DataConvert.WriteValueToXmlElement(writer, (object)SecurityPolicy, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Site");
		DataConvert.WriteValueToXmlElement(writer, (object)Site, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "SystemUpdate");
		DataConvert.WriteValueToXmlElement(writer, (object)SystemUpdate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Update");
		DataConvert.WriteValueToXmlElement(writer, (object)Update, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "User");
		DataConvert.WriteValueToXmlElement(writer, (object)User, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "View");
		DataConvert.WriteValueToXmlElement(writer, (object)View, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Web");
		DataConvert.WriteValueToXmlElement(writer, (object)Web, serializationContext);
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
		case "Activity":
			flag = true;
			reader.ReadName();
			m_activity = reader.ReadBoolean();
			break;
		case "Add":
			flag = true;
			reader.ReadName();
			m_add = reader.ReadBoolean();
			break;
		case "Alert":
			flag = true;
			reader.ReadName();
			m_alert = reader.ReadBoolean();
			break;
		case "ChangeTokenEnd":
			flag = true;
			reader.ReadName();
			m_changeTokenEnd = reader.Read<ChangeToken>();
			break;
		case "ChangeTokenStart":
			flag = true;
			reader.ReadName();
			m_changeTokenStart = reader.Read<ChangeToken>();
			break;
		case "ContentType":
			flag = true;
			reader.ReadName();
			m_contentType = reader.ReadBoolean();
			break;
		case "DeleteObject":
			flag = true;
			reader.ReadName();
			m_deleteObject = reader.ReadBoolean();
			break;
		case "FetchLimit":
			flag = true;
			reader.ReadName();
			m_fetchLimit = reader.ReadInt64();
			break;
		case "Field":
			flag = true;
			reader.ReadName();
			m_field = reader.ReadBoolean();
			break;
		case "File":
			flag = true;
			reader.ReadName();
			m_file = reader.ReadBoolean();
			break;
		case "Folder":
			flag = true;
			reader.ReadName();
			m_folder = reader.ReadBoolean();
			break;
		case "Group":
			flag = true;
			reader.ReadName();
			m_group = reader.ReadBoolean();
			break;
		case "GroupMembershipAdd":
			flag = true;
			reader.ReadName();
			m_groupMembershipAdd = reader.ReadBoolean();
			break;
		case "GroupMembershipDelete":
			flag = true;
			reader.ReadName();
			m_groupMembershipDelete = reader.ReadBoolean();
			break;
		case "Item":
			flag = true;
			reader.ReadName();
			m_item = reader.ReadBoolean();
			break;
		case "LatestFirst":
			flag = true;
			reader.ReadName();
			m_latestFirst = reader.ReadBoolean();
			break;
		case "List":
			flag = true;
			reader.ReadName();
			m_list = reader.ReadBoolean();
			break;
		case "Move":
			flag = true;
			reader.ReadName();
			m_move = reader.ReadBoolean();
			break;
		case "Navigation":
			flag = true;
			reader.ReadName();
			m_navigation = reader.ReadBoolean();
			break;
		case "RecursiveAll":
			flag = true;
			reader.ReadName();
			m_recursiveAll = reader.ReadBoolean();
			break;
		case "Rename":
			flag = true;
			reader.ReadName();
			m_rename = reader.ReadBoolean();
			break;
		case "RequireSecurityTrim":
			flag = true;
			reader.ReadName();
			m_requireSecurityTrim = reader.ReadBoolean();
			break;
		case "Restore":
			flag = true;
			reader.ReadName();
			m_restore = reader.ReadBoolean();
			break;
		case "RoleAssignmentAdd":
			flag = true;
			reader.ReadName();
			m_roleAssignmentAdd = reader.ReadBoolean();
			break;
		case "RoleAssignmentDelete":
			flag = true;
			reader.ReadName();
			m_roleAssignmentDelete = reader.ReadBoolean();
			break;
		case "RoleDefinitionAdd":
			flag = true;
			reader.ReadName();
			m_roleDefinitionAdd = reader.ReadBoolean();
			break;
		case "RoleDefinitionDelete":
			flag = true;
			reader.ReadName();
			m_roleDefinitionDelete = reader.ReadBoolean();
			break;
		case "RoleDefinitionUpdate":
			flag = true;
			reader.ReadName();
			m_roleDefinitionUpdate = reader.ReadBoolean();
			break;
		case "SecurityPolicy":
			flag = true;
			reader.ReadName();
			m_securityPolicy = reader.ReadBoolean();
			break;
		case "Site":
			flag = true;
			reader.ReadName();
			m_site = reader.ReadBoolean();
			break;
		case "SystemUpdate":
			flag = true;
			reader.ReadName();
			m_systemUpdate = reader.ReadBoolean();
			break;
		case "Update":
			flag = true;
			reader.ReadName();
			m_update = reader.ReadBoolean();
			break;
		case "User":
			flag = true;
			reader.ReadName();
			m_user = reader.ReadBoolean();
			break;
		case "View":
			flag = true;
			reader.ReadName();
			m_view = reader.ReadBoolean();
			break;
		case "Web":
			flag = true;
			reader.ReadName();
			m_web = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
