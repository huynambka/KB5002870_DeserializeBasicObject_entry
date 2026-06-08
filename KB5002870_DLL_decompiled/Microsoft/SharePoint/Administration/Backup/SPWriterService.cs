using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("52ab8924-8383-45bd-81b2-6e1953752f9b")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWriterService : SPWindowsService
{
	public override string TypeName => SPResource.GetString("SPWriterServiceInstanceTypeName");

	public override bool SystemService => true;

	public SPWriterService()
	{
	}

	public SPWriterService(string name, SPFarm farm)
		: base(name, farm)
	{
	}
}
