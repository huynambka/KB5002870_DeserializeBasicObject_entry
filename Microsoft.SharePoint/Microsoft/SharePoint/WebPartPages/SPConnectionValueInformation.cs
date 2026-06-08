using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F21 RID: 12065
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPConnectionValueInformation
	{
		// Token: 0x170096BE RID: 38590
		// (get) Token: 0x0601D2C8 RID: 119496 RVA: 0x009FACA4 File Offset: 0x009F8EA4
		// (set) Token: 0x0601D2C9 RID: 119497 RVA: 0x009FACAC File Offset: 0x009F8EAC
		public bool IsValueLookupId
		{
			get
			{
				return this._isValueLookupId;
			}
			set
			{
				this._isValueLookupId = value;
			}
		}

		// Token: 0x040187E5 RID: 100325
		private bool _isValueLookupId;
	}
}
