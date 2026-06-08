using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x02001491 RID: 5265
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPFileSyncObject))]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableByLinkObject))]
	[SubsetCallableType]
	[ClientCallableType(Name = "Folder", ServerTypeId = "{dbe8175a-505d-4eff-bec4-6c809709808b}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "ServerRelativeUrl", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})", OnQueryingMethodName = "OnQuerying", OnRESTfulQueryingMethodName = "OnRESTfulQuerying")]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.InternalInterface, ExcludeInterface = typeof(ISPShareableObject))]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFolder : ISPShareableByLinkObject, ISPShareableObject, ISPFileSyncObject
	{
		// Token: 0x0600D506 RID: 54534 RVA: 0x005461A4 File Offset: 0x005443A4
		internal SPFolder(SPFolderCollection folders, int index)
		{
			this.m_Folders = folders;
			this.m_Index = index;
			this.m_strUncanonicalWebRelativeUrl = null;
			this.m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl((string)this.m_Folders.Folder.m_SubFolders[0, this.m_Index]);
			this.m_Web = folders.Web;
			this.m_uniqueId = Guid.Empty;
		}

		// Token: 0x0600D507 RID: 54535 RVA: 0x0054621B File Offset: 0x0054441B
		[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "773fef39-02e3-4df6-8c9e-fbdeaeac6121")]
		internal SPFolder(SPWeb web, string strUrl)
			: this(web, strUrl, false, Guid.Empty)
		{
		}

		// Token: 0x0600D508 RID: 54536 RVA: 0x0054622B File Offset: 0x0054442B
		internal SPFolder(SPWeb web, Guid uniqueId)
			: this(web, null, false, uniqueId)
		{
		}

		// Token: 0x0600D509 RID: 54537 RVA: 0x00546237 File Offset: 0x00544437
		[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "fe3189ea-c047-4da2-8837-fc9834826767")]
		internal SPFolder(SPWeb web, string strUrl, bool bServerRel)
			: this(web, strUrl, bServerRel, Guid.Empty)
		{
		}

		// Token: 0x0600D50A RID: 54538 RVA: 0x00546248 File Offset: 0x00544448
		[PoundPercentUnsafe("Use SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId) instead", ID = "0519bad9-131f-4d6f-aa17-f4d5bbc6eeec")]
		internal SPFolder(SPWeb web, string strUrl, bool bServerRel, Guid uniqueId)
		{
			this.m_Index = -1;
			this.m_Web = web;
			string text;
			if (bServerRel && strUrl != null)
			{
				text = this.m_Web.GetWebRelativeUrlFromUrl(strUrl);
			}
			else
			{
				text = strUrl;
			}
			this.m_strUncanonicalWebRelativeUrl = text;
			string text2 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text, false);
			this.m_strWebRelativeUrl = SPResourcePath.FromDecodedUrl(text2);
			this.m_uniqueId = uniqueId;
		}

		// Token: 0x0600D50B RID: 54539 RVA: 0x005462B4 File Offset: 0x005444B4
		internal SPFolder(SPWeb web, SPResourcePath strUrl, bool bServerRel, Guid uniqueId)
		{
			this.m_Index = -1;
			this.m_Web = web;
			this.m_strUncanonicalWebRelativeUrl = null;
			if (bServerRel && strUrl != null)
			{
				this.m_strWebRelativeUrl = this.m_Web.GetWebRelativeUrlFromUrl(strUrl, true, false);
			}
			else
			{
				this.m_strWebRelativeUrl = strUrl;
			}
			this.m_uniqueId = uniqueId;
		}

		// Token: 0x1700410F RID: 16655
		// (get) Token: 0x0600D50C RID: 54540 RVA: 0x0054631C File Offset: 0x0054451C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPBasePermissions EffectiveRawPermissions
		{
			get
			{
				if (this.m_basePerms == SPBasePermissions.EmptyMask)
				{
					this.PropertiesCore(true);
				}
				if (this.m_basePerms == SPBasePermissions.EmptyMask)
				{
					Guid guid;
					ulong num;
					bool flag;
					StorePath storePath;
					this.ParentWeb.Request.GetSecurityInfo(SPResourcePath.ToStorePath(this.ParentWeb.Path), SPResourcePath.ToStorePath(this.Path), out guid, out num, out flag, out storePath);
					this.m_basePerms = (SPBasePermissions)num;
				}
				return this.m_basePerms | SPSecurity.PermissionsAdded.Permissions;
			}
		}

		// Token: 0x0600D50D RID: 54541 RVA: 0x00546390 File Offset: 0x00544590
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void Search_GetXml(XmlTextWriter w, bool securityOnly, ref string lastItemIdOnPage, int requestLoad, bool removeInvalidXmlChars, bool writeLastItemIdOnPageToOutput)
		{
			w.WriteStartElement("Folder");
			w.WriteStartElement("Metadata");
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				w.WriteStartElement("Scope".ToLowerInvariant());
				w.WriteAttributeString("ID".ToLowerInvariant(), this.ParentList.RoleAssignments.Id.ToString("B"));
				this.ParentList.RoleAssignments.GetXml(w, SPRoleAssignmentCollection.GetXmlFlags.IncludeDenyMask);
				w.WriteEndElement();
			}
			w.WriteEndElement();
			int num;
			bool flag = int.TryParse(lastItemIdOnPage, out num);
			StringBuilder stringBuilder = new StringBuilder();
			if (flag)
			{
				if (lastItemIdOnPage != null && lastItemIdOnPage.Length > 0)
				{
					stringBuilder.Append("<Where><Gt><FieldRef Name=\"ID\"/><Value Type=\"Counter\">");
					stringBuilder.Append(lastItemIdOnPage);
					stringBuilder.Append("</Value></Gt></Where>");
				}
				stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\"/></OrderBy>");
			}
			else
			{
				stringBuilder.Append("<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileLeafRef\" /></OrderBy>");
			}
			uint num2 = this.ComputeRowLimit(this.ParentList, 4000U, requestLoad);
			SPQuery spquery = new SPQuery();
			spquery.ViewFields = string.Empty;
			if (securityOnly)
			{
				spquery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ScopeId\" />";
			}
			spquery.Query = stringBuilder.ToString();
			spquery.ListItemCollectionPosition = new SPListItemCollectionPosition(lastItemIdOnPage);
			spquery.RowLimit = num2;
			spquery.Folder = this;
			spquery.DatesInUtc = true;
			spquery.IncludeAllUserPermissions = true;
			spquery.QueryThrottleMode = SPQueryThrottleOption.Override;
			spquery.QueryOpt = SPQuery.SPQueryOpt.IgnoreCollation | SPQuery.SPQueryOpt.SearchCrawl;
			if (SPMeeting.IsMeetingWorkspaceWeb(this.ParentList.ParentWeb))
			{
				spquery.MeetingInstanceId = -1;
			}
			spquery.ExpandUserField = true;
			SPListItemCollection items = this.ParentList.GetItems(spquery);
			XmlHelperFlags xmlHelperFlags = XmlHelperFlags.SkipFieldsWithInvalidName | XmlHelperFlags.ForceBrowserRender | XmlHelperFlags.IncludeDenyMask | XmlHelperFlags.TrimScopes;
			xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.AllowRichText, true);
			xmlHelperFlags = xmlHelperFlags.SetFlag(XmlHelperFlags.RemoveInvalidXmlChars, removeInvalidXmlChars);
			using (SPChunkedStringBuffer xmlInternal = items.GetXmlInternal(null, xmlHelperFlags))
			{
				xmlInternal.WriteRaw(w);
			}
			if ((long)items.Count < (long)((ulong)num2))
			{
				lastItemIdOnPage = null;
			}
			else if (flag)
			{
				lastItemIdOnPage = items[items.Count - 1].ID.ToString(CultureInfo.InvariantCulture);
			}
			else if (items.ListItemCollectionPosition != null)
			{
				lastItemIdOnPage = items.ListItemCollectionPosition.PagingInfo;
			}
			else
			{
				lastItemIdOnPage = null;
			}
			if (writeLastItemIdOnPageToOutput)
			{
				w.WriteElementString("LastItemIdOnPage", string.IsNullOrEmpty(lastItemIdOnPage) ? "" : lastItemIdOnPage);
			}
			w.WriteEndElement();
		}

		// Token: 0x0600D50E RID: 54542 RVA: 0x00546614 File Offset: 0x00544814
		internal uint ComputeRowLimit(SPList spList, uint initialRowLimit, int requestLoad)
		{
			uint num = initialRowLimit;
			double num2 = 0.0;
			try
			{
				foreach (object obj in spList.Fields)
				{
					SPField spfield = (SPField)obj;
					if ((spfield.Type == SPFieldType.Lookup && !spfield.IsLookupToDocsField) || spfield.Type == SPFieldType.WorkflowStatus)
					{
						num2 += 1.0;
					}
				}
				if (num2 != 0.0)
				{
					num /= (uint)Math.Ceiling(0.4 * num2);
				}
				num = Math.Min(spList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation, num);
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch
			{
				num = initialRowLimit;
			}
			num = (uint)(requestLoad * (int)num / 100);
			if (num < 1U)
			{
				num = 1U;
			}
			return num;
		}

		// Token: 0x17004110 RID: 16656
		// (get) Token: 0x0600D50F RID: 54543 RVA: 0x00546708 File Offset: 0x00544908
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPAuditMaskType EffectiveAuditMask
		{
			get
			{
				if (this.m_auditMask == null)
				{
					uint num = 0U;
					SPResourcePath spresourcePath;
					SPResourcePath spresourcePath2;
					this.GetDirNameLeafName(out spresourcePath, out spresourcePath2);
					this.ParentWeb.Request.ReadAuditFlags(SPResourcePath.ToStorePath(this.ParentWeb.Path), this.ParentWeb.Site.ID, SPResourcePath.ToStorePath(spresourcePath), SPResourcePath.ToStorePath(spresourcePath2), 1, true, out num);
					this.m_auditMask = new SPAuditMaskType?((SPAuditMaskType)num);
				}
				return this.m_auditMask.Value;
			}
		}

		// Token: 0x17004111 RID: 16657
		// (get) Token: 0x0600D510 RID: 54544 RVA: 0x00546785 File Offset: 0x00544985
		[ClientCallable]
		public string ProgID
		{
			get
			{
				return (string)this.Properties["vti_progid"];
			}
		}

		// Token: 0x17004112 RID: 16658
		// (get) Token: 0x0600D511 RID: 54545 RVA: 0x0054679C File Offset: 0x0054499C
		[ClientCallable]
		internal bool IsWOPIEnabled
		{
			get
			{
				return SPWOPIHost.IsWOPIEnabled(string.Empty, this.ProgID, SPWOPIAction.Default, false);
			}
		}

		// Token: 0x17004113 RID: 16659
		// (get) Token: 0x0600D512 RID: 54546 RVA: 0x005467B0 File Offset: 0x005449B0
		internal SPFolderCollection Folders
		{
			get
			{
				this.EnsureParentFolderCollection();
				return this.m_Folders;
			}
		}

		// Token: 0x17004114 RID: 16660
		// (get) Token: 0x0600D513 RID: 54547 RVA: 0x005467C0 File Offset: 0x005449C0
		[ClientCallable]
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345", "1cb8dc53-eb83-4633-9407-6403ec8b74a7" })]
		public SPFolder ParentFolder
		{
			get
			{
				if (this.m_Folders != null)
				{
					return this.m_Folders.Folder;
				}
				int num = this.Path.DecodedUrl.LastIndexOf('/');
				if (-1 == num)
				{
					return this.m_Web.RootFolder;
				}
				string text = this.Path.DecodedUrl.Substring(0, num);
				return this.m_Web.GetFolder(SPResourcePath.FromDecodedUrl(text));
			}
		}

		// Token: 0x17004115 RID: 16661
		// (get) Token: 0x0600D514 RID: 54548 RVA: 0x00546828 File Offset: 0x00544A28
		public SPWeb ParentWeb
		{
			get
			{
				return this.m_Web;
			}
		}

		// Token: 0x17004116 RID: 16662
		// (get) Token: 0x0600D515 RID: 54549 RVA: 0x00546830 File Offset: 0x00544A30
		[PoundPercentUnsafe(Message = "Use Path instead", ID = "c107c912-d595-4308-8b62-c898a2a31345", AlternateNotImplemented = false)]
		public string Url
		{
			get
			{
				if (this.m_strUncanonicalWebRelativeUrl != null)
				{
					return this.m_strUncanonicalWebRelativeUrl;
				}
				return SPResourcePath.GetDecodedUrlOrDefault(this.Path);
			}
		}

		// Token: 0x17004117 RID: 16663
		// (get) Token: 0x0600D516 RID: 54550 RVA: 0x0054684C File Offset: 0x00544A4C
		public SPResourcePath Path
		{
			get
			{
				this.EnsureWebRelativeUrl();
				return this.m_strWebRelativeUrl;
			}
		}

		// Token: 0x17004118 RID: 16664
		// (get) Token: 0x0600D517 RID: 54551 RVA: 0x0054685C File Offset: 0x00544A5C
		[ClientCallable]
		public Guid UniqueId
		{
			get
			{
				if (this.m_htProperties != null)
				{
					string text = this.m_htProperties["vti_replid"].ToString().Substring(4);
					return new Guid(text);
				}
				this.EnsureUniqueId();
				return this.m_uniqueId;
			}
		}

		// Token: 0x17004119 RID: 16665
		// (get) Token: 0x0600D518 RID: 54552 RVA: 0x005468A0 File Offset: 0x00544AA0
		internal string ETag
		{
			get
			{
				return (string)this.Properties["vti_etag"];
			}
		}

		// Token: 0x1700411A RID: 16666
		// (get) Token: 0x0600D519 RID: 54553 RVA: 0x005468B7 File Offset: 0x00544AB7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		string ISPFileSyncObject.ETag
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
			get
			{
				return this.ETag;
			}
		}

		// Token: 0x0600D51A RID: 54554 RVA: 0x005468BF File Offset: 0x00544ABF
		internal static string BuildETag(Guid docId, int docVersion)
		{
			return SPFile.BuildETag(docId, docVersion, ETagFlags.fetNone);
		}

		// Token: 0x1700411B RID: 16667
		// (get) Token: 0x0600D51B RID: 54555 RVA: 0x005468C9 File Offset: 0x00544AC9
		[ClientCallable]
		public int ItemCount
		{
			get
			{
				this.ThrowIfNullProperties();
				return (int)this.Properties["vti_folderitemcount"];
			}
		}

		// Token: 0x1700411C RID: 16668
		// (get) Token: 0x0600D51C RID: 54556 RVA: 0x005468E8 File Offset: 0x00544AE8
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, SetProperty = false)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPStorageMetrics StorageMetrics
		{
			get
			{
				if (this.m_storageMetrics == null)
				{
					this.ThrowIfNullProperties();
					this.m_storageMetrics = new SPStorageMetrics(Convert.ToInt64(this.Properties["vti_storagemetricstotalsize"], CultureInfo.InvariantCulture), (this.Properties["vti_storagemetricslastmodified"] == null) ? DateTime.MinValue : DateTime.SpecifyKind((DateTime)this.Properties["vti_storagemetricslastmodified"], DateTimeKind.Utc), Convert.ToInt64(this.Properties["vti_storagemetricstotalfilestreamsize"], CultureInfo.InvariantCulture), Convert.ToInt64(this.Properties["vti_storagemetricstotalfilecount"], CultureInfo.InvariantCulture));
				}
				return this.m_storageMetrics;
			}
		}

		// Token: 0x1700411D RID: 16669
		// (get) Token: 0x0600D51D RID: 54557 RVA: 0x00546999 File Offset: 0x00544B99
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		public string Name
		{
			get
			{
				return global::System.IO.Path.GetFileName(this.Url);
			}
		}

		// Token: 0x1700411E RID: 16670
		// (get) Token: 0x0600D51E RID: 54558 RVA: 0x005469A8 File Offset: 0x00544BA8
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[PoundPercentUnsafe(Message = "Use ServerRelativePath instead", ID = "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", AlternateNotImplemented = false)]
		public string ServerRelativeUrl
		{
			get
			{
				if (SPResourcePath.GetDecodedUrlOrDefault(this.m_Web.ServerRelativePath) == "/")
				{
					return this.m_Web.ServerRelativeUrl + this.Url;
				}
				return this.m_Web.ServerRelativeUrl + "/" + this.Url;
			}
		}

		// Token: 0x1700411F RID: 16671
		// (get) Token: 0x0600D51F RID: 54559 RVA: 0x00546A04 File Offset: 0x00544C04
		[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		public SPResourcePath ServerRelativePath
		{
			get
			{
				if (SPResourcePath.GetDecodedUrlOrDefault(this.m_Web.ServerRelativePath) == "/")
				{
					return SPResourcePath.Concat(this.m_Web.ServerRelativePath, this.Path);
				}
				return SPResourcePath.Concat(this.m_Web.ServerRelativePath, SPResourcePath.DirectorySeparator, this.Path);
			}
		}

		// Token: 0x17004120 RID: 16672
		// (get) Token: 0x0600D520 RID: 54560 RVA: 0x00546A5F File Offset: 0x00544C5F
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFolderCanonicalId(this);
			}
		}

		// Token: 0x17004121 RID: 16673
		// (get) Token: 0x0600D521 RID: 54561 RVA: 0x00546A68 File Offset: 0x00544C68
		// (set) Token: 0x0600D522 RID: 54562 RVA: 0x00546AB0 File Offset: 0x00544CB0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[PoundPercentUnsafe("Use WelcomePagePath/WelcomePageParameters instead", "75e6afcb-c3c8-46ca-b73a-22d40f900486")]
		[ClientCallable]
		public string WelcomePage
		{
			get
			{
				this.ThrowIfNullProperties();
				if (this.m_strRedirectUrl == null)
				{
					string text = (string)this.Properties["vti_welcomepage"];
					if (text == null)
					{
						text = string.Empty;
					}
					this.m_strRedirectUrl = text;
				}
				return this.m_strRedirectUrl;
			}
			set
			{
				string text = null;
				SPResourcePath spresourcePath = null;
				string text2 = null;
				if (this.ParentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb) && !this.ParentWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						this.WelcomePage = value;
						this.Update();
						return;
					}
				}
				if (value != null && value != string.Empty)
				{
					bool flag = false;
					int num = int.MaxValue;
					int num2 = int.MaxValue;
					int num3 = value.IndexOf("..");
					if (num3 > 0)
					{
						int num4 = value.IndexOf('?');
						if (num4 >= 0)
						{
							num = num4;
						}
						if (num3 < num)
						{
							num4 = value.IndexOf('#');
							if (num4 >= 0)
							{
								num2 = num4;
							}
						}
					}
					if (num3 < 0 || num3 > num || num3 > num2)
					{
						bool flag2 = false;
						text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(value, true, out flag2);
						if (!flag2 && text[0] != '/')
						{
							flag = true;
						}
					}
					if (!flag)
					{
						throw new ArgumentException(SPResource.GetString("InvalidWelcomePage", new object[0]));
					}
					this.ExtractWelcomePageParts(text, out spresourcePath, out text2);
				}
				else
				{
					text = string.Empty;
					spresourcePath = SPResourcePath.EmptyPath;
					text2 = string.Empty;
				}
				this.SetWelcomePage(spresourcePath, text2);
				this.Properties["vti_welcomepage"] = text;
				this.m_strRedirectUrl = text;
			}
		}

		// Token: 0x0600D523 RID: 54563 RVA: 0x00546C10 File Offset: 0x00544E10
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal void SetWelcomePage(SPResourcePath welcomePagePath, string welcomePageParameters)
		{
			if (SPResourcePath.IsNullOrEmpty(welcomePagePath) && !string.IsNullOrEmpty(welcomePageParameters))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(20465670U, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentException));
			}
			if (!string.IsNullOrEmpty(welcomePageParameters) && welcomePageParameters[0] != '?' && welcomePageParameters[0] != '#')
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(20465671U, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentException));
			}
			if (welcomePagePath != null && welcomePagePath.DecodedUrl.Length > SPGlobal.MAX_FULL_URL_LENGTH)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(20465672U, ULSCat.msoulscat_WSS_General, "welcomePagePath", typeof(ArgumentOutOfRangeException));
			}
			if (welcomePageParameters != null && welcomePageParameters.Length > 2048)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(20465673U, ULSCat.msoulscat_WSS_General, "welcomePageParameters", typeof(ArgumentOutOfRangeException));
			}
			this.Properties["vti_welcomepagepath"] = ((welcomePagePath != null) ? welcomePagePath.DecodedUrl : string.Empty);
			this.Properties["vti_welcomepagequery"] = welcomePageParameters ?? string.Empty;
			this.Properties["vti_welcomepage"] = SPResourcePath.GetDecodedUrlOrDefault(welcomePagePath) + welcomePageParameters;
		}

		// Token: 0x17004122 RID: 16674
		// (get) Token: 0x0600D524 RID: 54564 RVA: 0x00546D4C File Offset: 0x00544F4C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPResourcePath WelcomePagePath
		{
			get
			{
				this.ThrowIfNullProperties();
				string text = (string)this.Properties["vti_welcomepagepath"];
				return SPResourcePath.FromDecodedUrl(text) ?? SPResourcePath.EmptyPath;
			}
		}

		// Token: 0x17004123 RID: 16675
		// (get) Token: 0x0600D525 RID: 54565 RVA: 0x00546D84 File Offset: 0x00544F84
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal string WelcomePageParameters
		{
			get
			{
				this.ThrowIfNullProperties();
				return (string)this.Properties["vti_welcomepagequery"];
			}
		}

		// Token: 0x17004124 RID: 16676
		// (get) Token: 0x0600D526 RID: 54566 RVA: 0x00546DA1 File Offset: 0x00544FA1
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFileCollection Files
		{
			get
			{
				if (this.m_fileCollection == null)
				{
					this.m_fileCollection = new SPFileCollection(this.m_Web, this);
				}
				return this.m_fileCollection;
			}
		}

		// Token: 0x17004125 RID: 16677
		// (get) Token: 0x0600D527 RID: 54567 RVA: 0x00546DC3 File Offset: 0x00544FC3
		[ClientCallable(Name = "Folders")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		public SPFolderCollection SubFolders
		{
			get
			{
				if (this.m_folderCollection == null)
				{
					this.m_folderCollection = new SPFolderCollection(this.m_Web, this);
				}
				return this.m_folderCollection;
			}
		}

		// Token: 0x0600D528 RID: 54568 RVA: 0x00546DE5 File Offset: 0x00544FE5
		[ClientCallable]
		public SPChangeCollection GetListItemChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
		{
			query.RequireSecurityTrim = true;
			return this.GetChangesPrivate(query, "SPFolderGetListItemChanges");
		}

		// Token: 0x0600D529 RID: 54569 RVA: 0x00546DFA File Offset: 0x00544FFA
		[ClientCallable]
		public SPChangeCollection GetChanges([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPChangeQuery query)
		{
			return this.GetChangesPrivate(query, "SPFolderGetChanges");
		}

		// Token: 0x0600D52A RID: 54570 RVA: 0x00546E08 File Offset: 0x00545008
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		private SPChangeCollection GetChangesPrivate(SPChangeQuery query, string scenarioName)
		{
			if (this.ParentList == null)
			{
				throw new NotSupportedException();
			}
			uint num;
			uint num2;
			uint num3;
			uint num4;
			if (RESTfulOperationContext.Current != null)
			{
				num = TaggingUtilities.ReserveTag(21504408U);
				num2 = TaggingUtilities.ReserveTag(21504409U);
				num3 = TaggingUtilities.ReserveTag(21504410U);
				num4 = TaggingUtilities.ReserveTag(21504411U);
			}
			else
			{
				num = TaggingUtilities.ReserveTag(21504412U);
				num2 = TaggingUtilities.ReserveTag(21504413U);
				num3 = TaggingUtilities.ReserveTag(21504414U);
				num4 = TaggingUtilities.ReserveTag(21504415U);
			}
			SPChangeCollection spchangeCollection2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(scenarioName, num, num2, num4, SPLogType.Engagement, null))
			{
				try
				{
					SPListItem item = this.Item;
					if ((item == null || !item.DoesUserHavePermissions(SPBasePermissions.OpenItems)) && (item != null || !this.ParentList.DoesUserHavePermissions(SPBasePermissions.OpenItems)))
					{
						throw new UnauthorizedAccessException();
					}
					string text = SPResourcePath.ToDecodedUrl(this.ParentWeb.GetServerRelativeUrlFromUrl(this.Path, true, false));
					if (text.StartsWith("/", StringComparison.InvariantCulture))
					{
						text = text.Substring(1);
					}
					query.PathLike = text;
					SPChangeCollection spchangeCollection = new SPChangeCollection(this.ParentList, query);
					query.PathLike = string.Empty;
					spreliabilityMonitor.Success(null);
					spchangeCollection2 = spchangeCollection;
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(num3, ex, null);
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
			return spchangeCollection2;
		}

		// Token: 0x17004126 RID: 16678
		// (get) Token: 0x0600D52B RID: 54571 RVA: 0x00546F78 File Offset: 0x00545178
		[ClientCallableProperty(Name = "Activities", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, ExcludeFromDefaultRetrieve = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal SPActivityEntitySet Activities
		{
			get
			{
				if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetFolderActivities))
				{
					return null;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				SPActivityEntitySet spactivityEntitySet2;
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPFolder.Activities", TaggingUtilities.ReserveTag(21780160U), TaggingUtilities.ReserveTag(21780161U), TaggingUtilities.ReserveTag(21780162U), SPLogType.Engagement, dictionary))
				{
					SPActivityEntitySet spactivityEntitySet = null;
					try
					{
						this.CheckPermissions(SPBasePermissions.ViewListItems);
						spactivityEntitySet = new SPActivityEntitySet(this);
						spreliabilityMonitor.Success(dictionary);
					}
					catch (UnauthorizedAccessException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21780163U), ex, null);
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(21780164U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPFolder.Activities: Exception while getting SPFolder Activities. Exception: [{0}]", new object[] { ex2 });
						spreliabilityMonitor.UnexpectedFailure(ex2, null);
						throw;
					}
					spactivityEntitySet2 = spactivityEntitySet;
				}
				return spactivityEntitySet2;
			}
		}

		// Token: 0x17004127 RID: 16679
		// (get) Token: 0x0600D52C RID: 54572 RVA: 0x0054706C File Offset: 0x0054526C
		public Guid ContainingDocumentLibrary
		{
			get
			{
				if (!this.m_bFetchedContainingDocLib)
				{
					string containingList = this.m_Web.Request.GetContainingList(this.m_Web.Url, SPResourcePath.ToStorePath(this.Path), false, true);
					if (string.IsNullOrEmpty(containingList))
					{
						this.m_containingDocLibId = Guid.Empty;
					}
					else
					{
						this.m_containingDocLibId = new Guid(containingList);
					}
					this.m_bFetchedContainingDocLib = true;
				}
				return this.m_containingDocLibId;
			}
		}

		// Token: 0x17004128 RID: 16680
		// (get) Token: 0x0600D52D RID: 54573 RVA: 0x005470D8 File Offset: 0x005452D8
		public bool RequiresCheckout
		{
			get
			{
				SPDocumentLibrary documentLibrary = this.DocumentLibrary;
				return documentLibrary != null && documentLibrary.ForceCheckout;
			}
		}

		// Token: 0x17004129 RID: 16681
		// (get) Token: 0x0600D52E RID: 54574 RVA: 0x005470F8 File Offset: 0x005452F8
		public SPDocumentLibrary DocumentLibrary
		{
			get
			{
				if (this.m_doclib == null)
				{
					Guid containingDocumentLibrary = this.ContainingDocumentLibrary;
					if (containingDocumentLibrary == Guid.Empty)
					{
						this.m_doclib = null;
					}
					else
					{
						this.m_doclib = this.ParentWeb.Lists.GetListById(containingDocumentLibrary, false) as SPDocumentLibrary;
					}
				}
				return this.m_doclib;
			}
		}

		// Token: 0x1700412A RID: 16682
		// (get) Token: 0x0600D52F RID: 54575 RVA: 0x00547150 File Offset: 0x00545350
		[ClientCallable]
		public bool Exists
		{
			get
			{
				bool flag = false;
				try
				{
					Hashtable hashtable = this.PropertiesCore(false);
					flag = hashtable != null;
				}
				catch
				{
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x0600D530 RID: 54576 RVA: 0x00547188 File Offset: 0x00545388
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		private void GetDirNameLeafName(out SPResourcePath dirName, out SPResourcePath leafName)
		{
			SPResourcePath spresourcePath = SPUtility.ServerRelativeUrlForStore(this.ParentWeb.GetServerRelativeUrlFromUrl(this.Path, true, false));
			Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(spresourcePath, out dirName, out leafName);
		}

		// Token: 0x0600D531 RID: 54577 RVA: 0x005471B8 File Offset: 0x005453B8
		internal bool CheckExists()
		{
			bool flag = false;
			try
			{
				SPResourcePath path = this.Path;
				Guid uniqueId = this.UniqueId;
				flag = path != null && uniqueId != Guid.Empty;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600D532 RID: 54578 RVA: 0x00547208 File Offset: 0x00545408
		internal bool CheckPermissions(SPBasePermissions mask)
		{
			return (this.EffectiveRawPermissions & mask) == mask;
		}

		// Token: 0x1700412B RID: 16683
		// (get) Token: 0x0600D533 RID: 54579 RVA: 0x00547218 File Offset: 0x00545418
		[ClientCallable(Name = "ListItemAllFields")]
		public SPListItem Item
		{
			get
			{
				if (this.m_Item == null)
				{
					if (this.m_Folders == null)
					{
						this.m_Item = this.m_Web.GetItem(this.ServerRelativePath, false, false, false, new string[0]);
					}
					else
					{
						this.m_Item = this.m_Folders.Folder.GetItem(this.ServerRelativePath, new string[0]);
					}
				}
				return this.m_Item;
			}
		}

		// Token: 0x0600D534 RID: 54580 RVA: 0x0054727F File Offset: 0x0054547F
		internal void InitializeItem(SPListItem item)
		{
			if (this.m_Item == null && item != null)
			{
				this.m_Item = item;
			}
		}

		// Token: 0x0600D535 RID: 54581 RVA: 0x00547294 File Offset: 0x00545494
		internal Hashtable PropertiesCore(bool throwException)
		{
			if (this.m_htProperties == null)
			{
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				if (this.m_Folders == null)
				{
					this.m_PropertyArray = this.m_Web.GetFileOrFolderProperties(this.Path, (ListDocsFlags)8200, throwException, out spbasePermissions);
				}
				else
				{
					this.m_PropertyArray = this.m_Folders.Folder.m_SubFolders[1, this.m_Index];
					if (this.m_PropertyArray == this.m_Folders.Folder.m_SubFolders)
					{
						this.m_PropertyArray = this.m_Web.GetFileOrFolderProperties(this.Path, ListDocsFlags.ListDocsFlags_Folders, throwException, out spbasePermissions);
						if (this.m_PropertyArray != null)
						{
							this.m_Folders.Folder.m_SubFolders[1, this.m_Index] = this.m_PropertyArray;
						}
					}
					else if (this.m_Folders.Folder.m_SubFolders[2, this.m_Index] != null)
					{
						spbasePermissions = (SPBasePermissions)this.m_Folders.Folder.m_SubFolders[2, this.m_Index];
					}
				}
				if (this.m_PropertyArray != null)
				{
					this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
				}
				this.m_basePerms = spbasePermissions;
			}
			return this.m_htProperties;
		}

		// Token: 0x1700412C RID: 16684
		// (get) Token: 0x0600D536 RID: 54582 RVA: 0x005473C2 File Offset: 0x005455C2
		public Hashtable Properties
		{
			get
			{
				return this.PropertiesCore(false);
			}
		}

		// Token: 0x1700412D RID: 16685
		// (get) Token: 0x0600D537 RID: 54583 RVA: 0x005473CB File Offset: 0x005455CB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		internal ISet<string> IndexedPropertyKeys
		{
			get
			{
				if (this.m_indexedPropertyKeys == null)
				{
					this.m_indexedPropertyKeys = SPUtilityInternal.GetIndexedPropertyKeys(this.Properties);
				}
				return this.m_indexedPropertyKeys;
			}
		}

		// Token: 0x1700412E RID: 16686
		// (get) Token: 0x0600D538 RID: 54584 RVA: 0x005473EC File Offset: 0x005455EC
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableProperty(Name = "Properties")]
		internal SPPropertyValues Properties_Client
		{
			get
			{
				this.ThrowIfNullProperties();
				if (this.m_allProps == null)
				{
					this.m_allProps = new SPFolderPropertyValues(this);
				}
				return this.m_allProps;
			}
		}

		// Token: 0x0600D539 RID: 54585 RVA: 0x0054740E File Offset: 0x0054560E
		public void AddProperty(object key, object value)
		{
			this.Properties.Add(key, value);
		}

		// Token: 0x0600D53A RID: 54586 RVA: 0x0054741D File Offset: 0x0054561D
		public void DeleteProperty(object key)
		{
			this.Properties.Remove(key);
		}

		// Token: 0x0600D53B RID: 54587 RVA: 0x0054742B File Offset: 0x0054562B
		public void SetProperty(object key, object value)
		{
			this.Properties[key] = value;
		}

		// Token: 0x0600D53C RID: 54588 RVA: 0x0054743A File Offset: 0x0054563A
		public object GetProperty(object key)
		{
			return this.Properties[key];
		}

		// Token: 0x1700412F RID: 16687
		// (get) Token: 0x0600D53D RID: 54589 RVA: 0x00547448 File Offset: 0x00545648
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public SPAudit Audit
		{
			get
			{
				if (this.m_Audit == null)
				{
					this.m_Audit = new SPAudit(this.m_Web, (this.m_Web.ServerRelativeUrl == "/") ? ("/" + this.Url) : (this.m_Web.ServerRelativeUrl + "/" + this.Url), SPAuditItemType.Folder, this);
				}
				return this.m_Audit;
			}
		}

		// Token: 0x17004130 RID: 16688
		// (get) Token: 0x0600D53E RID: 54590 RVA: 0x005474BA File Offset: 0x005456BA
		[ClientCallable]
		public DateTime TimeLastModified
		{
			get
			{
				this.ThrowIfNullProperties();
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timelastmodified"], DateTimeKind.Utc);
			}
		}

		// Token: 0x17004131 RID: 16689
		// (get) Token: 0x0600D53F RID: 54591 RVA: 0x005474E0 File Offset: 0x005456E0
		internal DateTime? NextToLastTimeModified
		{
			get
			{
				this.ThrowIfNullProperties();
				DateTime? dateTime = null;
				object obj;
				if ((obj = this.Properties["vti_nexttolasttimemodified"]) != null)
				{
					dateTime = new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc));
				}
				return dateTime;
			}
		}

		// Token: 0x17004132 RID: 16690
		// (get) Token: 0x0600D540 RID: 54592 RVA: 0x00547525 File Offset: 0x00545725
		[ClientCallable]
		public DateTime TimeCreated
		{
			get
			{
				this.ThrowIfNullProperties();
				return DateTime.SpecifyKind((DateTime)this.Properties["vti_timecreated"], DateTimeKind.Utc);
			}
		}

		// Token: 0x0600D541 RID: 54593 RVA: 0x00547548 File Offset: 0x00545748
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		void ISPFileSyncObject.Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag)
		{
			this.UpdateInternal(true, useIncomingCreatedTime, matchingETag, originatorId, updateNoVersion, out newETag);
		}

		// Token: 0x0600D542 RID: 54594 RVA: 0x00547558 File Offset: 0x00545758
		[ClientCallable]
		public void Update()
		{
			string text = null;
			this.UpdateInternal(false, false, null, Guid.Empty, false, out text);
		}

		// Token: 0x0600D543 RID: 54595 RVA: 0x00547578 File Offset: 0x00545778
		internal void Update(SPFolderUpdateInformation parameters)
		{
			string text = null;
			this.UpdateInternal(parameters.UseIncomingLastModifiedTime, parameters.UseIncomingCreatedTime, parameters.MatchingETag, parameters.OriginatorId, parameters.UpdateNoVersion, out text);
		}

		// Token: 0x0600D544 RID: 54596 RVA: 0x005475B0 File Offset: 0x005457B0
		private void UpdateInternal(bool useIncomingLastModifiedTime, bool useIncomingCreatedTime, string matchingETag, Guid originatorId, bool updateNoVersion, out string newETag)
		{
			newETag = null;
			if (this.m_htProperties != null)
			{
				if (this.m_indexedPropertyKeys != null)
				{
					SPUtilityInternal.SetIndexedPropertyKeys(this.m_htProperties, this.m_indexedPropertyKeys);
				}
				SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
				try
				{
					byte b = 0;
					this.m_Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(this.m_Web.Path), SPResourcePath.ToStorePath(this.Path), null, this.m_PropertyArray, false, false, useIncomingLastModifiedTime, useIncomingCreatedTime, true, matchingETag, ref originatorId, updateNoVersion, out newETag, out b);
				}
				finally
				{
					this.DirtyThisFolderObject();
				}
			}
		}

		// Token: 0x0600D545 RID: 54597 RVA: 0x00547650 File Offset: 0x00545850
		internal void UpdateOnImport(bool isCopy)
		{
			if (this.m_htProperties != null)
			{
				SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
				try
				{
					byte b = 0;
					string text = null;
					Guid empty = Guid.Empty;
					this.m_Web.Request.UpdateFileOrFolderProperties(SPResourcePath.ToStorePath(this.m_Web.Path), SPResourcePath.ToStorePath(this.Path), null, this.m_PropertyArray, !isCopy, false, isCopy, false, true, null, ref empty, false, out text, out b);
				}
				finally
				{
					this.DirtyThisFolderObject();
				}
			}
		}

		// Token: 0x0600D546 RID: 54598 RVA: 0x005476DC File Offset: 0x005458DC
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		private void EnsureParentFolderCollection()
		{
			if (this.m_Folders != null)
			{
				return;
			}
			this.m_Folders = this.ParentFolder.Folders;
			this.m_Index = this.m_Folders[this.Url].m_Index;
		}

		// Token: 0x0600D547 RID: 54599 RVA: 0x00547714 File Offset: 0x00545914
		[PoundPercentUnsafe(ID = "35390446-3e78-4804-b4e9-89d264392573", Message = "Use EnsureSubFolder(SPResourcePath) instead")]
		internal SPFolder EnsureSubFolder(string path)
		{
			SPFolder folder = this.ParentWeb.GetFolder(global::System.IO.Path.Combine(this.Url, path));
			SPFolder spfolder = folder;
			List<SPFolder> list = new List<SPFolder>();
			while (!spfolder.Exists)
			{
				list.Add(spfolder);
				spfolder = spfolder.ParentFolder;
			}
			for (int i = list.Count - 1; i >= 0; i--)
			{
				spfolder = spfolder.SubFolders.Add(list[i].Url);
			}
			return spfolder;
		}

		// Token: 0x0600D548 RID: 54600 RVA: 0x00547788 File Offset: 0x00545988
		internal SPFolder EnsureSubFolder(SPResourcePath folderPath)
		{
			SPFolder folder = this.ParentWeb.GetFolder(SPUrlUtility.CombineUrl(this.Path, folderPath));
			SPFolder spfolder = folder;
			List<SPFolder> list = new List<SPFolder>();
			while (!spfolder.Exists)
			{
				list.Add(spfolder);
				spfolder = spfolder.ParentFolder;
			}
			for (int i = list.Count - 1; i >= 0; i--)
			{
				spfolder = spfolder.SubFolders.Add(list[i].Path, null);
			}
			return spfolder;
		}

		// Token: 0x0600D549 RID: 54601 RVA: 0x005477FC File Offset: 0x005459FC
		internal void InitializeProperties(object metainfo, SPBasePermissions permMask)
		{
			this.m_PropertyArray = metainfo;
			this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
			this.m_basePerms = permMask;
			this.m_uniqueId = new Guid(this.m_htProperties["vti_replid"].ToString().Substring(4));
		}

		// Token: 0x0600D54A RID: 54602 RVA: 0x00547850 File Offset: 0x00545A50
		internal void EnsureFileFolderData()
		{
			if (!this.m_bFilesAndFoldersInited)
			{
				uint num = 0U;
				uint num2 = 0U;
				this.m_Web.GetFileAndFolderProperties(this.Path, ref this.m_Files, ref this.m_SubFolders, ref num, ref num2);
				this.m_NumberOfFiles = (int)num;
				this.m_NumberOfSubFolders = (int)num2;
				this.m_bFilesAndFoldersInited = true;
			}
		}

		// Token: 0x0600D54B RID: 54603 RVA: 0x0054789F File Offset: 0x00545A9F
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Url;
		}

		// Token: 0x0600D54C RID: 54604 RVA: 0x005478A8 File Offset: 0x00545AA8
		[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath) instead", ID = "fb9ac80d-8b22-4821-82aa-daac74ac39bd")]
		public void MoveTo(string strNewUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			string text2;
			this.MoveCopyInternal(spresourcePath, false, null, Guid.Empty, out text2);
		}

		// Token: 0x0600D54D RID: 54605 RVA: 0x005478D4 File Offset: 0x00545AD4
		[ClientCallable(Name = "MoveTo")]
		[PoundPercentUnsafe(Message = "Use MoveTo(SPResourcePath newPath) instead", ID = "9f2b7895-67b6-48bf-af38-2228d276894c")]
		internal void MoveTo_Client(string newUrl)
		{
			if (string.IsNullOrEmpty(newUrl))
			{
				throw SPUtility.GetStandardArgumentNullException("newUrl");
			}
			this.MoveTo(newUrl);
		}

		// Token: 0x0600D54E RID: 54606 RVA: 0x005478F0 File Offset: 0x00545AF0
		[ClientCallable(Name = "MoveToUsingPath", IsBeta = true)]
		public void MoveTo([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] [ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath newPath)
		{
			if (newPath == null || string.IsNullOrEmpty(newPath.DecodedUrl))
			{
				throw SPUtility.GetStandardArgumentNullException("newPath");
			}
			string text;
			this.MoveCopyInternal(newPath, false, null, Guid.Empty, out text);
		}

		// Token: 0x0600D54F RID: 54607 RVA: 0x00547930 File Offset: 0x00545B30
		[PoundPercentUnsafe(ID = "da151097-f801-4b38-b284-1d38edb149a7", Message = "AddSubFolder(SPResourcePath leafPath) instead")]
		[ClientCallable]
		internal void AddSubFolder(string leafName)
		{
			SPListItem splistItem = this.ParentList.AddItem(this.Url, SPFileSystemObjectType.Folder, leafName);
			splistItem["FileLeafRef"] = leafName;
			splistItem["ContentType"] = SPUtility.GetLocalizedString("$Resources: core,Folder;", "core", this.ParentWeb.Language);
			splistItem.Update();
		}

		// Token: 0x0600D550 RID: 54608 RVA: 0x00547988 File Offset: 0x00545B88
		[ClientCallable(Name = "AddSubFolderUsingPath", IsBeta = true)]
		internal void AddSubFolder([ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Path)] [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPResourcePath leafPath)
		{
			SPListItem splistItem = this.ParentList.AddItem(this.Path, SPFileSystemObjectType.Folder, leafPath);
			splistItem["FileLeafRef"] = leafPath;
			splistItem["ContentType"] = SPUtility.GetLocalizedString("$Resources: core,Folder;", "core", this.ParentWeb.Language);
			splistItem.Update();
		}

		// Token: 0x0600D551 RID: 54609 RVA: 0x005479E0 File Offset: 0x00545BE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InternalInterface)]
		void ISPFileSyncObject.MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list)
		{
			this.MoveCopyInternal(newUrl, false, etagMatch, originatorId, out newETag);
		}

		// Token: 0x0600D552 RID: 54610 RVA: 0x005479F0 File Offset: 0x00545BF0
		[PoundPercentUnsafe("Use CopyTo(SPResourcePath) instead", "301ee094-77a4-4d33-8468-8482d7ccac28")]
		public void CopyTo(string strNewUrl)
		{
			string text = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(strNewUrl, true);
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			this.CopyTo(spresourcePath);
		}

		// Token: 0x0600D553 RID: 54611 RVA: 0x00547A14 File Offset: 0x00545C14
		public void CopyTo(SPResourcePath newPath)
		{
			if (newPath == null)
			{
				throw new ArgumentNullException("newPath");
			}
			string text;
			this.MoveCopyInternal(newPath, true, null, Guid.Empty, out text);
		}

		// Token: 0x0600D554 RID: 54612 RVA: 0x00547A48 File Offset: 0x00545C48
		private void MoveCopyInternal(SPResourcePath newPath, bool bIsCopy, string etagMatch, Guid originatorId, out string newETag)
		{
			SPResourcePath webRelativeUrlFromUrl = this.m_Web.GetWebRelativeUrlFromUrl(newPath, true, false);
			try
			{
				this.m_Web.Request.MoveUrl(this.m_Web.Url, SPResourcePath.ToStorePath(this.Path), SPResourcePath.ToStorePath(webRelativeUrlFromUrl), bIsCopy ? MoveUrlFlags.IsCopy : ((MoveUrlFlags)0), etagMatch, ref originatorId, out newETag, false);
				if (!bIsCopy)
				{
					this.m_strWebRelativeUrl = webRelativeUrlFromUrl;
					this.m_strUncanonicalWebRelativeUrl = null;
					this.m_uniqueId = Guid.Empty;
				}
			}
			finally
			{
				if (!bIsCopy)
				{
					this.DirtyThisFolderObject();
				}
				else
				{
					this.DirtyFolderCollection();
				}
			}
		}

		// Token: 0x0600D555 RID: 54613 RVA: 0x00547AE0 File Offset: 0x00545CE0
		private void DirtyFolderCollection()
		{
			if (this.m_Folders != null)
			{
				this.m_Folders.SetParentFolderAsDirty();
				this.m_Folders = null;
				this.m_Index = -1;
			}
			this.DirtyThisFolderObject();
		}

		// Token: 0x0600D556 RID: 54614 RVA: 0x00547B0C File Offset: 0x00545D0C
		internal void DirtyThisFolderObject()
		{
			if (this.m_Folders != null)
			{
				this.m_Folders.Folder.m_SubFolders[1, this.m_Index] = this.m_Folders.Folder.m_SubFolders;
			}
			this.m_bFetchedContainingDocLib = false;
			this.m_doclib = null;
			this.m_bFetchedListId = false;
			this.m_bFilesAndFoldersInited = false;
			this.m_PropertyArray = null;
			this.m_htProperties = null;
			this.m_indexedPropertyKeys = null;
			this.m_Item = null;
			this.m_strRedirectUrl = null;
			this.m_basePerms = SPBasePermissions.EmptyMask;
			this.m_auditMask = null;
		}

		// Token: 0x0600D557 RID: 54615 RVA: 0x00547BA0 File Offset: 0x00545DA0
		private Guid DeleteCore(DeleteOp deleteOp, bool deleteOnlyIfEmpty, string etagMatch, Guid originatorId, bool ignoreCompliancePolicy = false)
		{
			Guid guid;
			try
			{
				DeleteFlags deleteFlags = (deleteOnlyIfEmpty ? DeleteFlags.DelFlag_DeleteOnlyIfEmpty : DeleteFlags.DelFlag_None);
				if (!SPKillSwitch.IsActivated(new Guid("7a6b6437-f46f-4763-8cc9-4a94aef1d9c1"), "01/17/2018", "IgnoreComplianceInFolderDelete"))
				{
					deleteFlags |= (ignoreCompliancePolicy ? DeleteFlags.DelFlag_IgnoreCompliancePolicy : DeleteFlags.DelFlag_None);
				}
				this.m_Web.Request.DeleteUrl(this.m_Web.Url, SPResourcePath.ToStorePath(this.Path), deleteFlags, etagMatch, (uint)deleteOp, ref originatorId, out guid);
			}
			finally
			{
				this.DirtyFolderCollection();
			}
			return guid;
		}

		// Token: 0x0600D558 RID: 54616 RVA: 0x00547C24 File Offset: 0x00545E24
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			this.DeleteCore(DeleteOp.Delete, false, null, Guid.Empty, false);
		}

		// Token: 0x0600D559 RID: 54617 RVA: 0x00547C36 File Offset: 0x00545E36
		[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
		public Guid Recycle()
		{
			return this.DeleteCore(DeleteOp.Recycle, false, null, Guid.Empty, false);
		}

		// Token: 0x0600D55A RID: 54618 RVA: 0x00547C47 File Offset: 0x00545E47
		internal Guid Recycle(bool deleteOnlyIfEmpty, string etagMatch)
		{
			return this.DeleteCore(DeleteOp.Recycle, deleteOnlyIfEmpty, etagMatch, Guid.Empty, false);
		}

		// Token: 0x0600D55B RID: 54619 RVA: 0x00547C58 File Offset: 0x00545E58
		internal Guid RecyclebyRetention(bool deleteOnlyIfEmpty, string etagMatch)
		{
			if (!SPImportContext.Current.IsRunning && !this.m_Web.CurrentUser.UserToken.IsSystemAccount)
			{
				ULS.SendTraceTag(34969036U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Unexpected, "Recycle with ignoreCompliancePolicy for folder {0} by non-admin user", new object[] { this.Url });
				throw new UnauthorizedAccessException(SPResource.GetString("NeedToBeSiteAdmin", new object[0]));
			}
			ULS.SendTraceTag(34969037U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Recycle with ignoreCompliancePolicy for folder {0} by admin user", new object[] { this.Url });
			return this.DeleteCore(DeleteOp.Recycle, deleteOnlyIfEmpty, etagMatch, Guid.Empty, true);
		}

		// Token: 0x0600D55C RID: 54620 RVA: 0x00547CFB File Offset: 0x00545EFB
		internal void TryRecycle(bool deleteOnlyIfEmpty, string etagMatch, Guid originatorId)
		{
			this.DeleteCore(DeleteOp.TryRecycle, deleteOnlyIfEmpty, etagMatch, originatorId, false);
		}

		// Token: 0x0600D55D RID: 54621 RVA: 0x00547D0C File Offset: 0x00545F0C
		public SPResourcePath GetUniqueFilename(SPResourcePath filename, SPResourcePath uniquifierPrefix, SPResourcePath uniquifierSuffix)
		{
			if (uniquifierPrefix == null)
			{
				throw SPUtility.GetStandardArgumentNullException("uniquifierPrefix");
			}
			if (uniquifierSuffix == null)
			{
				throw SPUtility.GetStandardArgumentNullException("uniquifierSuffix");
			}
			if (uniquifierPrefix.DecodedUrl.Length > SPConstants.MaxFileNameUniquifierPrefixSuffixLength)
			{
				throw SPUtility.GetStandardArgumentException("uniquifierPrefix");
			}
			if (uniquifierSuffix.DecodedUrl.Length > SPConstants.MaxFileNameUniquifierPrefixSuffixLength)
			{
				throw SPUtility.GetStandardArgumentException("uniquifierSuffix");
			}
			SPResourcePath spresourcePath = this.ServerRelativePath;
			spresourcePath = SPResourcePath.FromDecodedUrl(spresourcePath.DecodedUrl.TrimStart(new char[] { '/' }));
			StorePath storePath = SPResourcePath.ToStorePath(filename);
			try
			{
				this.m_Web.Request.GetUniqueFilename(SPResourcePath.ToStorePath(spresourcePath), SPResourcePath.ToStorePath(uniquifierPrefix), SPResourcePath.ToStorePath(uniquifierSuffix), ref storePath);
			}
			finally
			{
				filename = SPResourcePath.FromDecodedUrl(storePath.strPath);
			}
			return filename;
		}

		// Token: 0x0600D55E RID: 54622 RVA: 0x00547DF0 File Offset: 0x00545FF0
		[PoundPercentUnsafe(Message = "Use GetUniqueFilename(SPResourcePath, SPResourcePath, SPResourcePath) instead", ID = "a87ae0f8-dfb2-4a68-b320-d94a97bd1f34")]
		internal string GetUniqueFilename(string filename, string uniquifierPrefix, string uniquifierSuffix)
		{
			return SPResourcePath.GetDecodedUrlOrDefault(this.GetUniqueFilename(SPResourcePath.FromDecodedUrlUnsafe(filename, false), SPResourcePath.FromDecodedUrlUnsafe(uniquifierPrefix, false), SPResourcePath.FromDecodedUrlUnsafe(uniquifierSuffix, false)));
		}

		// Token: 0x0600D55F RID: 54623 RVA: 0x00547E14 File Offset: 0x00546014
		private void InitializeCorrespondingItems(params string[] fields)
		{
			string text = "";
			if (fields != null && fields.Length > 0)
			{
				foreach (string text2 in fields)
				{
					if (text2 != null)
					{
						text += text2;
					}
				}
			}
			if (this.m_FieldList != text)
			{
				if (this.m_FileRefDict != null)
				{
					ULS.SendTraceTag(942957170U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPFolder.InitializeCorrespondingItems: hash table invalidated");
				}
				this.m_FieldList = text;
				this.m_FileRefDict = null;
			}
			if (this.m_FileRefDict == null)
			{
				string text3 = null;
				string containingList = this.m_Web.Request.GetContainingList(this.m_Web.Url, SPResourcePath.ToStorePath(this.Path), false, false);
				if (string.IsNullOrEmpty(containingList))
				{
					throw new SPException(SPResource.GetString("NotInList", new object[0]));
				}
				SPList splist = this.m_Web.Lists[new Guid(containingList)];
				if (fields != null && fields.Length > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (string text4 in fields)
					{
						if (text4 != null)
						{
							stringBuilder.Append("<FieldRef Name=\"" + text4 + "\"/>");
						}
					}
					foreach (object obj in splist.Fields)
					{
						SPField spfield = (SPField)obj;
						bool flag = false;
						foreach (string text5 in fields)
						{
							if (text5 == spfield.InternalName)
							{
								flag = true;
								break;
							}
						}
						if (!flag && spfield.MustFetchByDefault)
						{
							stringBuilder.Append("<FieldRef Name=\"");
							stringBuilder.Append(spfield.InternalName);
							stringBuilder.Append("\"/>");
						}
					}
					text3 = stringBuilder.ToString();
				}
				SPListItemCollection items = splist.GetItems(new SPQuery
				{
					Folder = this,
					ViewAttributes = "ModerationType=\"Moderator\"",
					ViewFields = text3
				});
				this.m_FileRefDict = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, true));
				foreach (object obj2 in items)
				{
					SPListItem splistItem = (SPListItem)obj2;
					this.m_FileRefDict[splistItem["FileRef"].ToString()] = splistItem;
				}
			}
		}

		// Token: 0x0600D560 RID: 54624 RVA: 0x005480B8 File Offset: 0x005462B8
		private void EnsureWebRelativeUrl()
		{
			if (this.m_strWebRelativeUrl != null)
			{
				return;
			}
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSecureDocIdFix) && this.m_Web.Site.ContentDatabase.SupportsGetSecureUrlForDocId)
			{
				Guid guid;
				int num;
				StorePath pathByUniqueId = this.m_Web.Request.GetPathByUniqueId(SPResourcePath.ToStorePath(this.m_Web.Path), ref this.m_uniqueId, out guid, out num);
				if (pathByUniqueId.strPath != null)
				{
					this.m_strWebRelativeUrl = this.m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, SPResourcePath.FromDecodedUrl(pathByUniqueId.strPath)), true, false);
					return;
				}
			}
			else
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, this.m_Web))
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetUrlDocId(new Guid?(this.m_Web.Site.ID), new Guid?(this.m_Web.ID), new Guid?(this.m_uniqueId)))
					{
						using (SqlDataReader sqlDataReader = this.m_Web.Site.SqlSession.ExecuteReader(spsqlCommand))
						{
							if (sqlDataReader.Read())
							{
								SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(sqlDataReader.GetString(0));
								string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(spresourcePath);
								SPResourcePath spresourcePath2 = SPResourcePath.FromDecodedUrl(sqlDataReader.GetString(1));
								if (decodedUrlOrDefault.Length == 0)
								{
									this.m_strWebRelativeUrl = this.m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath2), true, false);
								}
								else
								{
									this.m_strWebRelativeUrl = this.m_Web.GetWebRelativeUrlFromUrl(SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath, SPResourcePath.DirectorySeparator, spresourcePath2), true, false);
								}
								this.m_strUncanonicalWebRelativeUrl = null;
							}
						}
					}
					if (this.m_strWebRelativeUrl == null)
					{
						throw new FileNotFoundException();
					}
				}
			}
		}

		// Token: 0x0600D561 RID: 54625 RVA: 0x005482CC File Offset: 0x005464CC
		private void EnsureUniqueId()
		{
			if (this.m_uniqueId != Guid.Empty)
			{
				return;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, this.m_Web))
			{
				SPResourcePath spresourcePath = SPUtility.ServerRelativeUrlForStore(this.m_Web.GetServerRelativeUrlFromUrl(this.m_strWebRelativeUrl, true, false));
				SPResourcePath spresourcePath2;
				SPResourcePath spresourcePath3;
				Microsoft.SharePoint.WebPartPages.Utility.SplitUrl(spresourcePath, out spresourcePath2, out spresourcePath3);
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDocIdUrl(new Guid?(this.m_Web.Site.ID), SPResourcePath.GetDecodedUrlOrDefault(spresourcePath2), SPResourcePath.GetDecodedUrlOrDefault(spresourcePath3), out sqlParameter))
				{
					this.m_Web.Site.SqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 0 && !(sqlParameter.Value is DBNull))
					{
						this.m_uniqueId = (Guid)sqlParameter.Value;
					}
				}
				if (this.m_uniqueId == Guid.Empty)
				{
					throw new FileNotFoundException();
				}
			}
		}

		// Token: 0x0600D562 RID: 54626 RVA: 0x005483DC File Offset: 0x005465DC
		internal SPListItem GetItem(string strFileRef, params string[] fields)
		{
			this.InitializeCorrespondingItems(fields);
			return (SPListItem)this.m_FileRefDict[strFileRef];
		}

		// Token: 0x0600D563 RID: 54627 RVA: 0x005483F6 File Offset: 0x005465F6
		internal SPListItem GetItem(SPResourcePath strFileRef, params string[] fields)
		{
			return this.GetItem(SPResourcePath.GetDecodedUrlOrDefault(strFileRef), fields);
		}

		// Token: 0x17004133 RID: 16691
		// (get) Token: 0x0600D564 RID: 54628 RVA: 0x00548408 File Offset: 0x00546608
		public Guid ParentListId
		{
			get
			{
				if (!this.m_bFetchedListId)
				{
					if (this.m_htProperties != null)
					{
						string text = (string)this.m_htProperties["vti_listid"];
						if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out this.m_parentListId))
						{
							this.m_bFetchedListId = true;
						}
					}
					if (!this.m_bFetchedListId)
					{
						string containingList = this.m_Web.Request.GetContainingList(this.m_Web.Url, SPResourcePath.ToStorePath(this.Path), false, false);
						if (string.IsNullOrEmpty(containingList))
						{
							this.m_parentListId = Guid.Empty;
						}
						else
						{
							this.m_parentListId = new Guid(containingList);
						}
					}
					this.m_bFetchedListId = true;
				}
				return this.m_parentListId;
			}
		}

		// Token: 0x17004134 RID: 16692
		// (get) Token: 0x0600D565 RID: 54629 RVA: 0x005484BA File Offset: 0x005466BA
		internal SPList ParentList
		{
			get
			{
				if (this.m_parentList != null)
				{
					return this.m_parentList;
				}
				this.m_parentList = this.m_Web.Lists[this.ParentListId];
				return this.m_parentList;
			}
		}

		// Token: 0x17004135 RID: 16693
		// (get) Token: 0x0600D566 RID: 54630 RVA: 0x005484ED File Offset: 0x005466ED
		internal SPList ParentListNoThrow
		{
			get
			{
				if (this.m_parentList != null)
				{
					return this.m_parentList;
				}
				this.m_parentList = this.m_Web.Lists.GetListById(this.ParentListId, false);
				return this.m_parentList;
			}
		}

		// Token: 0x0600D567 RID: 54631 RVA: 0x00548524 File Offset: 0x00546724
		private IList<SPContentType> GetContentTypes(string ids)
		{
			if (ids == null || ids.Length == 0)
			{
				return null;
			}
			SPContentTypeCollection contentTypes = this.ParentList.ContentTypes;
			IList<SPContentType> list = new List<SPContentType>();
			foreach (string text in ids.Split(new char[] { ',' }))
			{
				SPContentType spcontentType = contentTypes[new SPContentTypeId(text)];
				if (spcontentType != null && spcontentType.IsAllowedInContentTypeOrder)
				{
					list.Add(spcontentType);
				}
			}
			return list;
		}

		// Token: 0x17004136 RID: 16694
		// (get) Token: 0x0600D568 RID: 54632 RVA: 0x005485A4 File Offset: 0x005467A4
		// (set) Token: 0x0600D569 RID: 54633 RVA: 0x005485EC File Offset: 0x005467EC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94", "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		public IList<SPContentType> UniqueContentTypeOrder
		{
			get
			{
				if (this.ParentListId == Guid.Empty)
				{
					throw new InvalidOperationException();
				}
				this.ThrowIfNullProperties();
				string text = (string)this.Properties["vti_contenttypeorder"];
				return this.GetContentTypes(text);
			}
			set
			{
				if (this.ParentListId == Guid.Empty)
				{
					throw new InvalidOperationException();
				}
				if (value == null)
				{
					this.Properties["vti_contenttypeorder"] = null;
					return;
				}
				if (value.Count == 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				StringBuilder stringBuilder = new StringBuilder();
				List<SPContentType> list = new List<SPContentType>();
				foreach (SPContentType spcontentType in value)
				{
					SPContentType spcontentType2 = this.ParentList.ContentTypes[spcontentType.Id];
					if (spcontentType2 == null || !spcontentType2.IsAllowedInContentTypeOrder)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					if (list.Contains(spcontentType2))
					{
						throw new ArgumentOutOfRangeException("value");
					}
					list.Add(spcontentType2);
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(spcontentType2.Id.ToString());
				}
				if (this.ServerRelativeUrl == this.ParentList.RootFolderUrl)
				{
					this.ParentList.ContentTypes.Reorder(list);
				}
				this.Properties["vti_contenttypeorder"] = stringBuilder.ToString();
				this.m_Web.ResetContentTypeOrderCache();
			}
		}

		// Token: 0x17004137 RID: 16695
		// (get) Token: 0x0600D56A RID: 54634 RVA: 0x00548748 File Offset: 0x00546948
		// (set) Token: 0x0600D56B RID: 54635 RVA: 0x005487A8 File Offset: 0x005469A8
		[ClientCallableProperty(Name = "UniqueContentTypeOrder", ExcludeFromDefaultRetrieve = true)]
		internal IList<SPContentTypeId> UniqueContentTypeOrder_Client
		{
			get
			{
				IList<SPContentType> uniqueContentTypeOrder = this.UniqueContentTypeOrder;
				if (uniqueContentTypeOrder == null)
				{
					return null;
				}
				List<SPContentTypeId> list = new List<SPContentTypeId>();
				foreach (SPContentType spcontentType in uniqueContentTypeOrder)
				{
					list.Add(spcontentType.Id);
				}
				return list;
			}
			[ClientCallableExceptionConstraint(FixedId = "4", Condition = "Operation is not valid due to the current state of the object.", ErrorType = typeof(InvalidOperationException))]
			set
			{
				if (this.ParentListId == Guid.Empty)
				{
					throw new InvalidOperationException();
				}
				if (value == null)
				{
					this.Properties["vti_contenttypeorder"] = null;
					return;
				}
				if (value.Count == 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				List<SPContentType> list = null;
				if (value != null)
				{
					list = new List<SPContentType>();
					foreach (SPContentTypeId spcontentTypeId in value)
					{
						list.Add(this.ParentList.ContentTypes[spcontentTypeId]);
					}
				}
				this.UniqueContentTypeOrder = list;
			}
		}

		// Token: 0x17004138 RID: 16696
		// (get) Token: 0x0600D56C RID: 54636 RVA: 0x00548854 File Offset: 0x00546A54
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		public IList<SPContentType> ContentTypeOrder
		{
			get
			{
				if (this.ParentListId == Guid.Empty)
				{
					throw new InvalidOperationException(SPResource.GetString("NotInList", new object[0]));
				}
				IList<SPContentType> list = null;
				if (this.m_htProperties != null)
				{
					list = this.UniqueContentTypeOrder;
				}
				if (list == null || list.Count == 0)
				{
					string contentTypeOrder = this.m_Web.GetContentTypeOrder(this.ServerRelativeUrl);
					if (contentTypeOrder != null)
					{
						if (contentTypeOrder.Length == 0)
						{
							return this.ParentList.DefaultContentTypeOrder;
						}
						list = this.GetContentTypes(contentTypeOrder);
					}
					else
					{
						try
						{
							this.m_Web.Request.GetFolderContentTypeOrder(this.m_Web.Url, this.ServerRelativeUrl.Substring(1), out contentTypeOrder);
						}
						catch (Exception)
						{
						}
						if (contentTypeOrder != null)
						{
							list = this.GetContentTypes(contentTypeOrder);
						}
					}
				}
				if (list == null || list.Count == 0)
				{
					list = this.ParentList.DefaultContentTypeOrder;
				}
				return list;
			}
		}

		// Token: 0x17004139 RID: 16697
		// (get) Token: 0x0600D56D RID: 54637 RVA: 0x0054893C File Offset: 0x00546B3C
		[ClientCallableProperty(Name = "ContentTypeOrder", ExcludeFromDefaultRetrieve = true)]
		internal IList<SPContentTypeId> ContentTypeOrder_Client
		{
			get
			{
				IList<SPContentType> contentTypeOrder = this.ContentTypeOrder;
				if (contentTypeOrder == null)
				{
					return null;
				}
				List<SPContentTypeId> list = new List<SPContentTypeId>();
				foreach (SPContentType spcontentType in contentTypeOrder)
				{
					list.Add(spcontentType.Id);
				}
				return list;
			}
		}

		// Token: 0x0600D56E RID: 54638 RVA: 0x0054899C File Offset: 0x00546B9C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		SharingLinkInfo ISPShareableByLinkObject.ShareByLink(SPShareSettings settings)
		{
			return SPShareByLinkImplementation.ShareByLink(this, settings);
		}

		// Token: 0x0600D56F RID: 54639 RVA: 0x005489A5 File Offset: 0x00546BA5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		string ISPShareableByLinkObject.ShareByLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
		{
			return SPShareByLinkImplementation.ShareByLink(this, bReadWrite, type, expiration, out sharingLinkInfo);
		}

		// Token: 0x0600D570 RID: 54640 RVA: 0x005489B2 File Offset: 0x00546BB2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPShareableByLinkObject.UnshareLink(SharingLinkKind kind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			SPShareByLinkImplementation.UnshareLink(this, kind, shareId, options);
		}

		// Token: 0x0600D571 RID: 54641 RVA: 0x005489BD File Offset: 0x00546BBD
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		void ISPShareableByLinkObject.UnshareLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			SPShareByLinkImplementation.UnshareLink(this, bReadWrite, type, options);
		}

		// Token: 0x0600D572 RID: 54642 RVA: 0x005489C8 File Offset: 0x00546BC8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		string ISPShareableByLinkObject.GetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
		{
			return SPShareByLinkImplementation.GetSharingLink(this, bReadWrite, type, roleAssignments, out sharingLinkInfo);
		}

		// Token: 0x0600D573 RID: 54643 RVA: 0x005489D5 File Offset: 0x00546BD5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		SharingLinkInfo ISPShareableByLinkObject.GetSharingLink(SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
		{
			return SPShareByLinkImplementation.GetSharingLink(this, kind, shareId, roleAssignments);
		}

		// Token: 0x0600D574 RID: 54644 RVA: 0x005489E0 File Offset: 0x00546BE0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite)
		{
			return SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
		}

		// Token: 0x0600D575 RID: 54645 RVA: 0x005489EA File Offset: 0x00546BEA
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
		{
			return SPShareByLinkImplementation.CanManageSharingLink(this, bReadWrite, type);
		}

		// Token: 0x0600D576 RID: 54646 RVA: 0x005489F4 File Offset: 0x00546BF4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanManageSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			return SPShareByLinkImplementation.CanManageSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason);
		}

		// Token: 0x0600D577 RID: 54647 RVA: 0x00548A0E File Offset: 0x00546C0E
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite)
		{
			return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, SPShareByLinkHelper.SharingType.Default);
		}

		// Token: 0x0600D578 RID: 54648 RVA: 0x00548A18 File Offset: 0x00546C18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool bReadWrite, SPShareByLinkHelper.SharingType type)
		{
			return SPShareByLinkImplementation.CanGetSharingLink(this, bReadWrite, type);
		}

		// Token: 0x0600D579 RID: 54649 RVA: 0x00548A24 File Offset: 0x00546C24
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		bool ISPShareableByLinkObject.CanGetSharingLink(bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			return SPShareByLinkImplementation.CanGetSharingLink(this, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason);
		}

		// Token: 0x1700413A RID: 16698
		// (get) Token: 0x0600D57A RID: 54650 RVA: 0x00548A3E File Offset: 0x00546C3E
		SPWeb ISPShareableObject.Web
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
			get
			{
				return this.ParentWeb;
			}
		}

		// Token: 0x1700413B RID: 16699
		// (get) Token: 0x0600D57B RID: 54651 RVA: 0x00548A46 File Offset: 0x00546C46
		bool ISPShareableByLinkObject.IsContainer
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
			get
			{
				return true;
			}
		}

		// Token: 0x1700413C RID: 16700
		// (get) Token: 0x0600D57C RID: 54652 RVA: 0x00548A49 File Offset: 0x00546C49
		SPSecurableObject ISPShareableObject.Securable
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
			get
			{
				return this.Item;
			}
		}

		// Token: 0x0600D57D RID: 54653 RVA: 0x00548A51 File Offset: 0x00546C51
		private void ThrowIfNullProperties()
		{
			if (this.Properties == null)
			{
				throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]));
			}
		}

		// Token: 0x0600D57E RID: 54654 RVA: 0x00548A76 File Offset: 0x00546C76
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		[PoundPercentUnsafe(ID = "b91496fa-3c7b-4c6b-90b3-93ce91c45d13", AlternateNotImplemented = true)]
		public string GetWOPILegacySupportUrl(SPWOPIFrameAction action)
		{
			return SPWOPIHost.GetWOPIRestrictedTargetUrl(this, action);
		}

		// Token: 0x0600D57F RID: 54655 RVA: 0x00548A7F File Offset: 0x00546C7F
		internal void OnRESTfulQuerying(RESTfulQuery query)
		{
			if (query != null && query.ShouldSelectProperty("StorageMetrics", true))
			{
				this.m_Web.IncludeStorageMetrics = true;
			}
		}

		// Token: 0x0600D580 RID: 54656 RVA: 0x00548A9E File Offset: 0x00546C9E
		internal void OnQuerying(ClientQuery query, ClientQuery childItemQuery)
		{
			if (query != null && query.ContainsProperty("StorageMetrics"))
			{
				this.m_Web.IncludeStorageMetrics = true;
			}
		}

		// Token: 0x0600D581 RID: 54657 RVA: 0x00548ABC File Offset: 0x00546CBC
		private void ExtractWelcomePageParts(string url, out SPResourcePath welcomePagePath, out string welcomePageParams)
		{
			welcomePageParams = string.Empty;
			welcomePagePath = SPResourcePath.EmptyPath;
			if (url.Length > 0)
			{
				int num = url.Length;
				int num2 = url.IndexOf('?');
				if (num2 < 0)
				{
					num2 = url.IndexOf('#');
				}
				if (num2 >= 0)
				{
					num = num2;
				}
				if (num > SPGlobal.MAX_FULL_URL_LENGTH)
				{
					welcomePagePath = SPResourcePath.FromDecodedUrl(url.Substring(0, SPGlobal.MAX_FULL_URL_LENGTH));
					return;
				}
				if (num > 0)
				{
					welcomePagePath = SPResourcePath.FromDecodedUrl(url.Substring(0, num));
					if (num2 >= 0)
					{
						int num3 = url.Length - num2;
						if (num3 > 2048)
						{
							num3 = 2048;
						}
						welcomePageParams = url.Substring(num2, num3);
					}
				}
			}
		}

		// Token: 0x040086C9 RID: 34505
		internal const string StorageMetricsPropertyName = "StorageMetrics";

		// Token: 0x040086CA RID: 34506
		private SPFolderCollection m_Folders;

		// Token: 0x040086CB RID: 34507
		private string m_strUncanonicalWebRelativeUrl;

		// Token: 0x040086CC RID: 34508
		private SPResourcePath m_strWebRelativeUrl;

		// Token: 0x040086CD RID: 34509
		private readonly SPWeb m_Web;

		// Token: 0x040086CE RID: 34510
		internal object[,] m_Files;

		// Token: 0x040086CF RID: 34511
		internal int m_NumberOfFiles;

		// Token: 0x040086D0 RID: 34512
		internal object[,] m_SubFolders;

		// Token: 0x040086D1 RID: 34513
		internal int m_NumberOfSubFolders;

		// Token: 0x040086D2 RID: 34514
		internal bool m_bFilesAndFoldersInited;

		// Token: 0x040086D3 RID: 34515
		private Guid m_parentListId;

		// Token: 0x040086D4 RID: 34516
		private bool m_bFetchedListId;

		// Token: 0x040086D5 RID: 34517
		private Guid m_containingDocLibId;

		// Token: 0x040086D6 RID: 34518
		private bool m_bFetchedContainingDocLib;

		// Token: 0x040086D7 RID: 34519
		private SPDocumentLibrary m_doclib;

		// Token: 0x040086D8 RID: 34520
		private Hashtable m_FileRefDict;

		// Token: 0x040086D9 RID: 34521
		private string m_FieldList;

		// Token: 0x040086DA RID: 34522
		private Guid m_uniqueId;

		// Token: 0x040086DB RID: 34523
		internal int m_Index;

		// Token: 0x040086DC RID: 34524
		private object m_PropertyArray;

		// Token: 0x040086DD RID: 34525
		private Hashtable m_htProperties;

		// Token: 0x040086DE RID: 34526
		private ISet<string> m_indexedPropertyKeys;

		// Token: 0x040086DF RID: 34527
		private SPListItem m_Item;

		// Token: 0x040086E0 RID: 34528
		private string m_strRedirectUrl;

		// Token: 0x040086E1 RID: 34529
		private SPAudit m_Audit;

		// Token: 0x040086E2 RID: 34530
		private SPFileCollection m_fileCollection;

		// Token: 0x040086E3 RID: 34531
		private SPFolderCollection m_folderCollection;

		// Token: 0x040086E4 RID: 34532
		private SPList m_parentList;

		// Token: 0x040086E5 RID: 34533
		private SPBasePermissions m_basePerms;

		// Token: 0x040086E6 RID: 34534
		private SPAuditMaskType? m_auditMask = null;

		// Token: 0x040086E7 RID: 34535
		private SPStorageMetrics m_storageMetrics;

		// Token: 0x040086E8 RID: 34536
		private SPFolderPropertyValues m_allProps;
	}
}
