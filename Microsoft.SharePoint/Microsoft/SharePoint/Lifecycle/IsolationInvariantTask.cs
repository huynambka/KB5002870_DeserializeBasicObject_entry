using System;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006CE RID: 1742
	internal abstract class IsolationInvariantTask : Task
	{
		// Token: 0x0600445C RID: 17500 RVA: 0x0021B8AF File Offset: 0x00219AAF
		internal override Guid GenerateIsolationKey()
		{
			return new Guid("c52a8fe4-f8f6-4713-a736-9eed53fc0003");
		}
	}
}
