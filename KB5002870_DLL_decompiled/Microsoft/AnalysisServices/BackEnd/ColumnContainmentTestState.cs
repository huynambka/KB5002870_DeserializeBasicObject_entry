namespace Microsoft.AnalysisServices.BackEnd;

internal class ColumnContainmentTestState
{
	private bool _isValueDistributionEmpty;

	private string[] _samplesInName;

	private int[] _signatures;

	public bool IsValueDistributionEmpty
	{
		get
		{
			return _isValueDistributionEmpty;
		}
		set
		{
			_isValueDistributionEmpty = value;
		}
	}

	public string[] SamplesInName
	{
		get
		{
			return _samplesInName;
		}
		set
		{
			_samplesInName = value;
		}
	}

	public int[] Signatures
	{
		get
		{
			return _signatures;
		}
		set
		{
			_signatures = value;
		}
	}
}
