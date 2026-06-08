using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001396 RID: 5014
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPInvalidPropertyException : SPException
	{
		// Token: 0x0600C8F4 RID: 51444 RVA: 0x00506AA2 File Offset: 0x00504CA2
		internal SPInvalidPropertyException(string strMessage, string strPropertyName)
			: base(strMessage)
		{
			this.m_PropertyName = strPropertyName;
		}

		// Token: 0x17003CD7 RID: 15575
		// (get) Token: 0x0600C8F5 RID: 51445 RVA: 0x00506AB2 File Offset: 0x00504CB2
		public string PropertyName
		{
			get
			{
				return this.m_PropertyName;
			}
		}

		// Token: 0x040081DB RID: 33243
		private string m_PropertyName;
	}
}
