using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ExistingCustomFields
{
	private CustomFieldDataSet existingCustomFields;

	internal static ExistingCustomFields GetInstance(CustomFields customFieldsProxy)
	{
		CustomFieldDataSet existingFields = customFieldsProxy.ReadCustomFields(string.Empty, autoCheckOut: false);
		return new ExistingCustomFields(existingFields);
	}

	protected ExistingCustomFields(CustomFieldDataSet existingFields)
	{
		existingCustomFields = existingFields;
	}

	public bool CustomFieldAlreadyExists(Guid mdPropUid)
	{
		return null != existingCustomFields.CustomFields.FindByMD_PROP_UID(mdPropUid);
	}
}
