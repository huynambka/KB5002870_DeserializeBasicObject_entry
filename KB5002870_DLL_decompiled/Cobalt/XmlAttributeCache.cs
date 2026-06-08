using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class XmlAttributeCache
{
	[Serializable]
	public class AttributeNotExistException : Exception
	{
		public AttributeNotExistException(string message)
			: base(message)
		{
		}
	}

	[Serializable]
	public class AttributeWrongTypeException : Exception
	{
		public AttributeWrongTypeException(string message)
			: base(message)
		{
		}
	}

	private Dictionary<string, string> _attributes = new Dictionary<string, string>();

	public int Count => _attributes.Count;

	public XmlAttributeCache(XmlReader xmlReader = null, bool ignoreNullValues = true)
	{
		ReadAttributes(xmlReader, ignoreNullValues);
	}

	public void ReadAttributes(XmlReader xmlReader, bool ignoreNullValues = true)
	{
		if (xmlReader == null || !xmlReader.HasAttributes)
		{
			return;
		}
		while (xmlReader.MoveToNextAttribute())
		{
			if (!string.IsNullOrEmpty(xmlReader.Value) || !ignoreNullValues)
			{
				_attributes[xmlReader.Name] = xmlReader.Value;
			}
		}
		xmlReader.MoveToElement();
	}

	public void WriteAttributes(XmlWriter xmlWriter)
	{
		foreach (KeyValuePair<string, string> attribute in _attributes)
		{
			xmlWriter.WriteAttributeString(attribute.Key, attribute.Value);
		}
	}

	public bool HasAttribute(string attributeName)
	{
		return _attributes.ContainsKey(attributeName);
	}

	public string AttributeAsString(string attributeName, string otherwise = null, bool nullIfNotFound = false)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			return _attributes[attributeName];
		}
		if (nullIfNotFound)
		{
			return null;
		}
		if (otherwise != null)
		{
			return otherwise;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsString(string attributeName, out string value)
	{
		return _attributes.TryGetValue(attributeName, out value);
	}

	public int AttributeAsInt(string attributeName, int? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return int.Parse(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsInt(string attributeName, bool throwIfInvalid, out int value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = 0;
			return false;
		}
		try
		{
			value = int.Parse(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = 0;
			return false;
		}
		return true;
	}

	public uint AttributeAsUint(string attributeName, uint? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return uint.Parse(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsUInt(string attributeName, bool throwIfInvalid, out uint value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = 0u;
			return false;
		}
		try
		{
			value = uint.Parse(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = 0u;
			return false;
		}
		return true;
	}

	public ulong AttributeAsUInt64(string attributeName, ulong? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return ulong.Parse(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool AttributeAsBool(string attributeName, bool? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return bool.Parse(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsBool(string attributeName, bool throwIfInvalid, out bool value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = false;
			return false;
		}
		try
		{
			value = bool.Parse(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = false;
			return false;
		}
		return true;
	}

	public LockId AttributeAsLockId(string attributeName, LockId? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			return new LockId(_attributes[attributeName]);
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public ArrayGuid AttributeAsGuid(string attributeName, ArrayGuid? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return new ArrayGuid(_attributes[attributeName]);
			}
			catch (Exception)
			{
				return ArrayGuid.Empty;
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsGuid(string attributeName, bool throwIfInvalid, out ArrayGuid value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = ArrayGuid.Empty;
			return false;
		}
		try
		{
			value = new ArrayGuid(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = ArrayGuid.Empty;
			return false;
		}
		return true;
	}

	public ExtendedGuid AttributeAsExtendedGuid(string attributeName, ExtendedGuid? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return new ExtendedGuid(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsExtendedGuid(string attributeName, bool throwIfInvalid, out ExtendedGuid value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = ExtendedGuid.Nil;
			return false;
		}
		try
		{
			value = new ExtendedGuid(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = ExtendedGuid.Nil;
			return false;
		}
		return true;
	}

	public Atom AttributeAsAtom(string attributeName, Atom otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				return Atom.CreateFromBase64(_attributes[attributeName]);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise != null)
		{
			return otherwise;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsAtom(string attributeName, bool throwIfInvalid, out Atom value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = null;
			return false;
		}
		try
		{
			value = Atom.CreateFromBase64(_attributes[attributeName]);
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = null;
			return false;
		}
		return true;
	}

	public DateTime AttributeAsDateTime(string attributeName, bool expectedFileTimeUtc, DateTime? otherwise = null)
	{
		if (_attributes.ContainsKey(attributeName))
		{
			try
			{
				if (expectedFileTimeUtc)
				{
					return DateTime.FromFileTimeUtc(long.Parse(_attributes[attributeName]));
				}
				return new DateTime(long.Parse(_attributes[attributeName]), DateTimeKind.Utc);
			}
			catch (Exception)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
		}
		if (otherwise.HasValue)
		{
			return otherwise.Value;
		}
		throw new AttributeNotExistException(attributeName);
	}

	public bool TryGetAttributeAsDateTime(string attributeName, bool expectedFileTimeUtc, bool throwIfInvalid, out DateTime value)
	{
		if (!_attributes.TryGetValue(attributeName, out var _))
		{
			value = default(DateTime);
			return false;
		}
		try
		{
			if (expectedFileTimeUtc)
			{
				value = DateTime.FromFileTimeUtc(long.Parse(_attributes[attributeName]));
			}
			else
			{
				value = new DateTime(long.Parse(_attributes[attributeName]), DateTimeKind.Utc);
			}
		}
		catch (Exception)
		{
			if (throwIfInvalid)
			{
				throw new AttributeWrongTypeException(attributeName);
			}
			value = default(DateTime);
			return false;
		}
		return true;
	}

	public void SetAttribute(string attributeName, string value)
	{
		_attributes[attributeName] = value ?? string.Empty;
	}

	public void SetAttribute(string attributeName, int value)
	{
		_attributes[attributeName] = value.ToString(CultureInfo.InvariantCulture);
	}

	public void SetAttribute(string attributeName, uint value)
	{
		_attributes[attributeName] = value.ToString(CultureInfo.InvariantCulture);
	}

	public void SetAttribute(string attributeName, ulong value)
	{
		_attributes[attributeName] = value.ToString(CultureInfo.InvariantCulture);
	}

	public void SetAttribute(string attributeName, bool value)
	{
		_attributes[attributeName] = value.ToString(CultureInfo.InvariantCulture);
	}

	public void SetAttribute(string attributeName, Guid value)
	{
		_attributes[attributeName] = value.ToString();
	}

	public void SetAttribute(string attributeName, LockId value)
	{
		_attributes[attributeName] = value.ToString();
	}

	public void SetAttribute(string attributeName, ArrayGuid value)
	{
		_attributes[attributeName] = value.ToString();
	}

	public void SetAttribute(string attributeName, Atom value)
	{
		_attributes[attributeName] = ((value != null) ? value.ToBase64() : "");
	}

	public void SetAttribute(string attributeName, ExtendedGuid value)
	{
		_attributes[attributeName] = value.ToString();
	}

	public void SetAttribute(string attributeName, bool expectedFileTimeUtc, DateTime value)
	{
		if (expectedFileTimeUtc)
		{
			_attributes[attributeName] = value.ToFileTimeUtc().ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			_attributes[attributeName] = value.Ticks.ToString(CultureInfo.InvariantCulture);
		}
	}
}
