using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class TaskCustomFieldProvider : ICustomFieldProvider
{
	private Guid _taskId;

	private Guid _projectId;

	private ProjectDataSet ProjectData;

	private Lazy<IReadOnlyList<string>> _fieldNames;

	private Lazy<CustomFieldCollection> _fieldCollection;

	private Lazy<CustomFieldCollection> _allValidFieldCollection;

	private bool _isDraftProject;

	public CustomFieldCollection FieldCollection => _fieldCollection.Value;

	public IReadOnlyList<string> FieldNames => _fieldNames.Value;

	public ICustomFieldValue this[Guid fieldId]
	{
		get
		{
			CustomField byGuid = _allValidFieldCollection.Value.GetByGuid(fieldId);
			if (byGuid != null)
			{
				return new TaskCustomFieldValue(_taskId, _isDraftProject, _projectId, ProjectData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal TaskCustomFieldProvider(Guid taskId, Guid projectId, ProjectDataSet projectData, bool isDraft)
	{
		TaskCustomFieldProvider taskCustomFieldProvider = this;
		_taskId = taskId;
		_projectId = projectId;
		ProjectData = projectData;
		_isDraftProject = isDraft;
		Func<HashSet<Guid>> valueFactory = () => ProjectData.FindTaskCustomFieldRowsByProjAndTaskUids(_taskId, _projectId).ToSet((ProjectDataSet.TaskCustomFieldsRow r) => r.MD_PROP_UID);
		Lazy<HashSet<Guid>> fieldList = new Lazy<HashSet<Guid>>(valueFactory);
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(fieldList.Value, projectId, isDraft));
		_allValidFieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(null, projectId, taskCustomFieldProvider._isDraftProject));
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => fieldList.Value.Select((Guid id) => (!(taskCustomFieldProvider._allValidFieldCollection.Value.GetByGuid(id) is LocalCustomField)) ? CustomField.FormatId(id) : LocalCustomField.FormatId(taskCustomFieldProvider._isDraftProject, projectId, id)).ToList());
	}
}
