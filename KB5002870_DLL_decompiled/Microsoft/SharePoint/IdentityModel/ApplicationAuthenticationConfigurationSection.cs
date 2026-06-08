using System.Configuration;
using System.Web;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class ApplicationAuthenticationConfigurationSection : ConfigurationSection
{
	internal const string ApplicationAuthenticationSectionXmlPath = "SharePoint/ApplicationAuthentication";

	[ConfigurationProperty("Application")]
	internal ApplicationElement Application => base["Application"] as ApplicationElement;

	internal static ApplicationAuthenticationConfigurationSection Current => HttpContext.Current.GetSection("SharePoint/ApplicationAuthentication") as ApplicationAuthenticationConfigurationSection;

	private ApplicationAuthenticationConfigurationSection()
	{
	}
}
