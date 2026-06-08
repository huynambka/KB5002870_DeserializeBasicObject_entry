using System;
using System.Data;

namespace Microsoft.AnalysisServices.Turtle;

public class ModelDataSet
{
	public DataSet DataSet;

	public DiscoverUtil.Options Options;

	public DateTime LastCubeSchemaUpdate;

	public DateTime LastCubeDataUpdate;
}
