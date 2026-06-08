using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class StatusTaskCustomFieldProvider : ICustomFieldProvider
{
	private Guid _taskId;

	private Guid _projectId;

	private StatusingDataSet _statusingData;

	private Lazy<IReadOnlyList<string>> _fieldNames;

	private Lazy<CustomFieldCollection> _fieldCollection;

	public IReadOnlyList<string> FieldNames => _fieldNames.Value;

	public CustomFieldCollection FieldCollection => _fieldCollection.Value;

	public ICustomFieldValue this[Guid fieldId]
	{
		get
		{
			CustomField byGuid = _fieldCollection.Value.GetByGuid(fieldId);
			if (byGuid != null)
			{
				return new StatusTaskCustomFieldValue(_taskId, _projectId, _statusingData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal StatusTaskCustomFieldProvider(Guid taskId, Guid projectId, StatusingDataSet statusingData)
	{
		_taskId = taskId;
		_projectId = projectId;
		_statusingData = statusingData;
		Func<HashSet<Guid>> valueFactory = () => (from r in _statusingData.TaskCustomFields.OfType<StatusingDataSet.TaskCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.TASK_UID == _taskId
			select r).ToSet((StatusingDataSet.TaskCustomFieldsRow r) => r.MD_PROP_UID);
		Lazy<HashSet<Guid>> fieldList = new Lazy<HashSet<Guid>>(valueFactory);
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => fieldList.Value.Select((Guid id) => CustomField.FormatId(id)).ToList());
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(fieldList.Value.ToSet()));
	}
}
