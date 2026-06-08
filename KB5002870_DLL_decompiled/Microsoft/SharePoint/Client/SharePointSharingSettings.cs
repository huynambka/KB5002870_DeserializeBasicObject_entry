using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SharePointSharingSettings", ServerTypeId = "{07dbebdf-94bc-4a22-843a-323551f64fab}")]
public class SharePointSharingSettings : ClientObject
{
	[Remote]
	public string AddToGroupModeName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AddToGroupModeName");
			return (string)((ClientObject)this).ObjectData.Properties["AddToGroupModeName"];
		}
	}

	[Remote]
	public IEnumerable<string> GroupNameLines
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupNameLines");
			return (IEnumerable<string>)((ClientObject)this).ObjectData.Properties["GroupNameLines"];
		}
	}

	[Remote]
	public IEnumerable<string> GroupRoleDefinitionNamesLines
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("GroupRoleDefinitionNamesLines");
			return (IEnumerable<string>)((ClientObject)this).ObjectData.Properties["GroupRoleDefinitionNamesLines"];
		}
	}

	[Remote]
	public bool IsMobileView
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsMobileView");
			return (bool)((ClientObject)this).ObjectData.Properties["IsMobileView"];
		}
	}

	[Remote]
	public bool PanelGivePermissionsVisible
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PanelGivePermissionsVisible");
			return (bool)((ClientObject)this).ObjectData.Properties["PanelGivePermissionsVisible"];
		}
	}

	[Remote]
	public bool PanelShowHideMoreOptionsVisible
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PanelShowHideMoreOptionsVisible");
			return (bool)((ClientObject)this).ObjectData.Properties["PanelShowHideMoreOptionsVisible"];
		}
	}

	[Remote]
	public bool PanelSimplifiedRoleSelectorVisible
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PanelSimplifiedRoleSelectorVisible");
			return (bool)((ClientObject)this).ObjectData.Properties["PanelSimplifiedRoleSelectorVisible"];
		}
	}

	[Remote]
	public PickerSettings PickerProperties
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PickerSettings pickerSettings;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("PickerProperties", out var value))
			{
				pickerSettings = (PickerSettings)value;
			}
			else
			{
				pickerSettings = new PickerSettings(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "PickerProperties"));
				((ClientObject)this).ObjectData.ClientObjectProperties["PickerProperties"] = pickerSettings;
			}
			return pickerSettings;
		}
	}

	[Remote]
	public IEnumerable<string> RequiredScriptFileLinks
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiredScriptFileLinks");
			return (IEnumerable<string>)((ClientObject)this).ObjectData.Properties["RequiredScriptFileLinks"];
		}
	}

	[Remote]
	public IEnumerable<string> RoleDefinitionNameLines
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RoleDefinitionNameLines");
			return (IEnumerable<string>)((ClientObject)this).ObjectData.Properties["RoleDefinitionNameLines"];
		}
	}

	[Remote]
	public string SelectedGroup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SelectedGroup");
			return (string)((ClientObject)this).ObjectData.Properties["SelectedGroup"];
		}
	}

	[Remote]
	public bool SharedWithEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharedWithEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["SharedWithEnabled"];
		}
	}

	[Remote]
	public string SharingCssLink
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SharingCssLink");
			return (string)((ClientObject)this).ObjectData.Properties["SharingCssLink"];
		}
	}

	[Remote]
	public bool TabbedDialogEnabled
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TabbedDialogEnabled");
			return (bool)((ClientObject)this).ObjectData.Properties["TabbedDialogEnabled"];
		}
	}

	[Remote]
	public int TabToShow
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TabToShow");
			return (int)((ClientObject)this).ObjectData.Properties["TabToShow"];
		}
	}

	[Remote]
	public string txtEmailSubjectText
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("txtEmailSubjectText");
			return (string)((ClientObject)this).ObjectData.Properties["txtEmailSubjectText"];
		}
	}

	[Remote]
	public string UserDisplayUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UserDisplayUrl");
			return (string)((ClientObject)this).ObjectData.Properties["UserDisplayUrl"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SharePointSharingSettings(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AddToGroupModeName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AddToGroupModeName"] = reader.ReadString();
			break;
		case "GroupNameLines":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupNameLines"] = reader.ReadList<string>();
			break;
		case "GroupRoleDefinitionNamesLines":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["GroupRoleDefinitionNamesLines"] = reader.ReadList<string>();
			break;
		case "IsMobileView":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsMobileView"] = reader.ReadBoolean();
			break;
		case "PanelGivePermissionsVisible":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PanelGivePermissionsVisible"] = reader.ReadBoolean();
			break;
		case "PanelShowHideMoreOptionsVisible":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PanelShowHideMoreOptionsVisible"] = reader.ReadBoolean();
			break;
		case "PanelSimplifiedRoleSelectorVisible":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PanelSimplifiedRoleSelectorVisible"] = reader.ReadBoolean();
			break;
		case "PickerProperties":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("PickerProperties", (object)PickerProperties, reader);
			((ClientObject)PickerProperties).FromJson(reader);
			break;
		case "RequiredScriptFileLinks":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiredScriptFileLinks"] = reader.ReadList<string>();
			break;
		case "RoleDefinitionNameLines":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RoleDefinitionNameLines"] = reader.ReadList<string>();
			break;
		case "SelectedGroup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SelectedGroup"] = reader.ReadString();
			break;
		case "SharedWithEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharedWithEnabled"] = reader.ReadBoolean();
			break;
		case "SharingCssLink":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SharingCssLink"] = reader.ReadString();
			break;
		case "TabbedDialogEnabled":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TabbedDialogEnabled"] = reader.ReadBoolean();
			break;
		case "TabToShow":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TabToShow"] = reader.ReadInt32();
			break;
		case "txtEmailSubjectText":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["txtEmailSubjectText"] = reader.ReadString();
			break;
		case "UserDisplayUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UserDisplayUrl"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
