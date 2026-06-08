using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002184 RID: 8580
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MoblogUtility
	{
		// Token: 0x06015134 RID: 86324 RVA: 0x0081F12C File Offset: 0x0081D32C
		internal static int GetPostId()
		{
			string text = "PID";
			return SPMobileUtility.GetUrlKeyValueAsInt(HttpContext.Current, text);
		}

		// Token: 0x06015135 RID: 86325 RVA: 0x0081F14C File Offset: 0x0081D34C
		internal static int GetViewType()
		{
			string text = "ViewType";
			return SPMobileUtility.GetUrlKeyValueAsInt(HttpContext.Current, text);
		}

		// Token: 0x06015136 RID: 86326 RVA: 0x0081F16C File Offset: 0x0081D36C
		internal static string GetCategory()
		{
			string text = "Category";
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
			return HttpUtility.UrlDecode(urlKeyValue);
		}

		// Token: 0x06015137 RID: 86327 RVA: 0x0081F194 File Offset: 0x0081D394
		internal static string AppendPostId(string url)
		{
			if (!string.IsNullOrEmpty(url))
			{
				int postId = MoblogUtility.GetPostId();
				if (postId != -1)
				{
					string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
					object obj = url;
					url = string.Concat(new object[] { obj, urlAppendSymbol, "PID=", postId });
				}
			}
			return url;
		}

		// Token: 0x06015138 RID: 86328 RVA: 0x0081F1E8 File Offset: 0x0081D3E8
		internal static string AppendViewType(string url, bool flipViewType)
		{
			if (!string.IsNullOrEmpty(url))
			{
				int num = MoblogUtility.GetViewType();
				if (num == -1)
				{
					num = 1;
				}
				string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
				url = url + urlAppendSymbol + "ViewType=";
				if (flipViewType)
				{
					if (num == 2)
					{
						url += 1;
					}
					else
					{
						url += 2;
					}
				}
				else
				{
					url += num;
				}
			}
			return url;
		}

		// Token: 0x06015139 RID: 86329 RVA: 0x0081F254 File Offset: 0x0081D454
		internal static string AppendCategory(string url)
		{
			string category = MoblogUtility.GetCategory();
			if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(category))
			{
				string text = SPMobileUtility.UrlKeyValueEncode(category);
				string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
				url = url + urlAppendSymbol + "Category=" + text;
			}
			return url;
		}

		// Token: 0x0601513A RID: 86330 RVA: 0x0081F298 File Offset: 0x0081D498
		internal static string AppendCategoryQueryString(string url, string category)
		{
			string text = "Category";
			return SPMobileUtility.AppendQueryString(url, text, category);
		}

		// Token: 0x0601513B RID: 86331 RVA: 0x0081F2B3 File Offset: 0x0081D4B3
		internal static SPList GetPostsList(SPMobileContext context)
		{
			return SPMobileUtility.GetListFromCache(context, SPListTemplateType.Posts);
		}

		// Token: 0x0601513C RID: 86332 RVA: 0x0081F2C0 File Offset: 0x0081D4C0
		internal static SPList GetCommentsList(SPMobileContext context)
		{
			return SPMobileUtility.GetListFromCache(context, SPListTemplateType.Comments);
		}

		// Token: 0x0601513D RID: 86333 RVA: 0x0081F2CD File Offset: 0x0081D4CD
		internal static SPList GetCategoriesList(SPMobileContext context)
		{
			return SPMobileUtility.GetListFromCache(context, SPListTemplateType.Categories);
		}

		// Token: 0x0400DB7A RID: 56186
		public const string PostItemIdUrlKey = "PID";

		// Token: 0x0400DB7B RID: 56187
		public const string ViewTypeUrlKey = "ViewType";

		// Token: 0x0400DB7C RID: 56188
		public const string CategoryUrlKey = "Category";

		// Token: 0x0400DB7D RID: 56189
		public const string PostTitleStringName = "PostTitle";

		// Token: 0x0400DB7E RID: 56190
		public const string NumCommentsStringName = "NumComments";

		// Token: 0x0400DB7F RID: 56191
		public const string PublishedDateStringName = "PublishedDate";

		// Token: 0x0400DB80 RID: 56192
		public const string BodyStringName = "Body";

		// Token: 0x0400DB81 RID: 56193
		internal const string PostCategoryStringName = "PostCategory";

		// Token: 0x0400DB82 RID: 56194
		internal const string AuthorStringName = "Author";

		// Token: 0x0400DB83 RID: 56195
		internal const string ModifiedStringName = "Modified";

		// Token: 0x0400DB84 RID: 56196
		internal const string FileLevel = "_Level";

		// Token: 0x0400DB85 RID: 56197
		public const string HomePageFileName = "bloghome.aspx";

		// Token: 0x0400DB86 RID: 56198
		public const string ViewCommentsFileName = "viewcomment.aspx";

		// Token: 0x0400DB87 RID: 56199
		public const string NewPostsFileName = "newpost.aspx";

		// Token: 0x0400DB88 RID: 56200
		public const string NewCommentsFileName = "newcomment.aspx";

		// Token: 0x0400DB89 RID: 56201
		public const string DispPostsFileName = "disppost.aspx";

		// Token: 0x0400DB8A RID: 56202
		internal const int AllCategoriesItemValue = -1;
	}
}
