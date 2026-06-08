using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectServer", ServerTypeId = "{3a609e5f-e2a1-497c-87a2-e5e8a781c096}")]
public sealed class ProjectServer : ClientObject
{
	[Remote]
	public CalendarCollection Calendars
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CalendarCollection calendarCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Calendars", out var value))
			{
				calendarCollection = (CalendarCollection)value;
			}
			else
			{
				calendarCollection = new CalendarCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Calendars"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Calendars"] = calendarCollection;
			}
			return calendarCollection;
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
	public int EngagementsTimephasedPageSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EngagementsTimephasedPageSize");
			return (int)((ClientObject)this).ObjectData.Properties["EngagementsTimephasedPageSize"];
		}
	}

	[Remote]
	public EnterpriseProjectTypeCollection EnterpriseProjectTypes
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseProjectTypeCollection enterpriseProjectTypeCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EnterpriseProjectTypes", out var value))
			{
				enterpriseProjectTypeCollection = (EnterpriseProjectTypeCollection)value;
			}
			else
			{
				enterpriseProjectTypeCollection = new EnterpriseProjectTypeCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EnterpriseProjectTypes"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EnterpriseProjectTypes"] = enterpriseProjectTypeCollection;
			}
			return enterpriseProjectTypeCollection;
		}
	}

	[Remote]
	public EnterpriseResourceCollection EnterpriseResources
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseResourceCollection enterpriseResourceCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EnterpriseResources", out var value))
			{
				enterpriseResourceCollection = (EnterpriseResourceCollection)value;
			}
			else
			{
				enterpriseResourceCollection = new EnterpriseResourceCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EnterpriseResources"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EnterpriseResources"] = enterpriseResourceCollection;
			}
			return enterpriseResourceCollection;
		}
	}

	[Remote]
	public int EnterpriseResourcesPageSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("EnterpriseResourcesPageSize");
			return (int)((ClientObject)this).ObjectData.Properties["EnterpriseResourcesPageSize"];
		}
	}

	[Remote]
	public EntityTypes EntityTypes
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityTypes entityTypes;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EntityTypes", out var value))
			{
				entityTypes = (EntityTypes)value;
			}
			else
			{
				entityTypes = new EntityTypes(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EntityTypes"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EntityTypes"] = entityTypes;
			}
			return entityTypes;
		}
	}

	[Remote]
	public EventHandlerCollection EventHandlers
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EventHandlerCollection eventHandlerCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EventHandlers", out var value))
			{
				eventHandlerCollection = (EventHandlerCollection)value;
			}
			else
			{
				eventHandlerCollection = new EventHandlerCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EventHandlers"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EventHandlers"] = eventHandlerCollection;
			}
			return eventHandlerCollection;
		}
	}

	[Remote]
	public EventCollection Events
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EventCollection eventCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Events", out var value))
			{
				eventCollection = (EventCollection)value;
			}
			else
			{
				eventCollection = new EventCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Events"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Events"] = eventCollection;
			}
			return eventCollection;
		}
	}

	[Remote]
	public bool IsDelegate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsDelegate");
			return (bool)((ClientObject)this).ObjectData.Properties["IsDelegate"];
		}
	}

	[Remote]
	public bool IsReadOnly
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsReadOnly");
			return (bool)((ClientObject)this).ObjectData.Properties["IsReadOnly"];
		}
	}

	[Remote]
	public LookupTableCollection LookupTables
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			LookupTableCollection lookupTableCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("LookupTables", out var value))
			{
				lookupTableCollection = (LookupTableCollection)value;
			}
			else
			{
				lookupTableCollection = new LookupTableCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "LookupTables"));
				((ClientObject)this).ObjectData.ClientObjectProperties["LookupTables"] = lookupTableCollection;
			}
			return lookupTableCollection;
		}
	}

	[Remote]
	public PhaseCollection Phases
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			PhaseCollection phaseCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Phases", out var value))
			{
				phaseCollection = (PhaseCollection)value;
			}
			else
			{
				phaseCollection = new PhaseCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Phases"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Phases"] = phaseCollection;
			}
			return phaseCollection;
		}
	}

	[Remote]
	public ProjectDetailPageCollection ProjectDetailPages
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectDetailPageCollection projectDetailPageCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectDetailPages", out var value))
			{
				projectDetailPageCollection = (ProjectDetailPageCollection)value;
			}
			else
			{
				projectDetailPageCollection = new ProjectDetailPageCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectDetailPages"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectDetailPages"] = projectDetailPageCollection;
			}
			return projectDetailPageCollection;
		}
	}

	[Remote]
	public ProjectCollection Projects
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectCollection projectCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Projects", out var value))
			{
				projectCollection = (ProjectCollection)value;
			}
			else
			{
				projectCollection = new ProjectCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Projects"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Projects"] = projectCollection;
			}
			return projectCollection;
		}
	}

	[Remote]
	public int ProjectsPageSize
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectsPageSize");
			return (int)((ClientObject)this).ObjectData.Properties["ProjectsPageSize"];
		}
	}

	[Remote]
	public StageCollection Stages
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			StageCollection stageCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Stages", out var value))
			{
				stageCollection = (StageCollection)value;
			}
			else
			{
				stageCollection = new StageCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Stages"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Stages"] = stageCollection;
			}
			return stageCollection;
		}
	}

	[Remote]
	public TimeSheetPeriodCollection TimeSheetPeriods
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			TimeSheetPeriodCollection timeSheetPeriodCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TimeSheetPeriods", out var value))
			{
				timeSheetPeriodCollection = (TimeSheetPeriodCollection)value;
			}
			else
			{
				timeSheetPeriodCollection = new TimeSheetPeriodCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TimeSheetPeriods"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TimeSheetPeriods"] = timeSheetPeriodCollection;
			}
			return timeSheetPeriodCollection;
		}
	}

	[Remote]
	public WorkflowActivities WorkflowActivities
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowActivities workflowActivities;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowActivities", out var value))
			{
				workflowActivities = (WorkflowActivities)value;
			}
			else
			{
				workflowActivities = new WorkflowActivities(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowActivities"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowActivities"] = workflowActivities;
			}
			return workflowActivities;
		}
	}

	[Remote]
	public WorkflowDesigner WorkflowDesigner
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowDesigner workflowDesigner;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("WorkflowDesigner", out var value))
			{
				workflowDesigner = (WorkflowDesigner)value;
			}
			else
			{
				workflowDesigner = new WorkflowDesigner(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "WorkflowDesigner"));
				((ClientObject)this).ObjectData.ClientObjectProperties["WorkflowDesigner"] = workflowDesigner;
			}
			return workflowDesigner;
		}
	}

	public ProjectServer(ClientRuntimeContext context)
		: this(context, (ObjectPath)new ObjectPathConstructor(context, "{3a609e5f-e2a1-497c-87a2-e5e8a781c096}", (object[])null))
	{
	}//IL_0009: Unknown result type (might be due to invalid IL or missing references)
	//IL_0013: Expected O, but got Unknown


	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectServer(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "Calendars":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Calendars", (object)Calendars, reader);
			((ClientObject)Calendars).FromJson(reader);
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "EngagementsTimephasedPageSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EngagementsTimephasedPageSize"] = reader.ReadInt32();
			break;
		case "EnterpriseProjectTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EnterpriseProjectTypes", (object)EnterpriseProjectTypes, reader);
			((ClientObject)EnterpriseProjectTypes).FromJson(reader);
			break;
		case "EnterpriseResources":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EnterpriseResources", (object)EnterpriseResources, reader);
			((ClientObject)EnterpriseResources).FromJson(reader);
			break;
		case "EnterpriseResourcesPageSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["EnterpriseResourcesPageSize"] = reader.ReadInt32();
			break;
		case "EntityTypes":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EntityTypes", (object)EntityTypes, reader);
			((ClientObject)EntityTypes).FromJson(reader);
			break;
		case "EventHandlers":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EventHandlers", (object)EventHandlers, reader);
			((ClientObject)EventHandlers).FromJson(reader);
			break;
		case "Events":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Events", (object)Events, reader);
			((ClientObject)Events).FromJson(reader);
			break;
		case "IsDelegate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsDelegate"] = reader.ReadBoolean();
			break;
		case "IsReadOnly":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsReadOnly"] = reader.ReadBoolean();
			break;
		case "LookupTables":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("LookupTables", (object)LookupTables, reader);
			((ClientObject)LookupTables).FromJson(reader);
			break;
		case "Phases":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Phases", (object)Phases, reader);
			((ClientObject)Phases).FromJson(reader);
			break;
		case "ProjectDetailPages":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectDetailPages", (object)ProjectDetailPages, reader);
			((ClientObject)ProjectDetailPages).FromJson(reader);
			break;
		case "Projects":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Projects", (object)Projects, reader);
			((ClientObject)Projects).FromJson(reader);
			break;
		case "ProjectsPageSize":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectsPageSize"] = reader.ReadInt32();
			break;
		case "Stages":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Stages", (object)Stages, reader);
			((ClientObject)Stages).FromJson(reader);
			break;
		case "TimeSheetPeriods":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TimeSheetPeriods", (object)TimeSheetPeriods, reader);
			((ClientObject)TimeSheetPeriods).FromJson(reader);
			break;
		case "WorkflowActivities":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowActivities", (object)WorkflowActivities, reader);
			((ClientObject)WorkflowActivities).FromJson(reader);
			break;
		case "WorkflowDesigner":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("WorkflowDesigner", (object)WorkflowDesigner, reader);
			((ClientObject)WorkflowDesigner).FromJson(reader);
			break;
		}
		return flag;
	}

	[Remote]
	public void StopDelegation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "StopDelegation", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments(DateTime deletedDate)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new DeletedPublishedAssignmentCollection(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetDeletedPublishedAssignments", new object[1] { deletedDate }));
	}
}
