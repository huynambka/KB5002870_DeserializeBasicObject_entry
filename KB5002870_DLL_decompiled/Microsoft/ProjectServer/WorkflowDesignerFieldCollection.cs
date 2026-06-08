using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F6C78E12-490C-415B-9CDA-0AAAD4464A00", CollectionChildItemType = typeof(WorkflowDesignerField), CollectionIndexerMethodClientName = "GetById")]
public class WorkflowDesignerFieldCollection : PJClientCallable, IEnumerable<WorkflowDesignerField>, IEnumerable
{
	internal const string UrlSegment = "Fields";

	internal const string UrlPath = "ProjectServer/WorkflowDesigner/Fields";

	private Lazy<CustomFieldDataSet> _fieldsData;

	private Lazy<Dictionary<string, WorkflowDesignerField>> _fields;

	private static WorkflowDesignerField[] _builtinFields = new WorkflowDesignerField[15]
	{
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJ_NAME", ProjectPropertyIntrinsicField.Name, (SPFieldType)2, readOnly: false),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJ_INFO_START_DATE", ProjectPropertyIntrinsicField.StartDate, (SPFieldType)4, readOnly: false),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJ_UID", ProjectPropertyIntrinsicField.ProjectUid, (SPFieldType)14, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_CREATED_DATE", ProjectPropertyIntrinsicField.CreatedDate, (SPFieldType)4, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJ_TYPE", ProjectPropertyIntrinsicField.ProjectType, (SPFieldType)1, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_WPROJ_LAST_PUB", ProjectPropertyIntrinsicField.LastPublishedDate, (SPFieldType)4, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJ_INFO_FINISH_DATE", ProjectPropertyIntrinsicField.FinishDate, (SPFieldType)4, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJECT_OWNER_NAME", ProjectPropertyIntrinsicField.OwnerName, (SPFieldType)2, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJECT_OWNER_DISPLAY_NAME", ProjectPropertyIntrinsicField.OwnerDisplayName, (SPFieldType)2, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PROJECT_OWNER_EMAIL", ProjectPropertyIntrinsicField.OwnerEmail, (SPFieldType)2, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PERCENT_COMPLETE", ProjectPropertyIntrinsicField.PercentCompleteWF4, (SPFieldType)1, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_OPTIMIZER_DECISION", ProjectPropertyIntrinsicField.OptimizerDecision, (SPFieldType)1, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_PLANNER_DECISION", ProjectPropertyIntrinsicField.PlannerDecision, (SPFieldType)1, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_APPROVED_START_DATE", ProjectPropertyIntrinsicField.ApprovedStart, (SPFieldType)4, readOnly: true),
		CreateBuiltinField("WORKFLOW_DESIGNER_PROPERTY_APPROVED_END_DATE", ProjectPropertyIntrinsicField.ApprovedEnd, (SPFieldType)4, readOnly: true)
	};

	private bool _usingTestDataSet;

	internal static WorkflowDesignerFieldCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new WorkflowDesignerFieldCollection()).Value;

	internal CustomFieldDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _fieldsData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_fieldsData = new Lazy<CustomFieldDataSet>(() => value);
		}
	}

	private WorkflowDesignerFieldCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_fieldsData = new Lazy<CustomFieldDataSet>(() => CallPSITag(1667332u, caller, (PSI psi) => psi.CSOMWebService.ReadCustomFieldsByProjectUidList(new Guid[0])));
		Func<Dictionary<string, WorkflowDesignerField>> valueFactory = () => _builtinFields.Concat(from r in _fieldsData.Value.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.MD_ENT_TYPE_UID == EntityTypes.Instance.ProjectEntity.Uid
			select CreateCustomField(r)).ToDictionary((WorkflowDesignerField f) => f.Id, (WorkflowDesignerField f) => f);
		_fields = new Lazy<Dictionary<string, WorkflowDesignerField>>(valueFactory);
	}

	private static WorkflowDesignerField CreateBuiltinField(string resourceName, string id, SPFieldType type, bool readOnly)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		WorkflowDesignerField workflowDesignerField = new WorkflowDesignerField();
		workflowDesignerField.ClientId = Guid.Empty;
		workflowDesignerField.DisplayName = PJUtility.GetLocalizedString(resourceName);
		workflowDesignerField.PropertyName = id;
		workflowDesignerField.SPFieldType = type;
		workflowDesignerField.IsReadOnly = readOnly;
		return workflowDesignerField;
	}

	private static WorkflowDesignerField CreateCustomField(CustomFieldDataSet.CustomFieldsRow row)
	{
		WorkflowDesignerField workflowDesignerField = new WorkflowDesignerField();
		workflowDesignerField.ClientId = (row.IsAPP_ENTITY_UIDNull() ? row.MD_PROP_UID : row.APP_ENTITY_UID);
		workflowDesignerField.DisplayName = row.MD_PROP_NAME;
		workflowDesignerField.FieldType = (Microsoft.Office.Project.Server.Library.CustomField.Type)row.MD_PROP_TYPE_ENUM;
		workflowDesignerField.IsReadOnly = false;
		workflowDesignerField.FieldRow = row;
		return workflowDesignerField;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public WorkflowDesignerField GetById(string objectId)
	{
		_fields.Value.TryGetValue(objectId, out var value);
		return value;
	}

	public IEnumerator<WorkflowDesignerField> GetEnumerator()
	{
		return _fields.Value.Values.OrderBy((WorkflowDesignerField f) => f.DisplayName, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
