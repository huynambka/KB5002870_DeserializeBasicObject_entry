using System;

namespace Microsoft.BusinessData.Infrastructure;

public sealed class HashCode : MarshalByRefObject
{
	private byte[] values;

	private int? hashValue;

	private string stringForm;

	public int Size => values.Length;

	public HashCode(byte[] hashCode)
	{
		if (hashCode == null || hashCode.Length == 0)
		{
			throw new ArgumentNullException("hashCode");
		}
		values = hashCode;
	}

	public HashCode(string base64EncodedHashCode)
	{
		if (string.IsNullOrEmpty(base64EncodedHashCode))
		{
			throw new ArgumentNullException("base64EncodedHashCode");
		}
		values = Convert.FromBase64String(base64EncodedHashCode);
	}

	public override bool Equals(object obj)
	{
		HashCode hashCode = obj as HashCode;
		if (hashCode != null)
		{
			if (hashCode.GetHashCode() != GetHashCode())
			{
				return false;
			}
			if (hashCode.Size == Size)
			{
				for (int i = 0; i < Size; i++)
				{
					if (values[i] != hashCode.values[i])
					{
						return false;
					}
				}
				return true;
			}
		}
		return false;
	}

	public override int GetHashCode()
	{
		if (!hashValue.HasValue)
		{
			int num = 0;
			for (int i = 0; i < values.Length; i++)
			{
				num ^= num << 8 * i % 4;
			}
			hashValue = num;
		}
		return hashValue.Value;
	}

	public override string ToString()
	{
		if (stringForm == null)
		{
			stringForm = Convert.ToBase64String(values);
		}
		return stringForm;
	}

	public static bool operator ==(HashCode left, HashCode right)
	{
		return object.Equals(left, right);
	}

	public static bool operator !=(HashCode left, HashCode right)
	{
		return !object.Equals(left, right);
	}
}
