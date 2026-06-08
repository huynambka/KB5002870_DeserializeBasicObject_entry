using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin;

public class FormCollection : ReadableStringCollection, IFormCollection, IReadableStringCollection, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
	public FormCollection(IDictionary<string, string[]> store)
		: base(store)
	{
	}
}
