using System;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001164 RID: 4452
	internal class CommentsToken
	{
		// Token: 0x17003585 RID: 13701
		// (get) Token: 0x0600B230 RID: 45616 RVA: 0x0047C712 File Offset: 0x0047A912
		// (set) Token: 0x0600B231 RID: 45617 RVA: 0x0047C71A File Offset: 0x0047A91A
		internal CommentsTokenType Type { get; set; }

		// Token: 0x17003586 RID: 13702
		// (get) Token: 0x0600B232 RID: 45618 RVA: 0x0047C723 File Offset: 0x0047A923
		// (set) Token: 0x0600B233 RID: 45619 RVA: 0x0047C72B File Offset: 0x0047A92B
		public DateTime Time { get; set; }

		// Token: 0x17003587 RID: 13703
		// (get) Token: 0x0600B234 RID: 45620 RVA: 0x0047C734 File Offset: 0x0047A934
		// (set) Token: 0x0600B235 RID: 45621 RVA: 0x0047C73C File Offset: 0x0047A93C
		public int Id { get; set; }

		// Token: 0x17003588 RID: 13704
		// (get) Token: 0x0600B236 RID: 45622 RVA: 0x0047C745 File Offset: 0x0047A945
		// (set) Token: 0x0600B237 RID: 45623 RVA: 0x0047C74D File Offset: 0x0047A94D
		public int ParentId { get; set; }

		// Token: 0x0600B238 RID: 45624 RVA: 0x0047C756 File Offset: 0x0047A956
		public CommentsToken(CommentsTokenType type, SPCommentInformation comment, DateTime time)
		{
			this.Type = type;
			this.Time = time;
			this.Id = comment.Id;
			this.ParentId = comment.ParentId;
		}

		// Token: 0x0600B239 RID: 45625 RVA: 0x0047C784 File Offset: 0x0047A984
		internal CommentsToken()
		{
		}

		// Token: 0x0600B23A RID: 45626 RVA: 0x0047C78C File Offset: 0x0047A98C
		public override string ToString()
		{
			byte[] bytes = BitConverter.GetBytes((int)this.Type);
			byte[] bytes2 = BitConverter.GetBytes(this.Id);
			byte[] bytes3 = BitConverter.GetBytes(this.ParentId);
			byte[] bytes4 = BitConverter.GetBytes(this.Time.ToBinary());
			return HttpServerUtility.UrlTokenEncode(bytes.Concat<byte>(bytes2).Concat<byte>(bytes3).Concat<byte>(bytes4)
				.ToArray<byte>());
		}

		// Token: 0x0600B23B RID: 45627 RVA: 0x0047C7F4 File Offset: 0x0047A9F4
		public static CommentsToken FromString(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				return null;
			}
			CommentsToken commentsToken = null;
			try
			{
				byte[] array = HttpServerUtility.UrlTokenDecode(token);
				int num = BitConverter.ToInt32(array, 0);
				if (num < 0 || num >= 3)
				{
					return null;
				}
				CommentsTokenType commentsTokenType = (CommentsTokenType)num;
				int num2 = BitConverter.ToInt32(array, 4);
				int num3 = BitConverter.ToInt32(array, 8);
				DateTime dateTime = DateTime.FromBinary(BitConverter.ToInt64(array, 12));
				commentsToken = new CommentsToken
				{
					Type = commentsTokenType,
					Id = num2,
					Time = dateTime,
					ParentId = num3
				};
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24654239U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not generate token object from string. {0}", new object[] { ex });
			}
			return commentsToken;
		}
	}
}
