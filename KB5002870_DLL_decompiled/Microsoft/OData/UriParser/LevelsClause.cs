namespace Microsoft.OData.UriParser;

public sealed class LevelsClause
{
	private bool isMaxLevel;

	private long level;

	public bool IsMaxLevel => isMaxLevel;

	public long Level => level;

	public LevelsClause(bool isMaxLevel, long level)
	{
		this.isMaxLevel = isMaxLevel;
		this.level = level;
	}
}
