using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class AccessControlledMetadataObject : MetadataObject
{
	protected AccessControlledMetadataObject(uint id, string name, bool isCached, int version)
		: base(id, name, isCached, version)
	{
	}

	public virtual IAccessControlList GetAccessControlList()
	{
		IAccessControlList accessControlList = GetNearestIndividuallySecurableMetadataObjectAncestor().GetAccessControlList();
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(925986166u, ULSCat.msoulscat_SPS_BusinessData, "AccessControlledMetadataObject with Id " + base.Id + " GetAcl() is returning ACL:");
			foreach (IAccessControlEntry item in accessControlList)
			{
				PortalLog.LogStringTag(925986167u, ULSCat.msoulscat_SPS_BusinessData, item.IdentityName + " has " + item.Rights);
			}
		}
		return accessControlList;
	}

	public override void Update()
	{
		if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
	}

	public override void Delete()
	{
		if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
	}

	protected abstract IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor();

	public virtual void WriteXmlSecurity(XmlWriter xmlWriter, PackageContents packageContents)
	{
	}
}
