using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class DiagnosticDal : DiagnosticDalBase
{
	private static readonly DataStoreEnum _diagnosticStore = DataStoreEnum.DiagnosticStore;

	internal DiagnosticDal(DAL dal)
		: base(dal, _diagnosticStore)
	{
	}
}
