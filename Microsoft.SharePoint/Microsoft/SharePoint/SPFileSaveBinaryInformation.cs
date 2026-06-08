using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001435 RID: 5173
	[ClientCallableType(Name = "FileSaveBinaryInformation", ServerTypeId = "c3de0784-43e6-4f12-bd0c-f0d9a34ebf93", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal class SPFileSaveBinaryInformation
	{
		// Token: 0x17003F06 RID: 16134
		// (get) Token: 0x0600CF97 RID: 53143 RVA: 0x0052B0C9 File Offset: 0x005292C9
		// (set) Token: 0x0600CF98 RID: 53144 RVA: 0x0052B0D1 File Offset: 0x005292D1
		[ClientCallable]
		public byte[] Content
		{
			get
			{
				return this.m_content;
			}
			set
			{
				this.m_content = value;
			}
		}

		// Token: 0x17003F07 RID: 16135
		// (get) Token: 0x0600CF99 RID: 53145 RVA: 0x0052B0DA File Offset: 0x005292DA
		// (set) Token: 0x0600CF9A RID: 53146 RVA: 0x0052B0E2 File Offset: 0x005292E2
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
		public Stream ContentStream
		{
			get
			{
				return this.m_contentStream;
			}
			set
			{
				this.m_contentStream = value;
			}
		}

		// Token: 0x17003F08 RID: 16136
		// (get) Token: 0x0600CF9B RID: 53147 RVA: 0x0052B0EB File Offset: 0x005292EB
		// (set) Token: 0x0600CF9C RID: 53148 RVA: 0x0052B0F3 File Offset: 0x005292F3
		[ClientCallable]
		public string ETag
		{
			get
			{
				return this.m_etagMatch;
			}
			set
			{
				this.m_etagMatch = value;
			}
		}

		// Token: 0x17003F09 RID: 16137
		// (get) Token: 0x0600CF9D RID: 53149 RVA: 0x0052B0FC File Offset: 0x005292FC
		// (set) Token: 0x0600CF9E RID: 53150 RVA: 0x0052B104 File Offset: 0x00529304
		[ClientCallable]
		public bool CheckRequiredFields
		{
			get
			{
				return this.m_checkRequiredFields;
			}
			set
			{
				this.m_checkRequiredFields = value;
			}
		}

		// Token: 0x17003F0A RID: 16138
		// (get) Token: 0x0600CF9F RID: 53151 RVA: 0x0052B10D File Offset: 0x0052930D
		// (set) Token: 0x0600CFA0 RID: 53152 RVA: 0x0052B115 File Offset: 0x00529315
		[ClientCallable]
		public Dictionary<string, object> FieldValues { get; set; }

		// Token: 0x040084CF RID: 33999
		private byte[] m_content;

		// Token: 0x040084D0 RID: 34000
		private Stream m_contentStream;

		// Token: 0x040084D1 RID: 34001
		private string m_etagMatch;

		// Token: 0x040084D2 RID: 34002
		private bool m_checkRequiredFields;
	}
}
