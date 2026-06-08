using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FCC RID: 12236
	internal class WebPartZoneIndexComparer : IComparer<WebPart>
	{
		// Token: 0x0601D9F9 RID: 121337 RVA: 0x00A35854 File Offset: 0x00A33A54
		public int Compare(WebPart webPartX, WebPart webPartY)
		{
			if (webPartX == null || webPartY == null)
			{
				throw new ArgumentNullException();
			}
			Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
			return comparer.Compare(webPartX.ZoneIndex, webPartY.ZoneIndex);
		}
	}
}
