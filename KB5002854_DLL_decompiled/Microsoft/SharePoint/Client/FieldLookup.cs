using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldLookup", ServerTypeId = "{ee47ff61-3260-43a9-be22-829a1fa85b44}")]
public class FieldLookup : Field
{
	[Remote]
	public bool AllowMultipleValues
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("AllowMultipleValues");
			return (bool)((ClientObject)this).ObjectData.Properties["AllowMultipleValues"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["AllowMultipleValues"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "AllowMultipleValues", (object)value));
			}
		}
	}

	[Remote]
	public IList<string> DependentLookupInternalNames
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DependentLookupInternalNames");
			return (IList<string>)((ClientObject)this).ObjectData.Properties["DependentLookupInternalNames"];
		}
	}

	[Remote]
	public bool IsDependentLookup
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDependentLookup");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDependentLookup"];
		}
	}

	[Remote]
	public bool IsRelationship
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsRelationship");
			return (bool)((ClientObject)this).ObjectData.Properties["IsRelationship"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsRelationship"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsRelationship", (object)value));
			}
		}
	}

	[Remote]
	public string LookupField
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LookupField");
			return (string)((ClientObject)this).ObjectData.Properties["LookupField"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LookupField"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LookupField", (object)value));
			}
		}
	}

	[Remote]
	public string LookupList
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LookupList");
			return (string)((ClientObject)this).ObjectData.Properties["LookupList"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LookupList"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LookupList", (object)value));
			}
		}
	}

	[Remote]
	public Guid LookupWebId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LookupWebId");
			return (Guid)((ClientObject)this).ObjectData.Properties["LookupWebId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["LookupWebId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "LookupWebId", (object)value));
			}
		}
	}

	[Remote]
	public string PrimaryFieldId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PrimaryFieldId");
			return (string)((ClientObject)this).ObjectData.Properties["PrimaryFieldId"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["PrimaryFieldId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "PrimaryFieldId", (object)value));
			}
		}
	}

	[Remote]
	public RelationshipDeleteBehaviorType RelationshipDeleteBehavior
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RelationshipDeleteBehavior");
			return (RelationshipDeleteBehaviorType)((ClientObject)this).ObjectData.Properties["RelationshipDeleteBehavior"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RelationshipDeleteBehavior"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RelationshipDeleteBehavior", (object)value));
			}
		}
	}

	[Remote]
	public bool UnlimitedLengthInDocumentLibrary
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("UnlimitedLengthInDocumentLibrary");
			return (bool)((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "UnlimitedLengthInDocumentLibrary", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public FieldLookup(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = base.InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AllowMultipleValues":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["AllowMultipleValues"] = reader.ReadBoolean();
			break;
		case "DependentLookupInternalNames":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DependentLookupInternalNames"] = reader.ReadList<string>();
			break;
		case "IsDependentLookup":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDependentLookup"] = reader.ReadBoolean();
			break;
		case "IsRelationship":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsRelationship"] = reader.ReadBoolean();
			break;
		case "LookupField":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LookupField"] = reader.ReadString();
			break;
		case "LookupList":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LookupList"] = reader.ReadString();
			break;
		case "LookupWebId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LookupWebId"] = reader.ReadGuid();
			break;
		case "PrimaryFieldId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PrimaryFieldId"] = reader.ReadString();
			break;
		case "RelationshipDeleteBehavior":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RelationshipDeleteBehavior"] = reader.ReadEnum<RelationshipDeleteBehaviorType>();
			break;
		case "UnlimitedLengthInDocumentLibrary":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["UnlimitedLengthInDocumentLibrary"] = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
