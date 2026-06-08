using System;

namespace Microsoft.Data.ConnectionUI;

public interface IDataConnectionProperties
{
	bool IsExtensible { get; }

	object this[string propertyName] { get; set; }

	bool IsComplete { get; }

	event EventHandler PropertyChanged;

	void Reset();

	void Parse(string s);

	void Add(string propertyName);

	bool Contains(string propertyName);

	void Remove(string propertyName);

	void Reset(string propertyName);

	void Test();

	string ToFullString();

	string ToDisplayString();
}
