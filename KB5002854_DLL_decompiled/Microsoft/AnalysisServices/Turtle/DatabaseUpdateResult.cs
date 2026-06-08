namespace Microsoft.AnalysisServices.Turtle;

public class DatabaseUpdateResult
{
	public string DbRequest;

	public string ModelRequest;

	public XmlaResultCollection DbResults;

	public XmlaResultCollection ModelResults;

	public ImpactDataSet ImpactDataSet;

	public TurtleTransactionImpact Impact;

	public Database Database { get; private set; }

	public bool ContainsErrors
	{
		get
		{
			if (DbResults == null || !DbResults.ContainsErrors)
			{
				if (ModelResults != null)
				{
					return ModelResults.ContainsErrors;
				}
				return false;
			}
			return true;
		}
	}

	internal DatabaseUpdateResult(Database db)
	{
		Database = db;
	}
}
