using System;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000271 RID: 625
	internal sealed class SPActivityToken : ActivityToken
	{
		// Token: 0x06001FD8 RID: 8152 RVA: 0x001D4F5E File Offset: 0x001D315E
		internal SPActivityToken()
		{
			this.m_activityTime = SPActivityAccessor.InvalidActivityTime;
			this.m_activityId = SPActivityAccessor.InvalidActivityId;
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x001D4F7C File Offset: 0x001D317C
		internal SPActivityToken(string token)
			: this()
		{
			this.ParseToken(token);
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x001D4F8B File Offset: 0x001D318B
		internal SPActivityToken(SPActivity activity)
		{
			this.m_activityTime = activity.Time;
			this.m_activityId = activity.Id;
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x001D4FAB File Offset: 0x001D31AB
		internal SPActivityToken(DateTime time, long id)
		{
			this.m_activityTime = time;
			this.m_activityId = id;
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x001D4FC1 File Offset: 0x001D31C1
		public override object ActivityIdStart
		{
			get
			{
				return this.m_activityId;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x001D4FCE File Offset: 0x001D31CE
		public override DateTime ActivityTimeStart
		{
			get
			{
				return this.m_activityTime;
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x001D4FD8 File Offset: 0x001D31D8
		public override string ToString()
		{
			byte[] bytes = BitConverter.GetBytes(this.m_activityTime.ToBinary());
			byte[] bytes2 = BitConverter.GetBytes(this.m_activityId);
			return Convert.ToBase64String(bytes.Concat<byte>(bytes2).ToArray<byte>());
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x001D5018 File Offset: 0x001D3218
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
				this.m_activityId = BitConverter.ToInt64(array2, 0);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20300752U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not generate token object from string", new object[] { ex.ToString() });
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x001D50AC File Offset: 0x001D32AC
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
					if (array != null && array.Length == 16)
					{
						DateTime.FromBinary(BitConverter.ToInt64(array, 0));
						byte[] array2 = array.Skip<byte>(8).ToArray<byte>();
						BitConverter.ToInt64(array2, 0);
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21500234U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "Could not generate SPActivityToken object from string. Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return flag;
		}

		// Token: 0x040015A6 RID: 5542
		private DateTime m_activityTime;

		// Token: 0x040015A7 RID: 5543
		private long m_activityId;
	}
}
