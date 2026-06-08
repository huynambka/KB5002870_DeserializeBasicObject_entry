using System;

namespace Microsoft.Office.Server.Search.ClickPredict;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
public sealed class LargeFeatureAttribute : Attribute
{
	public int DictionaryCount { get; private set; }

	public LargeFeatureAttribute(int dictionaryCount)
	{
		DictionaryCount = dictionaryCount;
	}

	public LargeFeatureAttribute()
		: this(8)
	{
	}
}
