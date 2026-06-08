using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6c05cbb3-dc3b-49e7-81e6-aa6c79c3f9d1", CollectionChildItemType = typeof(StageCustomField), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/CustomFields")]
public class StageCustomFieldCollection : PJClientCallable, IEnumerable<StageCustomField>, IEnumerable
{
	internal const string UrlSegment = "CustomFields";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')/CustomFields";

	private Lazy<Uri> _urlPath;

	private Lazy<IEnumerable<WorkflowDataSet.WorkflowStageCustomFieldsRow>> _elementsRows;

	private Lazy<Dictionary<Guid, StageCustomField>> _fields;

	internal Stage Stage { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal StageCustomFieldCollection(Stage stage)
	{
		Stage = stage;
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Stage.UrlPath, "CustomFields" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_elementsRows = new Lazy<IEnumerable<WorkflowDataSet.WorkflowStageCustomFieldsRow>>(() => Stage.StageRow.GetWorkflowStageCustomFieldsRows());
		_fields = new Lazy<Dictionary<Guid, StageCustomField>>(() => _elementsRows.Value.ToDictionary((WorkflowDataSet.WorkflowStageCustomFieldsRow r) => r.MD_PROP_UID, (WorkflowDataSet.WorkflowStageCustomFieldsRow r) => new StageCustomField(this, r)));
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public StageCustomField GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public StageCustomField GetByGuid(Guid uid)
	{
		StageCustomField value = null;
		_fields.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<StageCustomField> GetEnumerator()
	{
		CultureInfo culture = ((StageCollection.Instance.TestDataSet != null) ? CultureInfo.InvariantCulture : base.Context.LanguageCulture);
		StringComparer comparer = StringComparer.Create(culture, ignoreCase: true);
		return _fields.Value.Values.OrderBy((StageCustomField f) => f.Name, comparer).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public StageCustomField Add(StageCustomFieldCreationInformation creationInfo)
	{
		WorkflowDataSet.WorkflowStageCustomFieldsRow workflowStageCustomFieldsRow = Stage.StageData.WorkflowStageCustomFields.NewWorkflowStageCustomFieldsRow();
		workflowStageCustomFieldsRow.STAGE_UID = Stage.Id;
		workflowStageCustomFieldsRow.MD_PROP_UID = creationInfo.Id;
		workflowStageCustomFieldsRow.READ_ONLY = creationInfo.ReadOnly;
		workflowStageCustomFieldsRow.REQUIRED = creationInfo.Required;
		Stage.StageData.WorkflowStageCustomFields.AddWorkflowStageCustomFieldsRow(workflowStageCustomFieldsRow);
		StageCustomField stageCustomField = new StageCustomField(this, workflowStageCustomFieldsRow);
		if (_fields.IsValueCreated)
		{
			_fields.Value.Add(stageCustomField.Id, stageCustomField);
		}
		return stageCustomField;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(StageCustomField field)
	{
		if (_fields.Value.Remove(field.Id))
		{
			field.DataSetRow.Delete();
			return true;
		}
		return false;
	}
}
