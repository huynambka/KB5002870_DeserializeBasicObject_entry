using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001433 RID: 5171
	internal sealed class SPFileBITSStreamInfo
	{
		// Token: 0x17003EC9 RID: 16073
		// (get) Token: 0x0600CF1A RID: 53018 RVA: 0x0052A931 File Offset: 0x00528B31
		// (set) Token: 0x0600CF1B RID: 53019 RVA: 0x0052A939 File Offset: 0x00528B39
		public Guid ParentDocId { get; private set; }

		// Token: 0x17003ECA RID: 16074
		// (get) Token: 0x0600CF1C RID: 53020 RVA: 0x0052A942 File Offset: 0x00528B42
		// (set) Token: 0x0600CF1D RID: 53021 RVA: 0x0052A94A File Offset: 0x00528B4A
		public SPResourcePath Name { get; private set; }

		// Token: 0x17003ECB RID: 16075
		// (get) Token: 0x0600CF1E RID: 53022 RVA: 0x0052A953 File Offset: 0x00528B53
		// (set) Token: 0x0600CF1F RID: 53023 RVA: 0x0052A95B File Offset: 0x00528B5B
		public Guid BITSSessionID { get; private set; }

		// Token: 0x17003ECC RID: 16076
		// (get) Token: 0x0600CF20 RID: 53024 RVA: 0x0052A964 File Offset: 0x00528B64
		// (set) Token: 0x0600CF21 RID: 53025 RVA: 0x0052A96C File Offset: 0x00528B6C
		public string OriginalETag { get; private set; }

		// Token: 0x17003ECD RID: 16077
		// (get) Token: 0x0600CF22 RID: 53026 RVA: 0x0052A975 File Offset: 0x00528B75
		// (set) Token: 0x0600CF23 RID: 53027 RVA: 0x0052A97D File Offset: 0x00528B7D
		public string FinalETag { get; private set; }

		// Token: 0x17003ECE RID: 16078
		// (get) Token: 0x0600CF24 RID: 53028 RVA: 0x0052A986 File Offset: 0x00528B86
		// (set) Token: 0x0600CF25 RID: 53029 RVA: 0x0052A98E File Offset: 0x00528B8E
		public byte[] StreamHash { get; private set; }

		// Token: 0x17003ECF RID: 16079
		// (get) Token: 0x0600CF26 RID: 53030 RVA: 0x0052A997 File Offset: 0x00528B97
		// (set) Token: 0x0600CF27 RID: 53031 RVA: 0x0052A99F File Offset: 0x00528B9F
		public long OriginalLength { get; private set; }

		// Token: 0x17003ED0 RID: 16080
		// (get) Token: 0x0600CF28 RID: 53032 RVA: 0x0052A9A8 File Offset: 0x00528BA8
		// (set) Token: 0x0600CF29 RID: 53033 RVA: 0x0052A9B0 File Offset: 0x00528BB0
		public bool Decrypted { get; private set; }

		// Token: 0x17003ED1 RID: 16081
		// (get) Token: 0x0600CF2A RID: 53034 RVA: 0x0052A9B9 File Offset: 0x00528BB9
		// (set) Token: 0x0600CF2B RID: 53035 RVA: 0x0052A9C1 File Offset: 0x00528BC1
		internal bool EmitV2 { get; set; }

		// Token: 0x17003ED2 RID: 16082
		// (get) Token: 0x0600CF2C RID: 53036 RVA: 0x0052A9CA File Offset: 0x00528BCA
		public byte[] XorHash
		{
			get
			{
				return SPFile.GetHashFromStreamHash(this.StreamHash);
			}
		}

		// Token: 0x0600CF2D RID: 53037 RVA: 0x0052A9D8 File Offset: 0x00528BD8
		public SPFileBITSStreamInfo(Guid ParentDocId, SPResourcePath Name, Guid BITSSessionID, string OriginalETag, string FinalETag, byte[] StreamHash, long OriginalLength, bool Decrypted)
		{
			this.ParentDocId = ParentDocId;
			this.Name = Name;
			this.BITSSessionID = BITSSessionID;
			this.OriginalETag = OriginalETag;
			this.FinalETag = FinalETag;
			this.StreamHash = StreamHash;
			this.OriginalLength = OriginalLength;
			this.Decrypted = Decrypted;
		}

		// Token: 0x0600CF2E RID: 53038 RVA: 0x0052AA28 File Offset: 0x00528C28
		public static SPFileBITSStreamInfo FromString(string propStr)
		{
			string[] array = propStr.Split(new string[] { ";#" }, StringSplitOptions.None);
			if (array.Length < 8)
			{
				ULS.SendTraceTag(9188443U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString - unexpected format");
				return null;
			}
			int num;
			if (!int.TryParse(array[0], out num) || (num != 1 && num != 2))
			{
				ULS.SendTraceTag(9188444U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString - invalid version: {0}", new object[] { array[0] });
				return null;
			}
			Guid guid;
			if (!Guid.TryParse(array[1], out guid))
			{
				ULS.SendTraceTag(9188445U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the ParentId: {0}", new object[] { array[1] });
				return null;
			}
			string text = array[2];
			Guid guid2;
			if (!Guid.TryParse(array[3], out guid2))
			{
				ULS.SendTraceTag(9188446U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the BITSSessionId: {0}", new object[] { array[3] });
				return null;
			}
			string text2 = array[4];
			string text3 = array[5];
			byte[] array2 = SPUtility.HexStringToByteArray(array[6]);
			long num2;
			if (!long.TryParse(array[7], out num2))
			{
				ULS.SendTraceTag(9188447U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "SPFileBITSStreamInfo::FromString failed to parse the file length: {0}", new object[] { array[7] });
				return null;
			}
			bool flag = false;
			if (array.Length > 8)
			{
				flag = array[8] == "1";
			}
			return new SPFileBITSStreamInfo(guid, SPResourcePath.FromDecodedUrl(text), guid2, text2, text3, array2, num2, flag);
		}

		// Token: 0x0600CF2F RID: 53039 RVA: 0x0052AB94 File Offset: 0x00528D94
		public override string ToString()
		{
			if (this.EmitV2)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5};#{6};#{7};#{8}", new object[]
				{
					2,
					this.ParentDocId,
					SPResourcePath.GetDecodedUrlOrDefault(this.Name),
					this.BITSSessionID,
					this.OriginalETag,
					this.FinalETag,
					SPUtility.HexStringFromBytes(this.StreamHash),
					this.OriginalLength,
					this.Decrypted ? "1" : "0"
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2};#{3};#{4};#{5};#{6};#{7}", new object[]
			{
				1,
				this.ParentDocId,
				SPResourcePath.GetDecodedUrlOrDefault(this.Name),
				this.BITSSessionID,
				this.OriginalETag,
				this.FinalETag,
				SPUtility.HexStringFromBytes(this.StreamHash),
				this.OriginalLength
			});
		}

		// Token: 0x04008491 RID: 33937
		private const int StreamInfoVersion1 = 1;

		// Token: 0x04008492 RID: 33938
		private const int StreamInfoVersion2 = 2;
	}
}
