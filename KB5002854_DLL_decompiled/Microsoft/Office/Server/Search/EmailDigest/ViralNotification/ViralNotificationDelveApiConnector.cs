using System.Web;
using Microsoft.Office.Server.Search.EmailDigest.Common;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.Server.Search.EmailDigest.ViralNotification;

public class ViralNotificationDelveApiConnector : DelveApiConnectorBase
{
	private const string ULSPrefix = "ViralNotificationDelveApiConnector::";

	public ViralNotificationDelveApiConnector(HttpContext context, UserProfile userProfile)
		: base(context, userProfile, "ViralNotificationDelveApiConnector::")
	{
	}
}
