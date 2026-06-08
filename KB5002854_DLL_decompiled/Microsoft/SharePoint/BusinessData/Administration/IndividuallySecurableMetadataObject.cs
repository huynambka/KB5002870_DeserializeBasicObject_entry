using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class IndividuallySecurableMetadataObject : AccessControlledMetadataObject
{
	protected IndividuallySecurableMetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
		: base(id, name, isCached, version, metadataCatalog)
	{
	}

	public override IAccessControlList GetAccessControlList(string settingId)
	{
		return GetAccessControlList(settingId, fallback: true);
	}

	public virtual IAccessControlList GetAccessControlList(string settingId, bool fallback)
	{
		return (IAccessControlList)(object)new BdcAccessControlList(CreateStruct(), settingId, fallback, MetadataCatalog.ServiceApplicationProxy);
	}

	public virtual void SetAccessControlList(IAccessControlList acl)
	{
		SetAccessControlList(acl, null);
	}

	public virtual void SetAccessControlList(IAccessControlList acl, string settingId)
	{
		if (acl == null)
		{
			throw new ArgumentNullException("acl");
		}
		if (!(acl is BdcAccessControlList bdcAccessControlList))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_IndividuallySecurable_UnsupportedAclType")));
		}
		bdcAccessControlList.SaveAs(CreateStruct(), settingId, MetadataCatalog.ServiceApplicationProxy);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public void CopyAclToSetting(string settingId)
	{
		MetadataCatalog.ServiceApplicationProxy.CopyAclToSetting(CreateStruct(), settingId);
	}

	public virtual void CopyAclAcrossChildren()
	{
		MetadataCatalog.ServiceApplicationProxy.CopyAclAcrossChildren(CreateStruct());
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	public virtual void CopyAclAcrossChildrenForSetting(string settingId)
	{
		FormDigestWrapper.ValidateFormDigest();
		MetadataCatalog.ServiceApplicationProxy.CopyAclAcrossChildrenForSetting(CreateStruct(), settingId);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}
}
