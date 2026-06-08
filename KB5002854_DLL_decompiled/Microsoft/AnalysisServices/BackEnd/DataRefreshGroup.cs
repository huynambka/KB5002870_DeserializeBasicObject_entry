using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DataRefreshGroup
{
	private List<DataModelingTable> tables = new List<DataModelingTable>();

	private string groupID;

	private ProcessType? processType;

	public IOfficeDataSource DataSource { get; private set; }

	public ReadOnlyCollection<DataModelingTable> Tables => new ReadOnlyCollection<DataModelingTable>(tables);

	public ProcessType? ProcessType => processType;

	public bool ProcessingTypeDefined => processType.HasValue;

	public DataRefreshGroup()
	{
		groupID = Guid.NewGuid().ToString();
		processType = null;
	}

	public DataRefreshGroup(IOfficeDataSource dataSource)
	{
		DataSource = dataSource;
	}

	public DataRefreshGroup(ProcessType? processType)
	{
		groupID = Guid.NewGuid().ToString();
		this.processType = processType;
	}

	public void AddModelingTable(DataModelingTable table)
	{
		tables.Add(table);
	}

	internal bool Contains(DataModelingTable table)
	{
		return tables.Contains(table);
	}
}
