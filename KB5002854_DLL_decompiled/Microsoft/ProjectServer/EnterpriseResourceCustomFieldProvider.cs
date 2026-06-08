using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

internal class EnterpriseResourceCustomFieldProvider : ICustomFieldProvider
{
	private Guid _resId;

	private ResourceDataSet _resourceData;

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
				return new EnterpriseResourceCustomFieldValue(_resId, _resourceData, byGuid.FieldRow);
			}
			return null;
		}
	}

	internal EnterpriseResourceCustomFieldProvider(Guid resId, ResourceDataSet resourceData)
	{
		_resId = resId;
		_resourceData = resourceData;
		Lazy<ISet<Guid>> validFields = new Lazy<ISet<Guid>>(() => (from fld in CustomFieldCollection.Instance
			where fld.EntityType.Uid == EntityTypes.Instance.ResourceEntity.Uid
			select fld.Id).ToSet());
		Lazy<HashSet<Guid>> fieldList = new Lazy<HashSet<Guid>>(() => _resourceData.FindResourceCustomFieldsRowsByRES_UID(_resId).ToSet((ResourceDataSet.ResourceCustomFieldsRow r) => r.MD_PROP_UID).Intersect(validFields.Value)
			.ToSet());
		_fieldNames = new Lazy<IReadOnlyList<string>>(() => fieldList.Value.Select((Guid id) => CustomField.FormatId(id)).ToList());
		_fieldCollection = new Lazy<CustomFieldCollection>(() => CustomFieldCollection.CreateFilteredCollection(fieldList.Value));
	}
}
