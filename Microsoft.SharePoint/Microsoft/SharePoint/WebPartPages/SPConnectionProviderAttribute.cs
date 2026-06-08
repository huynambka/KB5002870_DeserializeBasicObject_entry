using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF4 RID: 12020
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class SPConnectionProviderAttribute : ConnectionProviderAttribute
	{
		// Token: 0x0601D171 RID: 119153 RVA: 0x009F6E38 File Offset: 0x009F5038
		public SPConnectionProviderAttribute(string locId)
			: base(locId)
		{
		}

		// Token: 0x0601D172 RID: 119154 RVA: 0x009F6E41 File Offset: 0x009F5041
		public SPConnectionProviderAttribute(string locId, string id)
			: base(locId, id)
		{
		}

		// Token: 0x0601D173 RID: 119155 RVA: 0x009F6E4B File Offset: 0x009F504B
		public SPConnectionProviderAttribute(string locId, Type connectionPointType)
			: base(locId, connectionPointType)
		{
		}

		// Token: 0x0601D174 RID: 119156 RVA: 0x009F6E55 File Offset: 0x009F5055
		public SPConnectionProviderAttribute(string locId, string id, Type connectionPointType)
			: base(locId, id, connectionPointType)
		{
		}

		// Token: 0x1700964E RID: 38478
		// (get) Token: 0x0601D175 RID: 119157 RVA: 0x009F6E60 File Offset: 0x009F5060
		public override string DisplayName
		{
			get
			{
				if (!this._replaced)
				{
					base.DisplayNameValue = WebPartPageResource.GetString(base.DisplayName);
					this._replaced = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x0401875F RID: 100191
		private bool _replaced;
	}
}
