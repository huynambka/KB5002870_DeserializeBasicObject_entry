using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001255 RID: 4693
	[Guid("8D8B6E93-D1E7-449a-A522-C35CBCE1BA63")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAlertTemplate : SPPersistedObject
	{
		// Token: 0x0600BA24 RID: 47652 RVA: 0x004B9E56 File Offset: 0x004B8056
		public SPAlertTemplate()
		{
		}

		// Token: 0x0600BA25 RID: 47653 RVA: 0x004B9E5E File Offset: 0x004B805E
		internal SPAlertTemplate(string address, SPPersistedObject obj, Guid id)
			: base(address, obj, id)
		{
		}

		// Token: 0x170037A5 RID: 14245
		// (get) Token: 0x0600BA26 RID: 47654 RVA: 0x004B9E69 File Offset: 0x004B8069
		// (set) Token: 0x0600BA27 RID: 47655 RVA: 0x004B9E71 File Offset: 0x004B8071
		public string Xml
		{
			get
			{
				return this.m_xml;
			}
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
			set
			{
				this.m_xml = value;
			}
		}

		// Token: 0x0600BA28 RID: 47656 RVA: 0x004B9E7A File Offset: 0x004B807A
		public string GetLocalizedXml(uint lcid)
		{
			return SPUtility.GetLocalizedString(this.m_xml, null, lcid);
		}

		// Token: 0x04006DCE RID: 28110
		[Persisted]
		private string m_xml;
	}
}
