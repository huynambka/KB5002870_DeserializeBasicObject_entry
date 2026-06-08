using System;
using System.Linq;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Comments;

internal class CommentsToken
{
	internal CommentsTokenType Type { get; set; }

	public DateTime Time { get; set; }

	public int Id { get; set; }

	public int ParentId { get; set; }

	public CommentsToken(CommentsTokenType type, SPCommentInformation comment, DateTime time)
	{
		Type = type;
		Time = time;
		Id = comment.Id;
		ParentId = comment.ParentId;
	}

	internal CommentsToken()
	{
	}

	public override string ToString()
	{
		byte[] bytes = BitConverter.GetBytes((int)Type);
		byte[] bytes2 = BitConverter.GetBytes(Id);
		byte[] bytes3 = BitConverter.GetBytes(ParentId);
		byte[] bytes4 = BitConverter.GetBytes(Time.ToBinary());
		return HttpServerUtility.UrlTokenEncode(bytes.Concat(bytes2).Concat(bytes3).Concat(bytes4)
			.ToArray());
	}

	public static CommentsToken FromString(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			return null;
		}
		CommentsToken result = null;
		try
		{
			byte[] value = HttpServerUtility.UrlTokenDecode(token);
			int num = BitConverter.ToInt32(value, 0);
			if (num < 0 || num >= 3)
			{
				return null;
			}
			CommentsTokenType type = (CommentsTokenType)num;
			int id = BitConverter.ToInt32(value, 4);
			int parentId = BitConverter.ToInt32(value, 8);
			DateTime time = DateTime.FromBinary(BitConverter.ToInt64(value, 12));
			CommentsToken commentsToken = new CommentsToken();
			commentsToken.Type = type;
			commentsToken.Id = id;
			commentsToken.Time = time;
			commentsToken.ParentId = parentId;
			result = commentsToken;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24654239u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not generate token object from string. {0}", ex);
		}
		return result;
	}
}
