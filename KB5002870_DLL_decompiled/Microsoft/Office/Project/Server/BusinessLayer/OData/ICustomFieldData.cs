using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface ICustomFieldData
{
	string ParentEntityName { get; }

	Dictionary<string, CfInfo> CustomFields { get; }
}
