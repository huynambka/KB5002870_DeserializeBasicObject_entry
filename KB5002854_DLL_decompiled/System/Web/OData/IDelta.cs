using System.Collections.Generic;

namespace System.Web.OData;

public interface IDelta
{
	IEnumerable<string> GetChangedPropertyNames();

	IEnumerable<string> GetUnchangedPropertyNames();

	bool TrySetPropertyValue(string name, object value);

	bool TryGetPropertyValue(string name, out object value);

	bool TryGetPropertyType(string name, out Type type);

	void Clear();
}
