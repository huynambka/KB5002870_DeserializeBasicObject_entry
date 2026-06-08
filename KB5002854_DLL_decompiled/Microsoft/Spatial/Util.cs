using System;
using System.Security;

namespace Microsoft.Spatial;

internal class Util
{
	private sealed class ValidatedNotNullAttribute : Attribute
	{
	}

	private static readonly Type OutOfMemoryType = typeof(OutOfMemoryException);

	private static readonly Type NullReferenceType = typeof(NullReferenceException);

	private static readonly Type SecurityType = typeof(SecurityException);

	internal static void CheckArgumentNull([ValidatedNotNull] object arg, string errorMessage)
	{
		if (arg == null)
		{
			throw new ArgumentNullException(errorMessage);
		}
	}

	internal static bool IsCatchableExceptionType(Exception e)
	{
		Type type = ((object)e).GetType();
		if ((object)type != OutOfMemoryType && (object)type != NullReferenceType)
		{
			return !PlatformHelper.IsAssignableFrom(SecurityType, type);
		}
		return false;
	}
}
