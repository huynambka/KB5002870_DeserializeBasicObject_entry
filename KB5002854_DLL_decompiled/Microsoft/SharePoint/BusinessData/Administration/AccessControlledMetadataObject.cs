using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class AccessControlledMetadataObject : MetadataObject
{
	protected AccessControlledMetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
	}

	public IAccessControlList GetAccessControlList()
	{
		return GetAccessControlList(null);
	}

	public virtual IAccessControlList GetAccessControlList(string settingId)
	{
		return (IAccessControlList)(object)new BdcAccessControlList(CreateStruct(), settingId, MetadataCatalog.ServiceApplicationProxy);
	}
}
