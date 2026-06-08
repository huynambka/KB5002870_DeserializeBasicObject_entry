using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class AssignmentCustomFieldProvider : ICustomFieldProvider
{
	private Guid _assnId;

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
				return new AssignmentCustomFieldValue(_assnId, _isDraftProject, _projectId, ProjectData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal AssignmentCustomFieldProvider(Guid assnId, Guid projectId, ProjectDataSet projectData, bool isDraft)
	{
		AssignmentCustomFieldProvider assignmentCustomFieldProvider = this;
		_assnId = assnId;
		_projectId = projectId;
		ProjectData = projectData;
		_isDraftProject = isDraft;
		Func<ISet<Guid>> valueFactory = () => ProjectData.FindAssnCustomFieldRowsByProjAndAssnUids(_assnId, _projectId).ToSet((ProjectDataSet.AssignmentCustomFieldsRow r) => r.MD_PROP_UID);
		Lazy<ISet<Guid>> secondaryPropUidsList = new Lazy<ISet<Guid>>(valueFactory);
		Lazy<Dictionary<Guid, bool>> primaryPropUidsList = new Lazy<Dictionary<Guid, bool>>(delegate
		{
			var enumerable = from fld in CustomFieldCollection.Instance
				where fld.EntityType.Uid == EntityTypes.Instance.TaskEntity.Uid || fld.EntityType.Uid == EntityTypes.Instance.ResourceEntity.Uid
				where !fld.FieldRow.IsMD_PROP_UID_SECONDARYNull() && secondaryPropUidsList.Value.Contains(fld.FieldRow.MD_PROP_UID_SECONDARY)
				select new
				{
					propUid = fld.FieldRow.MD_PROP_UID,
					isLocal = false
				};
			if (projectData.Tables.Contains("CustomFields"))
			{
				enumerable = enumerable.Union(from r in projectData.Tables["CustomFields"].AsEnumerable()
					where r.Field<Guid?>("MD_PROP_UID_SECONDARY").HasValue && secondaryPropUidsList.Value.Contains(r.Field<Guid>("MD_PROP_UID_SECONDARY"))
					where r.Field<Guid?>("MD_ENT_TYPE_UID") == EntityTypes.Instance.ResourceEntity.Uid || r.Field<Guid?>("MD_ENT_TYPE_UID") == EntityTypes.Instance.TaskEntity.Uid
					select new
					{
						propUid = r.Field<Guid>("MD_PROP_UID"),
						isLocal = true
					});
			}
			return enumerable.ToDictionary(f => f.propUid, f => f.isLocal);
		});
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => primaryPropUidsList.Value.Keys.Select((Guid id) => (!primaryPropUidsList.Value[id]) ? CustomField.FormatId(id) : LocalCustomField.FormatId(isDraft, assignmentCustomFieldProvider._projectId, id)).ToList());
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(primaryPropUidsList.Value.Keys.ToSet(), assignmentCustomFieldProvider._projectId, isDraft));
		_allValidFieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(null, assignmentCustomFieldProvider._projectId, isDraft));
	}
}
