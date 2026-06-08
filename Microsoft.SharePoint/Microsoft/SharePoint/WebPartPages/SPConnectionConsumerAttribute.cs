using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF3 RID: 12019
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class SPConnectionConsumerAttribute : ConnectionConsumerAttribute
	{
		// Token: 0x0601D16C RID: 119148 RVA: 0x009F6DE8 File Offset: 0x009F4FE8
		public SPConnectionConsumerAttribute(string locId)
			: base(locId)
		{
		}

		// Token: 0x0601D16D RID: 119149 RVA: 0x009F6DF1 File Offset: 0x009F4FF1
		public SPConnectionConsumerAttribute(string locId, string id)
			: base(locId, id)
		{
		}

		// Token: 0x0601D16E RID: 119150 RVA: 0x009F6DFB File Offset: 0x009F4FFB
		public SPConnectionConsumerAttribute(string locId, Type connectionPointType)
			: base(locId, connectionPointType)
		{
		}

		// Token: 0x0601D16F RID: 119151 RVA: 0x009F6E05 File Offset: 0x009F5005
		public SPConnectionConsumerAttribute(string locId, string id, Type connectionPointType)
			: base(locId, id, connectionPointType)
		{
		}

		// Token: 0x1700964D RID: 38477
		// (get) Token: 0x0601D170 RID: 119152 RVA: 0x009F6E10 File Offset: 0x009F5010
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

		// Token: 0x0401875E RID: 100190
		private bool _replaced;
	}
}
