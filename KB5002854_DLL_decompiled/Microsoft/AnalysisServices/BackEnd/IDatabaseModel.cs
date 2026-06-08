using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IDatabaseModel : IDisposable
{
	string ImportTable(DataModelingDataSource ds, IDataTable relationalDataTable, bool createOdataAnnotations);

	IEnumerable<XmlaWarning> ProcessTable(IDataTable relationalDataTable, string dataSourceID, OutOfLineBindingData oolData);

	void RollBackImport(string tableFriendlyName);
}
