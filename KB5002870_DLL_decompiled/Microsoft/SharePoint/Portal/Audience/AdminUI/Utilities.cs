using System;
using Microsoft.Office.Server.Audience;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

internal class Utilities
{
	public static Microsoft.Office.Server.Audience.Audience GetAudienceByGUIDString(AudienceCollection Auds, string guidStr, bool throwIfDNE = true)
	{
		Microsoft.Office.Server.Audience.Audience audience = null;
		try
		{
			Guid audienceID = new Guid(guidStr);
			if (!throwIfDNE && !Auds.AudienceExist(audienceID))
			{
				return null;
			}
			audience = Auds[audienceID];
			if (audience == null)
			{
				throw new UIException(StringResourceManager.GetString((LocStringId)2882));
			}
			return audience;
		}
		catch (AudienceArgumentException)
		{
			throw new UIException(StringResourceManager.GetString((LocStringId)2882));
		}
		catch (ArgumentNullException)
		{
			throw new UIException(StringResourceManager.GetString((LocStringId)2896));
		}
		catch (FormatException)
		{
			throw new UIException(StringResourceManager.GetString((LocStringId)2897));
		}
	}
}
