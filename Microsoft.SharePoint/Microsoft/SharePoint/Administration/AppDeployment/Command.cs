using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000CD4 RID: 3284
	internal abstract class Command
	{
		// Token: 0x17002A45 RID: 10821
		// (get) Token: 0x06008D24 RID: 36132 RVA: 0x003DF9F1 File Offset: 0x003DDBF1
		public string Name
		{
			get
			{
				return base.GetType().Name;
			}
		}

		// Token: 0x06008D25 RID: 36133
		public abstract void Run();

		// Token: 0x06008D26 RID: 36134
		protected abstract void OnRun();
	}
}
