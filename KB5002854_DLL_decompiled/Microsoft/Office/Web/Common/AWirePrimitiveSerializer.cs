using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.Office.Web.Common;

public abstract class AWirePrimitiveSerializer : IWireSerializer
{
	public abstract string Serialization { get; }

	protected abstract void PreAddValue();

	protected abstract void PostAddValue();

	protected abstract void AddKeyValuePair(string key, string value, bool formatValueAsString = false);

	public abstract string SerializeObject(object obj);

	public void AddValue(string key, sbyte value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, byte value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, short value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, ushort value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, int value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, uint value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, long value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, ulong value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, float value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, double value)
	{
		InternalAddValue(key, value.ToString(CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, bool value)
	{
		InternalAddValue(key, value ? "true" : "false");
	}

	public void AddValue(string key, Enum value)
	{
		AddValue(key, Convert.ToInt64(value, CultureInfo.InvariantCulture));
	}

	public void AddValue(string key, string value)
	{
		InternalAddValue(key, value, formatValueAsString: true);
	}

	public virtual void AddValue(string key, IWireSerializable objectToSerialize)
	{
		throw new NotImplementedException();
	}

	public virtual void AddInheritedObject(string key, IWireSerializable objectToSerialize)
	{
		throw new NotImplementedException();
	}

	public virtual void AddObjectThroughCallback(string key, WireSerializer.SerializationCallback handler)
	{
		throw new NotImplementedException();
	}

	public virtual void AddValue(string key, IEnumerable list)
	{
		throw new NotImplementedException();
	}

	public virtual void AddInheritedObjects(string key, IList list)
	{
		throw new NotImplementedException();
	}

	public virtual void AddListThroughCallback(string key, WireSerializer.SerializationCallback handler)
	{
		throw new NotImplementedException();
	}

	public virtual void AddValue(string key, IDictionary dictionary)
	{
		throw new NotImplementedException();
	}

	public virtual void AddInheritedObjects(string key, IDictionary dictionary)
	{
		throw new NotImplementedException();
	}

	protected void InternalAddValue(string key, string value, bool formatValueAsString = false)
	{
		PreAddValue();
		AddKeyValuePair(key, value, formatValueAsString);
		PostAddValue();
	}
}
