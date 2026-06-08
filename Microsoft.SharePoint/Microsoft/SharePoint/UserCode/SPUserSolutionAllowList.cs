using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F53 RID: 8019
	internal sealed class SPUserSolutionAllowList : IDisposable
	{
		// Token: 0x06013D5C RID: 81244 RVA: 0x007B0794 File Offset: 0x007AE994
		private SPUserSolutionAllowList(SPList allowList)
		{
			this.allowList = allowList;
		}

		// Token: 0x06013D5D RID: 81245 RVA: 0x007B07A4 File Offset: 0x007AE9A4
		public static SPUserSolutionAllowList GetUserSolutionAllowList(SPWebApplication webApplication)
		{
			SPUserSolutionAllowList spuserSolutionAllowList = null;
			SPList allowListInternal = SPUserSolutionAllowList.GetAllowListInternal(webApplication, false);
			if (allowListInternal != null)
			{
				spuserSolutionAllowList = new SPUserSolutionAllowList(allowListInternal);
			}
			return spuserSolutionAllowList;
		}

		// Token: 0x06013D5E RID: 81246 RVA: 0x007B07C8 File Offset: 0x007AE9C8
		public bool ContainsSolutionWithSignature(SPUserSolution solution)
		{
			if (this.allowList == null)
			{
				ULS.SendTraceTag(19957717U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "The allow list is null.  This object may have been disposed.");
				return false;
			}
			string signature = solution.Signature;
			SPQuery spquery = new SPQuery();
			spquery.Query = string.Format(CultureInfo.InvariantCulture, "\r\n<Where>\r\n    <Eq>\r\n        <FieldRef Name=\"SolutionHash\"/>\r\n        <Value Type=\"Text\">{0}</Value>\r\n    </Eq>\r\n</Where>", new object[] { signature });
			spquery.ViewFields = "<FieldRef Name=\"SolutionId\" /><FieldRef Name=\"SolutionHash\"/>";
			spquery.RowLimit = 2U;
			SPListItemCollection items = this.allowList.GetItems(spquery);
			int count = items.Count;
			bool flag = count > 0;
			if (!flag)
			{
				ULS.SendTraceTag(19957718U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Could not find an item in the allow list matching signature {0}", new object[] { signature });
			}
			else
			{
				if (count == 1)
				{
					ULS.SendTraceTag(19957719U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found exactly one item in the allow list matching signature {0}", new object[] { signature });
				}
				else
				{
					ULS.SendTraceTag(19957720U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Found more than one item in the allow list matching signature {0}", new object[] { signature });
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						string text = splistItem.GetValue("SolutionId", false) as string;
						string text2 = splistItem.GetValue("SolutionHash", false) as string;
						ULS.SendTraceTag(19957721U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Allow list entry: Name {0}; Solution Id {1}; Solution Hash {2}", new object[] { splistItem.Name, text, text2 });
					}
				}
			}
			return flag;
		}

		// Token: 0x06013D5F RID: 81247 RVA: 0x007B098C File Offset: 0x007AEB8C
		public void Dispose()
		{
			if (this.allowList != null)
			{
				this.allowList.ParentWeb.Site.Dispose();
				this.allowList = null;
			}
		}

		// Token: 0x06013D60 RID: 81248 RVA: 0x007B09B4 File Offset: 0x007AEBB4
		internal static SPList GetAllowListInternal(SPWebApplication webApplication, bool throwException)
		{
			SPList splist = null;
			bool flag = true;
			Guid guid;
			flag &= SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<Guid>(webApplication, "UserSolutionAllowListId", out guid);
			Guid guid2;
			if (!(flag & SPUtility.GetPropertyValueFromPersistedObjectPropertyBag<Guid>(webApplication, "UserSolutionAllowListSiteId", out guid2)))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListCouldNotFindIds", new object[] { guid, guid2 });
				ULS.SendTraceTag(19957722U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, @string);
				if (throwException)
				{
					throw new ArgumentException(@string, "webApplication");
				}
			}
			else
			{
				ULS.SendTraceTag(19957723U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "User solution allow list ID's found. Allow list ID: {0}; Site ID: {1}", new object[] { guid, guid2 });
				SPSite spsite = null;
				try
				{
					spsite = new SPSite(guid2);
				}
				catch (Exception ex)
				{
					string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteNotFound", new object[] { spsite.ID });
					ULS.SendExceptionTag(19957724U, ULSCat.msoulscat_WSS_UserCode, ex, string2, new object[0]);
					if (throwException)
					{
						throw new ArgumentException(string2, "webApplication", ex);
					}
				}
				if (spsite != null)
				{
					try
					{
						if (spsite.WebApplication.Id != webApplication.Id)
						{
							string string3 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteNotInSameWebApplication", new object[]
							{
								spsite.ID,
								spsite.WebApplication.Id,
								webApplication.Id
							});
							ULS.SendTraceTag(19957725U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, string3);
							if (throwException)
							{
								throw new ArgumentException(string3, "webApplication");
							}
						}
						else if (spsite.SiteSubscription != null && spsite.SiteSubscription.Id != SPSiteSubscriptionIdentifier.Default)
						{
							string string4 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListSiteBelongsToSiteSubscription", new object[]
							{
								spsite.ID,
								spsite.SiteSubscription.Id
							});
							ULS.SendTraceTag(19957726U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, string4);
							if (throwException)
							{
								throw new ArgumentException(string4, "webApplication");
							}
						}
						else
						{
							splist = spsite.RootWeb.Lists.GetListById(guid, false);
							if (splist == null)
							{
								string string5 = SPResource.GetString(CultureInfo.CurrentUICulture, "UserSolutionAllowListNotFound", new object[] { guid, guid2 });
								ULS.SendTraceTag(19957727U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, string5);
								if (throwException)
								{
									throw new ArgumentException(string5, "webApplication");
								}
							}
							else
							{
								ULS.SendTraceTag(19957728U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Monitorable, "Found user solution allow list");
							}
						}
					}
					finally
					{
						if (splist == null)
						{
							spsite.Dispose();
						}
					}
				}
			}
			return splist;
		}

		// Token: 0x0400CF88 RID: 53128
		private const string UserSolutionAllowListContainsSolutionQueryFormat = "\r\n<Where>\r\n    <Eq>\r\n        <FieldRef Name=\"SolutionHash\"/>\r\n        <Value Type=\"Text\">{0}</Value>\r\n    </Eq>\r\n</Where>";

		// Token: 0x0400CF89 RID: 53129
		private const string UserSolutionAllowListContainsSolutionQueryViewFields = "<FieldRef Name=\"SolutionId\" /><FieldRef Name=\"SolutionHash\"/>";

		// Token: 0x0400CF8A RID: 53130
		private SPList allowList;
	}
}
