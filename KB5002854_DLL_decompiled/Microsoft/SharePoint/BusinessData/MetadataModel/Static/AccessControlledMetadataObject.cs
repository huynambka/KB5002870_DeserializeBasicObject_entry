using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal abstract class AccessControlledMetadataObject : MetadataObject, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAccessControlledMetadataObjectInternal
{
	private IAccessControlList acl;

	private object syncRoot = new object();

	private uint aclCacheInvalidationStamp;

	protected AccessControlledMetadataObject(DatabaseBackedMetadataCatalog metadataCatalog)
		: base(metadataCatalog)
	{
	}

	IAccessControlList IAccessControlledMetadataObjectInternal.GetAccessControlListInternal()
	{
		IAccessControlListMaterializer accessControlListMaterializer = base.MaterializerFactory.CreateAccessControlListMaterializer();
		if (acl == null || aclCacheInvalidationStamp != accessControlListMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot)
			{
				if (acl == null || aclCacheInvalidationStamp != accessControlListMaterializer.RelationshipCacheInvalidationStamp)
				{
					acl = accessControlListMaterializer.GetAccessControlListForObject(CreateStruct());
					aclCacheInvalidationStamp = accessControlListMaterializer.RelationshipCacheInvalidationStamp;
				}
			}
		}
		return acl;
	}

	public virtual IAccessControlList GetAccessControlList()
	{
		return ((IAccessControlledMetadataObjectInternal)this).GetAccessControlListInternal().Clone();
	}

	protected abstract MetadataObjectStruct CreateStruct();
}
