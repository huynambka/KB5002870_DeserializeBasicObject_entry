using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal static class MismatchedTypeJoinHelper
{
	public static void ResolveTypeMatchConflicts(Type resolvingKeyType, Type opposingKeyType, ref IEnumerable<KeyValuePair<object, object[]>> resolvingKeyTupleEnumerator)
	{
		if (!(resolvingKeyType == opposingKeyType))
		{
			if (opposingKeyType == typeof(double))
			{
				ResolveDoubleComparison(resolvingKeyType, ref resolvingKeyTupleEnumerator);
			}
			else if (resolvingKeyType != typeof(double))
			{
				throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinPropertyType);
			}
		}
	}

	private static void ResolveDoubleComparison(Type otherType, ref IEnumerable<KeyValuePair<object, object[]>> otherKeyTupleEnumerator)
	{
		if (otherType == typeof(int))
		{
			otherKeyTupleEnumerator = IntToDoubleKeyConverter(otherKeyTupleEnumerator);
			return;
		}
		throw new QueryException(AccessServerMessageId.QueryException_InvalidJoinPropertyType, otherType, typeof(double));
	}

	private static IEnumerable<KeyValuePair<object, object[]>> IntToDoubleKeyConverter(IEnumerable<KeyValuePair<object, object[]>> source)
	{
		foreach (KeyValuePair<object, object[]> kvp in source)
		{
			KeyValuePair<object, object[]> keyValuePair = kvp;
			if (keyValuePair.Key == DBNull.Value)
			{
				yield return kvp;
				continue;
			}
			KeyValuePair<object, object[]> keyValuePair2 = kvp;
			object key = (double)(int)keyValuePair2.Key;
			KeyValuePair<object, object[]> keyValuePair3 = kvp;
			yield return new KeyValuePair<object, object[]>(key, keyValuePair3.Value);
		}
	}
}
