using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001008 RID: 4104
	[DataContract]
	internal class SPOAuthErrorResponseBody
	{
		// Token: 0x17003299 RID: 12953
		// (get) Token: 0x0600A68D RID: 42637 RVA: 0x00439FEE File Offset: 0x004381EE
		// (set) Token: 0x0600A68E RID: 42638 RVA: 0x00439FF6 File Offset: 0x004381F6
		[DataMember(Name = "error", EmitDefaultValue = false)]
		public string Category { get; private set; }

		// Token: 0x1700329A RID: 12954
		// (get) Token: 0x0600A68F RID: 42639 RVA: 0x00439FFF File Offset: 0x004381FF
		// (set) Token: 0x0600A690 RID: 42640 RVA: 0x0043A007 File Offset: 0x00438207
		[DataMember(Name = "error_description", EmitDefaultValue = false)]
		public string Description { get; private set; }

		// Token: 0x0600A691 RID: 42641 RVA: 0x0043A010 File Offset: 0x00438210
		public SPOAuthErrorResponseBody(Exception ex)
		{
			this.Description = ex.Message;
			SPOAuthException ex2 = ex as SPOAuthException;
			if (ex2 != null)
			{
				this.Description = ex2.Description;
				this.Category = ex2.Category;
			}
		}
	}
}
