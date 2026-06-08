using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A3 RID: 6051
	internal class ListItemLookupField : ListItemField
	{
		// Token: 0x0600FB46 RID: 64326 RVA: 0x0062B8C4 File Offset: 0x00629AC4
		public ListItemLookupField(string name, string sqlColumnName, int row, string lookupList, bool isMultipleValue, Guid fieldId)
			: base(name, sqlColumnName, row)
		{
			if (lookupList == "UserInfo")
			{
				this.m_isUserLookup = true;
			}
			else if (ContentTypeSerializer.IsPossibleListGuidLookup(lookupList))
			{
				this.m_lookupListId = new Guid(lookupList);
			}
			this.m_isMultiValue = isMultipleValue;
			base.Id = fieldId;
		}

		// Token: 0x17004D54 RID: 19796
		// (get) Token: 0x0600FB47 RID: 64327 RVA: 0x0062B917 File Offset: 0x00629B17
		// (set) Token: 0x0600FB48 RID: 64328 RVA: 0x0062B91F File Offset: 0x00629B1F
		public Guid LookupListId
		{
			get
			{
				return this.m_lookupListId;
			}
			set
			{
				this.m_lookupListId = value;
			}
		}

		// Token: 0x17004D55 RID: 19797
		// (get) Token: 0x0600FB49 RID: 64329 RVA: 0x0062B928 File Offset: 0x00629B28
		// (set) Token: 0x0600FB4A RID: 64330 RVA: 0x0062B930 File Offset: 0x00629B30
		public bool IsUserLookup
		{
			get
			{
				return this.m_isUserLookup;
			}
			set
			{
				this.m_isUserLookup = value;
			}
		}

		// Token: 0x17004D56 RID: 19798
		// (get) Token: 0x0600FB4B RID: 64331 RVA: 0x0062B939 File Offset: 0x00629B39
		// (set) Token: 0x0600FB4C RID: 64332 RVA: 0x0062B941 File Offset: 0x00629B41
		public bool IsMultiValue
		{
			get
			{
				return this.m_isMultiValue;
			}
			set
			{
				this.m_isMultiValue = value;
			}
		}

		// Token: 0x04009B36 RID: 39734
		private Guid m_lookupListId;

		// Token: 0x04009B37 RID: 39735
		private bool m_isUserLookup;

		// Token: 0x04009B38 RID: 39736
		private bool m_isMultiValue;
	}
}
