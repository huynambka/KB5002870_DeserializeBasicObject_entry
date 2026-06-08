using System;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001478 RID: 5240
	[ClientCallableType(Name = "FileCreationInformation", ServerTypeId = "{f5c8173c-cae6-4469-a7af-3879ca3c617c}", ValueObject = true)]
	internal class SPFileCreationInformation
	{
		// Token: 0x1700409B RID: 16539
		// (get) Token: 0x0600D3C5 RID: 54213 RVA: 0x00541A0D File Offset: 0x0053FC0D
		// (set) Token: 0x0600D3C6 RID: 54214 RVA: 0x00541A15 File Offset: 0x0053FC15
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinLength, Value = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)]
		public string Url
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x1700409C RID: 16540
		// (get) Token: 0x0600D3C7 RID: 54215 RVA: 0x00541A1E File Offset: 0x0053FC1E
		// (set) Token: 0x0600D3C8 RID: 54216 RVA: 0x00541A26 File Offset: 0x0053FC26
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

		// Token: 0x1700409D RID: 16541
		// (get) Token: 0x0600D3C9 RID: 54217 RVA: 0x00541A2F File Offset: 0x0053FC2F
		// (set) Token: 0x0600D3CA RID: 54218 RVA: 0x00541A37 File Offset: 0x0053FC37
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

		// Token: 0x1700409E RID: 16542
		// (get) Token: 0x0600D3CB RID: 54219 RVA: 0x00541A40 File Offset: 0x0053FC40
		// (set) Token: 0x0600D3CC RID: 54220 RVA: 0x00541A48 File Offset: 0x0053FC48
		[ClientCallable]
		public bool Overwrite { get; set; }

		// Token: 0x04008651 RID: 34385
		private string m_url;

		// Token: 0x04008652 RID: 34386
		private byte[] m_content;

		// Token: 0x04008653 RID: 34387
		private Stream m_contentStream;
	}
}
