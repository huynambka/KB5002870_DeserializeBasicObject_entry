using System;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A7 RID: 13223
	internal class ThrottlingState
	{
		// Token: 0x17009FEC RID: 40940
		// (get) Token: 0x0601EF5F RID: 126815 RVA: 0x00AAC16A File Offset: 0x00AAA36A
		// (set) Token: 0x0601EF60 RID: 126816 RVA: 0x00AAC172 File Offset: 0x00AAA372
		internal int RetriedTimes { get; private set; }

		// Token: 0x0601EF61 RID: 126817 RVA: 0x00AAC17B File Offset: 0x00AAA37B
		internal ThrottlingState(int retriedTimes)
		{
			this.RetriedTimes = retriedTimes;
		}

		// Token: 0x0601EF62 RID: 126818 RVA: 0x00AAC18A File Offset: 0x00AAA38A
		internal static ThrottlingState GetDefault()
		{
			return new ThrottlingState(0);
		}

		// Token: 0x0601EF63 RID: 126819 RVA: 0x00AAC192 File Offset: 0x00AAA392
		internal ThrottlingState NextThrottlingState()
		{
			return new ThrottlingState(this.RetriedTimes + 1);
		}

		// Token: 0x0601EF64 RID: 126820 RVA: 0x00AAC1A4 File Offset: 0x00AAA3A4
		internal string Serialize()
		{
			string text;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
					{
						binaryWriter.Write(1);
						binaryWriter.Write(this.RetriedTimes);
					}
					text = Convert.ToBase64String(memoryStream.ToArray());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20709460U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|Serialize|Exception:{0}", new object[] { ex.ToString() });
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0601EF65 RID: 126821 RVA: 0x00AAC254 File Offset: 0x00AAA454
		internal static ThrottlingState DeserializeThrottlingState(string src)
		{
			if (string.IsNullOrEmpty(src))
			{
				return ThrottlingState.GetDefault();
			}
			ThrottlingState throttlingState;
			try
			{
				using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(src)))
				{
					using (BinaryReader binaryReader = new BinaryReader(memoryStream))
					{
						int num = binaryReader.ReadInt32();
						if (num != 1)
						{
							ULS.SendTraceTag(20709461U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|DeserializeThrottlingState: Version number mismatched.");
							throttlingState = ThrottlingState.GetDefault();
						}
						else
						{
							int num2 = binaryReader.ReadInt32();
							throttlingState = new ThrottlingState(num2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20709462U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "ThrottlingState|DeserializeThrottlingState|Exception:{0}", new object[] { ex.ToString() });
				throttlingState = ThrottlingState.GetDefault();
			}
			return throttlingState;
		}

		// Token: 0x040198EA RID: 104682
		private const int c_version = 1;

		// Token: 0x040198EB RID: 104683
		private const int c_defaultRetriedTimes = 0;
	}
}
