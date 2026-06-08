using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001660 RID: 5728
	[ClientCallableType(ServerTypeId = "{85614AD4-7A40-49E0-B272-6D1807DBFCC6}", ValueObject = true, Name = "EncryptionOption")]
	[SubsetCallableType]
	public class EncryptionOption
	{
		// Token: 0x17004712 RID: 18194
		// (get) Token: 0x0600E8B9 RID: 59577 RVA: 0x005B1D9B File Offset: 0x005AFF9B
		// (set) Token: 0x0600E8B8 RID: 59576 RVA: 0x005B1D85 File Offset: 0x005AFF85
		[ClientCallable]
		public byte[] AES256CBCKey
		{
			get
			{
				return this._key;
			}
			set
			{
				if (value.Length != 32)
				{
					throw new ArgumentOutOfRangeException();
				}
				this._key = value;
			}
		}

		// Token: 0x0400925F RID: 37471
		private byte[] _key;
	}
}
