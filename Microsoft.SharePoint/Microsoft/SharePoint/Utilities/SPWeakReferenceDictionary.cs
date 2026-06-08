using System;
using System.Collections;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002157 RID: 8535
	internal sealed class SPWeakReferenceDictionary<TKey, TValue> where TValue : class
	{
		// Token: 0x06014DED RID: 85485 RVA: 0x0080A2D3 File Offset: 0x008084D3
		public SPWeakReferenceDictionary(int capacity)
		{
			this.m_Capacity = capacity;
			this.m_Hashtable = new Hashtable(capacity);
		}

		// Token: 0x17006421 RID: 25633
		// (get) Token: 0x06014DEE RID: 85486 RVA: 0x0080A2EE File Offset: 0x008084EE
		public int Count
		{
			get
			{
				return this.m_Hashtable.Count;
			}
		}

		// Token: 0x17006422 RID: 25634
		// (get) Token: 0x06014DEF RID: 85487 RVA: 0x0080A2FB File Offset: 0x008084FB
		public int Capacity
		{
			get
			{
				return this.m_Capacity;
			}
		}

		// Token: 0x06014DF0 RID: 85488 RVA: 0x0080A304 File Offset: 0x00808504
		public bool TryGetValue(TKey key, out TValue value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			WeakReference weakReference = (WeakReference)this.m_Hashtable[key];
			bool flag;
			if (weakReference != null)
			{
				value = (TValue)((object)weakReference.Target);
				flag = value != null;
			}
			else
			{
				value = default(TValue);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014DF1 RID: 85489 RVA: 0x0080A370 File Offset: 0x00808570
		public void Add(TKey key, TValue value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.m_Hashtable[new SPWeakReferenceDictionary<TKey, TValue>.SPWeakReferenceKey(key)] = new WeakReference(value);
			GC.KeepAlive(key);
		}

		// Token: 0x0400D955 RID: 55637
		private Hashtable m_Hashtable;

		// Token: 0x0400D956 RID: 55638
		private int m_Capacity;

		// Token: 0x02002158 RID: 8536
		private sealed class SPWeakReferenceKey : WeakReference
		{
			// Token: 0x06014DF2 RID: 85490 RVA: 0x0080A3CF File Offset: 0x008085CF
			public SPWeakReferenceKey(object target)
				: base(target)
			{
				if (target == null)
				{
					throw new ArgumentNullException("target");
				}
				this.hashCode = target.GetHashCode();
			}

			// Token: 0x06014DF3 RID: 85491 RVA: 0x0080A3F2 File Offset: 0x008085F2
			public override int GetHashCode()
			{
				return this.hashCode;
			}

			// Token: 0x06014DF4 RID: 85492 RVA: 0x0080A3FA File Offset: 0x008085FA
			public override bool Equals(object o)
			{
				return object.ReferenceEquals(o, this) || object.Equals(o, this.Target);
			}

			// Token: 0x0400D957 RID: 55639
			private int hashCode;
		}
	}
}
