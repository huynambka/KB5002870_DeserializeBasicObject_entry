using System;
using System.Collections.Generic;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CustomFieldValueRow : ICustomFieldData
{
	private SchedulingDataAccess _data;

	private ICustomFieldContainerRow _cfContainer;

	public bool HasCustomFields => false;

	public CustomFieldValueRow(SchedulingDataAccess data, ICustomFieldContainerRow cfCntr)
	{
		_data = data;
		_cfContainer = cfCntr;
	}

	public object GetCustomFieldValue(Guid propertyID)
	{
		return _data.GetCustomFieldValue(_cfContainer.Guid, propertyID);
	}

	public void SetCustomFieldValue(Guid propertyID, object value, bool multivalued)
	{
		_data.SetCustomFieldValue(_cfContainer.Guid, propertyID, value, multivalued);
	}

	public void CopyCustomFieldValuesTo(Dictionary<Guid, object> table)
	{
		_data.GetAssignmentCustomFieldValues(_cfContainer.ProjectGuid, _cfContainer.Guid, table);
	}

	public void CopyCustomFieldNamesTo(Dictionary<Guid, string> table)
	{
	}

	public string GetCustomFieldName(Guid propertyID)
	{
		return _data.GetCustomFieldName(propertyID);
	}

	public void SetCustomFieldName(Guid propertyID, string propertyName)
	{
		_data.SetCustomFieldName(propertyID, propertyName);
	}
}
