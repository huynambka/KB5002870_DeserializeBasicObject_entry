using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

public sealed class SPWebUpdateParameters
{
	private SPWebPropertyBagUpdateFlags m_pbuFlags;

	public SPWebPropertyBagUpdateFlags PropertyBagUpdateFlags
	{
		get
		{
			return m_pbuFlags;
		}
		set
		{
			if (!SPFarm.Local.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			m_pbuFlags = value;
		}
	}
}
