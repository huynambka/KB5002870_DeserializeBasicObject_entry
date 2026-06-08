using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000990 RID: 2448
	[Guid("AA4FD927-A0B9-42E9-A8C9-F6A88DBCF022")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPProductCustomData : SPAutoSerializingObject
	{
		// Token: 0x06006556 RID: 25942 RVA: 0x002FC067 File Offset: 0x002FA267
		internal SPProductCustomData()
		{
		}

		// Token: 0x17001CBB RID: 7355
		// (get) Token: 0x06006557 RID: 25943 RVA: 0x002FC06F File Offset: 0x002FA26F
		// (set) Token: 0x06006558 RID: 25944 RVA: 0x002FC077 File Offset: 0x002FA277
		internal string PatchDisplayName
		{
			get
			{
				return this.m_PatchDisplayName;
			}
			set
			{
				this.m_PatchDisplayName = value;
			}
		}

		// Token: 0x06006559 RID: 25945 RVA: 0x002FC080 File Offset: 0x002FA280
		internal static SPProductCustomData FromString(string customData)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.InnerXml = customData;
			SPProductCustomData spproductCustomData = new SPProductCustomData();
			spproductCustomData.SetStateXml(xmlDocument);
			return spproductCustomData;
		}

		// Token: 0x04003C69 RID: 15465
		[Persisted]
		private string m_PatchDisplayName;
	}
}
