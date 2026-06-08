using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F81 RID: 3969
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPEntityResultTable
	{
		// Token: 0x17003160 RID: 12640
		// (get) Token: 0x0600A1B5 RID: 41397 RVA: 0x00417041 File Offset: 0x00415241
		// (set) Token: 0x0600A1B6 RID: 41398 RVA: 0x00417049 File Offset: 0x00415249
		[DataMember]
		internal bool IsLeafNode
		{
			get
			{
				return this.m_IsLeafNode;
			}
			set
			{
				this.m_IsLeafNode = value;
			}
		}

		// Token: 0x17003161 RID: 12641
		// (get) Token: 0x0600A1B7 RID: 41399 RVA: 0x00417052 File Offset: 0x00415252
		// (set) Token: 0x0600A1B8 RID: 41400 RVA: 0x0041705A File Offset: 0x0041525A
		[DataMember]
		internal int Count
		{
			get
			{
				return this.m_Count;
			}
			set
			{
				this.m_Count = value;
			}
		}

		// Token: 0x17003162 RID: 12642
		// (get) Token: 0x0600A1B9 RID: 41401 RVA: 0x00417063 File Offset: 0x00415263
		// (set) Token: 0x0600A1BA RID: 41402 RVA: 0x0041706B File Offset: 0x0041526B
		[DataMember]
		internal List<Dictionary<string, string>> ResultTable
		{
			get
			{
				return this.m_rowValues;
			}
			set
			{
				this.m_rowValues = value;
			}
		}

		// Token: 0x0600A1BB RID: 41403 RVA: 0x00417074 File Offset: 0x00415274
		internal SPEntityResultTable()
		{
			this.m_rowValues = new List<Dictionary<string, string>>();
		}

		// Token: 0x0600A1BC RID: 41404 RVA: 0x00417087 File Offset: 0x00415287
		internal void AddRow(PickerEntity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity", "entity must not be null");
			}
			if (string.IsNullOrEmpty(entity.Key))
			{
				throw new ArgumentException(null, "entity");
			}
			this.AddRowInternal(entity);
		}

		// Token: 0x0600A1BD RID: 41405 RVA: 0x004170BC File Offset: 0x004152BC
		internal void AddRows(IEnumerable<PickerEntity> entities)
		{
			if (entities == null)
			{
				throw new ArgumentNullException("entities");
			}
			foreach (PickerEntity pickerEntity in entities)
			{
				this.AddRowInternal(pickerEntity);
			}
		}

		// Token: 0x0600A1BE RID: 41406 RVA: 0x00417114 File Offset: 0x00415314
		private void AddRowInternal(PickerEntity entity)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Ek", SPEncode.HtmlEncode(entity.Key));
			dictionary.Add("DspT", SPEncode.HtmlEncode(entity.DisplayText));
			dictionary.Add("Dscrp", SPEncode.HtmlEncode(entity.Description));
			dictionary.Add("Rt", SPEncode.HtmlEncode(entity.EntityGroupName) + ": " + SPEncode.HtmlEncode(entity.ProviderDisplayName));
			Hashtable entityData = entity.EntityData;
			if (entityData != null && entityData.Count != 0)
			{
				DictionaryEntry[] array = new DictionaryEntry[entityData.Count];
				entityData.CopyTo(array, 0);
				for (int i = 0; i < array.Length; i++)
				{
					dictionary.Add(array[i].Key.ToString(), SPEncode.HtmlEncode(Convert.ToString(array[i].Value, CultureInfo.InvariantCulture)));
				}
			}
			this.m_rowValues.Add(dictionary);
			this.m_Count++;
		}

		// Token: 0x04005CF8 RID: 23800
		private List<Dictionary<string, string>> m_rowValues;

		// Token: 0x04005CF9 RID: 23801
		private int m_Count;

		// Token: 0x04005CFA RID: 23802
		private bool m_IsLeafNode;
	}
}
