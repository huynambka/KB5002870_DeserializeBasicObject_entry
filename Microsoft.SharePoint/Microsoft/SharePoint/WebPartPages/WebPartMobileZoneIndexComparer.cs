using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FBA RID: 12218
	internal class WebPartMobileZoneIndexComparer : IComparer<WebPart>
	{
		// Token: 0x0601D94B RID: 121163 RVA: 0x00A30F0F File Offset: 0x00A2F10F
		internal WebPartMobileZoneIndexComparer(uint maxIndex, SPAttachedProperties properties)
		{
			this.m_maxIndex = maxIndex;
			this.m_attachedProperties = properties;
		}

		// Token: 0x0601D94C RID: 121164 RVA: 0x00A30F28 File Offset: 0x00A2F128
		public int Compare(WebPart webPartX, WebPart webPartY)
		{
			if (webPartX == null)
			{
				throw new ArgumentNullException("webPartX");
			}
			if (webPartY == null)
			{
				throw new ArgumentNullException("webPartY");
			}
			string mobileZoneIndexProperty = WebPartMobileUtility.MobileZoneIndexProperty;
			SPAttachedProperty spattachedProperty = this.m_attachedProperties.Get(webPartX, mobileZoneIndexProperty);
			SPAttachedProperty spattachedProperty2 = this.m_attachedProperties.Get(webPartY, mobileZoneIndexProperty);
			uint num = ((spattachedProperty == null) ? this.m_maxIndex : ((uint)spattachedProperty.Value));
			uint num2 = ((spattachedProperty2 == null) ? this.m_maxIndex : ((uint)spattachedProperty2.Value));
			Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
			return comparer.Compare(num, num2);
		}

		// Token: 0x04018BE8 RID: 101352
		private uint m_maxIndex;

		// Token: 0x04018BE9 RID: 101353
		private SPAttachedProperties m_attachedProperties;
	}
}
