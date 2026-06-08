using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3A609E5F-E2A1-497c-87A2-E5E8A781C096", Name = "ProjectServer", SampleUrl = "{apiroot}/ProjectServer")]
public sealed class PSContext : IDisposable
{
	internal const string UrlPath = "ProjectServer";

	internal const string SampleUrl = "{apiroot}/ProjectServer";

	private SPSite _site;

	private PJClientCallableContext _context;

	[ClientCallableProperty(Name = "WorkflowActivities")]
	public WorkflowActivities WorkflowActivities
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_WorkflowActivities", (Dictionary<string, object>)null);
			return WorkflowActivities.Instance;
		}
	}

	[ClientCallableProperty(Name = "WorkflowDesigner")]
	public WorkflowDesigner WorkflowDesigner
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_WorkflowDesigner", (Dictionary<string, object>)null);
			return WorkflowDesigner.Instance;
		}
	}

	[ClientCallableProperty(Name = "EntityTypes")]
	public EntityTypes EntityTypes
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_EntityTypes", (Dictionary<string, object>)null);
			return EntityTypes.Instance;
		}
	}

	[ClientCallableProperty(Name = "Projects")]
	public ProjectCollection Projects
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_Projects", (Dictionary<string, object>)null);
			return ProjectCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "CustomFields")]
	public CustomFieldCollection CustomFields
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_CustomFields", (Dictionary<string, object>)null);
			return CustomFieldCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "LookupTables")]
	public LookupTableCollection LookupTables
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_LookupTables", (Dictionary<string, object>)null);
			return LookupTableCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "EnterpriseProjectTypes")]
	public EnterpriseProjectTypeCollection EnterpriseProjectTypes
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_EnterpriseProjectTypes", (Dictionary<string, object>)null);
			return EnterpriseProjectTypeCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "Phases")]
	public PhaseCollection Phases
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_Phases", (Dictionary<string, object>)null);
			return PhaseCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "Stages")]
	public StageCollection Stages
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_Stages", (Dictionary<string, object>)null);
			return StageCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "ProjectDetailPages")]
	public ProjectDetailPageCollection ProjectDetailPages
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_ProjectDetailPages", (Dictionary<string, object>)null);
			return ProjectDetailPageCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "EnterpriseResources")]
	public EnterpriseResourceCollection EnterpriseResources
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_EnterpriseResources", (Dictionary<string, object>)null);
			return EnterpriseResourceCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "Events")]
	public EventCollection Events
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_Events", (Dictionary<string, object>)null);
			return EventCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "EventHandlers")]
	public EventHandlerCollection EventHandlers
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_EventHandlers", (Dictionary<string, object>)null);
			return EventHandlerCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "TimeSheetPeriods")]
	public TimeSheetPeriodCollection TimeSheetPeriods
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_TimeSheetPeriods", (Dictionary<string, object>)null);
			return TimeSheetPeriodCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "Calendars")]
	public CalendarCollection Calendars
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_Calendars", (Dictionary<string, object>)null);
			return CalendarCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "UserPermissions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public UserPermissionCollection UserPermissions
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_UserPermissions", (Dictionary<string, object>)null);
			return UserPermissionCollection.Instance;
		}
	}

	[ClientCallableProperty(Name = "ProjectWorkflowInstances", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public ProjectWorkflowInstanceCollection ProjectWorkflowInstances
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_ProjectWorkflowInstances", (Dictionary<string, object>)null);
			return ProjectWorkflowInstanceCollection.Instance;
		}
	}

	[ClientCallableProperty]
	public bool IsReadOnly
	{
		get
		{
			if (PJClientCallableContext.PJContext != null)
			{
				return PJClientCallableContext.PJContext.IsReadOnly;
			}
			return false;
		}
	}

	[ClientCallableProperty]
	public bool IsDelegate => PJClientCallableContext.PJContext.IsDelegate;

	[ClientCallableProperty]
	public int ProjectsPageSize => 20;

	[ClientCallableProperty]
	public int EnterpriseResourcesPageSize => 1000;

	[ClientCallableProperty]
	public int EngagementsTimephasedPageSize => 20;

	[ClientCallableProperty(Name = "Settings", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	public ServerSettings ServerSettings
	{
		get
		{
			SPUserEngagement.WriteLog("PJO_CSOM_ServerSettings", (Dictionary<string, object>)null);
			return ServerSettings.Instance;
		}
	}

	private PSContext(Uri siteUrl)
		: this((siteUrl == null) ? ((SPSite)null) : new SPSite(siteUrl.ToString()))
	{
	}//IL_0010: Unknown result type (might be due to invalid IL or missing references)


	private PSContext(SPSite site)
		: this((site == null) ? null : site.RootWeb)
	{
		_site = site;
	}

	private PSContext(SPWeb web)
	{
		if (web != null)
		{
			_context = new PJClientCallableContext(web);
		}
	}

	public void Dispose()
	{
		if (_context != null)
		{
			_context.Dispose();
			_context = null;
		}
		if (_site != null)
		{
			_site.Dispose();
			_site = null;
		}
	}

	public static PSContext GetContext(Uri siteUrl)
	{
		return new PSContext(siteUrl);
	}

	public static PSContext GetContext(SPSite site)
	{
		return new PSContext(site);
	}

	public static PSContext GetContext(SPWeb web)
	{
		return new PSContext(web);
	}

	[ClientCallable]
	internal PSContext()
	{
	}

	[ClientCallableMethod]
	public void StopDelegation()
	{
		EnterpriseResourceCollection.Instance.StopDelegation();
	}

	[ClientCallableMethod]
	public DeletedPublishedAssignmentCollection GetDeletedPublishedAssignments(DateTime deletedDate)
	{
		SPUserEngagement.WriteLog("PJO_CSOM_DeletedPublishedAssignments", (Dictionary<string, object>)null);
		return DeletedPublishedAssignmentCollection.Instance(deletedDate);
	}
}
