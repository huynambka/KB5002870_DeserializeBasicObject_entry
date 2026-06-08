using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Http;

internal class EmptyReadOnlyDictionary<TKey, TValue>
{
	private static readonly ReadOnlyDictionary<TKey, TValue> _value = new ReadOnlyDictionary<TKey, TValue>(new Dictionary<TKey, TValue>());

	public static IDictionary<TKey, TValue> Value => _value;
}
