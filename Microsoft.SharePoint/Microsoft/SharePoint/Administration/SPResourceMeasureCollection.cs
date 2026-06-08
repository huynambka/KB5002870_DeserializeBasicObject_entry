using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F77 RID: 8055
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPResourceMeasureCollection : SPPersistedChildCollection<SPResourceMeasure>
	{
		// Token: 0x06013E24 RID: 81444 RVA: 0x007B2C22 File Offset: 0x007B0E22
		internal SPResourceMeasureCollection(SPPersistedObject parent)
			: base(parent)
		{
		}

		// Token: 0x06013E25 RID: 81445 RVA: 0x007B2C2C File Offset: 0x007B0E2C
		public SPResourceMeasure Add(string name)
		{
			SPResourceMeasure spresourceMeasure = new SPResourceMeasure(name, base.Parent);
			spresourceMeasure.Update();
			this.Add(spresourceMeasure);
			return spresourceMeasure;
		}
	}
}
