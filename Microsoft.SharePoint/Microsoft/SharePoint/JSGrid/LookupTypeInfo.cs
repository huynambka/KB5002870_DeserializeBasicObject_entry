using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C31 RID: 7217
	[DebuggerDisplay("Id = {Id}, {Lookup}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class LookupTypeInfo
	{
		// Token: 0x17005736 RID: 22326
		// (get) Token: 0x06011E07 RID: 73223 RVA: 0x006E5945 File Offset: 0x006E3B45
		// (set) Token: 0x06011E08 RID: 73224 RVA: 0x006E594D File Offset: 0x006E3B4D
		public string Id { get; private set; }

		// Token: 0x17005737 RID: 22327
		// (get) Token: 0x06011E09 RID: 73225 RVA: 0x006E5956 File Offset: 0x006E3B56
		// (set) Token: 0x06011E0A RID: 73226 RVA: 0x006E595E File Offset: 0x006E3B5E
		public IEnumerable<LookupTypeItem> Lookup { get; private set; }

		// Token: 0x17005738 RID: 22328
		// (get) Token: 0x06011E0B RID: 73227 RVA: 0x006E5967 File Offset: 0x006E3B67
		// (set) Token: 0x06011E0C RID: 73228 RVA: 0x006E596F File Offset: 0x006E3B6F
		public bool ShowImage { get; set; }

		// Token: 0x17005739 RID: 22329
		// (get) Token: 0x06011E0D RID: 73229 RVA: 0x006E5978 File Offset: 0x006E3B78
		// (set) Token: 0x06011E0E RID: 73230 RVA: 0x006E5980 File Offset: 0x006E3B80
		public bool ShowText { get; set; }

		// Token: 0x1700573A RID: 22330
		// (get) Token: 0x06011E0F RID: 73231 RVA: 0x006E5989 File Offset: 0x006E3B89
		// (set) Token: 0x06011E10 RID: 73232 RVA: 0x006E5991 File Offset: 0x006E3B91
		public bool LimitToList { get; set; }

		// Token: 0x06011E11 RID: 73233 RVA: 0x006E59AC File Offset: 0x006E3BAC
		public LookupTypeInfo(string id, IEnumerable<LookupTypeItem> items)
		{
			this.Id = id;
			this.Lookup = items;
			this.ShowText = true;
			this.LimitToList = true;
			this.dataToStringMap = items.Distinct<LookupTypeItem>(EqualityComparer<LookupTypeItem>.Default).ToDictionary<LookupTypeItem, object, string>((LookupTypeItem item) => item.Value, (LookupTypeItem item) => item.LocalString);
		}

		// Token: 0x06011E12 RID: 73234 RVA: 0x006E5A2C File Offset: 0x006E3C2C
		internal int ValueComparer(object x, object y, bool strict)
		{
			string text = null;
			string text2 = null;
			if (x != null)
			{
				this.dataToStringMap.TryGetValue(x, out text);
			}
			if (y != null)
			{
				this.dataToStringMap.TryGetValue(y, out text2);
			}
			return GridSerializer.DefaultCompare(text, text2, strict);
		}

		// Token: 0x06011E13 RID: 73235 RVA: 0x006E5A6C File Offset: 0x006E3C6C
		internal string ValueLocalizer(DataRow row, object value)
		{
			if (value != null)
			{
				string text;
				this.dataToStringMap.TryGetValue(value, out text);
				return text;
			}
			return null;
		}

		// Token: 0x0400BB1A RID: 47898
		private IDictionary<object, string> dataToStringMap;
	}
}
