using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartZoneIndexComparer : IComparer<System.Web.UI.WebControls.WebParts.WebPart>
{
	public int Compare(System.Web.UI.WebControls.WebParts.WebPart webPartX, System.Web.UI.WebControls.WebParts.WebPart webPartY)
	{
		if (webPartX == null || webPartY == null)
		{
			throw new ArgumentNullException();
		}
		Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
		return comparer.Compare(webPartX.ZoneIndex, webPartY.ZoneIndex);
	}
}
