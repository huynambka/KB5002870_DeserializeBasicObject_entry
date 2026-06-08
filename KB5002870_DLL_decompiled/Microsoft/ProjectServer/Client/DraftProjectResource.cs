using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DraftProjectResource", ServerTypeId = "{7c605b45-1710-4752-822b-92d287a5265b}")]
public class DraftProjectResource : ProjectResource
{
	public Dictionary<string, object> FieldValues
	{
		get
		{
			Dictionary<string, object> dictionary = null;
			object value = null;
			if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("$m_dict", out value))
			{
				dictionary = value as Dictionary<string, object>;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
				((ClientObject)this).ObjectData.MethodReturnObjects["$m_dict"] = dictionary;
			}
			return dictionary;
		}
	}

	public object this[string fieldName]
	{
		[PseudoRemote(Name = "GetFieldValue")]
		get
		{
			return GetFieldValue(fieldName);
		}
		[Remote(Name = "SetCustomFieldValue")]
		set
		{
			SetCustomFieldValue(fieldName, value);
		}
	}

	[Remote]
	public DraftAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			DraftAssignmentCollection draftAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				draftAssignmentCollection = (DraftAssignmentCollection)value;
			}
			else
			{
				draftAssignmentCollection = new DraftAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = draftAssignmentCollection;
			}
			return draftAssignmentCollection;
		}
	}

	[Remote]
	public bool CanLevel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CanLevel");
			return (bool)((ClientObject)this).ObjectData.Properties["CanLevel"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CanLevel"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CanLevel", (object)value));
			}
		}
	}

	[Remote]
	public string Code
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Code");
			return (string)((ClientObject)this).ObjectData.Properties["Code"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Code"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Code", (object)value));
			}
		}
	}

	[Remote]
	public AccrueAt CostAccrual
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostAccrual");
			return (AccrueAt)((ClientObject)this).ObjectData.Properties["CostAccrual"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CostAccrual"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CostAccrual", (object)value));
			}
		}
	}

	[Remote]
	public string CostCenter
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostCenter");
			return (string)((ClientObject)this).ObjectData.Properties["CostCenter"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CostCenter"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CostCenter", (object)value));
			}
		}
	}

	[Remote]
	public double CostPerUse
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CostPerUse");
			return (double)((ClientObject)this).ObjectData.Properties["CostPerUse"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CostPerUse"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CostPerUse", (object)value));
			}
		}
	}

	[Remote]
	public User DefaultAssignmentOwner
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("DefaultAssignmentOwner", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "DefaultAssignmentOwner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["DefaultAssignmentOwner"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["DefaultAssignmentOwner"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultAssignmentOwner", (object)value));
			}
		}
	}

	[Remote]
	public BookingType DefaultBookingType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultBookingType");
			return (BookingType)((ClientObject)this).ObjectData.Properties["DefaultBookingType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["DefaultBookingType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "DefaultBookingType", (object)value));
			}
		}
	}

	[Remote]
	public string Email
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Email");
			return (string)((ClientObject)this).ObjectData.Properties["Email"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Email"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Email", (object)value));
			}
		}
	}

	[Remote]
	public string Group
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Group");
			return (string)((ClientObject)this).ObjectData.Properties["Group"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Group"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Group", (object)value));
			}
		}
	}

	[Remote]
	public string Initials
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Initials");
			return (string)((ClientObject)this).ObjectData.Properties["Initials"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Initials"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Initials", (object)value));
			}
		}
	}

	[Remote]
	public string MaterialLabel
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaterialLabel");
			return (string)((ClientObject)this).ObjectData.Properties["MaterialLabel"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MaterialLabel"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MaterialLabel", (object)value));
			}
		}
	}

	[Remote]
	public double MaximumCapacity
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MaximumCapacity");
			return (double)((ClientObject)this).ObjectData.Properties["MaximumCapacity"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["MaximumCapacity"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "MaximumCapacity", (object)value));
			}
		}
	}

	[Remote]
	public string Name
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Name");
			return (string)((ClientObject)this).ObjectData.Properties["Name"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Name"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Name", (object)value));
			}
		}
	}

	[Remote]
	public double OvertimeRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeRate");
			return (double)((ClientObject)this).ObjectData.Properties["OvertimeRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeRate", (object)value));
			}
		}
	}

	[Remote]
	public OvertimeRateFormat OvertimeRateUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OvertimeRateUnits");
			return (OvertimeRateFormat)((ClientObject)this).ObjectData.Properties["OvertimeRateUnits"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["OvertimeRateUnits"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "OvertimeRateUnits", (object)value));
			}
		}
	}

	[Remote]
	public string Phonetics
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Phonetics");
			return (string)((ClientObject)this).ObjectData.Properties["Phonetics"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Phonetics"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Phonetics", (object)value));
			}
		}
	}

	[Remote]
	public double StandardRate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StandardRate");
			return (double)((ClientObject)this).ObjectData.Properties["StandardRate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StandardRate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StandardRate", (object)value));
			}
		}
	}

	[Remote]
	public StandardRateFormat StandardRateUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("StandardRateUnits");
			return (StandardRateFormat)((ClientObject)this).ObjectData.Properties["StandardRateUnits"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["StandardRateUnits"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "StandardRateUnits", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DraftProjectResource(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override void InitNonPropertyFieldFromJson(string peekedName, JsonReader reader)
	{
		KeyValuePair<string, object> keyValuePair = reader.ReadKeyValue();
		FieldValues[keyValuePair.Key] = keyValuePair.Value;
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
		case "Assignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignments", (object)Assignments, reader);
			((ClientObject)Assignments).FromJson(reader);
			break;
		case "CanLevel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CanLevel"] = reader.ReadBoolean();
			break;
		case "Code":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Code"] = reader.ReadString();
			break;
		case "CostAccrual":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostAccrual"] = reader.ReadEnum<AccrueAt>();
			break;
		case "CostCenter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostCenter"] = reader.ReadString();
			break;
		case "CostPerUse":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostPerUse"] = reader.ReadDouble();
			break;
		case "DefaultAssignmentOwner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("DefaultAssignmentOwner", (object)DefaultAssignmentOwner, reader);
			((ClientObject)DefaultAssignmentOwner).FromJson(reader);
			break;
		case "DefaultBookingType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultBookingType"] = reader.ReadEnum<BookingType>();
			break;
		case "Email":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Email"] = reader.ReadString();
			break;
		case "Group":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Group"] = reader.ReadString();
			break;
		case "Initials":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Initials"] = reader.ReadString();
			break;
		case "MaterialLabel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaterialLabel"] = reader.ReadString();
			break;
		case "MaximumCapacity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaximumCapacity"] = reader.ReadDouble();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "OvertimeRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeRate"] = reader.ReadDouble();
			break;
		case "OvertimeRateUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OvertimeRateUnits"] = reader.ReadEnum<OvertimeRateFormat>();
			break;
		case "Phonetics":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Phonetics"] = reader.ReadString();
			break;
		case "StandardRate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StandardRate"] = reader.ReadDouble();
			break;
		case "StandardRateUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["StandardRateUnits"] = reader.ReadEnum<StandardRateFormat>();
			break;
		}
		return flag;
	}

	[PseudoRemote]
	internal object GetFieldValue(string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		object value = null;
		if (FieldValues.TryGetValue(fieldName, out value))
		{
			return value;
		}
		throw new PropertyOrFieldNotInitializedException();
	}

	public override void RefreshLoad()
	{
		((ClientObject)this).RefreshLoad();
		((ClientObject)this).LoadExpandoFields();
	}

	protected override void LoadExpandoFields()
	{
		foreach (string key in FieldValues.Keys)
		{
			((ClientObject)this).Retrieve(new string[1] { key });
		}
	}

	[Remote]
	internal void SetCustomFieldValue(string fieldName, object value)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		FieldValues[fieldName] = value;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetCustomFieldValue", new object[2] { fieldName, value });
		if (context != null)
		{
			context.AddQuery(val);
		}
	}

	[Remote]
	public void DeleteObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "DeleteObject", (object[])null);
		context.AddQuery(val);
		((ClientObject)this).RemoveFromParentCollection();
	}
}
