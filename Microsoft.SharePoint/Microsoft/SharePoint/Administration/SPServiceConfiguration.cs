using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B71 RID: 2929
	[Guid("8CDBC3F2-4BA7-4A6E-BF73-48205086C4C0")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPServiceConfiguration : SPPersistedObject
	{
		// Token: 0x06007CAB RID: 31915 RVA: 0x00392D83 File Offset: 0x00390F83
		public SPServiceConfiguration()
		{
		}

		// Token: 0x06007CAC RID: 31916 RVA: 0x00392D8B File Offset: 0x00390F8B
		private SPServiceConfiguration(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x1700243B RID: 9275
		// (get) Token: 0x06007CAD RID: 31917 RVA: 0x00392D95 File Offset: 0x00390F95
		public static SPServiceConfiguration Default
		{
			get
			{
				return SPServiceConfiguration.GetDefault(SPFarm.Local);
			}
		}

		// Token: 0x06007CAE RID: 31918 RVA: 0x00392DA4 File Offset: 0x00390FA4
		private static SPServiceConfiguration GetDefault(SPFarm farm)
		{
			if (null == farm)
			{
				return null;
			}
			string defaultLocalObjectName = SPConstants.DefaultLocalObjectName;
			SPServiceConfiguration spserviceConfiguration = farm.GetChild<SPServiceConfiguration>(defaultLocalObjectName);
			if (null == spserviceConfiguration)
			{
				spserviceConfiguration = new SPServiceConfiguration(defaultLocalObjectName, farm);
			}
			return spserviceConfiguration;
		}
	}
}
