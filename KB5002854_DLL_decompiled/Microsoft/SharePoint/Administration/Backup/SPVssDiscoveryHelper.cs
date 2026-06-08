using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[Guid("90D39685-EA0E-47a9-8924-F95CA6B84A61")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPVssDiscoveryHelper : SPPersistedObject
{
	public SPVssDiscoveryHelper()
	{
	}

	protected SPVssDiscoveryHelper(string name)
		: base(name, SPFarm.Local)
	{
	}

	public virtual Collection<SPVssComponentDefinition> Run()
	{
		return null;
	}

	internal bool TestVss()
	{
		object[,] components = SPWriterServiceInstance.OnIdentify();
		SPWriterServiceInstance.OnPreBackup(components);
		SPWriterServiceInstance.OnPostRestore(components, bForceReattachDb: true);
		return true;
	}
}
