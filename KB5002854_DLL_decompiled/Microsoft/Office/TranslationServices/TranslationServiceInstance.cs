using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("8f932238-bf7e-40a4-a38a-eea962faf756")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TranslationServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => ResourceHelper.GetString(LocStringId.TranslationServiceInstanceTypeName);

	public TranslationServiceInstance()
	{
	}

	internal TranslationServiceInstance(string name, SPServer server, TranslationService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}
}
