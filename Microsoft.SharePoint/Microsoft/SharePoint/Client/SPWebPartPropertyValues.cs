using System;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x02002FFD RID: 12285
	internal class SPWebPartPropertyValues : SPPropertyValues
	{
		// Token: 0x0601DC0F RID: 121871 RVA: 0x00A47EE3 File Offset: 0x00A460E3
		internal SPWebPartPropertyValues(global::System.Web.UI.WebControls.WebParts.WebPart webpart)
		{
			this.m_part = webpart;
		}

		// Token: 0x17009905 RID: 39173
		// (get) Token: 0x0601DC10 RID: 121872 RVA: 0x00A47EF4 File Offset: 0x00A460F4
		internal override string[] FieldNames
		{
			get
			{
				Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = this.GetPropertyEntries();
				List<string> list = new List<string>();
				foreach (string text in propertyEntries.Keys)
				{
					list.Add(text);
				}
				return list.ToArray();
			}
		}

		// Token: 0x0601DC11 RID: 121873 RVA: 0x00A47F5C File Offset: 0x00A4615C
		internal override object GetFieldValue(string fieldName)
		{
			Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = this.GetPropertyEntries();
			SPPersonalizablePropertyEntry sppersonalizablePropertyEntry;
			if (!propertyEntries.TryGetValue(fieldName, out sppersonalizablePropertyEntry))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartClientOM_PropertyDoesNotExist", new object[] { fieldName }));
			}
			return sppersonalizablePropertyEntry.GetPropertyExportValue(this.m_part);
		}

		// Token: 0x0601DC12 RID: 121874 RVA: 0x00A47FA4 File Offset: 0x00A461A4
		internal override void SetFieldValue(string fieldName, object value)
		{
			Dictionary<string, SPPersonalizablePropertyEntry> propertyEntries = this.GetPropertyEntries();
			SPPersonalizablePropertyEntry sppersonalizablePropertyEntry;
			if (propertyEntries.TryGetValue(fieldName, out sppersonalizablePropertyEntry))
			{
				sppersonalizablePropertyEntry.SetPropertyImportValue(this.m_part, value);
				return;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("WebPartClientOM_PropertyDoesNotExist", new object[] { fieldName }));
		}

		// Token: 0x0601DC13 RID: 121875 RVA: 0x00A47FEC File Offset: 0x00A461EC
		private Dictionary<string, SPPersonalizablePropertyEntry> GetPropertyEntries()
		{
			if (this.m_personalProps == null)
			{
				BinaryWebPartSerializer binaryWebPartSerializer = BinaryWebPartSerializer.CreateBinaryWebPartSerializer(null, this.m_part);
				Dictionary<string, SPPersonalizablePropertyEntry> dictionary = new Dictionary<string, SPPersonalizablePropertyEntry>();
				Dictionary<string, SPPersonalizablePropertyEntry>[] personalizableProperties = binaryWebPartSerializer.GetPersonalizableProperties();
				if (personalizableProperties != null && personalizableProperties.Length > 0)
				{
					foreach (Dictionary<string, SPPersonalizablePropertyEntry> dictionary2 in personalizableProperties)
					{
						foreach (SPPersonalizablePropertyEntry sppersonalizablePropertyEntry in dictionary2.Values)
						{
							if (ODataUtility.IsODataPrimitive(sppersonalizablePropertyEntry.GetTypeForExport(this.m_part)))
							{
								dictionary.Add(sppersonalizablePropertyEntry.Name, sppersonalizablePropertyEntry);
							}
						}
					}
				}
				this.m_personalProps = dictionary;
			}
			return this.m_personalProps;
		}

		// Token: 0x04018ED7 RID: 102103
		private global::System.Web.UI.WebControls.WebParts.WebPart m_part;

		// Token: 0x04018ED8 RID: 102104
		private Dictionary<string, SPPersonalizablePropertyEntry> m_personalProps;
	}
}
