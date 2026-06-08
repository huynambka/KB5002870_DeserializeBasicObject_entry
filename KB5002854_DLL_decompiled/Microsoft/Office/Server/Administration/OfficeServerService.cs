using System.Runtime.InteropServices;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("5A9AEE06-DD63-4DF0-B7D5-1C3F1B0C1749")]
internal sealed class OfficeServerService : SPService
{
	public override string TypeName => StringResourceManager.GetString("OfficeServerServiceTypeName");

	public override bool Hidden => true;

	public OfficeServerService()
	{
	}

	public OfficeServerService(string name, SPFarm farm)
		: base(name, farm)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPService)this).AutoProvision = true;
	}
}
