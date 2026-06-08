using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class ProjectCustomFieldProvider : ICustomFieldProvider
{
	private Guid _projectId;

	private Lazy<ProjectDataSet> _projectData;

	private Lazy<IReadOnlyList<string>> _fieldNames;

	private Lazy<CustomFieldCollection> _usedFieldCollection;

	private Lazy<CustomFieldCollection> _allValidFieldCollection;

	private bool _isDraftProject;

	public CustomFieldCollection FieldCollection => _usedFieldCollection.Value;

	public IReadOnlyList<string> FieldNames => _fieldNames.Value;

	public ICustomFieldValue this[Guid fieldId]
	{
		get
		{
			CustomField byGuid = _allValidFieldCollection.Value.GetByGuid(fieldId);
			if (byGuid != null)
			{
				return new ProjectCustomFieldValue(_isDraftProject, _projectId, _projectData.Value, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal ProjectCustomFieldProvider(Guid projectId, Lazy<ProjectDataSet> projectData, bool isDraft)
	{
		ProjectCustomFieldProvider projectCustomFieldProvider = this;
		_projectId = projectId;
		_projectData = projectData;
		_isDraftProject = isDraft;
		Func<HashSet<Guid>> valueFactory = () => (from r in _projectData.Value.ProjectCustomFields.OfType<ProjectDataSet.ProjectCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.PROJ_UID == _projectId
			select r).ToSet((ProjectDataSet.ProjectCustomFieldsRow r) => r.MD_PROP_UID);
		Lazy<HashSet<Guid>> fieldList = new Lazy<HashSet<Guid>>(valueFactory);
		_usedFieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(fieldList.Value, projectId, projectCustomFieldProvider._isDraftProject));
		_allValidFieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(null, projectId, projectCustomFieldProvider._isDraftProject));
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => fieldList.Value.Select((Guid id) => (!(projectCustomFieldProvider._allValidFieldCollection.Value.GetByGuid(id) is LocalCustomField)) ? CustomField.FormatId(id) : LocalCustomField.FormatId(projectCustomFieldProvider._isDraftProject, projectId, id)).ToList());
	}
}
