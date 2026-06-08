using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002148 RID: 8520
	public class ByteArrayComparer : IEqualityComparer<byte[]>
	{
		// Token: 0x17006411 RID: 25617
		// (get) Token: 0x06014DB8 RID: 85432 RVA: 0x00809E10 File Offset: 0x00808010
		public static ByteArrayComparer Comparer
		{
			get
			{
				if (ByteArrayComparer._comparer == null)
				{
					ByteArrayComparer._comparer = new ByteArrayComparer();
				}
				return ByteArrayComparer._comparer;
			}
		}

		// Token: 0x06014DB9 RID: 85433 RVA: 0x00809E28 File Offset: 0x00808028
		public bool Equals(byte[] left, byte[] right)
		{
			if (left == null || right == null)
			{
				return left == right;
			}
			return left.SequenceEqual<byte>(right);
		}

		// Token: 0x06014DBA RID: 85434 RVA: 0x00809E3F File Offset: 0x0080803F
		public int GetHashCode(byte[] key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return key.Sum<byte>((byte b) => (int)b);
		}

		// Token: 0x0400D942 RID: 55618
		private static ByteArrayComparer _comparer;
	}
}
