using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F38 RID: 12088
	internal class BinaryWebPartSerialization
	{
		// Token: 0x0601D4F1 RID: 120049 RVA: 0x00A0C28F File Offset: 0x00A0A48F
		protected BinaryWebPartSerialization(SPWebPartManager webPartManager)
		{
			this.m_webPartManager = webPartManager;
		}

		// Token: 0x1700974B RID: 38731
		// (get) Token: 0x0601D4F2 RID: 120050 RVA: 0x00A0C29E File Offset: 0x00A0A49E
		protected SPWebPartManager WebPartManager
		{
			get
			{
				return this.m_webPartManager;
			}
		}

		// Token: 0x0601D4F3 RID: 120051 RVA: 0x00A0C2A6 File Offset: 0x00A0A4A6
		protected static object[] ByteArrayToObjectArray(SPSerializationBinderBase binder, byte[] data)
		{
			return (object[])Utility.DeserializeByteArrayToObject(binder, data);
		}

		// Token: 0x0601D4F4 RID: 120052 RVA: 0x00A0C2B4 File Offset: 0x00A0A4B4
		internal static object TokenizeString(string candidate)
		{
			int num = (int)WebPartNameTable.LookupPredefinedStringConstant(candidate);
			if (num != 65535)
			{
				return num;
			}
			return candidate;
		}

		// Token: 0x0601D4F5 RID: 120053 RVA: 0x00A0C2D8 File Offset: 0x00A0A4D8
		protected static string ResolveTokenizedString(BinaryWebPartDeserializer serializedPart)
		{
			object nextObject = serializedPart.GetNextObject();
			if (nextObject is int)
			{
				return BinaryWebPartSerialization.s_nameTable.LookupPredefinedString(Convert.ToUInt16(nextObject, CultureInfo.InvariantCulture));
			}
			if (2 == serializedPart.SerializationMinorVersion && nextObject is IndexedString)
			{
				return ((IndexedString)nextObject).Value;
			}
			return (string)nextObject;
		}

		// Token: 0x0601D4F6 RID: 120054 RVA: 0x00A0C330 File Offset: 0x00A0A530
		private static bool IsSupportPTCIPersonalizableEntryValueType(object value)
		{
			bool flag = false;
			if (value != null)
			{
				if (value is string)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601D4F7 RID: 120055 RVA: 0x00A0C354 File Offset: 0x00A0A554
		internal static bool IsSupportPTCIPersonalizableEntry(string entryKey, PersonalizationEntry entry, bool throwIfNotSupported)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(entryKey) && entry != null && BinaryWebPartSerialization.IsSupportPTCIPersonalizableEntryValueType(entry.Value))
			{
				flag = true;
			}
			if (!flag && throwIfNotSupported)
			{
				string text = ((!string.IsNullOrEmpty(entryKey)) ? entryKey : string.Empty);
				string text2 = ((entry != null && entry.Value != null) ? entry.Value.GetType().FullName : string.Empty);
				throw new WebPartPageUserException(WebPartPageResource.GetStringTemp("UserCodeWebPart_UnsupportedIPersonlizablePropertyType", text, text2));
			}
			return flag;
		}

		// Token: 0x04018908 RID: 100616
		internal const int SERIALIZATION_MAJOR_VERSION = 2;

		// Token: 0x04018909 RID: 100617
		internal const int SERIALIZATION_MINOR_VERSION = 3;

		// Token: 0x0401890A RID: 100618
		private SPWebPartManager m_webPartManager;

		// Token: 0x0401890B RID: 100619
		private static WebPartNameTable s_nameTable = WebPartNameTable.GlobalNameTable();
	}
}
