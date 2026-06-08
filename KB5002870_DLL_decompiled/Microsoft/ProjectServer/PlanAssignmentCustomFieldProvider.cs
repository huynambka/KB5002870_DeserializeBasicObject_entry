using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class PlanAssignmentCustomFieldProvider : ICustomFieldProvider
{
	private Guid _assnId;

	private Guid _planId;

	private ResourcePlanDataSet _planData;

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
				return new PlanAssignmentCustomFieldValue(_assnId, _planId, _planData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal PlanAssignmentCustomFieldProvider(Guid assnId, Guid planId, ResourcePlanDataSet planData)
	{
		_assnId = assnId;
		_planId = planId;
		_planData = planData;
		Lazy<IDictionary<Guid, Guid>> validFields = new Lazy<IDictionary<Guid, Guid>>(() => CustomFieldCollection.Instance.Where((CustomField fld) => fld.EntityType.Uid == EntityTypes.Instance.TaskEntity.Uid || fld.EntityType.Uid == EntityTypes.Instance.ResourceEntity.Uid).ToDictionary((CustomField fld) => fld.FieldRow.MD_PROP_UID_SECONDARY, (CustomField fld) => fld.Id));
		Lazy<HashSet<Guid>> fieldList = new Lazy<HashSet<Guid>>(() => (from r in _planData.PlanAssignmentCustomFields.OfType<ResourcePlanDataSet.PlanAssignmentCustomFieldsRow>()
			where r.RowState != DataRowState.Deleted && r.ASSN_UID == _assnId && r.PROJ_UID == _planId && validFields.Value.ContainsKey(r.MD_PROP_UID)
			select validFields.Value[r.MD_PROP_UID]).ToSet());
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => fieldList.Value.Select((Guid id) => CustomField.FormatId(id)).ToList());
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(fieldList.Value));
	}
}
