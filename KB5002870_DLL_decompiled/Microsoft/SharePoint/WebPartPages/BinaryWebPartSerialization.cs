using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class BinaryWebPartSerialization
{
	internal const int SERIALIZATION_MAJOR_VERSION = 2;

	internal const int SERIALIZATION_MINOR_VERSION = 3;

	private SPWebPartManager m_webPartManager;

	private static WebPartNameTable s_nameTable = WebPartNameTable.GlobalNameTable();

	protected SPWebPartManager WebPartManager => m_webPartManager;

	protected BinaryWebPartSerialization(SPWebPartManager webPartManager)
	{
		m_webPartManager = webPartManager;
	}

	protected static object[] ByteArrayToObjectArray(SPSerializationBinderBase binder, byte[] data)
	{
		return (object[])Utility.DeserializeByteArrayToObject(binder, data);
	}

	internal static object TokenizeString(string candidate)
	{
		int num = WebPartNameTable.LookupPredefinedStringConstant(candidate);
		if (num != 65535)
		{
			return num;
		}
		return candidate;
	}

	protected static string ResolveTokenizedString(BinaryWebPartDeserializer serializedPart)
	{
		object nextObject = serializedPart.GetNextObject();
		if (nextObject is int)
		{
			return s_nameTable.LookupPredefinedString(Convert.ToUInt16(nextObject, CultureInfo.InvariantCulture));
		}
		if (2 == serializedPart.SerializationMinorVersion && nextObject is IndexedString)
		{
			return ((IndexedString)nextObject).Value;
		}
		return (string)nextObject;
	}

	private static bool IsSupportPTCIPersonalizableEntryValueType(object value)
	{
		bool result = false;
		if (value != null)
		{
			if (value is string)
			{
				result = true;
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	internal static bool IsSupportPTCIPersonalizableEntry(string entryKey, PersonalizationEntry entry, bool throwIfNotSupported)
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(entryKey) && entry != null && IsSupportPTCIPersonalizableEntryValueType(entry.Value))
		{
			flag = true;
		}
		if (!flag && throwIfNotSupported)
		{
			string value = ((!string.IsNullOrEmpty(entryKey)) ? entryKey : string.Empty);
			string value2 = ((entry != null && entry.Value != null) ? entry.Value.GetType().FullName : string.Empty);
			throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("UserCodeWebPart_UnsupportedIPersonlizablePropertyType", value, value2));
		}
		return flag;
	}
}
