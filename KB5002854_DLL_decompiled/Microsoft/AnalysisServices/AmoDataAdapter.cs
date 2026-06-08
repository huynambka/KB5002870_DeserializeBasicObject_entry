using System.Data;
using System.Data.Common;

namespace Microsoft.AnalysisServices;

public class AmoDataAdapter : DataAdapter
{
	private AmoDataReader reader;

	public AmoDataAdapter(AmoDataReader reader)
	{
		this.reader = reader;
	}

	public override int Fill(DataSet dataSet)
	{
		int result = base.Fill(dataSet, "Table", reader, 0, int.MaxValue);
		AdjustTableNames(dataSet);
		return result;
	}

	private void AdjustTableNames(DataSet dataSet)
	{
		if (reader.XmlaDataReader.RowsetNames.Count != dataSet.Tables.Count)
		{
			return;
		}
		for (int i = 0; i < dataSet.Tables.Count; i++)
		{
			if (!string.IsNullOrEmpty(reader.XmlaDataReader.RowsetNames[i]))
			{
				dataSet.Tables[i].TableName = reader.XmlaDataReader.RowsetNames[i];
			}
		}
	}
}
