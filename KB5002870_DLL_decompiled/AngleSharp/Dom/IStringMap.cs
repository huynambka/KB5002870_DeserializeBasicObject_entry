using System.Collections;
using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DOMStringMap")]
public interface IStringMap : IEnumerable<KeyValuePair<string, string>>, IEnumerable
{
	[DomAccessor(Accessors.Getter | Accessors.Setter)]
	string this[string name] { get; set; }

	[DomAccessor(Accessors.Deleter)]
	void Remove(string name);
}
