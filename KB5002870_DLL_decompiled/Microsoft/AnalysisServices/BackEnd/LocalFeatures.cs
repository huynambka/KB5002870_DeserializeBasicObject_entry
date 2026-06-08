namespace Microsoft.AnalysisServices.BackEnd;

internal class LocalFeatures
{
	private bool _isKeyKeyJoin;

	private double _mutualContainmentStrength;

	private double _fromColumnNameToTableNameSimilarity;

	private double _fromColumnNameToColumnNameSimilarity;

	private double _fromColumnNameToCombinedNameSimilarity;

	public bool IsKeyKeyJoin
	{
		get
		{
			return _isKeyKeyJoin;
		}
		set
		{
			_isKeyKeyJoin = value;
		}
	}

	public double MutualContainmentStrength
	{
		get
		{
			return _mutualContainmentStrength;
		}
		set
		{
			_mutualContainmentStrength = value;
		}
	}

	public double FromColumnNameToTableNameSimilarity
	{
		get
		{
			return _fromColumnNameToTableNameSimilarity;
		}
		set
		{
			_fromColumnNameToTableNameSimilarity = value;
		}
	}

	public double FromColumnNameToColumnNameSimilarity
	{
		get
		{
			return _fromColumnNameToColumnNameSimilarity;
		}
		set
		{
			_fromColumnNameToColumnNameSimilarity = value;
		}
	}

	public double FromColumnNameToCombinedNameSimilarity
	{
		get
		{
			return _fromColumnNameToCombinedNameSimilarity;
		}
		set
		{
			_fromColumnNameToCombinedNameSimilarity = value;
		}
	}
}
