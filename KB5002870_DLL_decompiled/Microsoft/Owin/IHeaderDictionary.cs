using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Owin;

public interface IHeaderDictionary : IReadableStringCollection, IDictionary<string, string[]>, ICollection<KeyValuePair<string, string[]>>, IEnumerable<KeyValuePair<string, string[]>>, IEnumerable
{
	new string this[string key] { get; set; }

	IList<string> GetCommaSeparatedValues(string key);

	void Append(string key, string value);

	void AppendValues(string key, params string[] values);

	void AppendCommaSeparatedValues(string key, params string[] values);

	void Set(string key, string value);

	void SetValues(string key, params string[] values);

	void SetCommaSeparatedValues(string key, params string[] values);
}
