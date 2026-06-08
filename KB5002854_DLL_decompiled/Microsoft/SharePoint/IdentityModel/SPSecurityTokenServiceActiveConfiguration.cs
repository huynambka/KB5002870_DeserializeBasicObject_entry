using System.ServiceModel.Activation;
using Microsoft.IdentityModel.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Allowed)]
internal sealed class SPSecurityTokenServiceActiveConfiguration : SPSecurityTokenServiceConfiguration
{
	public SPSecurityTokenServiceActiveConfiguration()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		SecurityTokenHandlerCollectionManager securityTokenHandlerCollectionManager = ((ServiceConfiguration)this).SecurityTokenHandlerCollectionManager;
		securityTokenHandlerCollectionManager[""].AddOrReplace((SecurityTokenHandler)new RsaSecurityTokenHandler());
		ConfigureTokenHandlerCollectionForLocalIssuer(securityTokenHandlerCollectionManager, "OnBehalfOf");
		ConfigureTokenHandlerCollectionForLocalIssuer(securityTokenHandlerCollectionManager, "ActAs");
	}

	private static void ConfigureTokenHandlerCollectionForLocalIssuer(SecurityTokenHandlerCollectionManager collectionManager, string key)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SecurityTokenHandlerCollection val = collectionManager[key];
		if (val[typeof(RsaSecurityTokenHandler)] == null)
		{
			val.AddOrReplace((SecurityTokenHandler)new RsaSecurityTokenHandler());
		}
	}
}
