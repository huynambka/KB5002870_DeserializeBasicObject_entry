using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("F36F7F8B-5E93-4F79-8E08-29FDEC543E3A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPIisWebService : SPService
{
	internal SPIisWebServiceSettings Settings => SPIisWebServiceSettings.GetOrCreateDefault(base.Farm);

	protected SPIisWebService()
	{
	}

	protected SPIisWebService(SPFarm farm)
		: base(SPConstants.DefaultLocalObjectName, farm)
	{
	}

	protected SPIisWebServiceApplicationPool EnsureApplicationPool(string name)
	{
		return SPIisWebServiceApplicationPool.Ensure(base.Farm, name);
	}

	public override void Update()
	{
		SPIisWebServiceSettings.EnsureDefault(base.Farm);
		base.Update();
	}
}
