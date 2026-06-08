using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "AD51DEC6-6566-49CE-ADEA-04B9CF609AA8", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(EPTObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/EnterpriseProjectTypes('{projecttypeid}')")]
public class EnterpriseProjectType : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseProjectTypes('{projecttypeid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<ProjectDetailPageCollection> _pdps;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(15)
	{
		{ "ENTERPRISE_PROJECT_TYPE_NAME", "Name" },
		{ "ENTERPRISE_PROJECT_TYPE_DESCRIPTION", "Description" },
		{ "WORKFLOW_ASSOCIATION_UID", "WorkflowAssociationId" },
		{ "WORKFLOW_ASSOCIATION_NAME", "WorkflowAssociationName" },
		{ "ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID", "ProjectPlanTemplateId" },
		{ "ENTERPRISE_PROJECT_TYPE_ORDER", "Order" },
		{ "ENTERPRISE_PROJECT_TYPE_IMAGE_URL", "ImageUrl" },
		{ "IS_DEFAULT_PROJECT_TYPE", "IsDefault" },
		{ "IS_MANAGED_PROJECT", "IsManaged" },
		{ "ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME", "WorkspaceTemplateName" },
		{ "WSS_DEFAULT_LANGUAGE", "WorkspaceTemplateLCID" },
		{ "AUTO_CREATE_SUBWEBS", "SiteCreationOption" },
		{ "WSS_SERVER_URL", "SiteCreationURL" },
		{ "SYNC_USERS_TO_PROJECT_SITE", "PermissionSyncEnable" },
		{ "SYNC_TASKS_TO_TASKLIST", "TaskListSyncEnable" }
	});

	internal WorkflowDataSet EPTData { get; set; }

	internal WorkflowDataSet.EnterpriseProjectTypeRow EPTRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public ProjectDetailPageCollection ProjectDetailPages => _pdps.Value;

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return EPTRow.ENTERPRISE_PROJECT_TYPE_NAME;
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_TYPE_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!EPTRow.IsENTERPRISE_PROJECT_TYPE_DESCRIPTIONNull())
			{
				return EPTRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION;
			}
			return null;
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public Guid WorkflowAssociationId
	{
		get
		{
			if (!EPTRow.IsWORKFLOW_ASSOCIATION_UIDNull())
			{
				return EPTRow.WORKFLOW_ASSOCIATION_UID;
			}
			return default(Guid);
		}
		set
		{
			EPTRow.WORKFLOW_ASSOCIATION_UID = value;
		}
	}

	[ClientCallableProperty]
	public string WorkflowAssociationName
	{
		get
		{
			if (!EPTRow.IsWORKFLOW_ASSOCIATION_NAMENull())
			{
				return EPTRow.WORKFLOW_ASSOCIATION_NAME;
			}
			return null;
		}
		set
		{
			EPTRow.WORKFLOW_ASSOCIATION_NAME = value;
		}
	}

	[ClientCallableProperty]
	public Guid ProjectPlanTemplateId
	{
		get
		{
			if (!EPTRow.IsENTERPRISE_PROJECT_PLAN_TEMPLATE_UIDNull())
			{
				return EPTRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID;
			}
			return default(Guid);
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = value;
		}
	}

	[ClientCallableProperty]
	public int Order
	{
		get
		{
			return EPTRow.ENTERPRISE_PROJECT_TYPE_ORDER;
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_TYPE_ORDER = value;
		}
	}

	[ClientCallableProperty]
	public string ImageUrl
	{
		get
		{
			if (!EPTRow.IsENTERPRISE_PROJECT_TYPE_IMAGE_URLNull())
			{
				return EPTRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL;
			}
			return null;
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL = value;
		}
	}

	[ClientCallableProperty]
	public bool IsDefault
	{
		get
		{
			return EPTRow.IS_DEFAULT_PROJECT_TYPE;
		}
		set
		{
			EPTRow.IS_DEFAULT_PROJECT_TYPE = value;
		}
	}

	[ClientCallableProperty]
	public bool IsManaged
	{
		get
		{
			if (!EPTRow.IsIS_MANAGED_PROJECTNull())
			{
				return EPTRow.IS_MANAGED_PROJECT;
			}
			return false;
		}
		set
		{
			EPTRow.IS_MANAGED_PROJECT = value;
		}
	}

	[ClientCallableProperty]
	public string WorkspaceTemplateName
	{
		get
		{
			return EPTRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME;
		}
		set
		{
			EPTRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = value;
		}
	}

	[ClientCallableProperty]
	public int WorkspaceTemplateLCID
	{
		get
		{
			if (!EPTRow.IsWSS_DEFAULT_LANGUAGENull())
			{
				return EPTRow.WSS_DEFAULT_LANGUAGE;
			}
			return 0;
		}
		set
		{
			EPTRow.WSS_DEFAULT_LANGUAGE = value;
		}
	}

	[ClientCallableProperty]
	public EnterpriseProjectTypeSiteCreationOptions SiteCreationOption
	{
		get
		{
			if (!EPTRow.IsAUTO_CREATE_SUBWEBSNull())
			{
				return (EnterpriseProjectTypeSiteCreationOptions)EPTRow.AUTO_CREATE_SUBWEBS;
			}
			return EnterpriseProjectTypeSiteCreationOptions.None;
		}
		set
		{
			if (value == EnterpriseProjectTypeSiteCreationOptions.None)
			{
				EPTRow.SetAUTO_CREATE_SUBWEBSNull();
			}
			else
			{
				EPTRow.AUTO_CREATE_SUBWEBS = (byte)value;
			}
		}
	}

	[ClientCallableProperty]
	public string SiteCreationURL
	{
		get
		{
			if (!EPTRow.IsWSS_SERVER_URLNull())
			{
				return EPTRow.WSS_SERVER_URL;
			}
			return null;
		}
		set
		{
			EPTRow.WSS_SERVER_URL = value;
		}
	}

	[ClientCallableProperty]
	public bool PermissionSyncEnable
	{
		get
		{
			if (!EPTRow.IsSYNC_USERS_TO_PROJECT_SITENull())
			{
				return EPTRow.SYNC_USERS_TO_PROJECT_SITE;
			}
			return false;
		}
		set
		{
			EPTRow.SYNC_USERS_TO_PROJECT_SITE = value;
		}
	}

	[ClientCallableProperty]
	public bool TaskListSyncEnable
	{
		get
		{
			if (!EPTRow.IsSYNC_TASKS_TO_TASKLISTNull())
			{
				return EPTRow.SYNC_TASKS_TO_TASKLIST;
			}
			return false;
		}
		set
		{
			EPTRow.SYNC_TASKS_TO_TASKLIST = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal EnterpriseProjectType()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/EnterpriseProjectTypes", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_pdps = new Lazy<ProjectDetailPageCollection>(() => ProjectDetailPageCollection.CreateFilteredCollection((from r in EPTData.EnterpriseProjectTypePDPs.OfType<WorkflowDataSet.EnterpriseProjectTypePDPsRow>()
			where r.RowState != DataRowState.Deleted && r.ENTERPRISE_PROJECT_TYPE_UID == base.ClientId
			select r).ToSet((WorkflowDataSet.EnterpriseProjectTypePDPsRow r) => r.PDP_UID)));
	}

	internal void CreatePDPs(IEnumerable<ProjectDetailPageCreationInformation> pdps)
	{
		List<WorkflowDataSet.EnterpriseProjectTypePDPsRow> list = (from r in EPTData.EnterpriseProjectTypePDPs.OfType<WorkflowDataSet.EnterpriseProjectTypePDPsRow>()
			where r.RowState != DataRowState.Deleted && r.ENTERPRISE_PROJECT_TYPE_UID == base.ClientId
			select r).ToList();
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow item in list)
		{
			item.Delete();
		}
		if (pdps == null)
		{
			return;
		}
		foreach (ProjectDetailPageCreationInformation pdp in pdps)
		{
			WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow = EPTData.EnterpriseProjectTypePDPs.NewEnterpriseProjectTypePDPsRow();
			enterpriseProjectTypePDPsRow.ENTERPRISE_PROJECT_TYPE_UID = base.ClientId;
			enterpriseProjectTypePDPsRow.PDP_UID = pdp.Id;
			enterpriseProjectTypePDPsRow.PDP_POSITION = pdp.Position;
			enterpriseProjectTypePDPsRow.IS_CREATE_PDP = pdp.IsCreate;
			EPTData.EnterpriseProjectTypePDPs.AddEnterpriseProjectTypePDPsRow(enterpriseProjectTypePDPsRow);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise project types.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		EnterpriseProjectTypeCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise project types.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (EnterpriseProjectTypeCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
