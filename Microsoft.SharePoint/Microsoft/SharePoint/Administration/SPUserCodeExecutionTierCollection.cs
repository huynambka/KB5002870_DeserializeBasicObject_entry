using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F91 RID: 8081
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserCodeExecutionTierCollection : SPPersistedChildCollection<SPUserCodeExecutionTier>
	{
		// Token: 0x06013EF5 RID: 81653 RVA: 0x007B77BF File Offset: 0x007B59BF
		internal SPUserCodeExecutionTierCollection(SPPersistedObject parent)
			: base(parent, new Comparison<SPUserCodeExecutionTier>(SPUserCodeExecutionTierCollection.CompareTiers))
		{
		}

		// Token: 0x06013EF6 RID: 81654 RVA: 0x007B77D4 File Offset: 0x007B59D4
		public SPUserCodeExecutionTier Add(string name)
		{
			SPUserCodeExecutionTier spuserCodeExecutionTier = new SPUserCodeExecutionTier(name, base.Parent);
			spuserCodeExecutionTier.Update();
			this.Add(spuserCodeExecutionTier);
			return spuserCodeExecutionTier;
		}

		// Token: 0x06013EF7 RID: 81655 RVA: 0x007B7800 File Offset: 0x007B5A00
		private static int CompareTiers(SPUserCodeExecutionTier x, SPUserCodeExecutionTier y)
		{
			return x.ResourceMaxValue.CompareTo(y.ResourceMaxValue);
		}
	}
}
