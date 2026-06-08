using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007CF RID: 1999
	internal abstract class SPCache<K, V>
	{
		// Token: 0x17001589 RID: 5513
		internal V this[K key]
		{
			get
			{
				if (!this.Enabled)
				{
					return default(V);
				}
				return this.GetValue(key);
			}
			set
			{
				if (!this.Enabled)
				{
					return;
				}
				this.SetValue(key, value);
			}
		}

		// Token: 0x06004E95 RID: 20117 RVA: 0x00261C23 File Offset: 0x0025FE23
		internal bool Remove(K key)
		{
			return this.Enabled && this.RemoveByKey(key);
		}

		// Token: 0x06004E96 RID: 20118
		internal abstract bool Invalidate(K key);

		// Token: 0x06004E97 RID: 20119
		protected abstract V GetValue(K key);

		// Token: 0x06004E98 RID: 20120
		protected abstract void SetValue(K key, V value);

		// Token: 0x06004E99 RID: 20121
		protected abstract bool RemoveByKey(K key);

		// Token: 0x04002FF4 RID: 12276
		internal bool Enabled;
	}
}
