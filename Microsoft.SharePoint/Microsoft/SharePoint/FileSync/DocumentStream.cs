using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003464 RID: 13412
	internal class DocumentStream
	{
		// Token: 0x0601F464 RID: 128100 RVA: 0x00AC0BC4 File Offset: 0x00ABEDC4
		public DocumentStream(string name, string mimeType, string preAuthUrl, long size, byte[] xorHash, byte[] writeValidationToken)
			: this(name, mimeType, preAuthUrl, size, Guid.Empty, xorHash, writeValidationToken, null)
		{
		}

		// Token: 0x0601F465 RID: 128101 RVA: 0x00AC0BE8 File Offset: 0x00ABEDE8
		public DocumentStream(string name, string mimeType, long size, Guid fragmentId, byte[] expectedFinalDataHash = null)
			: this(name, mimeType, null, size, fragmentId, null, null, expectedFinalDataHash)
		{
		}

		// Token: 0x0601F466 RID: 128102 RVA: 0x00AC0C08 File Offset: 0x00ABEE08
		private DocumentStream(string name, string mimeType, string preAuthUrl, long size, Guid fragmentId, byte[] xorHash, byte[] writeValidationToken, byte[] expectedFinalDataHash)
		{
			this.Name = name;
			this.MimeType = mimeType;
			this.PreAuthURL = preAuthUrl;
			this.FragmentId = fragmentId;
			this.Size = size;
			this.XorHash = xorHash;
			this.WriteValidationToken = writeValidationToken;
			this.ExpectedFinalDataHash = expectedFinalDataHash;
		}

		// Token: 0x0601F467 RID: 128103 RVA: 0x00AC0C58 File Offset: 0x00ABEE58
		public DocumentStream(string name, StreamSegment segment)
		{
			this.Name = name;
			this.SourceSegment = segment;
		}

		// Token: 0x0601F468 RID: 128104 RVA: 0x00AC0C70 File Offset: 0x00ABEE70
		public static DocumentStream FromBITS(string streamName, SPFileBITSStreamInfo bitsStreamInfo)
		{
			string extension = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(bitsStreamInfo.Name));
			string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension(extension);
			return new DocumentStream(streamName, mimeTypeFromExtension, null, bitsStreamInfo.OriginalLength, bitsStreamInfo.XorHash, bitsStreamInfo.XorHash)
			{
				FragmentId = bitsStreamInfo.BITSSessionID,
				Decrypted = bitsStreamInfo.Decrypted
			};
		}

		// Token: 0x0601F469 RID: 128105 RVA: 0x00AC0CCC File Offset: 0x00ABEECC
		internal static DocumentStream FromListItem(SPListItem item)
		{
			string text = (string)item["File_x0020_Type"];
			string mimeTypeFromExtension = SPUtility.GetMimeTypeFromExtension("." + text);
			string text2 = (string)item["File_x0020_Size"];
			byte[] xorHash = item.XorHash;
			byte[] writeValidationToken = item.WriteValidationToken;
			string text3 = SPUtility.DetermineLayoutsUrl(item.ParentList.ParentWeb, null, false, true);
			List<string> list = new List<string> { "UniqueId" };
			NameValueCollection nameValueCollection = new NameValueCollection { 
			{
				"UniqueId",
				item.UniqueId.ToString("B")
			} };
			if (!SPKillSwitch.IsActivated(DocumentStream.AppendSyncAgentToPreAuthUrl, "9/8/2016", "ContextStore_SkySyncThrottling"))
			{
				list.Add("UserAgent");
				nameValueCollection.Add("UserAgent", "SkySync");
			}
			string text4 = SPUtilityInternal.AppendQueryParametersToUrl(SPUrlUtility.CombineUrl(text3, "download.aspx"), list, nameValueCollection);
			long num = 0L;
			if (!long.TryParse(text2, out num))
			{
				ULS.SendTraceTag(3762113U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "DocumentStream.FromListItem: FileSize was not a valid string ('{0}'); item ID: {1}", new object[] { text2, item.UniqueId });
				throw new SyncUnableToProcessQueryResultsException(3024, "Could not parse document size");
			}
			return new DocumentStream("Binary", mimeTypeFromExtension, text4, num, xorHash, writeValidationToken);
		}

		// Token: 0x0601F46A RID: 128106 RVA: 0x00AC0E24 File Offset: 0x00ABF024
		internal bool StreamEqualTo(SPFileBITSStreamInfo lastBITSCommitStreamInfo)
		{
			return lastBITSCommitStreamInfo.OriginalLength == this.Size && lastBITSCommitStreamInfo.XorHash != null && this.XorHash != null && lastBITSCommitStreamInfo.XorHash.SequenceEqual<byte>(this.XorHash);
		}

		// Token: 0x0601F46B RID: 128107 RVA: 0x00AC0E5C File Offset: 0x00ABF05C
		internal static bool StreamEquals(DocumentStream first, DocumentStream second)
		{
			if (first == null && second == null)
			{
				return true;
			}
			if (first != null && second != null && first.Size == second.Size)
			{
				if (first.XorHash == null && second.XorHash == null)
				{
					return true;
				}
				if (first.XorHash != null && second.XorHash != null && first.XorHash.Length == second.XorHash.Length)
				{
					return first.XorHash.SequenceEqual<byte>(second.XorHash);
				}
			}
			return false;
		}

		// Token: 0x1700A142 RID: 41282
		// (get) Token: 0x0601F46C RID: 128108 RVA: 0x00AC0ECC File Offset: 0x00ABF0CC
		// (set) Token: 0x0601F46D RID: 128109 RVA: 0x00AC0ED4 File Offset: 0x00ABF0D4
		public string Name { get; private set; }

		// Token: 0x1700A143 RID: 41283
		// (get) Token: 0x0601F46E RID: 128110 RVA: 0x00AC0EDD File Offset: 0x00ABF0DD
		// (set) Token: 0x0601F46F RID: 128111 RVA: 0x00AC0EE5 File Offset: 0x00ABF0E5
		public string MimeType { get; private set; }

		// Token: 0x1700A144 RID: 41284
		// (get) Token: 0x0601F470 RID: 128112 RVA: 0x00AC0EEE File Offset: 0x00ABF0EE
		// (set) Token: 0x0601F471 RID: 128113 RVA: 0x00AC0EF6 File Offset: 0x00ABF0F6
		public string PreAuthURL { get; set; }

		// Token: 0x1700A145 RID: 41285
		// (get) Token: 0x0601F472 RID: 128114 RVA: 0x00AC0EFF File Offset: 0x00ABF0FF
		// (set) Token: 0x0601F473 RID: 128115 RVA: 0x00AC0F07 File Offset: 0x00ABF107
		public long Size { get; private set; }

		// Token: 0x1700A146 RID: 41286
		// (get) Token: 0x0601F474 RID: 128116 RVA: 0x00AC0F10 File Offset: 0x00ABF110
		// (set) Token: 0x0601F475 RID: 128117 RVA: 0x00AC0F18 File Offset: 0x00ABF118
		public Guid FragmentId { get; private set; }

		// Token: 0x1700A147 RID: 41287
		// (get) Token: 0x0601F476 RID: 128118 RVA: 0x00AC0F21 File Offset: 0x00ABF121
		// (set) Token: 0x0601F477 RID: 128119 RVA: 0x00AC0F29 File Offset: 0x00ABF129
		public byte[] XorHash { get; private set; }

		// Token: 0x1700A148 RID: 41288
		// (get) Token: 0x0601F478 RID: 128120 RVA: 0x00AC0F32 File Offset: 0x00ABF132
		// (set) Token: 0x0601F479 RID: 128121 RVA: 0x00AC0F3A File Offset: 0x00ABF13A
		public byte[] WriteValidationToken { get; private set; }

		// Token: 0x1700A149 RID: 41289
		// (get) Token: 0x0601F47A RID: 128122 RVA: 0x00AC0F43 File Offset: 0x00ABF143
		// (set) Token: 0x0601F47B RID: 128123 RVA: 0x00AC0F4B File Offset: 0x00ABF14B
		public StreamSegment SourceSegment { get; private set; }

		// Token: 0x1700A14A RID: 41290
		// (get) Token: 0x0601F47C RID: 128124 RVA: 0x00AC0F54 File Offset: 0x00ABF154
		// (set) Token: 0x0601F47D RID: 128125 RVA: 0x00AC0F5C File Offset: 0x00ABF15C
		public bool Decrypted { get; private set; }

		// Token: 0x1700A14B RID: 41291
		// (get) Token: 0x0601F47E RID: 128126 RVA: 0x00AC0F65 File Offset: 0x00ABF165
		// (set) Token: 0x0601F47F RID: 128127 RVA: 0x00AC0F6D File Offset: 0x00ABF16D
		public byte[] ExpectedFinalDataHash { get; set; }

		// Token: 0x04019BCC RID: 105420
		private static Guid AppendSyncAgentToPreAuthUrl = new Guid("df9de134-d81a-412c-b0f9-b85809e51c32");
	}
}
