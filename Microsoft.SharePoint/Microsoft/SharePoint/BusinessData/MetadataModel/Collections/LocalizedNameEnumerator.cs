using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364E RID: 13902
	internal class LocalizedNameEnumerator : MarshalByRefObject, IEnumerator<KeyValuePair<int, string>>, IDisposable, IEnumerator
	{
		// Token: 0x06020465 RID: 132197 RVA: 0x00B2ED53 File Offset: 0x00B2CF53
		internal LocalizedNameEnumerator(IEnumerator dictionaryEntryEnumerator)
		{
			this.dictionaryEntryEnumerator = dictionaryEntryEnumerator;
		}

		// Token: 0x1700A52D RID: 42285
		// (get) Token: 0x06020466 RID: 132198 RVA: 0x00B2ED64 File Offset: 0x00B2CF64
		public KeyValuePair<int, string> Current
		{
			get
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)this.dictionaryEntryEnumerator.Current;
				return new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
		}

		// Token: 0x06020467 RID: 132199 RVA: 0x00B2ED9F File Offset: 0x00B2CF9F
		public void Dispose()
		{
		}

		// Token: 0x1700A52E RID: 42286
		// (get) Token: 0x06020468 RID: 132200 RVA: 0x00B2EDA4 File Offset: 0x00B2CFA4
		object IEnumerator.Current
		{
			get
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)this.dictionaryEntryEnumerator.Current;
				return new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
		}

		// Token: 0x06020469 RID: 132201 RVA: 0x00B2EDE4 File Offset: 0x00B2CFE4
		public bool MoveNext()
		{
			return this.dictionaryEntryEnumerator.MoveNext();
		}

		// Token: 0x0602046A RID: 132202 RVA: 0x00B2EDF1 File Offset: 0x00B2CFF1
		public void Reset()
		{
			this.dictionaryEntryEnumerator.Reset();
		}

		// Token: 0x0401A58C RID: 107916
		private IEnumerator dictionaryEntryEnumerator;
	}
}
