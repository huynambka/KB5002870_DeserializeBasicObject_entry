using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FEF RID: 12271
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ConsumerParameter
	{
		// Token: 0x0601DBBD RID: 121789 RVA: 0x00A46930 File Offset: 0x00A44B30
		public ConsumerParameter(string name, ConsumerParameterCapabilities capabilities)
		{
			this.name = name;
			this.capabilities = capabilities;
		}

		// Token: 0x170098E2 RID: 39138
		// (get) Token: 0x0601DBBE RID: 121790 RVA: 0x00A46946 File Offset: 0x00A44B46
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170098E3 RID: 39139
		// (get) Token: 0x0601DBBF RID: 121791 RVA: 0x00A4694E File Offset: 0x00A44B4E
		public ConsumerParameterCapabilities Capabilities
		{
			get
			{
				return this.capabilities;
			}
		}

		// Token: 0x04018EB4 RID: 102068
		private string name;

		// Token: 0x04018EB5 RID: 102069
		private ConsumerParameterCapabilities capabilities;
	}
}
