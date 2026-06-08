using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001351 RID: 4945
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPDocumentLibrary : SPList
	{
		// Token: 0x0600C5A4 RID: 50596 RVA: 0x004FB51B File Offset: 0x004F971B
		internal SPDocumentLibrary(SPListCollection lists, object[,] arrListProps, uint iRow)
			: base(lists, arrListProps, iRow)
		{
			this.DocumentTemplateUrl = this.ServerRelativeDocumentTemplateUrl;
		}

		// Token: 0x17003B84 RID: 15236
		// (get) Token: 0x0600C5A5 RID: 50597 RVA: 0x004FB534 File Offset: 0x004F9734
		public override bool UseFormsForDisplay
		{
			get
			{
				object obj = base.Properties["vti_UseFormsForDisplay"];
				return obj != null && (int)obj != 0;
			}
		}

		// Token: 0x17003B85 RID: 15237
		// (get) Token: 0x0600C5A6 RID: 50598 RVA: 0x004FB562 File Offset: 0x004F9762
		public string ServerRelativeDocumentTemplateUrl
		{
			get
			{
				base.EnsurePropsFresh();
				return (string)this.m_arrListProps[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)];
			}
		}

		// Token: 0x17003B86 RID: 15238
		// (get) Token: 0x0600C5A7 RID: 50599 RVA: 0x004FB583 File Offset: 0x004F9783
		// (set) Token: 0x0600C5A8 RID: 50600 RVA: 0x004FB58B File Offset: 0x004F978B
		internal override string DocumentTemplateUrl_Client
		{
			get
			{
				return this.ServerRelativeDocumentTemplateUrl;
			}
			set
			{
				this.DocumentTemplateUrl = value;
			}
		}

		// Token: 0x17003B87 RID: 15239
		// (get) Token: 0x0600C5A9 RID: 50601 RVA: 0x004FB594 File Offset: 0x004F9794
		// (set) Token: 0x0600C5AA RID: 50602 RVA: 0x004FB5F8 File Offset: 0x004F97F8
		public string DocumentTemplateUrl
		{
			get
			{
				object obj = this.m_ListAttributesDict["NewListTemplate"];
				string text;
				if (obj != null)
				{
					text = (string)obj;
				}
				else
				{
					base.EnsurePropsFresh();
					text = (string)this.m_arrListProps[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)];
				}
				if (text != null && text.Length > 0)
				{
					return SPUtility.ConvertToServiceRelUrl(text, base.ParentWebUrl);
				}
				return text;
			}
			set
			{
				string text = value;
				if (text != null && text.Length > 0 && !SPUtility.StsStartsWith(text, "/"))
				{
					try
					{
						text = base.ParentWeb.GetServerRelativeUrlFromUrl(text);
					}
					catch (ArgumentException)
					{
						throw new ArgumentException(SPResource.GetString("InvalidDoclibTemplateUrl", new object[] { "\n\n" }));
					}
				}
				this.m_arrListProps[(int)((UIntPtr)0), (int)((UIntPtr)this.m_iRow)] = text;
				this.m_ListAttributesDict["NewListTemplate"] = text;
			}
		}

		// Token: 0x17003B88 RID: 15240
		// (get) Token: 0x0600C5AB RID: 50603 RVA: 0x004FB688 File Offset: 0x004F9888
		// (set) Token: 0x0600C5AC RID: 50604 RVA: 0x004FB69B File Offset: 0x004F989B
		public bool IsCatalog
		{
			get
			{
				return (base.Flags & 16UL) != 0UL;
			}
			set
			{
			}
		}

		// Token: 0x17003B89 RID: 15241
		// (get) Token: 0x0600C5AD RID: 50605 RVA: 0x004FB69D File Offset: 0x004F989D
		internal override bool IsCatalog_Client
		{
			get
			{
				return this.IsCatalog;
			}
		}

		// Token: 0x17003B8A RID: 15242
		// (get) Token: 0x0600C5AE RID: 50606 RVA: 0x004FB6A5 File Offset: 0x004F98A5
		// (set) Token: 0x0600C5AF RID: 50607 RVA: 0x004FB6A8 File Offset: 0x004F98A8
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public string EmailInsertsFolder
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17003B8B RID: 15243
		// (get) Token: 0x0600C5B0 RID: 50608 RVA: 0x004FB6AA File Offset: 0x004F98AA
		// (set) Token: 0x0600C5B1 RID: 50609 RVA: 0x004FB6C0 File Offset: 0x004F98C0
		public bool ThumbnailsEnabled
		{
			get
			{
				return (base.Flags & 16777216UL) != 0UL;
			}
			set
			{
				if (value)
				{
					base.Flags |= 16777216UL;
				}
				else
				{
					base.Flags &= 18446744073692774399UL;
				}
				this.m_ListAttributesDict["EnableThumbnails"] = value;
			}
		}

		// Token: 0x17003B8C RID: 15244
		// (get) Token: 0x0600C5B2 RID: 50610 RVA: 0x004FB70E File Offset: 0x004F990E
		// (set) Token: 0x0600C5B3 RID: 50611 RVA: 0x004FB74C File Offset: 0x004F994C
		public int ThumbnailSize
		{
			get
			{
				return (int)((this.m_arrListProps[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)] == null) ? 0 : this.m_arrListProps[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)]);
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_arrListProps[(int)((UIntPtr)16), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["ThumbnailSize"] = value;
			}
		}

		// Token: 0x17003B8D RID: 15245
		// (get) Token: 0x0600C5B4 RID: 50612 RVA: 0x004FB799 File Offset: 0x004F9999
		// (set) Token: 0x0600C5B5 RID: 50613 RVA: 0x004FB7D4 File Offset: 0x004F99D4
		public int WebImageWidth
		{
			get
			{
				return (int)((this.m_arrListProps[(int)((UIntPtr)17), (int)((UIntPtr)this.m_iRow)] == null) ? 0 : this.m_arrListProps[(int)((UIntPtr)17), (int)((UIntPtr)this.m_iRow)]);
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_arrListProps[(int)((UIntPtr)17), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["WebImageWidth"] = value;
			}
		}

		// Token: 0x17003B8E RID: 15246
		// (get) Token: 0x0600C5B6 RID: 50614 RVA: 0x004FB821 File Offset: 0x004F9A21
		// (set) Token: 0x0600C5B7 RID: 50615 RVA: 0x004FB85C File Offset: 0x004F9A5C
		public int WebImageHeight
		{
			get
			{
				return (int)((this.m_arrListProps[(int)((UIntPtr)18), (int)((UIntPtr)this.m_iRow)] == null) ? 0 : this.m_arrListProps[(int)((UIntPtr)18), (int)((UIntPtr)this.m_iRow)]);
			}
			set
			{
				if (value < 1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_arrListProps[(int)((UIntPtr)18), (int)((UIntPtr)this.m_iRow)] = value;
				this.m_ListAttributesDict["WebImageHeight"] = value;
			}
		}

		// Token: 0x0600C5B8 RID: 50616 RVA: 0x004FB8AC File Offset: 0x004F9AAC
		public SPListItemCollection GetItemsInFolder(SPView view, SPFolder folder)
		{
			SPQuery spquery = new SPQuery();
			spquery.Folder = folder;
			if (view == null)
			{
				return base.GetItems(spquery);
			}
			return base.GetItems(spquery, view.InternalName);
		}

		// Token: 0x17003B8F RID: 15247
		// (get) Token: 0x0600C5B9 RID: 50617 RVA: 0x004FB8E0 File Offset: 0x004F9AE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		public IList<SPCheckedOutFile> CheckedOutFiles
		{
			get
			{
				IList<SPCheckedOutFile> list;
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.Min, this))
				{
					if (this.m_checkedOutFiles != null)
					{
						list = this.m_checkedOutFiles;
					}
					else
					{
						SPSite site = base.ParentWeb.Site;
						SqlSession sqlSession = site.SqlSession;
						List<SPCheckedOutFile> list2 = new List<SPCheckedOutFile>();
						string text = SPUtility.ServerUrlToStoreUrl(base.RootFolderUrl);
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetListCheckedOutFiles(new Guid?(site.ID), text))
						{
							using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
							{
								while (sqlDataReader.Read())
								{
									TypeCode typeCode = Type.GetTypeCode(sqlDataReader.GetFieldType(7));
									long num = ((typeCode == TypeCode.Int64) ? sqlDataReader.GetInt64(7) : ((long)sqlDataReader.GetInt32(7)));
									list2.Add(new SPCheckedOutFile(base.ParentWeb, this, sqlDataReader.GetString(0), sqlDataReader.GetString(1), sqlDataReader.GetInt32(2), sqlDataReader.GetInt32(3), sqlDataReader.GetString(4), sqlDataReader.GetString(5), sqlDataReader.GetDateTime(6), num));
								}
							}
						}
						this.m_checkedOutFiles = list2.AsReadOnly();
						list = list2;
					}
				}
				return list;
			}
		}

		// Token: 0x0600C5BA RID: 50618 RVA: 0x004FBA5C File Offset: 0x004F9C5C
		internal void TakeOverCheckedOutFile(string serverRelativeUrl)
		{
			if (serverRelativeUrl == null || serverRelativeUrl.Length == 0)
			{
				throw new ArgumentException(SPUtility.GetStringNullOrEmptyMessage("serverRelativeUrl"));
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.TakeOverCheckedOutFiles, this))
			{
				string text;
				string text2;
				Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(serverRelativeUrl, out text, out text2);
				SPSite site = base.ParentWeb.Site;
				SqlSession sqlSession = site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_TakeOverCheckOut(new Guid?(site.ID), new Guid?(base.ID), text, text2, new int?(base.ParentWeb.CurrentUser.ID)))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue != 0)
					{
						throw new SPException(SPResource.GetString("TakeOverCheckOutError", new object[0]));
					}
				}
			}
			this.m_checkedOutFiles = null;
		}

		// Token: 0x0600C5BB RID: 50619 RVA: 0x004FBB50 File Offset: 0x004F9D50
		internal void TakeOverCheckedOutFiles(ICollection serverRelativeUrls)
		{
			if (serverRelativeUrls == null)
			{
				throw new ArgumentNullException("serverRelativeUrls");
			}
			if (serverRelativeUrls.Count == 0)
			{
				return;
			}
			if ((long)serverRelativeUrls.Count > (long)((ulong)base.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation))
			{
				ULS.SendTraceTag(8156483U, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Operation throttled: too many files ({0}) specified for TakeOverCheckedOutFiles.", new object[] { serverRelativeUrls.Count });
				throw new SPQueryThrottledException();
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.TakeOverCheckedOutFiles, this))
			{
				SPSite site = base.ParentWeb.Site;
				SqlSession sqlSession = site.SqlSession;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetQuery("SET @Processed = -1; DECLARE @Ret int;");
					spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
					spsqlCommand.Parameters.AddWithValue("@ListId", base.ID);
					spsqlCommand.Parameters.AddWithValue("@UserId", base.ParentWeb.CurrentUser.ID);
					int num = 0;
					foreach (object obj in serverRelativeUrls)
					{
						string text = (string)obj;
						if (text == null || text.Length == 0 || text.Length > SPGlobal.MAX_FULL_URL_LENGTH)
						{
							throw new ArgumentOutOfRangeException("serverRelativeUrls");
						}
						string text2;
						string text3;
						Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(text, out text2, out text3);
						string text4 = "@DirName" + num.ToString(CultureInfo.InvariantCulture);
						string text5 = "@LeafName" + num.ToString(CultureInfo.InvariantCulture);
						spsqlCommand.AppendQuery("EXEC @Ret = proc_TakeOverCheckOut @SiteId, @ListId, ");
						spsqlCommand.AppendQuery(text4);
						spsqlCommand.AppendQuery(",");
						spsqlCommand.AppendQuery(text5);
						spsqlCommand.AppendQuery(", @UserId; IF (@Ret <> 0) BEGIN SET @Processed = ");
						spsqlCommand.AppendInt(num);
						spsqlCommand.AppendQuery("; GOTO cleanup; END;");
						spsqlCommand.Parameters.AddWithValue(text4, text2);
						spsqlCommand.Parameters.AddWithValue(text5, text3);
						num++;
					}
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@Processed", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					spsqlCommand.AppendQuery("cleanup:");
					sqlSession.ExecuteNonQuery(spsqlCommand);
					int num2 = (int)sqlParameter.Value;
					if (num2 != -1)
					{
						if (num2 > 0)
						{
							this.m_checkedOutFiles = null;
						}
						throw new SPException(SPResource.GetString("TakeOverCheckOutError", new object[0]));
					}
				}
			}
			this.m_checkedOutFiles = null;
		}

		// Token: 0x0400746E RID: 29806
		internal const string FormsDirectoryName = "Forms";

		// Token: 0x0400746F RID: 29807
		internal IList<SPCheckedOutFile> m_checkedOutFiles;
	}
}
