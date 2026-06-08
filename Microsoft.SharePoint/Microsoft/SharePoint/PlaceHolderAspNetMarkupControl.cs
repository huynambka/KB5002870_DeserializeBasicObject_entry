using System;
using System.Web.UI;

namespace Microsoft.SharePoint
{
	// Token: 0x0200159F RID: 5535
	internal class PlaceHolderAspNetMarkupControl : Control
	{
		// Token: 0x0600E1E4 RID: 57828 RVA: 0x0058F1C4 File Offset: 0x0058D3C4
		public static Control GetPlaceHolderControl()
		{
			if (PlaceHolderAspNetMarkupControl._placeHolderControl == null)
			{
				PlaceHolderAspNetMarkupControl._placeHolderControl = new PlaceHolderAspNetMarkupControl();
			}
			return PlaceHolderAspNetMarkupControl._placeHolderControl;
		}

		// Token: 0x04008DFE RID: 36350
		private static Control _placeHolderControl;
	}
}
