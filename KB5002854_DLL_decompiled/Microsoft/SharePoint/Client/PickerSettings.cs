using System.ComponentModel;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client.Utilities;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.PickerSettings", ServerTypeId = "{8d31357d-328a-45cc-a5ab-b15c9c83eb71}")]
public class PickerSettings : ClientObject
{
	[Remote]
	public bool AllowEmailAddresses
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowEmailAddresses");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowEmailAddresses"];
		}
	}

	[Remote]
	public bool AllowOnlyEmailAddresses
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowOnlyEmailAddresses");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowOnlyEmailAddresses"];
		}
	}

	[Remote]
	public string PrincipalAccountType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrincipalAccountType");
			return (string)((ClientObject)this).ObjectData.Properties["PrincipalAccountType"];
		}
	}

	[Remote]
	public PrincipalSource PrincipalSource
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrincipalSource");
			return (PrincipalSource)((ClientObject)this).ObjectData.Properties["PrincipalSource"];
		}
	}

	[Remote]
	public PeoplePickerQuerySettings QuerySettings
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("QuerySettings");
			return (PeoplePickerQuerySettings)((ClientObject)this).ObjectData.Properties["QuerySettings"];
		}
	}

	[Remote]
	public int VisibleSuggestions
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("VisibleSuggestions");
			return (int)((ClientObject)this).ObjectData.Properties["VisibleSuggestions"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PickerSettings(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "AllowEmailAddresses":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowEmailAddresses"] = reader.ReadBoolean();
			break;
		case "AllowOnlyEmailAddresses":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowOnlyEmailAddresses"] = reader.ReadBoolean();
			break;
		case "PrincipalAccountType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrincipalAccountType"] = reader.ReadString();
			break;
		case "PrincipalSource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrincipalSource"] = reader.ReadEnum<PrincipalSource>();
			break;
		case "QuerySettings":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["QuerySettings"] = reader.Read<PeoplePickerQuerySettings>();
			break;
		case "VisibleSuggestions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["VisibleSuggestions"] = reader.ReadInt32();
			break;
		}
		return flag;
	}
}
