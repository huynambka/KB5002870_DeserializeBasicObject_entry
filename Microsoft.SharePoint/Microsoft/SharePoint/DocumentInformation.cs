using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E86 RID: 7814
	internal class DocumentInformation : IDisposable
	{
		// Token: 0x060134D0 RID: 79056 RVA: 0x00766F68 File Offset: 0x00765168
		internal DocumentInformation(string theDocId, Exception documentNotFoundException = null)
			: this(theDocId, true, documentNotFoundException)
		{
		}

		// Token: 0x060134D1 RID: 79057 RVA: 0x00766F74 File Offset: 0x00765174
		internal DocumentInformation(string theDocId, bool useContext, Exception documentNotFoundException = null)
		{
			this.useContext = useContext;
			this.docId = theDocId;
			this.InitInfoFetched();
			this.shouldDisposeWebAndSite = !this.useContext;
			if (documentNotFoundException != null)
			{
				this.documentNotFoundException = documentNotFoundException;
				return;
			}
			this.documentNotFoundException = new FileNotFoundException();
		}

		// Token: 0x060134D2 RID: 79058 RVA: 0x00766FC0 File Offset: 0x007651C0
		internal DocumentInformation(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.docId = SPUrlUtility.CombineUrl(item.Web.Url, item.Url);
			this.InitInfoFetched();
			this.shouldDisposeWebAndSite = false;
			this.useListItem = true;
			this.listItem = item;
			this.documentNotFoundException = new FileNotFoundException();
		}

		// Token: 0x060134D3 RID: 79059 RVA: 0x00767024 File Offset: 0x00765224
		private void InitInfoFetched()
		{
			this.infoFetched = new Dictionary<DocumentInformation.InfoToFetch, bool>();
			Array values = Enum.GetValues(typeof(DocumentInformation.InfoToFetch));
			foreach (object obj in values)
			{
				DocumentInformation.InfoToFetch infoToFetch = (DocumentInformation.InfoToFetch)obj;
				this.infoFetched[infoToFetch] = false;
			}
		}

		// Token: 0x17005DA1 RID: 23969
		// (get) Token: 0x060134D4 RID: 79060 RVA: 0x0076709C File Offset: 0x0076529C
		internal string DocId
		{
			get
			{
				return this.docId;
			}
		}

		// Token: 0x17005DA2 RID: 23970
		// (get) Token: 0x060134D5 RID: 79061 RVA: 0x007670A4 File Offset: 0x007652A4
		internal bool MembersCanShare
		{
			get
			{
				bool flag;
				if (!SPKillSwitch.IsActivated(new Guid("0DC4AD00-3929-412F-86E1-02ADE7A00A1C"), "9/7/2017", "DocumentInfoMCS"))
				{
					SPStandardRoleInformation standardRoleDefinitions;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(this.web);
					}
					flag = this.Web.MembersCanShare && !this.securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, this.web.CurrentUser, this.securable as SPListItem);
				}
				else
				{
					flag = this.Web.MembersCanShare && DocumentInformation.MapToRole(this.securable.EffectiveBasePermissions) == Role.Edit;
				}
				return flag;
			}
		}

		// Token: 0x17005DA3 RID: 23971
		// (get) Token: 0x060134D6 RID: 79062 RVA: 0x0076716C File Offset: 0x0076536C
		internal SPSite Site
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.WebAndSite);
				return this.site;
			}
		}

		// Token: 0x17005DA4 RID: 23972
		// (get) Token: 0x060134D7 RID: 79063 RVA: 0x0076717B File Offset: 0x0076537B
		internal SPWeb Web
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.WebAndSite);
				return this.web;
			}
		}

		// Token: 0x17005DA5 RID: 23973
		// (get) Token: 0x060134D8 RID: 79064 RVA: 0x0076718A File Offset: 0x0076538A
		internal SPList List
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.Everything);
				return this.list;
			}
		}

		// Token: 0x17005DA6 RID: 23974
		// (get) Token: 0x060134D9 RID: 79065 RVA: 0x00767199 File Offset: 0x00765399
		internal SPListItem ListItem
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.Everything);
				return this.listItem;
			}
		}

		// Token: 0x17005DA7 RID: 23975
		// (get) Token: 0x060134DA RID: 79066 RVA: 0x007671A8 File Offset: 0x007653A8
		internal SPSecurableObject Securable
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.Everything);
				return this.securable;
			}
		}

		// Token: 0x17005DA8 RID: 23976
		// (get) Token: 0x060134DB RID: 79067 RVA: 0x007671B7 File Offset: 0x007653B7
		internal bool IsDocumentSharingSupported
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.Everything);
				return this.isDocumentSharingSupported;
			}
		}

		// Token: 0x17005DA9 RID: 23977
		// (get) Token: 0x060134DC RID: 79068 RVA: 0x007671C6 File Offset: 0x007653C6
		internal bool IsShareByLinkSupported
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.WebAndSite);
				return this.isShareByLinkSupported && (this.shareByLinkType != SPShareByLinkHelper.SharingType.Default || this.IsExternalSharingAllowedByDLP);
			}
		}

		// Token: 0x17005DAA RID: 23978
		// (get) Token: 0x060134DD RID: 79069 RVA: 0x007671EC File Offset: 0x007653EC
		internal SPShareByLinkHelper.SharingType ShareByLinkType
		{
			get
			{
				SPShareByLinkHelper.SharingType sharingType = SPShareByLinkHelper.SharingType.Default;
				if (this.IsShareByLinkSupported)
				{
					sharingType = this.shareByLinkType;
				}
				return sharingType;
			}
		}

		// Token: 0x17005DAB RID: 23979
		// (get) Token: 0x060134DE RID: 79070 RVA: 0x0076720B File Offset: 0x0076540B
		internal bool IsShareByEmailSupported
		{
			get
			{
				this.EnsureSecurable(DocumentInformation.InfoToFetch.WebAndSite);
				return this.isShareByEmailSupported && this.IsExternalSharingAllowedByDLP;
			}
		}

		// Token: 0x17005DAC RID: 23980
		// (get) Token: 0x060134DF RID: 79071 RVA: 0x00767224 File Offset: 0x00765424
		internal bool IsExternalSharingAllowedByDLP
		{
			get
			{
				if (this.isExternalSharingAllowedByDLP == null)
				{
					if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPDocumentExternalSharing))
					{
						SPListItem splistItem = null;
						try
						{
							splistItem = this.ListItem;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(19989705U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.IsExternalSharingAllowedByDLP: Can not get list item:{0}", new object[] { ex.Message });
						}
						this.isExternalSharingAllowedByDLP = new bool?(SPSharingSettingsManager.IsExternalSharingAllowedByDLP(splistItem));
					}
					else
					{
						this.isExternalSharingAllowedByDLP = new bool?(true);
					}
				}
				return this.isExternalSharingAllowedByDLP.Value;
			}
		}

		// Token: 0x17005DAD RID: 23981
		// (get) Token: 0x060134E0 RID: 79072 RVA: 0x007672C8 File Offset: 0x007654C8
		internal bool IsShareByEmailAllowedBySettings
		{
			get
			{
				if (this.isShareByEmailAllowedBySettings == null)
				{
					this.isShareByEmailAllowedBySettings = new bool?(SPSharingSettingsManager.IsShareByEmailAllowed(this.Securable));
				}
				return this.isShareByEmailAllowedBySettings.Value;
			}
		}

		// Token: 0x060134E1 RID: 79073 RVA: 0x007672F8 File Offset: 0x007654F8
		internal static Role MapToRole(SPBasePermissions effectivePermissions)
		{
			Role role;
			if ((effectivePermissions & SPBasePermissions.ManagePermissions) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.AddListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.DeleteListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.OpenItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask)
			{
				role = Role.Owner;
			}
			else if ((effectivePermissions & SPBasePermissions.AddListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.EditListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.OpenItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask)
			{
				role = Role.Edit;
			}
			else if ((effectivePermissions & SPBasePermissions.OpenItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.ReviewListItems) != SPBasePermissions.EmptyMask)
			{
				role = Role.Review;
			}
			else if ((effectivePermissions & SPBasePermissions.OpenItems) != SPBasePermissions.EmptyMask && (effectivePermissions & SPBasePermissions.ViewListItems) != SPBasePermissions.EmptyMask)
			{
				role = Role.View;
			}
			else
			{
				role = Role.None;
			}
			return role;
		}

		// Token: 0x060134E2 RID: 79074 RVA: 0x007673AC File Offset: 0x007655AC
		[PoundPercentUnsafe(Message = "Create DocumentInformation from an SPListItem instead of from a string", ID = "3baf7b04-42fe-42bd-bfb6-847fac010639")]
		private void EnsureSecurable(DocumentInformation.InfoToFetch infoToFetch)
		{
			if ((infoToFetch == DocumentInformation.InfoToFetch.WebAndSite || infoToFetch == DocumentInformation.InfoToFetch.Everything) && !this.infoFetched[DocumentInformation.InfoToFetch.WebAndSite])
			{
				this.infoFetched[DocumentInformation.InfoToFetch.WebAndSite] = true;
				if (this.useContext)
				{
					this.web = SPContext.Current.Web;
					this.site = this.web.Site;
				}
				else if (this.useListItem)
				{
					this.web = this.listItem.ParentList.ParentWeb;
					this.site = this.web.Site;
				}
				else
				{
					this.site = new SPSite(this.docId);
					this.web = new SPWeb(this.site, this.docId, false);
				}
				this.isShareByLinkSupported = this.site.ShareByLinkEnabled;
				if (this.isShareByLinkSupported)
				{
					this.isShareByLinkSupported = SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(this.site.SiteSubscription, this.site);
				}
				this.shareByLinkType = SPShareByLinkHelper.SharingType.Default;
				if (this.isShareByLinkSupported)
				{
					this.shareByLinkType = SPShareByLinkHelper.SharingType.Default;
				}
				else
				{
					this.isShareByLinkSupported = this.web.EnableCompanyWideSharingLinks;
					if (this.isShareByLinkSupported)
					{
						this.shareByLinkType = SPShareByLinkHelper.SharingType.Organization;
					}
				}
				this.isShareByEmailSupported = this.site.ShareByEmailEnabled;
			}
			if (infoToFetch != DocumentInformation.InfoToFetch.Everything || this.infoFetched[DocumentInformation.InfoToFetch.Everything])
			{
				return;
			}
			this.infoFetched[DocumentInformation.InfoToFetch.Everything] = true;
			if (this.useListItem)
			{
				this.list = this.listItem.ParentList;
				this.securable = this.listItem;
			}
			else
			{
				Guid uniqueIdFromLinkingUrl = SPUtility.GetUniqueIdFromLinkingUrl(this.docId);
				if (uniqueIdFromLinkingUrl != Guid.Empty)
				{
					SPReliabilityMonitorBase.WriteUsageTag(7094471U, "SPObjectSharingInformation.EnsureSecurable: durable link passed as URL", null, default(Guid), null, null);
					ULS.SendTraceTag(9204059U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: durable link passed as URL");
					SPFile file = this.Web.GetFile(uniqueIdFromLinkingUrl);
					bool flag = false;
					if (file.Exists)
					{
						this.listItem = file.ListItemAllFields;
						this.list = this.listItem.ParentList;
						this.securable = this.listItem;
						flag = true;
					}
					else
					{
						SPFolder folder = this.Web.GetFolder(uniqueIdFromLinkingUrl);
						if (folder.Exists)
						{
							this.list = folder.ParentList;
							this.listItem = folder.Item;
							this.securable = this.listItem;
							flag = true;
						}
					}
					if (!flag)
					{
						SPReliabilityMonitorBase.WriteFailureTag(7094472U, string.Format(CultureInfo.InvariantCulture, "SPObjectSharingInformation.EnsureSecurable: File with Guid:(0} doesn't exist for {1}", new object[] { uniqueIdFromLinkingUrl, this.docId }), null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
						ULS.SendTraceTag(7094473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: file couldn't be found for durable link {0}.", new object[] { this.docId });
					}
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(7094474U, "SPObjectSharingInformation.EnsureSecurable: link is not durable, processing item.", null, default(Guid), null, null);
					Uri uri = new Uri(this.docId);
					string absolutePath = uri.AbsolutePath;
					ULS.SendTraceTag(9204060U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: link is not durable, processing item: {0}", new object[] { absolutePath });
					this.list = null;
					this.listItem = null;
					this.securable = null;
					Guid guid;
					object objectForUrl = this.Web.GetObjectForUrl(absolutePath, out guid);
					if (objectForUrl != null)
					{
						this.listItem = objectForUrl as SPListItem;
						if (this.listItem != null)
						{
							this.list = this.listItem.ParentList;
							this.securable = this.listItem;
						}
						else if (guid != Guid.Empty)
						{
							this.list = this.web.Lists[guid];
							Uri fullUrlFromUrl = this.web.GetFullUrlFromUrl(this.list.RootFolderUrl);
							if (Uri.Compare(fullUrlFromUrl, uri, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
							{
								this.securable = this.list;
							}
							else
							{
								this.list = null;
							}
						}
						else
						{
							ULS.SendTraceTag(7094475U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}.EnsureSecurable:{1}", new object[]
							{
								"DocumentInfo",
								"the '" + this.docId + "' resource is not part of a list or library."
							});
						}
					}
					else
					{
						ULS.SendTraceTag(9204061U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: Processing item, but no listitem for {0}.", new object[] { this.docId });
						SPReliabilityMonitorBase.WriteUsageTag(7094476U, string.Format(CultureInfo.InvariantCulture, "SPObjectSharingInformation.EnsureSecurable: Processing item, but no listitem for {0}.", new object[] { this.docId }), null, default(Guid), null, null);
					}
				}
			}
			if (this.list != null)
			{
				this.isDocumentSharingSupported = SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<bool>(this.MembersCanShare, () => SPDocumentSharingManager.IsSharingSupported(this.list));
				return;
			}
			ULS.SendTraceTag(7094477U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}.EnsureSecurable:{1}", new object[]
			{
				"DocumentInfo",
				"'" + this.docId + "' could not be found."
			});
			throw this.documentNotFoundException;
		}

		// Token: 0x060134E3 RID: 79075 RVA: 0x007678C5 File Offset: 0x00765AC5
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060134E4 RID: 79076 RVA: 0x007678D4 File Offset: 0x00765AD4
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.shouldDisposeWebAndSite)
			{
				if (this.web != null)
				{
					this.web.Dispose();
					this.web = null;
				}
				if (this.site != null)
				{
					this.site.Dispose();
					this.site = null;
				}
			}
		}

		// Token: 0x0400C9A1 RID: 51617
		private Dictionary<DocumentInformation.InfoToFetch, bool> infoFetched;

		// Token: 0x0400C9A2 RID: 51618
		private bool useContext;

		// Token: 0x0400C9A3 RID: 51619
		private string docId;

		// Token: 0x0400C9A4 RID: 51620
		private SPSite site;

		// Token: 0x0400C9A5 RID: 51621
		private SPWeb web;

		// Token: 0x0400C9A6 RID: 51622
		private SPList list;

		// Token: 0x0400C9A7 RID: 51623
		private SPListItem listItem;

		// Token: 0x0400C9A8 RID: 51624
		private SPSecurableObject securable;

		// Token: 0x0400C9A9 RID: 51625
		private Exception documentNotFoundException;

		// Token: 0x0400C9AA RID: 51626
		private bool isDocumentSharingSupported;

		// Token: 0x0400C9AB RID: 51627
		private bool isShareByLinkSupported;

		// Token: 0x0400C9AC RID: 51628
		private SPShareByLinkHelper.SharingType shareByLinkType;

		// Token: 0x0400C9AD RID: 51629
		private bool isShareByEmailSupported;

		// Token: 0x0400C9AE RID: 51630
		private bool shouldDisposeWebAndSite;

		// Token: 0x0400C9AF RID: 51631
		private bool useListItem;

		// Token: 0x0400C9B0 RID: 51632
		private bool? isExternalSharingAllowedByDLP;

		// Token: 0x0400C9B1 RID: 51633
		private bool? isShareByEmailAllowedBySettings;

		// Token: 0x02001E87 RID: 7815
		private enum InfoToFetch
		{
			// Token: 0x0400C9B3 RID: 51635
			WebAndSite,
			// Token: 0x0400C9B4 RID: 51636
			Everything
		}
	}
}
