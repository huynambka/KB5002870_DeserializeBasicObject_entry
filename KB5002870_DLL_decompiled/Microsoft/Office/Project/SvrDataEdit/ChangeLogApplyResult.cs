namespace Microsoft.Office.Project.SvrDataEdit;

internal struct ChangeLogApplyResult
{
	private int result;

	private int successCount;

	public int Result
	{
		get
		{
			return result;
		}
		set
		{
			result = value;
		}
	}

	public int SuccessCount
	{
		get
		{
			return successCount;
		}
		set
		{
			successCount = value;
		}
	}

	public ChangeLogApplyResult(int result, int successCount)
	{
		this.result = result;
		this.successCount = successCount;
	}
}
