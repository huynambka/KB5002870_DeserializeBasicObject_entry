using System;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001FF RID: 511
	internal sealed class ClientActivityToken : ActivityToken
	{
		// Token: 0x06001C35 RID: 7221 RVA: 0x001C54AB File Offset: 0x001C36AB
		internal ClientActivityToken()
		{
			this.m_activityTime = ClientActivityAccessor.InvalidActivityTime;
			this.m_activityId = ClientActivityAccessor.InvalidActivityId;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x001C54C9 File Offset: 0x001C36C9
		internal ClientActivityToken(string token)
			: this()
		{
			this.ParseToken(token);
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x001C54D8 File Offset: 0x001C36D8
		internal ClientActivityToken(DateTime time, string id)
		{
			this.m_activityTime = time;
			this.m_activityId = id;
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x001C54EE File Offset: 0x001C36EE
		internal ClientActivityToken(DateTime time)
			: this()
		{
			this.m_activityTime = time;
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06001C39 RID: 7225 RVA: 0x001C54FD File Offset: 0x001C36FD
		public override object ActivityIdStart
		{
			get
			{
				return this.m_activityId;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06001C3A RID: 7226 RVA: 0x001C5505 File Offset: 0x001C3705
		public override DateTime ActivityTimeStart
		{
			get
			{
				return this.m_activityTime;
			}
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x001C5510 File Offset: 0x001C3710
		public override string ToString()
		{
			byte[] bytes = BitConverter.GetBytes(this.m_activityTime.ToBinary());
			byte[] bytes2 = Encoding.UTF8.GetBytes(this.m_activityId);
			return Convert.ToBase64String(bytes.Concat<byte>(bytes2).ToArray<byte>());
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x001C5554 File Offset: 0x001C3754
		internal static bool IsValid(ref string token, bool isUrlSafe)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(token))
			{
				try
				{
					if (isUrlSafe)
					{
						token = ActivityUtils.FromUrlSafe(token);
					}
					byte[] array = Convert.FromBase64String(token);
					if (array != null && array.Length == 44)
					{
						DateTime.FromBinary(BitConverter.ToInt64(array, 0));
						byte[] array2 = array.Skip<byte>(8).ToArray<byte>();
						Encoding.UTF8.GetString(array2);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35726995U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Could not generate SPActivityToken object from string. Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return flag;
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x001C55F4 File Offset: 0x001C37F4
		private void ParseToken(string token)
		{
			try
			{
				if (string.IsNullOrEmpty(token))
				{
					throw new ArgumentNullException("token");
				}
				byte[] array = Convert.FromBase64String(token);
				this.m_activityTime = DateTime.FromBinary(BitConverter.ToInt64(array, 0));
				byte[] array2 = array.Skip<byte>(8).ToArray<byte>();
				this.m_activityId = Encoding.UTF8.GetString(array2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726996U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not generate token object from string", new object[] { ex.ToString() });
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04001375 RID: 4981
		private DateTime m_activityTime;

		// Token: 0x04001376 RID: 4982
		private string m_activityId;
	}
}
