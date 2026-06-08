using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009AA RID: 2474
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPRestrictedObjectModel : SPAutoSerializingObject
	{
		// Token: 0x17001D03 RID: 7427
		// (get) Token: 0x0600663E RID: 26174 RVA: 0x00303770 File Offset: 0x00301970
		public SPObjectModelTypeCollection RestrictedTypes
		{
			get
			{
				SPObjectModelTypeCollection spobjectModelTypeCollection = this.m_restrictedTypes;
				if (spobjectModelTypeCollection == null)
				{
					spobjectModelTypeCollection = new SPObjectModelTypeCollection();
					this.m_restrictedTypes = spobjectModelTypeCollection;
				}
				return spobjectModelTypeCollection;
			}
		}

		// Token: 0x04003CFF RID: 15615
		[Persisted]
		private SPObjectModelTypeCollection m_restrictedTypes;
	}
}
