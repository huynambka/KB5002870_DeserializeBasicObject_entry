using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartMobileZoneIndexComparer : IComparer<System.Web.UI.WebControls.WebParts.WebPart>
{
	private uint m_maxIndex;

	private SPAttachedProperties m_attachedProperties;

	internal WebPartMobileZoneIndexComparer(uint maxIndex, SPAttachedProperties properties)
	{
		m_maxIndex = maxIndex;
		m_attachedProperties = properties;
	}

	public int Compare(System.Web.UI.WebControls.WebParts.WebPart webPartX, System.Web.UI.WebControls.WebParts.WebPart webPartY)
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
		SPAttachedProperty sPAttachedProperty = m_attachedProperties.Get(webPartX, mobileZoneIndexProperty);
		SPAttachedProperty sPAttachedProperty2 = m_attachedProperties.Get(webPartY, mobileZoneIndexProperty);
		uint num = ((sPAttachedProperty == null) ? m_maxIndex : ((uint)sPAttachedProperty.Value));
		uint num2 = ((sPAttachedProperty2 == null) ? m_maxIndex : ((uint)sPAttachedProperty2.Value));
		Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
		return comparer.Compare(num, num2);
	}
}
