using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface ICustomFieldDataFactory
{
	bool TryGetCustomFieldData(Guid entityTypeUid, out ICustomFieldData customFieldData);
}
