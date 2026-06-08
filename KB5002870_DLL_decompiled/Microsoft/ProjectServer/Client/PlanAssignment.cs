using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PlanAssignment", ServerTypeId = "{f97903cb-3125-474c-bdad-03e77d26d0bd}")]
public class PlanAssignment : ClientObject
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
	public BookingType BookingType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("BookingType");
			return (BookingType)((ClientObject)this).ObjectData.Properties["BookingType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["BookingType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BookingType", (object)value));
			}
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
	}

	[Remote]
	public string Code
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Code");
			return (string)((ClientObject)this).ObjectData.Properties["Code"];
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
	}

	[Remote]
	public CustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CustomFieldCollection customFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				customFieldCollection = (CustomFieldCollection)value;
			}
			else
			{
				customFieldCollection = new CustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = customFieldCollection;
			}
			return customFieldCollection;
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
	}

	[Remote]
	public string Group
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Group");
			return (string)((ClientObject)this).ObjectData.Properties["Group"];
		}
	}

	[Remote]
	public DateTime HireDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HireDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["HireDate"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public PlanAssignmentIntervalCollection Intervals
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PlanAssignmentIntervalCollection planAssignmentIntervalCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Intervals", out var value))
			{
				planAssignmentIntervalCollection = (PlanAssignmentIntervalCollection)value;
			}
			else
			{
				planAssignmentIntervalCollection = new PlanAssignmentIntervalCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Intervals"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Intervals"] = planAssignmentIntervalCollection;
			}
			return planAssignmentIntervalCollection;
		}
	}

	[Remote]
	public bool IsTeam
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsTeam");
			return (bool)((ClientObject)this).ObjectData.Properties["IsTeam"];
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
	}

	[Remote]
	public string Phonetics
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Phonetics");
			return (string)((ClientObject)this).ObjectData.Properties["Phonetics"];
		}
	}

	[Remote]
	public EnterpriseResource Resource
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResource enterpriseResource;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Resource", out var value))
			{
				enterpriseResource = (EnterpriseResource)value;
			}
			else
			{
				enterpriseResource = new EnterpriseResource(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Resource"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Resource"] = enterpriseResource;
			}
			return enterpriseResource;
		}
	}

	[Remote]
	public EnterpriseResourceType ResourceType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourceType");
			return (EnterpriseResourceType)((ClientObject)this).ObjectData.Properties["ResourceType"];
		}
	}

	[Remote]
	public DateTime TerminationDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TerminationDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["TerminationDate"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public PlanAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "BookingType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["BookingType"] = reader.ReadEnum<BookingType>();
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
		case "CostCenter":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CostCenter"] = reader.ReadString();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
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
		case "HireDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HireDate"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "Intervals":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Intervals", (object)Intervals, reader);
			((ClientObject)Intervals).FromJson(reader);
			break;
		case "IsTeam":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsTeam"] = reader.ReadBoolean();
			break;
		case "Name":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Name"] = reader.ReadString();
			break;
		case "Phonetics":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Phonetics"] = reader.ReadString();
			break;
		case "Resource":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Resource", (object)Resource, reader);
			((ClientObject)Resource).FromJson(reader);
			break;
		case "ResourceType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourceType"] = reader.ReadEnum<EnterpriseResourceType>();
			break;
		case "TerminationDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TerminationDate"] = reader.ReadDateTime();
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
