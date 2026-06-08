using System;

namespace Microsoft.Web.Design;

internal sealed class Utils
{
	private Utils()
	{
	}

	internal static void ValidateIndex(string argumentName, int index, int minValid, int maxValid)
	{
		if (index < minValid || index >= maxValid)
		{
			ArgumentOutOfRangeException ex = new ArgumentOutOfRangeException(argumentName);
			throw ex;
		}
	}

	internal static T TreatAs<T>(T x)
	{
		return x;
	}
}
