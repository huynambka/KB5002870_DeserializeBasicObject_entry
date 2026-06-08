using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C98 RID: 3224
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("52ab8924-8383-45bd-81b2-6e1953752f9b")]
	internal class SPWriterService : SPWindowsService
	{
		// Token: 0x06008A43 RID: 35395 RVA: 0x003D2E76 File Offset: 0x003D1076
		public SPWriterService()
		{
		}

		// Token: 0x06008A44 RID: 35396 RVA: 0x003D2E7E File Offset: 0x003D107E
		public SPWriterService(string name, SPFarm farm)
			: base(name, farm)
		{
		}

		// Token: 0x1700294C RID: 10572
		// (get) Token: 0x06008A45 RID: 35397 RVA: 0x003D2E88 File Offset: 0x003D1088
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SPWriterServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x1700294D RID: 10573
		// (get) Token: 0x06008A46 RID: 35398 RVA: 0x003D2E9A File Offset: 0x003D109A
		public override bool SystemService
		{
			get
			{
				return true;
			}
		}
	}
}
