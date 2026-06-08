using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x02003682 RID: 13954
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class AccessControlledMetadataObject : MetadataObject, IAccessControlledMetadataObject, IMetadataObject, IMetadataStruct, IAccessControlledMetadataObjectInternal
	{
		// Token: 0x06020546 RID: 132422 RVA: 0x00B3090E File Offset: 0x00B2EB0E
		internal AccessControlledMetadataObject(string name, IDynamicMetadataProvider provider)
			: base(name, provider)
		{
		}

		// Token: 0x06020547 RID: 132423 RVA: 0x00B30918 File Offset: 0x00B2EB18
		public IAccessControlList GetAccessControlList()
		{
			return ((IAccessControlledMetadataObjectInternal)this).GetAccessControlListInternal().Clone();
		}

		// Token: 0x06020548 RID: 132424 RVA: 0x00B30925 File Offset: 0x00B2EB25
		internal void SetAccessControlList(IAccessControlList aclInput)
		{
			this.acl = aclInput;
		}

		// Token: 0x06020549 RID: 132425 RVA: 0x00B3092E File Offset: 0x00B2EB2E
		IAccessControlList IAccessControlledMetadataObjectInternal.GetAccessControlListInternal()
		{
			if (this.acl == null)
			{
				if (base.DynamicMetadataProvider == null)
				{
					return new BdcAccessControlList();
				}
				this.acl = base.DynamicMetadataProvider.GetAccessControlList(this);
			}
			return this.acl;
		}

		// Token: 0x0602054A RID: 132426 RVA: 0x00B30960 File Offset: 0x00B2EB60
		internal override void ReadXmlSecurity(XmlReader xmlReader, ParseContext parseContext, bool commit)
		{
			this.acl = AccessControlListParser.ReadXml(xmlReader, parseContext, !commit);
		}

		// Token: 0x0602054B RID: 132427 RVA: 0x00B30973 File Offset: 0x00B2EB73
		protected override void ReadResources(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents)
		{
			base.ReadResources(xmlReader, parseContext, packageContents);
			this.ReadXmlSecurity(xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
		}

		// Token: 0x0401A85D RID: 108637
		private IAccessControlList acl;
	}
}
