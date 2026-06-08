using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class StatusAssignmentCustomFieldProvider : ICustomFieldProvider
{
	private Guid _assnId;

	private Guid _projectId;

	private StatusingDataSet _statusingData;

	private Lazy<IReadOnlyList<string>> _fieldNames;

	private Lazy<CustomFieldCollection> _fieldCollection;

	public CustomFieldCollection FieldCollection => _fieldCollection.Value;

	public IReadOnlyList<string> FieldNames => _fieldNames.Value;

	public ICustomFieldValue this[Guid fieldId]
	{
		get
		{
			CustomField byGuid = CustomFieldCollection.Instance.GetByGuid(fieldId);
			if (byGuid != null)
			{
				return new StatusAssignmentCustomFieldValue(_assnId, _projectId, _statusingData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal StatusAssignmentCustomFieldProvider(Guid assnId, Guid projectId, StatusingDataSet statusingData)
	{
		_assnId = assnId;
		_projectId = projectId;
		_statusingData = statusingData;
		Func<HashSet<Guid>> valueFactory = () => (from r in _statusingData.AssnCustomFields.OfType<StatusingDataSet.AssnCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.ASSN_UID == _assnId && r.PROJ_UID == _projectId
			select r).ToSet((StatusingDataSet.AssnCustomFieldsRow r) => r.MD_PROP_UID);
		Lazy<HashSet<Guid>> secondaryPropUids = new Lazy<HashSet<Guid>>(valueFactory);
		Lazy<HashSet<Guid>> primaryPropUids = new Lazy<HashSet<Guid>>(() => (from fld in CustomFieldCollection.Instance
			where fld.EntityType.Uid == EntityTypes.Instance.TaskEntity.Uid || fld.EntityType.Uid == EntityTypes.Instance.ResourceEntity.Uid
			where secondaryPropUids.Value.Contains(fld.FieldRow.MD_PROP_UID_SECONDARY)
			select fld.ClientId).ToSet());
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => primaryPropUids.Value.Select((Guid id) => CustomField.FormatId(id)).ToList());
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(primaryPropUids.Value));
	}
}
