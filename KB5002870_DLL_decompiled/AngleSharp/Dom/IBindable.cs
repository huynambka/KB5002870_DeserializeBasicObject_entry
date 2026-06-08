using System;

namespace AngleSharp.Dom;

public interface IBindable
{
	event Action<string> Changed;

	void Update(string value);
}
