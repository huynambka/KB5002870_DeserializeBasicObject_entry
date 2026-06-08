using System.Net;

namespace Microsoft.AnalysisServices.AdomdClient;

public static class SecurityProtocolTypeExtensions
{
	public const SecurityProtocolType Tls12 = (SecurityProtocolType)3072;

	public const SecurityProtocolType Tls11 = (SecurityProtocolType)768;

	public static void EnableStrongSecurityProtocol()
	{
		if ((ServicePointManager.SecurityProtocol & (SecurityProtocolType)3072) != (SecurityProtocolType)3072)
		{
			if ((ServicePointManager.SecurityProtocol & (SecurityProtocolType)768) == (SecurityProtocolType)768)
			{
				ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072;
			}
			else if ((ServicePointManager.SecurityProtocol & SecurityProtocolType.Tls) == SecurityProtocolType.Tls)
			{
				ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3840;
			}
			else
			{
				ServicePointManager.SecurityProtocol |= (SecurityProtocolType)4032;
			}
		}
		ServicePointManager.SecurityProtocol &= ~SecurityProtocolType.Ssl3;
	}
}
