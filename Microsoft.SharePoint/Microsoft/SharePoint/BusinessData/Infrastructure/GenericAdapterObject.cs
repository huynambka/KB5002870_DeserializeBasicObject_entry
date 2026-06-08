using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.BusinessData;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003604 RID: 13828
	internal sealed class GenericAdapterObject : IDictionary, ICollection, IEnumerable, IDataRecord
	{
		// Token: 0x060202A6 RID: 131750 RVA: 0x00B25FAD File Offset: 0x00B241AD
		internal GenericAdapterObject(int initialCapacity)
		{
			if (initialCapacity < 10)
			{
				this.keys = new List<string>(initialCapacity);
				this.values = new List<object>(initialCapacity);
				return;
			}
			this.hash = new Dictionary<string, object>(initialCapacity);
		}

		// Token: 0x1700A4D5 RID: 42197
		internal object this[string key]
		{
			get
			{
				if (this.hash == null)
				{
					for (int i = 0; i < this.keys.Count; i++)
					{
						if (this.keys[i].Equals(key))
						{
							return this.values[i];
						}
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAdapterObject_NoSuchColumn"), new object[] { key }));
				}
				object obj = null;
				if (this.hash.TryGetValue(key, out obj))
				{
					return obj;
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DbAdapterObject_NoSuchColumn"), new object[] { key }));
			}
			set
			{
				if (this.hash == null)
				{
					for (int i = 0; i < this.keys.Count; i++)
					{
						if (this.keys[i].Equals(key))
						{
							this.values[i] = value;
							return;
						}
					}
					this.keys.Add(key);
					this.values.Add(value);
					return;
				}
				this.hash[key] = value;
			}
		}

		// Token: 0x060202A9 RID: 131753 RVA: 0x00B2610B File Offset: 0x00B2430B
		void IDictionary.Add(object key, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202AA RID: 131754 RVA: 0x00B26112 File Offset: 0x00B24312
		void IDictionary.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202AB RID: 131755 RVA: 0x00B2611C File Offset: 0x00B2431C
		bool IDictionary.Contains(object key)
		{
			if (this.hash != null)
			{
				return this.hash.ContainsKey((string)key);
			}
			foreach (string text in this.keys)
			{
				if (text.Equals(key))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060202AC RID: 131756 RVA: 0x00B2618C File Offset: 0x00B2438C
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A4D6 RID: 42198
		// (get) Token: 0x060202AD RID: 131757 RVA: 0x00B26193 File Offset: 0x00B24393
		bool IDictionary.IsFixedSize
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700A4D7 RID: 42199
		// (get) Token: 0x060202AE RID: 131758 RVA: 0x00B2619A File Offset: 0x00B2439A
		bool IDictionary.IsReadOnly
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700A4D8 RID: 42200
		// (get) Token: 0x060202AF RID: 131759 RVA: 0x00B261A1 File Offset: 0x00B243A1
		ICollection IDictionary.Keys
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060202B0 RID: 131760 RVA: 0x00B261A8 File Offset: 0x00B243A8
		void IDictionary.Remove(object key)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A4D9 RID: 42201
		// (get) Token: 0x060202B1 RID: 131761 RVA: 0x00B261AF File Offset: 0x00B243AF
		ICollection IDictionary.Values
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700A4DA RID: 42202
		object IDictionary.this[object key]
		{
			get
			{
				return this[key.ToString()];
			}
			set
			{
				this[key.ToString()] = value;
			}
		}

		// Token: 0x060202B4 RID: 131764 RVA: 0x00B261D3 File Offset: 0x00B243D3
		void ICollection.CopyTo(Array array, int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A4DB RID: 42203
		// (get) Token: 0x060202B5 RID: 131765 RVA: 0x00B261DA File Offset: 0x00B243DA
		public int Count
		{
			get
			{
				if (this.hash != null)
				{
					return this.hash.Count;
				}
				return this.keys.Count;
			}
		}

		// Token: 0x1700A4DC RID: 42204
		// (get) Token: 0x060202B6 RID: 131766 RVA: 0x00B261FB File Offset: 0x00B243FB
		bool ICollection.IsSynchronized
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700A4DD RID: 42205
		// (get) Token: 0x060202B7 RID: 131767 RVA: 0x00B26202 File Offset: 0x00B24402
		object ICollection.SyncRoot
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060202B8 RID: 131768 RVA: 0x00B26209 File Offset: 0x00B24409
		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A4DE RID: 42206
		// (get) Token: 0x060202B9 RID: 131769 RVA: 0x00B26210 File Offset: 0x00B24410
		int IDataRecord.FieldCount
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x060202BA RID: 131770 RVA: 0x00B26218 File Offset: 0x00B24418
		bool IDataRecord.GetBoolean(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202BB RID: 131771 RVA: 0x00B2621F File Offset: 0x00B2441F
		byte IDataRecord.GetByte(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202BC RID: 131772 RVA: 0x00B26226 File Offset: 0x00B24426
		long IDataRecord.GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202BD RID: 131773 RVA: 0x00B2622D File Offset: 0x00B2442D
		char IDataRecord.GetChar(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202BE RID: 131774 RVA: 0x00B26234 File Offset: 0x00B24434
		long IDataRecord.GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202BF RID: 131775 RVA: 0x00B2623B File Offset: 0x00B2443B
		IDataReader IDataRecord.GetData(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C0 RID: 131776 RVA: 0x00B26242 File Offset: 0x00B24442
		string IDataRecord.GetDataTypeName(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C1 RID: 131777 RVA: 0x00B26249 File Offset: 0x00B24449
		DateTime IDataRecord.GetDateTime(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C2 RID: 131778 RVA: 0x00B26250 File Offset: 0x00B24450
		decimal IDataRecord.GetDecimal(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C3 RID: 131779 RVA: 0x00B26257 File Offset: 0x00B24457
		double IDataRecord.GetDouble(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C4 RID: 131780 RVA: 0x00B2625E File Offset: 0x00B2445E
		Type IDataRecord.GetFieldType(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C5 RID: 131781 RVA: 0x00B26265 File Offset: 0x00B24465
		float IDataRecord.GetFloat(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C6 RID: 131782 RVA: 0x00B2626C File Offset: 0x00B2446C
		Guid IDataRecord.GetGuid(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C7 RID: 131783 RVA: 0x00B26273 File Offset: 0x00B24473
		short IDataRecord.GetInt16(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C8 RID: 131784 RVA: 0x00B2627A File Offset: 0x00B2447A
		int IDataRecord.GetInt32(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202C9 RID: 131785 RVA: 0x00B26281 File Offset: 0x00B24481
		long IDataRecord.GetInt64(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202CA RID: 131786 RVA: 0x00B26288 File Offset: 0x00B24488
		string IDataRecord.GetName(int i)
		{
			if (this.hash == null)
			{
				return this.keys[i];
			}
			string text = string.Empty;
			foreach (string text2 in this.hash.Keys)
			{
				if (i == 0)
				{
					text = text2;
					break;
				}
				i--;
			}
			return text;
		}

		// Token: 0x060202CB RID: 131787 RVA: 0x00B262FC File Offset: 0x00B244FC
		int IDataRecord.GetOrdinal(string name)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202CC RID: 131788 RVA: 0x00B26303 File Offset: 0x00B24503
		string IDataRecord.GetString(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202CD RID: 131789 RVA: 0x00B2630C File Offset: 0x00B2450C
		object IDataRecord.GetValue(int i)
		{
			if (this.hash == null)
			{
				return this.values[i];
			}
			foreach (object obj in this.hash.Values)
			{
				if (i == 0)
				{
					return obj;
				}
				i--;
			}
			return null;
		}

		// Token: 0x060202CE RID: 131790 RVA: 0x00B2637C File Offset: 0x00B2457C
		int IDataRecord.GetValues(object[] valuesArray)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060202CF RID: 131791 RVA: 0x00B26383 File Offset: 0x00B24583
		bool IDataRecord.IsDBNull(int i)
		{
			throw new NotSupportedException();
		}

		// Token: 0x1700A4DF RID: 42207
		object IDataRecord.this[int i]
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700A4E0 RID: 42208
		object IDataRecord.this[string name]
		{
			get
			{
				return this[name];
			}
		}

		// Token: 0x0401A4C5 RID: 107717
		private const int threshold = 10;

		// Token: 0x0401A4C6 RID: 107718
		private IList<object> values;

		// Token: 0x0401A4C7 RID: 107719
		private IList<string> keys;

		// Token: 0x0401A4C8 RID: 107720
		private IDictionary<string, object> hash;
	}
}
