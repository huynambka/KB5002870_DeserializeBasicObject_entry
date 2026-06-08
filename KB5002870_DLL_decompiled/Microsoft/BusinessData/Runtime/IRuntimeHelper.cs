using System.Collections;
using System.Collections.Generic;
using System.Data;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IRuntimeHelper
{
	Identity ExtractIdentity(IFieldValueDictionary fields);

	T GetFirstItem<T>(IEnumerable collection) where T : class, IMetadataObject;

	T[] FilterMetadataObjectsByProperty<T>(IEnumerable<T> collection, string propertyName) where T : class, IMetadataObject;

	T[] FilterMetadataObjectsByProperty<T>(IEnumerable<T> collection, string propertyName, object propertyValue) where T : class, IMetadataObject;

	bool VerifyEntityInstanceReference(EntityInstanceReference reference, string entityNamespace, string entityName);

	bool VerifyEntityInstanceReference(EntityInstanceReference reference, string entityNamespace, string entityName, string specificFinderName);

	bool VerifyEntityInstanceReference(EntityInstanceReference reference, string lobsystemInstanceName);

	IUserInputFilter GetUserInputFilterByName(IFilterCollection filters, string name);

	IOutputFilter GetOutputFilterByName(IFilterCollection filters, string name);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, bool createSerializedIdColumn);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int rowCount, bool createSerializedIdColumn);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int offsetFromStart, int rowCount);

	DataTable CreateDataTable(IEntityInstanceEnumerator dataSource, int offsetFromStart, int rowCount, bool createSerializedIdColumn);
}
