using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal struct FunctionParseInfo
{
	private readonly int minArgumentCount;

	private readonly int maxArgumentCount;

	private readonly PredefinedFunction type;

	public bool VariableArgumentCount => minArgumentCount != maxArgumentCount;

	public int MaximumArgumentCount => maxArgumentCount;

	public int MinimumArgumentCount => minArgumentCount;

	public PredefinedFunction Type => type;

	public FunctionParseInfo(PredefinedFunction type, int argumentCount)
		: this(type, argumentCount, argumentCount)
	{
	}

	public FunctionParseInfo(PredefinedFunction type, int minArgumentCount, int maxArgumentCount)
	{
		if (minArgumentCount < 0)
		{
			throw new ArgumentOutOfRangeException("minArgumentCount", minArgumentCount, "Minimum argument count must not be less than zero");
		}
		if (maxArgumentCount < minArgumentCount)
		{
			throw new ArgumentOutOfRangeException("maxArgumentCount", maxArgumentCount, "Maximum argument count must not be less than minimum argument count");
		}
		this.minArgumentCount = minArgumentCount;
		this.maxArgumentCount = maxArgumentCount;
		this.type = type;
	}
}
