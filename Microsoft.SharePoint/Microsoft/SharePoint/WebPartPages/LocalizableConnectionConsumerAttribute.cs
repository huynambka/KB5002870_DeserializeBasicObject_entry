using System;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E74 RID: 11892
	[AttributeUsage(AttributeTargets.Method)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class LocalizableConnectionConsumerAttribute : ConnectionConsumerAttribute
	{
		// Token: 0x0601CC8F RID: 117903 RVA: 0x009D3C59 File Offset: 0x009D1E59
		public LocalizableConnectionConsumerAttribute(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x0601CC90 RID: 117904 RVA: 0x009D3C62 File Offset: 0x009D1E62
		public LocalizableConnectionConsumerAttribute(string displayName, string id)
			: base(displayName, id)
		{
		}

		// Token: 0x0601CC91 RID: 117905 RVA: 0x009D3C6C File Offset: 0x009D1E6C
		public LocalizableConnectionConsumerAttribute(string displayName, Type connectionPointType)
			: base(displayName, connectionPointType)
		{
		}

		// Token: 0x0601CC92 RID: 117906 RVA: 0x009D3C76 File Offset: 0x009D1E76
		public LocalizableConnectionConsumerAttribute(string displayName, string id, Type connectionPointType)
			: base(displayName, id, connectionPointType)
		{
		}

		// Token: 0x1700955B RID: 38235
		// (get) Token: 0x0601CC93 RID: 117907 RVA: 0x009D3C84 File Offset: 0x009D1E84
		public override string DisplayName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this._replaced)
				{
					string @string = WebPartPageResource.GetString(base.DisplayName);
					if (!string.IsNullOrEmpty(@string))
					{
						base.DisplayNameValue = @string;
					}
					this._replaced = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04017FE5 RID: 98277
		private bool _replaced;
	}
}
