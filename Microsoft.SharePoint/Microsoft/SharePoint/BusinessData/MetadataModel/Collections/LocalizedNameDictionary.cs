using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200364D RID: 13901
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	internal sealed class LocalizedNameDictionary : MarshalByRefObject, ILocalizedNameDictionary, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<int, string>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<int, string>>, IEnumerable<KeyValuePair<int, string>>, IEnumerable
	{
		// Token: 0x06020459 RID: 132185 RVA: 0x00B2E9C6 File Offset: 0x00B2CBC6
		internal void Set(int lcid, string value)
		{
			if (this.dictionary == null)
			{
				this.dictionary = new HybridDictionary(1);
			}
			this.dictionary[lcid] = value;
		}

		// Token: 0x0602045A RID: 132186 RVA: 0x00B2E9EE File Offset: 0x00B2CBEE
		public bool ContainsKey(int key)
		{
			return this.dictionary != null && this.dictionary.Contains(key);
		}

		// Token: 0x1700A528 RID: 42280
		// (get) Token: 0x0602045B RID: 132187 RVA: 0x00B2EA0C File Offset: 0x00B2CC0C
		public ICollection<int> Keys
		{
			get
			{
				if (this.dictionary == null)
				{
					return new int[0];
				}
				int[] array = new int[this.dictionary.Count];
				int num = 0;
				foreach (object obj in this.dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					array[num++] = (int)dictionaryEntry.Key;
				}
				return array;
			}
		}

		// Token: 0x0602045C RID: 132188 RVA: 0x00B2EA98 File Offset: 0x00B2CC98
		public bool TryGetValue(int key, out string value)
		{
			if (this.dictionary == null)
			{
				value = null;
				return false;
			}
			if (this.dictionary.Contains(key))
			{
				value = (string)this.dictionary[key];
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x1700A529 RID: 42281
		// (get) Token: 0x0602045D RID: 132189 RVA: 0x00B2EAD8 File Offset: 0x00B2CCD8
		public ICollection<string> Values
		{
			get
			{
				if (this.dictionary == null)
				{
					return new string[0];
				}
				string[] array = new string[this.dictionary.Count];
				int num = 0;
				foreach (object obj in this.dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					array[num++] = (string)dictionaryEntry.Value;
				}
				return array;
			}
		}

		// Token: 0x1700A52A RID: 42282
		public string this[int key]
		{
			get
			{
				if (this.dictionary == null)
				{
					return null;
				}
				return (string)this.dictionary[key];
			}
		}

		// Token: 0x0602045F RID: 132191 RVA: 0x00B2EB86 File Offset: 0x00B2CD86
		public bool Contains(KeyValuePair<int, string> item)
		{
			return this.dictionary != null && string.Compare(item.Value, (string)this.dictionary[item.Key], StringComparison.Ordinal) == 0;
		}

		// Token: 0x06020460 RID: 132192 RVA: 0x00B2EBC0 File Offset: 0x00B2CDC0
		public void CopyTo(KeyValuePair<int, string>[] array, int arrayIndex)
		{
			if (this.dictionary == null)
			{
				return;
			}
			foreach (object obj in this.dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				array[arrayIndex++] = new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
			}
		}

		// Token: 0x1700A52B RID: 42283
		// (get) Token: 0x06020461 RID: 132193 RVA: 0x00B2EC4C File Offset: 0x00B2CE4C
		public int Count
		{
			get
			{
				if (this.dictionary == null)
				{
					return 0;
				}
				return this.dictionary.Count;
			}
		}

		// Token: 0x1700A52C RID: 42284
		KeyValuePair<int, string> Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<int, string>>.this[int index]
		{
			get
			{
				if (this.dictionary == null)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				foreach (object obj in this.dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (index == 0)
					{
						return new KeyValuePair<int, string>((int)dictionaryEntry.Key, (string)dictionaryEntry.Value);
					}
					index--;
				}
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06020463 RID: 132195 RVA: 0x00B2ED0C File Offset: 0x00B2CF0C
		public IEnumerator<KeyValuePair<int, string>> GetEnumerator()
		{
			if (this.dictionary == null)
			{
				this.dictionary = new HybridDictionary(2);
			}
			return new LocalizedNameEnumerator(this.dictionary.GetEnumerator());
		}

		// Token: 0x06020464 RID: 132196 RVA: 0x00B2ED32 File Offset: 0x00B2CF32
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.dictionary == null)
			{
				this.dictionary = new HybridDictionary(2);
			}
			return this.dictionary.GetEnumerator();
		}

		// Token: 0x0401A58B RID: 107915
		private HybridDictionary dictionary;
	}
}
