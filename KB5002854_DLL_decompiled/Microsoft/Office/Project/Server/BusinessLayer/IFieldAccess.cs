using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface IFieldAccess
{
	int CompareProperty(ProjectDataSet ds, object propertyValue);

	bool PropertyContains(ProjectDataSet ds, object propertyValue);

	object ReadProperty(ProjectDataSet ds);

	void UpdateProperty(ProjectDataSet ds, object propertyValue);
}
