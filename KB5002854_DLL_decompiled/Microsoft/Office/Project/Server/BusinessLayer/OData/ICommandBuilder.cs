using System.Data.Services.Providers;
using Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface ICommandBuilder
{
	ResourceType EntityType { get; set; }

	EntityStorageInfo EntityStorageInfoObject { get; }

	bool IsCountRequest { get; set; }

	SqlConditionPart CurrentFilterPart { get; }

	void SetMaxRowsToBeReturned(int maxRowsCount);

	void SetRowsCountToBeSkipped(int skipRowsCount);

	void AddNewFilterPart();

	void AddSortByProperty(string propertyName, SqlColumnReferenceBase columnRef, bool sortAscending);

	void AddSelectProperty(string propertyName);

	SqlColumnReferenceBase ResolveColumnReference(string propertyName);

	void ProcessNavigationalProperty(ResourceProperty property);

	OdataSqlCommand GetBuiltSqlCommand();

	void AddParameterToCurrentFilterPart(object parameterValue);

	void AddSqmInformation();
}
