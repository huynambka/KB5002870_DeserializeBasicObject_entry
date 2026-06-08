using System;
using System.Collections;

namespace Microsoft.Office.Web.Common;

public interface IWireSerializer
{
	string Serialization { get; }

	string SerializeObject(object obj);

	void AddValue(string key, sbyte value);

	void AddValue(string key, byte value);

	void AddValue(string key, short value);

	void AddValue(string key, ushort value);

	void AddValue(string key, int value);

	void AddValue(string key, uint value);

	void AddValue(string key, long value);

	void AddValue(string key, ulong value);

	void AddValue(string key, float value);

	void AddValue(string key, double value);

	void AddValue(string key, bool value);

	void AddValue(string key, Enum value);

	void AddValue(string key, string value);

	void AddValue(string key, IWireSerializable objectToSerialize);

	void AddInheritedObject(string key, IWireSerializable objectToSerialize);

	void AddObjectThroughCallback(string key, WireSerializer.SerializationCallback handler);

	void AddValue(string key, IEnumerable list);

	void AddInheritedObjects(string key, IList list);

	void AddListThroughCallback(string key, WireSerializer.SerializationCallback handler);

	void AddValue(string key, IDictionary dictionary);

	void AddInheritedObjects(string key, IDictionary dictionary);
}
