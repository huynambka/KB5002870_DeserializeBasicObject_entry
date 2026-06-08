using System.Configuration;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class ApplicationElement : ConfigurationElement
{
	public const string ApplicationElementName = "Application";

	private const string IdentifierAttributeName = "Identifier";

	[ConfigurationProperty("Identifier", IsRequired = true)]
	public string Identifier
	{
		get
		{
			return base["Identifier"] as string;
		}
		set
		{
			base["Identifier"] = value;
		}
	}
}
