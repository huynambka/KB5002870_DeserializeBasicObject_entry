using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "CBEA79D3-A220-4CDD-ACF3-FA6B23C04F4F", CollectionChildItemType = typeof(EnterpriseProjectType), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/EnterpriseProjectTypes")]
public class EnterpriseProjectTypeCollection : PJClientCallable, IEnumerable<EnterpriseProjectType>, IEnumerable
{
	internal const string UrlSegment = "EnterpriseProjectTypes";

	internal const string UrlPath = "ProjectServer/EnterpriseProjectTypes";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseProjectTypes";

	private Lazy<WorkflowDataSet> _eptData;

	private Lazy<Dictionary<Guid, EnterpriseProjectType>> _epts;

	private bool _usingTestDataSet;

	internal static EnterpriseProjectTypeCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new EnterpriseProjectTypeCollection()).Value;

	internal WorkflowDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _eptData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_eptData = new Lazy<WorkflowDataSet>(() => value);
		}
	}

	private EnterpriseProjectTypeCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_eptData = new Lazy<WorkflowDataSet>(() => CallPSITag(1667225u, caller, (PSI psi) => psi.CSOMWebService.ReadEPTsByProjectUidList(new Guid[0])));
		Func<Dictionary<Guid, EnterpriseProjectType>> valueFactory = () => _eptData.Value.EnterpriseProjectType.OfType<WorkflowDataSet.EnterpriseProjectTypeRow>().ToDictionary((WorkflowDataSet.EnterpriseProjectTypeRow r) => r.ENTERPRISE_PROJECT_TYPE_UID, (WorkflowDataSet.EnterpriseProjectTypeRow r) => CreateEPT(r));
		_epts = new Lazy<Dictionary<Guid, EnterpriseProjectType>>(valueFactory);
	}

	private EnterpriseProjectType CreateEPT(WorkflowDataSet.EnterpriseProjectTypeRow row)
	{
		EnterpriseProjectType enterpriseProjectType = new EnterpriseProjectType();
		enterpriseProjectType.ClientId = row.ENTERPRISE_PROJECT_TYPE_UID;
		enterpriseProjectType.EPTData = _eptData.Value;
		enterpriseProjectType.EPTRow = row;
		return enterpriseProjectType;
	}

	private List<WorkflowDataSet> SplitEPTDataSet()
	{
		return _eptData.Value.SplitChanges(_eptData.Value.EnterpriseProjectType).ToList();
	}

	private static void CheckEnterpriseProjectTypeAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EnterpriseProjectType GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public EnterpriseProjectType GetByGuid(Guid uid)
	{
		EnterpriseProjectType value = null;
		_epts.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<EnterpriseProjectType> GetEnumerator()
	{
		return _epts.Value.Values.OrderBy((EnterpriseProjectType e) => e.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise project types.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckEnterpriseProjectTypeAppPermission();
		if (!_eptData.IsValueCreated || !_eptData.Value.HasChanges())
		{
			return;
		}
		List<Guid> deletedEPTIds = new List<Guid>();
		foreach (WorkflowDataSet wds in SplitEPTDataSet())
		{
			switch (wds.EnterpriseProjectType[0].RowState)
			{
			case DataRowState.Added:
				if (!_usingTestDataSet)
				{
					CallPSITag(1667226u, delegate(PSI psi)
					{
						psi.CSOMWebService.CreateEnterpriseProjectType(wds);
					});
				}
				break;
			case DataRowState.Unchanged:
			case DataRowState.Modified:
				if (!_usingTestDataSet)
				{
					CallPSITag(1667227u, (PSI psi) => psi.CSOMWebService.UpdateEnterpriseProjectType(wds));
				}
				break;
			case DataRowState.Deleted:
				deletedEPTIds.Add(wds.EnterpriseProjectType[0].Field<Guid>("ENTERPRISE_PROJECT_TYPE_UID", DataRowVersion.Original));
				break;
			}
		}
		if (deletedEPTIds.Count > 0 && !_usingTestDataSet)
		{
			CallPSITag(1667228u, delegate(PSI psi)
			{
				psi.CSOMWebService.DeleteEnterpriseProjectTypes(deletedEPTIds.ToArray());
			});
		}
		_eptData.Value.AcceptChanges();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "An enterprise project type the specified Id already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 35200)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise project types.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public EnterpriseProjectType Add(EnterpriseProjectTypeCreationInformation parameters)
	{
		CheckEnterpriseProjectTypeAppPermission();
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		EnterpriseProjectType enterpriseProjectType = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = (flag ? null : _eptData.Value.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(parameters.Id));
		if (enterpriseProjectTypeRow != null)
		{
			throw new PJClientCallableException(PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid);
		}
		if (string.IsNullOrEmpty(parameters.WorkspaceTemplateName))
		{
			throw new ArgumentException("EnterpriseProjectTypeCreationInformation.WorkspaceTemplatedName required.");
		}
		if (parameters.ProjectDetailPages == null || parameters.ProjectDetailPages.Count < 1)
		{
			throw new PJClientCallableException(PSErrorID.EnterpriseProjectTypeAtLeastOnePDPIsRequired);
		}
		enterpriseProjectTypeRow = _eptData.Value.EnterpriseProjectType.NewEnterpriseProjectTypeRow();
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_UID = parameters.Id;
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_NAME = parameters.Name;
		enterpriseProjectTypeRow.IS_DEFAULT_PROJECT_TYPE = parameters.IsDefault;
		enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_UID = parameters.WorkflowAssociationId;
		enterpriseProjectTypeRow.WORKFLOW_ASSOCIATION_NAME = parameters.WorkflowAssociationName;
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = parameters.ProjectPlanTemplateId;
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_ORDER = parameters.Order;
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_IMAGE_URL = parameters.ImageUrl;
		enterpriseProjectTypeRow.IS_MANAGED_PROJECT = parameters.IsManaged;
		enterpriseProjectTypeRow.ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = parameters.WorkspaceTemplateName;
		enterpriseProjectTypeRow.PROJ_IDENTIFIER_PREFIX = parameters.ProjectIdPrefix;
		enterpriseProjectTypeRow.PROJ_IDENTIFIER_POSTFIX = parameters.ProjectIdPostfix;
		enterpriseProjectTypeRow.PROJ_IDENTIFIER_SEED = parameters.ProjectIdSeed;
		enterpriseProjectTypeRow.PROJ_IDENTIFIER_MINDIGIT = ((parameters.ProjectIdMinDigit <= 0) ? 1 : parameters.ProjectIdMinDigit);
		if (!string.IsNullOrEmpty(parameters.Description))
		{
			enterpriseProjectTypeRow.ENTERPRISE_PROJECT_TYPE_DESCRIPTION = parameters.Description;
		}
		enterpriseProjectTypeRow.WSS_DEFAULT_LANGUAGE = (int)parameters.WorkspaceTemplateLCID;
		enterpriseProjectTypeRow.AUTO_CREATE_SUBWEBS = (byte)EnumConverter.ToInt(parameters.SiteCreationOption.Equals(EnterpriseProjectTypeSiteCreationOptions.NotSpecified) ? EnterpriseProjectTypeSiteCreationOptions.None : parameters.SiteCreationOption);
		enterpriseProjectTypeRow.SYNC_TASKS_TO_TASKLIST = parameters.TaskListSyncEnable;
		enterpriseProjectTypeRow.SYNC_USERS_TO_PROJECT_SITE = parameters.PermissionSyncEnable;
		enterpriseProjectTypeRow.WSS_SERVER_URL = parameters.SiteCreationURL;
		_eptData.Value.EnterpriseProjectType.AddEnterpriseProjectTypeRow(enterpriseProjectTypeRow);
		enterpriseProjectType = CreateEPT(enterpriseProjectTypeRow);
		enterpriseProjectType.CreatePDPs(parameters.ProjectDetailPages);
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(enterpriseProjectType);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (_epts.IsValueCreated)
		{
			_epts.Value.Add(enterpriseProjectType.Id, enterpriseProjectType);
		}
		return enterpriseProjectType;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify enterprise project types.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(EnterpriseProjectType ept)
	{
		CheckEnterpriseProjectTypeAppPermission();
		WorkflowDataSet.EnterpriseProjectTypeRow enterpriseProjectTypeRow = _eptData.Value.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(ept.Id);
		if (enterpriseProjectTypeRow != null)
		{
			foreach (DataRelation childRelation in _eptData.Value.EnterpriseProjectType.ChildRelations)
			{
				DataRow[] childRows = enterpriseProjectTypeRow.GetChildRows(childRelation);
				foreach (DataRow dataRow in childRows)
				{
					dataRow.Delete();
				}
			}
			enterpriseProjectTypeRow.Delete();
			if (_epts.IsValueCreated)
			{
				_epts.Value.Remove(ept.Id);
			}
		}
		return null != enterpriseProjectTypeRow;
	}
}
