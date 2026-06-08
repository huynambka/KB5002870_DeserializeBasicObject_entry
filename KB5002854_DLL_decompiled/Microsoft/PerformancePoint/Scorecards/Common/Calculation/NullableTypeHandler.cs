using System;
using Microsoft.PerformancePoint.Common.Calculation;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

internal class NullableTypeHandler : TypeHandler
{
	public NullableTypeHandler(IParserEnvironment parserEnvironment)
		: base(parserEnvironment)
	{
	}

	public bool IsNull()
	{
		bool result = false;
		if (((TypeHandler)this).CurrentTypeCode == TypeCode.Object && ((TypeHandler)this).ToObject() == null)
		{
			result = true;
		}
		return result;
	}
}
