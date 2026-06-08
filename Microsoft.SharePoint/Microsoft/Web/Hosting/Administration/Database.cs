using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CEC RID: 3308
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Database
	{
		// Token: 0x17002A76 RID: 10870
		// (get) Token: 0x06008DF2 RID: 36338 RVA: 0x003E1BE4 File Offset: 0x003DFDE4
		// (set) Token: 0x06008DF3 RID: 36339 RVA: 0x003E1BEC File Offset: 0x003DFDEC
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A77 RID: 10871
		// (get) Token: 0x06008DF4 RID: 36340 RVA: 0x003E1BF5 File Offset: 0x003DFDF5
		// (set) Token: 0x06008DF5 RID: 36341 RVA: 0x003E1BFD File Offset: 0x003DFDFD
		[DataMember]
		public string Password { get; set; }

		// Token: 0x17002A78 RID: 10872
		// (get) Token: 0x06008DF6 RID: 36342 RVA: 0x003E1C06 File Offset: 0x003DFE06
		// (set) Token: 0x06008DF7 RID: 36343 RVA: 0x003E1C0E File Offset: 0x003DFE0E
		[DataMember]
		public string ConnectionString { get; set; }
	}
}
