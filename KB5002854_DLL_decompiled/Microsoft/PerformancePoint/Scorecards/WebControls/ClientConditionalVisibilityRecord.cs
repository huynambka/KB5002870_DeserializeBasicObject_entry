using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public sealed class ClientConditionalVisibilityRecord
{
	private List<ClientVisibilityConnectionRecord> _visibilityConnectionRecords;

	public List<ClientVisibilityConnectionRecord> VisibilityConnectionRecords
	{
		get
		{
			return _visibilityConnectionRecords;
		}
		set
		{
			_visibilityConnectionRecords = value;
		}
	}

	public ClientConditionalVisibilityRecord(List<ClientVisibilityConnectionRecord> visibilityConnectionRecords)
	{
		_visibilityConnectionRecords = visibilityConnectionRecords;
	}

	public ClientConditionalVisibilityRecord()
	{
	}
}
