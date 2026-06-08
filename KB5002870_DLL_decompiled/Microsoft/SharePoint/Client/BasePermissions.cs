using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.BasePermissions", ValueObject = true, ServerTypeId = "{db780e5a-6bc6-41ad-8e64-9dfa761afb6d}")]
public class BasePermissions : ClientValueObject
{
	private uint m_high;

	private uint m_low;

	[Remote]
	internal uint High
	{
		get
		{
			return m_high;
		}
		set
		{
			m_high = value;
		}
	}

	[Remote]
	internal uint Low
	{
		get
		{
			return m_low;
		}
		set
		{
			m_low = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{db780e5a-6bc6-41ad-8e64-9dfa761afb6d}";

	public void Set(PermissionKind perm)
	{
		switch (perm)
		{
		case PermissionKind.FullMask:
			m_low = 65535u;
			m_high = 32767u;
			return;
		case PermissionKind.EmptyMask:
			m_low = 0u;
			m_high = 0u;
			return;
		}
		int num = (int)perm;
		num--;
		uint num2 = 1u;
		if (num >= 0 && num < 32)
		{
			num2 <<= num;
			m_low |= num2;
		}
		else if (num >= 32 && num < 64)
		{
			num2 <<= num - 32;
			m_high |= num2;
		}
	}

	public void Clear(PermissionKind perm)
	{
		int num = (int)perm;
		num--;
		uint num2 = 1u;
		if (num >= 0 && num < 32)
		{
			num2 <<= num;
			num2 = ~num2;
			m_low &= num2;
		}
		else if (num >= 32 && num < 64)
		{
			num2 <<= num - 32;
			num2 = ~num2;
			m_high &= num2;
		}
	}

	public void ClearAll()
	{
		m_high = 0u;
		m_low = 0u;
	}

	public bool Has(PermissionKind perm)
	{
		switch (perm)
		{
		case PermissionKind.EmptyMask:
			return true;
		case PermissionKind.FullMask:
			if ((m_high & 0x7FFF) == 32767)
			{
				return m_low == 65535;
			}
			return false;
		default:
		{
			int num = (int)perm;
			num--;
			uint num2 = 1u;
			if (num >= 0 && num < 32)
			{
				num2 <<= num;
				return 0 != (m_low & num2);
			}
			if (num >= 32 && num < 64)
			{
				num2 <<= num - 32;
				return 0 != (m_high & num2);
			}
			return false;
		}
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is BasePermissions basePermissions))
		{
			return false;
		}
		if (basePermissions.m_high == m_high)
		{
			return basePermissions.m_low == m_low;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_high.GetHashCode() + m_low.GetHashCode();
	}

	public bool HasPermissions(uint high, uint low)
	{
		if ((m_high & high) == high)
		{
			return (m_low & low) == low;
		}
		return false;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "High");
		DataConvert.WriteValueToXmlElement(writer, (object)High, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Low");
		DataConvert.WriteValueToXmlElement(writer, (object)Low, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "High":
			flag = true;
			reader.ReadName();
			m_high = reader.ReadUInt32();
			break;
		case "Low":
			flag = true;
			reader.ReadName();
			m_low = reader.ReadUInt32();
			break;
		}
		return flag;
	}
}
