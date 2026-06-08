using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class DocumentInformation : IDisposable
{
	private enum InfoToFetch
	{
		WebAndSite,
		Everything
	}

	private Dictionary<InfoToFetch, bool> infoFetched;

	private bool useContext;

	private string docId;

	private SPSite site;

	private SPWeb web;

	private SPList list;

	private SPListItem listItem;

	private SPSecurableObject securable;

	private Exception documentNotFoundException;

	private bool isDocumentSharingSupported;

	private bool isShareByLinkSupported;

	private SPShareByLinkHelper.SharingType shareByLinkType;

	private bool isShareByEmailSupported;

	private bool shouldDisposeWebAndSite;

	private bool useListItem;

	private bool? isExternalSharingAllowedByDLP;

	private bool? isShareByEmailAllowedBySettings;

	internal string DocId => docId;

	internal bool MembersCanShare
	{
		get
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(new Guid("0DC4AD00-3929-412F-86E1-02ADE7A00A1C"), "9/7/2017", "DocumentInfoMCS"))
			{
				SPStandardRoleInformation standardRoleDefinitions;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
				}
				return Web.MembersCanShare && !securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, web.CurrentUser, securable as SPListItem);
			}
			return Web.MembersCanShare && MapToRole(securable.EffectiveBasePermissions) == Role.Edit;
		}
	}

	internal SPSite Site
	{
		get
		{
			EnsureSecurable(InfoToFetch.WebAndSite);
			return site;
		}
	}

	internal SPWeb Web
	{
		get
		{
			EnsureSecurable(InfoToFetch.WebAndSite);
			return web;
		}
	}

	internal SPList List
	{
		get
		{
			EnsureSecurable(InfoToFetch.Everything);
			return list;
		}
	}

	internal SPListItem ListItem
	{
		get
		{
			EnsureSecurable(InfoToFetch.Everything);
			return listItem;
		}
	}

	internal SPSecurableObject Securable
	{
		get
		{
			EnsureSecurable(InfoToFetch.Everything);
			return securable;
		}
	}

	internal bool IsDocumentSharingSupported
	{
		get
		{
			EnsureSecurable(InfoToFetch.Everything);
			return isDocumentSharingSupported;
		}
	}

	internal bool IsShareByLinkSupported
	{
		get
		{
			EnsureSecurable(InfoToFetch.WebAndSite);
			if (isShareByLinkSupported)
			{
				if (shareByLinkType != SPShareByLinkHelper.SharingType.Default)
				{
					return true;
				}
				return IsExternalSharingAllowedByDLP;
			}
			return false;
		}
	}

	internal SPShareByLinkHelper.SharingType ShareByLinkType
	{
		get
		{
			SPShareByLinkHelper.SharingType result = SPShareByLinkHelper.SharingType.Default;
			if (IsShareByLinkSupported)
			{
				result = shareByLinkType;
			}
			return result;
		}
	}

	internal bool IsShareByEmailSupported
	{
		get
		{
			EnsureSecurable(InfoToFetch.WebAndSite);
			if (isShareByEmailSupported)
			{
				return IsExternalSharingAllowedByDLP;
			}
			return false;
		}
	}

	internal bool IsExternalSharingAllowedByDLP
	{
		get
		{
			if (!isExternalSharingAllowedByDLP.HasValue)
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPDocumentExternalSharing))
				{
					SPListItem sPListItem = null;
					try
					{
						sPListItem = ListItem;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19989705u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPObjectSharingInformation.IsExternalSharingAllowedByDLP: Can not get list item:{0}", ex.Message);
					}
					isExternalSharingAllowedByDLP = SPSharingSettingsManager.IsExternalSharingAllowedByDLP(sPListItem);
				}
				else
				{
					isExternalSharingAllowedByDLP = true;
				}
			}
			return isExternalSharingAllowedByDLP.Value;
		}
	}

	internal bool IsShareByEmailAllowedBySettings
	{
		get
		{
			if (!isShareByEmailAllowedBySettings.HasValue)
			{
				isShareByEmailAllowedBySettings = SPSharingSettingsManager.IsShareByEmailAllowed(Securable);
			}
			return isShareByEmailAllowedBySettings.Value;
		}
	}

	internal DocumentInformation(string theDocId, Exception documentNotFoundException = null)
		: this(theDocId, useContext: true, documentNotFoundException)
	{
	}

	internal DocumentInformation(string theDocId, bool useContext, Exception documentNotFoundException = null)
	{
		this.useContext = useContext;
		docId = theDocId;
		InitInfoFetched();
		shouldDisposeWebAndSite = !this.useContext;
		if (documentNotFoundException != null)
		{
			this.documentNotFoundException = documentNotFoundException;
		}
		else
		{
			this.documentNotFoundException = new FileNotFoundException();
		}
	}

	internal DocumentInformation(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		docId = SPUrlUtility.CombineUrl(item.Web.Url, item.Url);
		InitInfoFetched();
		shouldDisposeWebAndSite = false;
		useListItem = true;
		listItem = item;
		documentNotFoundException = new FileNotFoundException();
	}

	private void InitInfoFetched()
	{
		infoFetched = new Dictionary<InfoToFetch, bool>();
		Array values = Enum.GetValues(typeof(InfoToFetch));
		foreach (InfoToFetch item in values)
		{
			infoFetched[item] = false;
		}
	}

	internal static Role MapToRole(SPBasePermissions effectivePermissions)
	{
		Role role = Role.None;
		if ((effectivePermissions & SPBasePermissions.ManagePermissions) != 0 && (effectivePermissions & SPBasePermissions.AddListItems) != 0 && (effectivePermissions & SPBasePermissions.DeleteListItems) != 0 && (effectivePermissions & SPBasePermissions.EditListItems) != 0 && (effectivePermissions & SPBasePermissions.OpenItems) != 0 && (effectivePermissions & SPBasePermissions.ViewListItems) != 0)
		{
			return Role.Owner;
		}
		if ((effectivePermissions & SPBasePermissions.AddListItems) != 0 && (effectivePermissions & SPBasePermissions.EditListItems) != 0 && (effectivePermissions & SPBasePermissions.OpenItems) != 0 && (effectivePermissions & SPBasePermissions.ViewListItems) != 0)
		{
			return Role.Edit;
		}
		if ((effectivePermissions & SPBasePermissions.OpenItems) != 0 && (effectivePermissions & SPBasePermissions.ViewListItems) != 0 && (effectivePermissions & SPBasePermissions.ReviewListItems) != 0)
		{
			return Role.Review;
		}
		if ((effectivePermissions & SPBasePermissions.OpenItems) != 0 && (effectivePermissions & SPBasePermissions.ViewListItems) != 0)
		{
			return Role.View;
		}
		return Role.None;
	}

	[PoundPercentUnsafe(Message = "Create DocumentInformation from an SPListItem instead of from a string", ID = "3baf7b04-42fe-42bd-bfb6-847fac010639")]
	private void EnsureSecurable(InfoToFetch infoToFetch)
	{
		if ((infoToFetch == InfoToFetch.WebAndSite || infoToFetch == InfoToFetch.Everything) && !infoFetched[InfoToFetch.WebAndSite])
		{
			infoFetched[InfoToFetch.WebAndSite] = true;
			if (useContext)
			{
				web = SPContext.Current.Web;
				site = web.Site;
			}
			else if (useListItem)
			{
				web = listItem.ParentList.ParentWeb;
				site = web.Site;
			}
			else
			{
				site = new SPSite(docId);
				web = new SPWeb(site, docId, bExactWebUrl: false);
			}
			isShareByLinkSupported = site.ShareByLinkEnabled;
			if (isShareByLinkSupported)
			{
				isShareByLinkSupported = SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site);
			}
			shareByLinkType = SPShareByLinkHelper.SharingType.Default;
			if (isShareByLinkSupported)
			{
				shareByLinkType = SPShareByLinkHelper.SharingType.Default;
			}
			else
			{
				isShareByLinkSupported = web.EnableCompanyWideSharingLinks;
				if (isShareByLinkSupported)
				{
					shareByLinkType = SPShareByLinkHelper.SharingType.Organization;
				}
			}
			isShareByEmailSupported = site.ShareByEmailEnabled;
		}
		if (infoToFetch != InfoToFetch.Everything || infoFetched[InfoToFetch.Everything])
		{
			return;
		}
		infoFetched[InfoToFetch.Everything] = true;
		if (useListItem)
		{
			list = listItem.ParentList;
			securable = listItem;
		}
		else
		{
			Guid uniqueIdFromLinkingUrl = SPUtility.GetUniqueIdFromLinkingUrl(docId);
			if (uniqueIdFromLinkingUrl != Guid.Empty)
			{
				SPReliabilityMonitorBase.WriteUsageTag(7094471u, "SPObjectSharingInformation.EnsureSecurable: durable link passed as URL");
				ULS.SendTraceTag(9204059u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: durable link passed as URL");
				SPFile file = Web.GetFile(uniqueIdFromLinkingUrl);
				bool flag = false;
				if (file.Exists)
				{
					listItem = file.ListItemAllFields;
					list = listItem.ParentList;
					securable = listItem;
					flag = true;
				}
				else
				{
					SPFolder folder = Web.GetFolder(uniqueIdFromLinkingUrl);
					if (folder.Exists)
					{
						list = folder.ParentList;
						listItem = folder.Item;
						securable = listItem;
						flag = true;
					}
				}
				if (!flag)
				{
					SPReliabilityMonitorBase.WriteFailureTag(7094472u, string.Format(CultureInfo.InvariantCulture, "SPObjectSharingInformation.EnsureSecurable: File with Guid:(0} doesn't exist for {1}", new object[2] { uniqueIdFromLinkingUrl, docId }));
					ULS.SendTraceTag(7094473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: file couldn't be found for durable link {0}.", docId);
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(7094474u, "SPObjectSharingInformation.EnsureSecurable: link is not durable, processing item.");
				Uri uri = new Uri(docId);
				string absolutePath = uri.AbsolutePath;
				ULS.SendTraceTag(9204060u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: link is not durable, processing item: {0}", absolutePath);
				list = null;
				listItem = null;
				securable = null;
				Guid listId;
				object objectForUrl = Web.GetObjectForUrl(absolutePath, out listId);
				if (objectForUrl != null)
				{
					listItem = objectForUrl as SPListItem;
					if (listItem != null)
					{
						list = listItem.ParentList;
						securable = listItem;
					}
					else if (listId != Guid.Empty)
					{
						list = web.Lists[listId];
						Uri fullUrlFromUrl = web.GetFullUrlFromUrl(list.RootFolderUrl);
						if (Uri.Compare(fullUrlFromUrl, uri, UriComponents.Path, UriFormat.Unescaped, StringComparison.OrdinalIgnoreCase) == 0)
						{
							securable = list;
						}
						else
						{
							list = null;
						}
					}
					else
					{
						ULS.SendTraceTag(7094475u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}.EnsureSecurable:{1}", "DocumentInfo", "the '" + docId + "' resource is not part of a list or library.");
					}
				}
				else
				{
					ULS.SendTraceTag(9204061u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPObjectSharingInformation.EnsureSecurable: Processing item, but no listitem for {0}.", docId);
					SPReliabilityMonitorBase.WriteUsageTag(7094476u, string.Format(CultureInfo.InvariantCulture, "SPObjectSharingInformation.EnsureSecurable: Processing item, but no listitem for {0}.", new object[1] { docId }));
				}
			}
		}
		if (list != null)
		{
			isDocumentSharingSupported = SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(MembersCanShare, () => SPDocumentSharingManager.IsSharingSupported(list));
			return;
		}
		ULS.SendTraceTag(7094477u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}.EnsureSecurable:{1}", "DocumentInfo", "'" + docId + "' could not be found.");
		throw documentNotFoundException;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && shouldDisposeWebAndSite)
		{
			if (web != null)
			{
				web.Dispose();
				web = null;
			}
			if (site != null)
			{
				site.Dispose();
				site = null;
			}
		}
	}
}
