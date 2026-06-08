using System;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F2B RID: 7979
	internal class SPUserActionToken
	{
		// Token: 0x17005F75 RID: 24437
		// (get) Token: 0x06013C5F RID: 80991 RVA: 0x007AB119 File Offset: 0x007A9319
		// (set) Token: 0x06013C60 RID: 80992 RVA: 0x007AB121 File Offset: 0x007A9321
		public int Id { get; private set; }

		// Token: 0x17005F76 RID: 24438
		// (get) Token: 0x06013C61 RID: 80993 RVA: 0x007AB12A File Offset: 0x007A932A
		// (set) Token: 0x06013C62 RID: 80994 RVA: 0x007AB132 File Offset: 0x007A9332
		public DateTime Time { get; private set; }

		// Token: 0x06013C63 RID: 80995 RVA: 0x007AB13B File Offset: 0x007A933B
		public SPUserActionToken(SPUserAction action)
		{
			this.Id = action.Principal.PrincipalId;
			this.Time = action.Time;
		}

		// Token: 0x06013C64 RID: 80996 RVA: 0x007AB160 File Offset: 0x007A9360
		public SPUserActionToken(int id, DateTime time)
		{
			this.Id = id;
			this.Time = time;
		}

		// Token: 0x06013C65 RID: 80997 RVA: 0x007AB176 File Offset: 0x007A9376
		private SPUserActionToken()
		{
		}

		// Token: 0x06013C66 RID: 80998 RVA: 0x007AB180 File Offset: 0x007A9380
		public override string ToString()
		{
			byte[] bytes = BitConverter.GetBytes(this.Id);
			byte[] bytes2 = BitConverter.GetBytes(this.Time.ToBinary());
			return Convert.ToBase64String(bytes.Concat<byte>(bytes2).ToArray<byte>());
		}

		// Token: 0x06013C67 RID: 80999 RVA: 0x007AB1C0 File Offset: 0x007A93C0
		public static SPUserActionToken FromString(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return null;
			}
			SPUserActionToken spuserActionToken = null;
			try
			{
				byte[] array = Convert.FromBase64String(token);
				int num = BitConverter.ToInt32(array, 0);
				DateTime dateTime = DateTime.FromBinary(BitConverter.ToInt64(array, 4));
				spuserActionToken = new SPUserActionToken
				{
					Id = num,
					Time = dateTime
				};
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654285U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not generate token object from string. {0}", new object[] { ex });
			}
			return spuserActionToken;
		}
	}
}
