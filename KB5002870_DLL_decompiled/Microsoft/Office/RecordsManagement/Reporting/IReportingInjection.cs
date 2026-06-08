using System.Collections;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IReportingInjection
{
	byte[] InjectData(byte[] templateData, object[][,] data, Hashtable parameters);
}
