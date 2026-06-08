using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF7 RID: 3319
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Plan
	{
		// Token: 0x17002A8D RID: 10893
		// (get) Token: 0x06008E33 RID: 36403 RVA: 0x003E1E7E File Offset: 0x003E007E
		// (set) Token: 0x06008E34 RID: 36404 RVA: 0x003E1E86 File Offset: 0x003E0086
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A8E RID: 10894
		// (get) Token: 0x06008E35 RID: 36405 RVA: 0x003E1E8F File Offset: 0x003E008F
		// (set) Token: 0x06008E36 RID: 36406 RVA: 0x003E1E97 File Offset: 0x003E0097
		[DataMember]
		public string Description { get; set; }
	}
}
