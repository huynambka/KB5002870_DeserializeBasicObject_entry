using System;
using System.Collections;

namespace Microsoft.SharePoint
{
	// Token: 0x0200129B RID: 4763
	internal class SPAttachmentsEnumerator : IEnumerator
	{
		// Token: 0x0600BCA6 RID: 48294 RVA: 0x004C7F61 File Offset: 0x004C6161
		internal SPAttachmentsEnumerator(IEnumerator enumerator)
		{
			this.m_Enum = enumerator;
		}

		// Token: 0x1700386F RID: 14447
		// (get) Token: 0x0600BCA7 RID: 48295 RVA: 0x004C7F70 File Offset: 0x004C6170
		public object Current
		{
			get
			{
				return SPResourcePath.GetDecodedUrlOrDefault(((SPAttachment)this.m_Enum.Current).FileName);
			}
		}

		// Token: 0x0600BCA8 RID: 48296 RVA: 0x004C7F8C File Offset: 0x004C618C
		public bool MoveNext()
		{
			return this.m_Enum.MoveNext();
		}

		// Token: 0x0600BCA9 RID: 48297 RVA: 0x004C7F99 File Offset: 0x004C6199
		public void Reset()
		{
			this.m_Enum.Reset();
		}

		// Token: 0x04006F50 RID: 28496
		private IEnumerator m_Enum;
	}
}
