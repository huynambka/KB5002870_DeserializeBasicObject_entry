using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017A2 RID: 6050
	internal class ListItemFieldValue : ListItemField
	{
		// Token: 0x0600FB3E RID: 64318 RVA: 0x0062B7FE File Offset: 0x006299FE
		public ListItemFieldValue()
		{
		}

		// Token: 0x0600FB3F RID: 64319 RVA: 0x0062B806 File Offset: 0x00629A06
		public ListItemFieldValue(ListItemField field)
			: this(field, string.Empty)
		{
		}

		// Token: 0x0600FB40 RID: 64320 RVA: 0x0062B814 File Offset: 0x00629A14
		public ListItemFieldValue(ListItemField field, string value)
			: this(field, value, null)
		{
		}

		// Token: 0x0600FB41 RID: 64321 RVA: 0x0062B820 File Offset: 0x00629A20
		public ListItemFieldValue(ListItemField field, string value, string value2)
		{
			base.Row = field.Row;
			base.SqlColumnName = field.SqlColumnName;
			base.SqlColumnName2 = field.SqlColumnName2;
			base.Name = field.Name;
			base.Id = field.Id;
			ListItemFieldValue listItemFieldValue = field as ListItemFieldValue;
			if (listItemFieldValue != null)
			{
				this.m_Value = listItemFieldValue.Value;
				this.m_Value2 = listItemFieldValue.Value2;
				return;
			}
			this.m_Value = value;
			this.m_Value2 = value2;
		}

		// Token: 0x17004D52 RID: 19794
		// (get) Token: 0x0600FB42 RID: 64322 RVA: 0x0062B8A0 File Offset: 0x00629AA0
		// (set) Token: 0x0600FB43 RID: 64323 RVA: 0x0062B8A8 File Offset: 0x00629AA8
		public string Value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17004D53 RID: 19795
		// (get) Token: 0x0600FB44 RID: 64324 RVA: 0x0062B8B1 File Offset: 0x00629AB1
		// (set) Token: 0x0600FB45 RID: 64325 RVA: 0x0062B8B9 File Offset: 0x00629AB9
		public string Value2
		{
			get
			{
				return this.m_Value2;
			}
			set
			{
				this.m_Value2 = value;
			}
		}

		// Token: 0x04009B34 RID: 39732
		private string m_Value;

		// Token: 0x04009B35 RID: 39733
		private string m_Value2;
	}
}
