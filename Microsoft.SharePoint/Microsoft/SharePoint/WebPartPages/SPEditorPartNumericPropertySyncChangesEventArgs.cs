using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0B RID: 12043
	internal sealed class SPEditorPartNumericPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1E6 RID: 119270 RVA: 0x009F79AA File Offset: 0x009F5BAA
		internal SPEditorPartNumericPropertySyncChangesEventArgs()
		{
		}

		// Token: 0x17009678 RID: 38520
		// (get) Token: 0x0601D1E7 RID: 119271 RVA: 0x009F79B2 File Offset: 0x009F5BB2
		// (set) Token: 0x0601D1E8 RID: 119272 RVA: 0x009F79BC File Offset: 0x009F5BBC
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				if (value == null || !ExtendedPropertyInfo.IsNumericType(value.GetType()))
				{
					string text = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidArgumentText", new object[0]), new object[] { "value" });
					throw new ArgumentException(text, "value");
				}
				this.m_value = value;
			}
		}

		// Token: 0x04018780 RID: 100224
		private object m_value;
	}
}
