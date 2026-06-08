using System.Data;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class BIDataResult
{
	private readonly string _mappingId;

	private readonly DataTable _dataTable;

	private readonly bool _dataValidated;

	public string MappingId => _mappingId;

	public DataTable DataTable => _dataTable;

	public bool DataValidated => _dataValidated;

	public BIDataResult(string mappingId, DataTable dataTable, bool dataValidated)
	{
		_dataValidated = dataValidated;
		_dataTable = dataTable;
		_mappingId = mappingId;
	}
}
