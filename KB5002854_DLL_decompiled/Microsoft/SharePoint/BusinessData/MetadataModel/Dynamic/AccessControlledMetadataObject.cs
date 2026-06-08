using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class AccessControlledMetadataObject : MetadataObject, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAccessControlledMetadataObjectInternal
{
	private IAccessControlList acl;

	internal AccessControlledMetadataObject(string name, IDynamicMetadataProvider provider)
		: base(name, provider)
	{
	}

	public IAccessControlList GetAccessControlList()
	{
		return ((IAccessControlledMetadataObjectInternal)this).GetAccessControlListInternal().Clone();
	}

	internal void SetAccessControlList(IAccessControlList aclInput)
	{
		acl = aclInput;
	}

	IAccessControlList IAccessControlledMetadataObjectInternal.GetAccessControlListInternal()
	{
		if (acl == null)
		{
			if (base.DynamicMetadataProvider == null)
			{
				return (IAccessControlList)(object)new BdcAccessControlList();
			}
			acl = base.DynamicMetadataProvider.GetAccessControlList(this);
		}
		return acl;
	}

	internal override void ReadXmlSecurity(XmlReader xmlReader, ParseContext parseContext, bool commit)
	{
		acl = AccessControlListParser.ReadXml(xmlReader, parseContext, !commit);
	}

	protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
	{
		base.ReadResources(xmlReader, parseContext, packageContents);
		ReadXmlSecurity(xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
	}
}
