using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F6F RID: 12143
	internal class MarkupProperties
	{
		// Token: 0x170097B0 RID: 38832
		// (get) Token: 0x0601D726 RID: 120614 RVA: 0x00A231A1 File Offset: 0x00A213A1
		// (set) Token: 0x0601D727 RID: 120615 RVA: 0x00A231A9 File Offset: 0x00A213A9
		public string Properties
		{
			get
			{
				return this._properties;
			}
			set
			{
				this._properties = value;
			}
		}

		// Token: 0x170097B1 RID: 38833
		// (get) Token: 0x0601D728 RID: 120616 RVA: 0x00A231B2 File Offset: 0x00A213B2
		// (set) Token: 0x0601D729 RID: 120617 RVA: 0x00A231BA File Offset: 0x00A213BA
		public string Preview
		{
			get
			{
				return this._preview;
			}
			set
			{
				this._preview = value;
			}
		}

		// Token: 0x170097B2 RID: 38834
		// (get) Token: 0x0601D72A RID: 120618 RVA: 0x00A231C3 File Offset: 0x00A213C3
		// (set) Token: 0x0601D72B RID: 120619 RVA: 0x00A231CB File Offset: 0x00A213CB
		public string Error
		{
			get
			{
				return this._error;
			}
			set
			{
				this._error = value;
			}
		}

		// Token: 0x04018ABC RID: 101052
		private string _properties = string.Empty;

		// Token: 0x04018ABD RID: 101053
		private string _preview = string.Empty;

		// Token: 0x04018ABE RID: 101054
		private string _error = string.Empty;
	}
}
