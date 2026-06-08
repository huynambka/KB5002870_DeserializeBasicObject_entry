using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EnterpriseResource", ServerTypeId = "{f6167b82-e04e-4ce2-8631-09ce14f6277e}")]
public class EnterpriseResource : ClientObject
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
	public StatusAssignmentCollection Assignments
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StatusAssignmentCollection statusAssignmentCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Assignments", out var value))
			{
				statusAssignmentCollection = (StatusAssignmentCollection)value;
			}
			else
			{
				statusAssignmentCollection = new StatusAssignmentCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Assignments"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Assignments"] = statusAssignmentCollection;
			}
			return statusAssignmentCollection;
		}
	}

	[Remote]
	public Calendar BaseCalendar
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Calendar calendar;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("BaseCalendar", out var value))
			{
				calendar = (Calendar)value;
			}
			else
			{
				calendar = new Calendar(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "BaseCalendar"));
				((ClientObject)this).ObjectData.ClientObjectProperties["BaseCalendar"] = calendar;
			}
			return calendar;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["BaseCalendar"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "BaseCalendar", (object)value));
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
	public EnterpriseResourceCostRateTableCollection CostRateTables
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResourceCostRateTableCollection enterpriseResourceCostRateTableCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CostRateTables", out var value))
			{
				enterpriseResourceCostRateTableCollection = (EnterpriseResourceCostRateTableCollection)value;
			}
			else
			{
				enterpriseResourceCostRateTableCollection = new EnterpriseResourceCostRateTableCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CostRateTables"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CostRateTables"] = enterpriseResourceCostRateTableCollection;
			}
			return enterpriseResourceCostRateTableCollection;
		}
	}

	[Remote]
	public DateTime Created
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Created");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Created"];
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
	public ResourceEngagementCollection Engagements
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ResourceEngagementCollection resourceEngagementCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Engagements", out var value))
			{
				resourceEngagementCollection = (ResourceEngagementCollection)value;
			}
			else
			{
				resourceEngagementCollection = new ResourceEngagementCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Engagements"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Engagements"] = resourceEngagementCollection;
			}
			return resourceEngagementCollection;
		}
	}

	[Remote]
	public string ExternalId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExternalId");
			return (string)((ClientObject)this).ObjectData.Properties["ExternalId"];
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ExternalId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ExternalId", (object)value));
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
	public DateTime HireDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HireDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["HireDate"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["HireDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "HireDate", (object)value));
			}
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
	public bool IsActive
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsActive");
			return (bool)((ClientObject)this).ObjectData.Properties["IsActive"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["IsActive"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "IsActive", (object)value));
			}
		}
	}

	[Remote]
	public bool IsBudget
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsBudget");
			return (bool)((ClientObject)this).ObjectData.Properties["IsBudget"];
		}
	}

	[Remote]
	public bool IsCheckedOut
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCheckedOut");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCheckedOut"];
		}
	}

	[Remote]
	public bool IsGeneric
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsGeneric");
			return (bool)((ClientObject)this).ObjectData.Properties["IsGeneric"];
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
	public DateTime Modified
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Modified");
			return (DateTime)((ClientObject)this).ObjectData.Properties["Modified"];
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
	public bool RequiresEngagements
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("RequiresEngagements");
			return (bool)((ClientObject)this).ObjectData.Properties["RequiresEngagements"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["RequiresEngagements"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "RequiresEngagements", (object)value));
			}
		}
	}

	[Remote]
	public CalendarExceptionCollection ResourceCalendarExceptions
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CalendarExceptionCollection calendarExceptionCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ResourceCalendarExceptions", out var value))
			{
				calendarExceptionCollection = (CalendarExceptionCollection)value;
			}
			else
			{
				calendarExceptionCollection = new CalendarExceptionCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ResourceCalendarExceptions"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ResourceCalendarExceptions"] = calendarExceptionCollection;
			}
			return calendarExceptionCollection;
		}
	}

	[Remote]
	public int ResourceIdentifier
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ResourceIdentifier");
			return (int)((ClientObject)this).ObjectData.Properties["ResourceIdentifier"];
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
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["TerminationDate"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TerminationDate", (object)value));
			}
		}
	}

	[Remote]
	public User TimesheetManager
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TimesheetManager", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TimesheetManager"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TimesheetManager"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["TimesheetManager"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "TimesheetManager", (object)value));
			}
		}
	}

	[Remote]
	public User User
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
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("User", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "User"));
				((ClientObject)this).ObjectData.ClientObjectProperties["User"] = val;
			}
			return val;
		}
		set
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			((ClientObject)this).ObjectData.ClientObjectProperties["User"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "User", (object)value));
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EnterpriseResource(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Assignments":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Assignments", (object)Assignments, reader);
			((ClientObject)Assignments).FromJson(reader);
			break;
		case "BaseCalendar":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("BaseCalendar", (object)BaseCalendar, reader);
			((ClientObject)BaseCalendar).FromJson(reader);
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
		case "CostRateTables":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CostRateTables", (object)CostRateTables, reader);
			((ClientObject)CostRateTables).FromJson(reader);
			break;
		case "Created":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Created"] = reader.ReadDateTime();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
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
		case "Engagements":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Engagements", (object)Engagements, reader);
			((ClientObject)Engagements).FromJson(reader);
			break;
		case "ExternalId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExternalId"] = reader.ReadString();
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
		case "Initials":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Initials"] = reader.ReadString();
			break;
		case "IsActive":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsActive"] = reader.ReadBoolean();
			break;
		case "IsBudget":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsBudget"] = reader.ReadBoolean();
			break;
		case "IsCheckedOut":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCheckedOut"] = reader.ReadBoolean();
			break;
		case "IsGeneric":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsGeneric"] = reader.ReadBoolean();
			break;
		case "IsTeam":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsTeam"] = reader.ReadBoolean();
			break;
		case "MaterialLabel":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MaterialLabel"] = reader.ReadString();
			break;
		case "Modified":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Modified"] = reader.ReadDateTime();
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
		case "RequiresEngagements":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["RequiresEngagements"] = reader.ReadBoolean();
			break;
		case "ResourceCalendarExceptions":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ResourceCalendarExceptions", (object)ResourceCalendarExceptions, reader);
			((ClientObject)ResourceCalendarExceptions).FromJson(reader);
			break;
		case "ResourceIdentifier":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ResourceIdentifier"] = reader.ReadInt32();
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
		case "TimesheetManager":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimesheetManager", (object)TimesheetManager, reader);
			((ClientObject)TimesheetManager).FromJson(reader);
			break;
		case "User":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("User", (object)User, reader);
			((ClientObject)User).FromJson(reader);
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

	[Remote]
	public void ForceCheckIn()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ForceCheckIn", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public static EnterpriseResource GetSelf(ClientRuntimeContext Context)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		object value = null;
		if (!Context.StaticObjects.TryGetValue("Microsoft$ProjectServer$EnterpriseResource$Self", out value))
		{
			value = new EnterpriseResource(Context, (ObjectPath)new ObjectPathStaticProperty(Context, "{f6167b82-e04e-4ce2-8631-09ce14f6277e}", "Self"));
			Context.StaticObjects["Microsoft$ProjectServer$EnterpriseResource$Self"] = value;
		}
		return (EnterpriseResource)value;
	}
}
