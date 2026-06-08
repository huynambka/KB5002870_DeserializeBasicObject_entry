using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal static class SPAccessRequestsUtility
{
	public enum StatusToInt
	{
		Pending,
		Approve,
		Accepted,
		Denied,
		Expired,
		Revoked
	}

	public static class FieldIds
	{
		public static Guid ReqForUser = new Guid("1BEC4DEB-9524-496d-AF14-7547F0581CEF");

		public static Guid ReqByUser = new Guid("1BEC4AEB-9524-496d-AF14-75400B581CEF");

		public static Guid RequestedFor = new Guid("58944C7D-8942-441d-878A-82C7D7065E3E");

		public static Guid RequestedForDisplayName = new Guid("{00BB4B7D-8942-441d-878A-82C7D7065E3E}");

		public static Guid RequestedForUserId = new Guid("{00BA4B7D-8942-441d-878A-82C7D7065E3E}");

		public static Guid Status = new Guid("7CEA1B74-B154-44a9-BCF4-6653E9F93C21");

		public static Guid Conversation = new Guid("258C0204-AD04-4e20-99CF-3415F66415C5");

		public static Guid RequestedBy = new Guid("E542F930-4FA9-4ec7-AEA3-A5A81C902ECF");

		public static Guid RequestedByUserId = new Guid("E542DC30-4FA9-4ec7-AEA3-A5A81C902ECF");

		public static Guid RequestedByDisplayName = new Guid("E54AF930-4FA9-4ec7-AEA3-A5A81C902ECF");

		public static Guid InheritingRequestedWebId = new Guid("8F3ECCCD-CE41-4c7b-89B7-D9609844BC3D");

		public static Guid RequestedWebID = new Guid("8E0C2659-8FAF-4668-B18E-995ABE0F5932");

		public static Guid ListId = new Guid("AC5E39AB-4C14-41d5-AEE4-7CE22DF51979");

		public static Guid ListItemId = new Guid("BB457D8E-D538-4e5e-836A-38CCC8B0D29E");

		public static Guid PermissionType = new Guid("BD9AC514-C078-4d1b-8E12-E06F2791E114");

		public static Guid PermissionLevelRequested = new Guid("4990B6B0-0D65-4dba-910B-A871AEF995EB");

		public static Guid RequestedObjectUrl = new Guid("862D98DB-C09D-4007-B4D5-632D1DBFEA1C");

		public static Guid RequestedObjectTitle = new Guid("CD724C16-3F90-4647-B144-A016D49D30E8");

		public static Guid Expires = new Guid("74190A86-799C-446b-8DF4-7B728064AC6C");

		public static Guid SendWelcomeEmail = new Guid("885A4839-745F-4685-9843-25120B275367");

		public static Guid AnonymousLinkType = new Guid("EEB5334B-3E6D-4d55-907D-48C5D765BB94");

		public static Guid WelcomeEmailSubject = new Guid("F9011CCA-05DE-4315-81AB-CFC24FED6F96");

		public static Guid WelcomeEmailBody = new Guid("5E4354E3-BD18-4162-A697-41249088C92C");

		public static Guid ExtendedWelcomeEmailBody = new Guid("45BBE78B-3DC0-4D87-995E-96329FF7F0AE");

		public static Guid IsInvitation = new Guid("A604DD56-A00D-4955-88FD-27300E60C91E");

		public static Guid ApprovedBy = new Guid("B5157518-8AF8-449c-AD81-34F49AB51069");

		public static Guid RequestId = new Guid("2CD27B85-913E-42ff-BD3F-524D03436A90");

		public static Guid CreatedId = new Guid("8C06BECA-0777-48F7-91C7-6DA68BC07B69");
	}

	public static class Strings
	{
		public static string pendingRequestsPageName = "AccessRequest.aspx";

		public static string personalRequestsPageName = "MyAccessRequest.aspx";

		public static string camlOrderByClause1 = "<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' /> ";

		public static string camlWhereClause1 = "<Where><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq></Where>";

		public static string camlWhereClause2 = "<Where><And><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq><Eq><FieldRef Name=\"{3}\" /><Value Type=\"{4}\">{5}</Value></Eq></And></Where>";

		public static string camlWhereForInvitations = "<Where><And><And><Eq><FieldRef Name=\"{0}\" /><Value Type=\"{1}\">{2}</Value></Eq><Eq><FieldRef Name=\"{3}\" /><Value Type=\"{4}\">{5}</Value></Eq></And><Geq><FieldRef Name=\"Expires\"></FieldRef><Value Type=\"DateTime\"><Today /></Value></Geq></And></Where>";

		public static string camlWhereForInvitationsOfSPWeb = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedWebId'/><Value Type='Lookup'>{1}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{2}</Value></Eq></And></And></And></And></And></And></Where>";

		public static string camlWhereForInvitationsOfSPList = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{1}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{2}</Value></Eq></And></And></And></And></And></Where>";

		public static string camlWhereForInvitationsOfSPListItem = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><And><Gt><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Gt><Eq><FieldRef Name='RequestedFor'/><Value Type='Text'>{1}</Value></Eq></And></And></And></And></Where>";

		public static string camlWhereForInvitationsOfSPListItemWithoutRequestFor = "<Where><And><And> <Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>{0}</Value></Eq><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq></And></And><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></Where>";

		public static string camlWhereForInvitationsOfSPListWithoutRequestFor = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></And></And></And></Where>";

		public static string camlWhereForInvitationsOfSPWebWithoutRequestFor = "<Where><And><Eq><FieldRef Name='Status'/><Value Type='Integer'>0</Value></Eq><And><Eq><FieldRef Name='RequestedListItemId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedListId'/><Value Type='Lookup'>00000000-0000-0000-0000-000000000000</Value></Eq><And><Eq><FieldRef Name='RequestedWebId'/><Value Type='Lookup'>{0}</Value></Eq><And><Eq><FieldRef Name='IsInvitation'/><Value Type='Boolean'>1</Value></Eq><Geq><FieldRef Name='Expires'/><Value Type='DateTime'><Today /></Value></Geq></And></And></And></And></And></Where>";

		public static string sharePointGroup = "SharePoint Group";

		public static string roleDefinition = "Role Definition";
	}

	private delegate void AddOrClauseToWhereClause(string newQueryComponent);

	private delegate string GetCompleteWhereQuery();

	private delegate void ProcessResults(SPListItemCollection spc);

	public const string PrincipalTypeGuestUser = "GUEST_USER";

	public const string GuestUserStatePending = "GUEST_USER_PENDING";

	internal const string PropagateAcl = "PropagateAcl";

	public const string _VTI_ACCREQ_LISTID = "_VTI_ACCESSREQUESTSLISTID";

	public const string AcceptInvitationPageName = "acceptinvite.aspx";

	public const string InvitationIdParameterName = "invitation";

	public const string ItemIdParameterName = "itemId";

	public const string ListIdParameterName = "listId";

	internal const string DocIdRedirPage = "DOCIDREDIR.ASPX";

	internal const string DocIdRedirItemIdName = "ID";

	internal const string DocIdRedirItemHintUrlName = "HintUrl";

	internal const string GuestAccessPage = "GUESTACCESS.ASPX";

	internal const string HomePage = "SITEPAGES/HOME.ASPX";

	internal const string ListIndexPropId = "docid_msft_hier_listidx";

	internal const string MDSLoginAllowedUrlName = "MDSLoginAllowedUrl";

	internal const string RootFolderName = "RootFolder";

	internal const string StartPage = "START.ASPX";

	internal const string AllItemPage = "FORMS/ALLITEMS.ASPX";

	internal const string AllItemId = "id";

	internal const string OneDrivePage = "ONEDRIVE.ASPX";

	internal static string _VTI_ACCREQ_PENDREQVWID = "_VTI_PENDINGREQUESTSVIEWID";

	internal static string _VTI_ACCREQ_PENDINVVWID = "_VTI_PENDINGINVITATIONSVIEWID";

	internal static string _VTI_ACCREQ_OLDREQVWID = "_VTI_OLDREQUESTSVIEWID";

	public static bool AcceptInvitation(SPWeb accessRequestListWeb, Guid reqid, SPUser guestUser, bool blockGrantPermission)
	{
		bool result = false;
		SPListItem retItem = null;
		if (TryGetPendingInvitation(accessRequestListWeb, reqid, out retItem))
		{
			if (blockGrantPermission)
			{
				SPAccessRequests.AcceptInvitation(retItem, guestUser, blockGrantPermission);
			}
			else
			{
				SPAccessRequests.AcceptInvitation(retItem, guestUser);
			}
			result = true;
		}
		return result;
	}

	public static string CreateAnonymousLinkMessage(string anonymousLink)
	{
		string result = null;
		if (anonymousLink != null)
		{
			result = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(anonymousLink, true, false));
			result = string.Format(CultureInfo.CurrentCulture, "<a href=\"{0}\">Open anonymous link</a>", new object[1] { result });
		}
		return result;
	}

	public static Uri GetInvitationLink(SPWeb web, SPList list, SPListItem listItem, string invitationId)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (listItem != null && list == null)
		{
			throw new ArgumentException("list should not be null if listItem is not null");
		}
		if (string.IsNullOrEmpty(invitationId))
		{
			throw new ArgumentNullException("invitationId");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPUtility.GetWebLayoutsFolder(web));
		stringBuilder.Append("acceptinvite.aspx");
		stringBuilder.Append("?");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("invitation", invitationId));
		if (list != null)
		{
			stringBuilder.Append("&");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("listId", list.ID.ToString()));
			if (listItem != null)
			{
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("itemId", listItem.UniqueId.ToString()));
			}
		}
		return new Uri(stringBuilder.ToString());
	}

	public static string GetUrlFromFieldUrlValueString(string fieldUrlValueString)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		string result = null;
		if (!string.IsNullOrEmpty(fieldUrlValueString))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(fieldUrlValueString);
			result = val.Url;
		}
		return result;
	}

	public static bool IsInvitationExpired(SPListItem invitation)
	{
		DateTime expiredTime = (DateTime)invitation[FieldIds.Expires];
		int status = (int)invitation[FieldIds.Status];
		return IsInvitationExpiredCore(expiredTime, status);
	}

	public static bool IsInvitationExpiredCore(DateTime expiredTime, int status)
	{
		if (DateTime.UtcNow > expiredTime || status == 4)
		{
			return true;
		}
		return false;
	}

	public static Guid GetAccessRequestsListId(SPWeb web)
	{
		Guid result = Guid.Empty;
		if (web.AllProperties != null && web.AllProperties.ContainsKey("_VTI_ACCESSREQUESTSLISTID"))
		{
			string text = (string)web.AllProperties["_VTI_ACCESSREQUESTSLISTID"];
			int num = text.IndexOf(',');
			string empty = string.Empty;
			if (num != -1)
			{
				empty = text.Substring(0, num);
				if (!string.IsNullOrEmpty(empty) && !Guid.TryParse(empty, out result))
				{
					result = Guid.Empty;
				}
			}
		}
		return result;
	}

	public static void EnsureWebpartsDefaultValues(SPList list)
	{
		string serverRelUrlToPendingReqPage = GetServerRelUrlToPendingReqPage(list);
		string fullUrl = SPUtility.GetFullUrl(list.ParentWeb.Site, serverRelUrlToPendingReqPage);
		SPLimitedWebPartManager limitedWebPartManager = list.ParentWeb.GetLimitedWebPartManager(fullUrl, PersonalizationScope.Shared);
		try
		{
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
			{
				XsltListViewWebPart val = (XsltListViewWebPart)(object)((item is XsltListViewWebPart) ? item : null);
				if (val != null)
				{
					SetWebpartDefault(val);
					limitedWebPartManager.SaveChanges((WebPart)(object)val);
				}
			}
		}
		finally
		{
			((IDisposable)limitedWebPartManager)?.Dispose();
		}
	}

	public static void SetWebpartDefault(XsltListViewWebPart xlv)
	{
		if (xlv != null)
		{
			xlv.InplaceSearchEnabled = false;
			((Part)(object)xlv).ChromeType = PartChromeType.None;
			xlv.DisableSaveAsNewViewButton = true;
			xlv.DisableViewSelectorMenu = true;
		}
	}

	public static void SetupAccReqIdsInPropertyBag(SPWeb web, SPList list)
	{
		Guid iD = list.ID;
		web.AllProperties.Add("_VTI_ACCESSREQUESTSLISTID", iD.ToString() + "," + list.Title);
		web.AllProperties.Add(_VTI_ACCREQ_PENDREQVWID, GetServerRelUrlToPendingReqPage(list));
	}

	private static string GetServerRelUrlToPendingReqPage(SPList list)
	{
		return list.Views.GetViewByBaseViewId("1").ServerRelativeUrl;
	}

	public static void CleanAccReqIdsInPropertyBag(SPWeb web)
	{
		if (web.AllProperties.ContainsKey("_VTI_ACCESSREQUESTSLISTID"))
		{
			web.AllProperties.Remove("_VTI_ACCESSREQUESTSLISTID");
		}
		if (web.AllProperties.ContainsKey(_VTI_ACCREQ_PENDREQVWID))
		{
			web.AllProperties.Remove(_VTI_ACCREQ_PENDREQVWID);
		}
		if (web.AllProperties.ContainsKey(_VTI_ACCREQ_PENDINVVWID))
		{
			web.AllProperties.Remove(_VTI_ACCREQ_PENDINVVWID);
		}
		if (web.AllProperties.ContainsKey(_VTI_ACCREQ_OLDREQVWID))
		{
			web.AllProperties.Remove(_VTI_ACCREQ_OLDREQVWID);
		}
	}

	public static bool TryGetAccessRequestList(SPWeb web, out SPList arl, bool ignoreRoleAssignments)
	{
		bool incompatibleListWithSameNameExists;
		return TryGetAccessRequestListCore(web, out arl, ignoreRoleAssignments, out incompatibleListWithSameNameExists);
	}

	public static bool TryGetAccessRequestListCore(SPWeb web, out SPList arl, bool ignoreRoleAssignments, out bool incompatibleListWithSameNameExists)
	{
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Invalid comparison between Unknown and I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I4
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Invalid comparison between Unknown and I4
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		CodeToRunElevated val = null;
		SPList templist = null;
		arl = null;
		incompatibleListWithSameNameExists = false;
		if (web != null && (((SPSecurableObject)web).HasUniqueRoleAssignments || ignoreRoleAssignments))
		{
			if (web.AllProperties.ContainsKey(_VTI_ACCREQ_PENDREQVWID))
			{
				try
				{
					templist = web.GetList(web.AllProperties[_VTI_ACCREQ_PENDREQVWID].ToString());
				}
				catch
				{
				}
			}
			if (templist == null)
			{
				Guid accessRequestsListId = GetAccessRequestsListId(web);
				if (accessRequestsListId != Guid.Empty && web.Lists != null)
				{
					try
					{
						templist = web.Lists[accessRequestsListId];
					}
					catch
					{
					}
				}
				if (templist == null)
				{
					CultureInfo cultureInfo = ((web.UICulture != null) ? web.UICulture : CultureInfo.CurrentCulture);
					string text = SPResource.GetString(cultureInfo, "AccessRequestList_ListName", new object[0]);
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							templist = web.Lists[text];
						}
						catch
						{
						}
					}
				}
				if (templist == null || (int)templist.BaseTemplate != 160)
				{
					try
					{
						SPListCollection listsOfTemplate = web.GetListsOfTemplate((SPListTemplateType)160);
						if (((SPBaseCollection)listsOfTemplate).Count > 0)
						{
							ULS.SendTraceTag(18356314u, GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Found access request list with different name than the expected. Access request list count = [{0}] ", ((SPBaseCollection)listsOfTemplate).Count);
							SPReliabilityMonitorBase.WriteUsageTag(18356315u, "Found access request list with different name than the expected");
							templist = listsOfTemplate[0];
							for (int i = 1; i < ((SPBaseCollection)listsOfTemplate).Count; i = checked(i + 1))
							{
								if (templist.Created < listsOfTemplate[i].Created)
								{
									templist = listsOfTemplate[i];
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18356316u, GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Failed to get access request list. Exception: {0}", ex);
					}
				}
				if (templist != null && (int)templist.BaseTemplate == 160)
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val2 = new SPSite(web.Site.ID);
							try
							{
								SPWeb val3 = val2.OpenWeb(web.ServerRelativeUrl);
								try
								{
									val3.AllowUnsafeUpdates = true;
									CleanAccReqIdsInPropertyBag(val3);
									if (templist != null)
									{
										SetupAccReqIdsInPropertyBag(val3, templist);
										EnsureWebpartsDefaultValues(templist);
									}
									val3.Update();
									ULS.SendTraceTag(18356317u, GetUlsCat(), ULSTraceLevel.Unexpected, "TryGetAccessRequestListCore: Self-Heal Access Request List properties in web property bag.");
									SPReliabilityMonitorBase.WriteUsageTag(18356318u, "Self-Heal Access Request List properties in web property bag.");
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
			}
		}
		if (templist != null)
		{
			if ((int)templist.BaseTemplate == 160)
			{
				arl = templist;
			}
			else
			{
				incompatibleListWithSameNameExists = true;
			}
		}
		return arl != null;
	}

	public static bool TryGetAccessRequestList(SPWeb web, out SPList arl)
	{
		return TryGetAccessRequestList(web, out arl, ignoreRoleAssignments: false);
	}

	internal static void GetExistingAccessRequestBulk(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, Dictionary<int, UserRequestPair> accessRequestsForUsers)
	{
		int[] userIds = new int[accessRequestsForUsers.Keys.Count];
		accessRequestsForUsers.Keys.CopyTo(userIds, 0);
		int count = accessRequestsForUsers.Count;
		List<bool> list = new List<bool>(count);
		checked
		{
			int crt;
			for (crt = 0; crt < count; crt++)
			{
				list.Add(item: false);
			}
			string completeQuery = string.Empty;
			crt = 0;
			int level = 0;
			string internalName = accReqList.Fields[FieldIds.Status].InternalName;
			string text = "Integer";
			string text2 = 0.ToString(CultureInfo.InvariantCulture);
			string left = string.Format(CultureInfo.InvariantCulture, GetEqStr(ref level), new object[3] { internalName, text, text2 });
			level = 0;
			string text3 = 3.ToString(CultureInfo.InvariantCulture);
			string right = string.Format(CultureInfo.InvariantCulture, GetEqStr(ref level), new object[3] { internalName, text, text3 });
			string filteringClause = MergeStr(left, right, "Or");
			GetExistingAccessRequestCore(accReqList, reqWeb, reqList, reqItem, list, reqByUserId, delegate(string newQueryComponent)
			{
				string text4 = userIds[crt].ToString(CultureInfo.InvariantCulture);
				crt++;
				newQueryComponent = string.Format(CultureInfo.InvariantCulture, newQueryComponent, new object[1] { text4 });
				if (!string.IsNullOrWhiteSpace(completeQuery))
				{
					completeQuery = MergeStr(completeQuery, newQueryComponent, "Or");
				}
				else
				{
					completeQuery = newQueryComponent;
				}
			}, () => MergeStr(filteringClause, completeQuery, "And"), delegate(SPListItemCollection spc)
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Expected O, but got Unknown
				foreach (SPListItem item in (SPBaseCollection)spc)
				{
					SPListItem val = item;
					int key = (int)val[FieldIds.RequestedForUserId];
					if (accessRequestsForUsers.TryGetValue(key, out var value))
					{
						value.Request = val;
					}
				}
			});
		}
	}

	public static bool TryGetExistingAccessRequest(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, int reqForUserId, string inviteForEmail, bool isInvitation, out SPListItem retItem)
	{
		bool flag = false;
		retItem = null;
		SPListItem theRequestOrInvitation = null;
		string completeQuery = string.Empty;
		List<bool> list = new List<bool>(1);
		list.Add(isInvitation);
		string reqForValueQueryFldName;
		if (isInvitation)
		{
			reqForValueQueryFldName = inviteForEmail;
		}
		else
		{
			reqForValueQueryFldName = reqForUserId.ToString(CultureInfo.InvariantCulture);
		}
		GetExistingAccessRequestCore(accReqList, reqWeb, reqList, reqItem, list, reqByUserId, delegate(string newQueryComponent)
		{
			newQueryComponent = string.Format(CultureInfo.InvariantCulture, newQueryComponent, new object[1] { reqForValueQueryFldName });
			if (!string.IsNullOrWhiteSpace(completeQuery))
			{
				completeQuery = "<Or>" + completeQuery + newQueryComponent + "</Or>";
			}
			else
			{
				completeQuery = newQueryComponent;
			}
		}, () => completeQuery, delegate(SPListItemCollection spc)
		{
			if (spc != null && ((SPBaseCollection)spc).Count > 0)
			{
				theRequestOrInvitation = spc[0];
			}
		});
		retItem = theRequestOrInvitation;
		return theRequestOrInvitation != null;
	}

	private static void GetExistingAccessRequestCore(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, List<bool> isRequestAnInvitation, int reqByUserId, AddOrClauseToWhereClause addToQueryCallback, GetCompleteWhereQuery getCompleteQueryCallback, ProcessResults processResultsCallback)
	{
		//IL_02a2: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		if (reqWeb == null)
		{
			throw new ArgumentNullException("reqWeb");
		}
		if (accReqList == null)
		{
			throw new ArgumentNullException("accReqList");
		}
		Guid inheritingwebGuid = Guid.Empty;
		Guid webGuid = Guid.Empty;
		Guid listGuid = Guid.Empty;
		Guid itemGuid = Guid.Empty;
		GetObjectReqDetails(accReqList, reqWeb, reqList, reqItem, out inheritingwebGuid, out webGuid, out listGuid, out itemGuid, out var _, out var _);
		string internalName = accReqList.Fields[FieldIds.RequestedWebID].InternalName;
		string internalName2 = accReqList.Fields[FieldIds.ListId].InternalName;
		string internalName3 = accReqList.Fields[FieldIds.ListItemId].InternalName;
		string internalName4 = accReqList.Fields[FieldIds.RequestedByUserId].InternalName;
		string internalName5 = accReqList.Fields[FieldIds.RequestedForUserId].InternalName;
		string internalName6 = accReqList.Fields[FieldIds.RequestedFor].InternalName;
		string internalName7 = accReqList.Fields[SPBuiltInFieldId.Modified].InternalName;
		SPQuery val = new SPQuery();
		val.RowLimit = checked((uint)isRequestAnInvitation.Count);
		string empty = string.Empty;
		string empty2 = string.Empty;
		string text = string.Format(CultureInfo.InvariantCulture, GetCAMLNestedClause(4, "And"), internalName4, "Integer", reqByUserId.ToString(CultureInfo.InvariantCulture), internalName, "Guid", webGuid.ToString(), internalName2, "Guid", listGuid.ToString(), internalName3, "Guid", itemGuid.ToString());
		foreach (bool item in isRequestAnInvitation)
		{
			if (item)
			{
				empty = internalName6;
				empty2 = "Text";
			}
			else
			{
				empty = internalName5;
				empty2 = "Integer";
			}
			int level = 0;
			addToQueryCallback(string.Format(CultureInfo.InvariantCulture, GetEqStr(ref level), new object[3] { empty, empty2, "{0}" }));
		}
		string text2 = getCompleteQueryCallback();
		if (string.IsNullOrWhiteSpace(text2))
		{
			text2 = text;
		}
		else if (!string.IsNullOrWhiteSpace(text))
		{
			text2 = MergeStr(text, text2, "And");
		}
		text2 = WrapInWhereClause(text2);
		text2 += GetOrderByClause(internalName7);
		val.Query = text2;
		SPListItemCollection val2 = null;
		try
		{
			val2 = accReqList.GetItems(val);
			processResultsCallback(val2);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2101250u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "Exception while trying to get user from access request list {0}.", ((Exception)(object)ex2).Message);
		}
	}

	public static void GetListTitleAndUri(SPWeb web, SPList listRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl)
	{
		itemTitle = listRequested.Title;
		itemDirectLinkText = listRequested.Title;
		string text = web.Site.MakeFullUrl(listRequested.RootFolder.ServerRelativePath.DecodedUrl);
		string uriString = SPHttpUtility.UrlPathEncode(text, false);
		directUrl = new Uri(uriString);
	}

	public static void GetItemTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl, bool supportListFolders = false)
	{
		if (itemRequested.File != null || (itemRequested.Folder != null && itemRequested.ServerRedirected))
		{
			GetDocumentTitleAndUri(web, itemRequested, out itemTitle, out itemDirectLinkText, out directUrl, out previewUrl);
		}
		else
		{
			GetListItemTitleAndUri(web, itemRequested, out itemTitle, out itemDirectLinkText, out directUrl, out previewUrl, supportListFolders);
		}
	}

	public static void GetListItemTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl, bool supportListFolders = false)
	{
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (supportListFolders)
		{
			previewUrl = null;
			if (itemRequested.Folder != null)
			{
				if (itemRequested.ParentList != null && (int)itemRequested.ParentList.BaseType == 0)
				{
					itemTitle = itemRequested.Title;
					itemDirectLinkText = itemRequested.Title;
				}
				else
				{
					itemTitle = itemRequested.Name;
					itemDirectLinkText = itemRequested.Name;
				}
				SPResourcePath serverRelativePathFromPath = itemRequested.Web.GetServerRelativePathFromPath(itemRequested.Path);
				directUrl = null;
				if (serverRelativePathFromPath != (SPResourcePath)null)
				{
					string uriString = SPHttpUtility.UrlPathEncode(itemRequested.Web.Site.MakeFullUrl(serverRelativePathFromPath.DecodedUrl), false);
					directUrl = new Uri(uriString);
				}
			}
			else
			{
				itemTitle = itemRequested.Name;
				itemDirectLinkText = itemRequested.Name;
				string uriString2 = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?{0}&{1}&{2}&{3}", SPHttpUtility.UrlKeyValueEncode("PageType", ((Enum)(PAGETYPE)4).ToString("D")), SPHttpUtility.UrlKeyValueEncode("ListId", itemRequested.ParentList.ID.ToString("D")), SPHttpUtility.UrlKeyValueEncode("ID", ((SPItem)itemRequested).ID.ToString(CultureInfo.InvariantCulture)), SPHttpUtility.UrlKeyValueEncode("ContentTypeID", ((object)itemRequested.ContentTypeId/*cast due to .constrained prefix*/).ToString())));
				directUrl = new Uri(uriString2);
			}
			return;
		}
		itemTitle = itemRequested.Name;
		itemDirectLinkText = itemRequested.Name;
		previewUrl = null;
		if (itemRequested.Folder != null)
		{
			SPResourcePath serverRelativePathFromPath2 = itemRequested.Web.GetServerRelativePathFromPath(itemRequested.Path);
			directUrl = null;
			if (serverRelativePathFromPath2 != (SPResourcePath)null)
			{
				string uriString3 = SPHttpUtility.UrlPathEncode(itemRequested.Web.Site.MakeFullUrl(serverRelativePathFromPath2.DecodedUrl), false);
				directUrl = new Uri(uriString3);
			}
		}
		else
		{
			string uriString4 = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(web), string.Format(CultureInfo.InvariantCulture, "listform.aspx?{0}&{1}&{2}&{3}", SPHttpUtility.UrlKeyValueEncode("PageType", ((Enum)(PAGETYPE)4).ToString("D")), SPHttpUtility.UrlKeyValueEncode("ListId", itemRequested.ParentList.ID.ToString("D")), SPHttpUtility.UrlKeyValueEncode("ID", ((SPItem)itemRequested).ID.ToString(CultureInfo.InvariantCulture)), SPHttpUtility.UrlKeyValueEncode("ContentTypeID", ((object)itemRequested.ContentTypeId/*cast due to .constrained prefix*/).ToString())));
			directUrl = new Uri(uriString4);
		}
	}

	public static void GetDocumentTitleAndUri(SPWeb web, SPListItem itemRequested, out string itemTitle, out string itemDirectLinkText, out Uri directUrl, out Uri previewUrl)
	{
		directUrl = null;
		previewUrl = null;
		itemTitle = Path.GetFileNameWithoutExtension(itemRequested.Name);
		itemDirectLinkText = itemRequested.Name;
		SPResourcePath serverRelativePathFromPath = web.GetServerRelativePathFromPath(itemRequested.Path);
		string text = string.Empty;
		if (serverRelativePathFromPath != (SPResourcePath)null)
		{
			text = serverRelativePathFromPath.DecodedUrl;
		}
		if (itemRequested.ServerRedirected)
		{
			ULS.SendTraceTag(20993091u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "This method should not be called from SPS.");
			string serverFileRedirectForLinking = SPUtility.GetServerFileRedirectForLinking(web, serverRelativePathFromPath, itemRequested.ProgId);
			directUrl = new Uri(serverFileRedirectForLinking);
			if (!string.IsNullOrEmpty(itemRequested.ServerRedirectedPreviewUrl))
			{
				previewUrl = new Uri(SPHttpUtility.UrlPathEncode(itemRequested.ServerRedirectedPreviewUrl, true));
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(text))
			{
				directUrl = new Uri(SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(text), false));
			}
			previewUrl = null;
		}
	}

	public static void GetObjectReqDetails(SPList accReqList, SPWeb reqWeb, SPList reqList, SPListItem reqItem, out Guid inheritingwebGuid, out Guid webGuid, out Guid listGuid, out Guid itemGuid, out string reqObjUrl, out string reqObjDisplayName)
	{
		inheritingwebGuid = Guid.Empty;
		webGuid = Guid.Empty;
		listGuid = Guid.Empty;
		itemGuid = Guid.Empty;
		reqObjDisplayName = string.Empty;
		reqObjUrl = string.Empty;
		if (reqWeb == null)
		{
			throw new ArgumentNullException("reqWeb");
		}
		if (reqItem != null && reqList != null)
		{
			webGuid = reqWeb.ID;
			listGuid = reqList.ID;
			itemGuid = reqItem.UniqueId;
			string itemDirectLinkText = string.Empty;
			_ = string.Empty;
			Uri directUrl = null;
			Uri previewUrl = null;
			GetItemTitleAndUri(reqWeb, reqItem, out reqObjDisplayName, out itemDirectLinkText, out directUrl, out previewUrl);
			reqObjUrl = ((directUrl != null) ? SPHttpUtility.UrlPathDecode(directUrl.AbsoluteUri, true) : null);
			if (previewUrl != null)
			{
				SPHttpUtility.UrlPathDecode(previewUrl.AbsoluteUri, true);
			}
		}
		else if (reqItem == null && reqList != null)
		{
			webGuid = reqWeb.ID;
			listGuid = reqList.ID;
			itemGuid = Guid.Empty;
			string itemDirectLinkText2 = string.Empty;
			Uri directUrl2 = null;
			GetListTitleAndUri(reqWeb, reqList, out reqObjDisplayName, out itemDirectLinkText2, out directUrl2);
			reqObjUrl = ((directUrl2 != null) ? SPHttpUtility.UrlPathDecode(directUrl2.AbsoluteUri, true) : null);
			ULS.SendTraceTag(8697029u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "Get the List or DocLib url which will be shared: '{0}'; ID: '{1}'", reqObjUrl, listGuid);
		}
		else
		{
			if (!((SPSecurableObject)reqWeb).HasUniqueRoleAssignments)
			{
				inheritingwebGuid = reqWeb.ID;
				reqWeb = accReqList.ParentWeb;
			}
			webGuid = reqWeb.ID;
			listGuid = Guid.Empty;
			itemGuid = Guid.Empty;
			reqObjUrl = reqWeb.Site.MakeFullUrl(reqWeb.ServerRelativeUrl);
			reqObjDisplayName = reqWeb.Title;
		}
	}

	public static bool DoesItemHavePendingInvitations(SPList accessRequestList, SPListItem item)
	{
		SPQuery sPQuery = GetSPQuery(string.Format(CultureInfo.InvariantCulture, Strings.camlWhereForInvitationsOfSPListItemWithoutRequestFor, new object[1] { item.UniqueId }));
		SPListItemCollection items = accessRequestList.GetItems(sPQuery);
		return ((SPBaseCollection)items).Count > 0;
	}

	public static bool DoesListHavePendingInvitations(SPList accessRequestList, SPList list)
	{
		SPQuery sPQuery = GetSPQuery(string.Format(CultureInfo.InvariantCulture, Strings.camlWhereForInvitationsOfSPListWithoutRequestFor, new object[1] { list.ID }));
		SPListItemCollection items = accessRequestList.GetItems(sPQuery);
		return ((SPBaseCollection)items).Count > 0;
	}

	public static bool DoesWebHavePendingInvitations(SPList accessRequestList, SPWeb web)
	{
		SPQuery sPQuery = GetSPQuery(string.Format(CultureInfo.InvariantCulture, Strings.camlWhereForInvitationsOfSPWebWithoutRequestFor, new object[1] { web.ID }));
		SPListItemCollection items = accessRequestList.GetItems(sPQuery);
		return ((SPBaseCollection)items).Count > 0;
	}

	private static SPQuery GetSPQuery(string queryText)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.RowLimit = 1u;
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.Query = queryText;
		return val;
	}

	public static bool TryGetExistingAccessRequest(SPWeb accReqListWebAsSystem, SPWeb reqWeb, SPList reqList, SPListItem reqItem, int reqByUserId, int reqForUserId, string inviteForEmail, bool isInvitation, out SPListItem retItem)
	{
		if (accReqListWebAsSystem == null)
		{
			throw new ArgumentNullException("accReqListWebAsSystem");
		}
		retItem = null;
		bool result = false;
		if (TryGetAccessRequestList(accReqListWebAsSystem, out var arl))
		{
			result = TryGetExistingAccessRequest(arl, reqWeb, reqList, reqItem, reqByUserId, reqForUserId, inviteForEmail, isInvitation, out retItem);
		}
		return result;
	}

	public static bool TryGetPendingInvitation(SPWeb accessRequestListWeb, Guid reqId, out SPListItem retItem)
	{
		//IL_007e: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		retItem = null;
		bool result = false;
		SPList arl = null;
		if (TryGetAccessRequestList(accessRequestListWeb, out arl))
		{
			string internalName = arl.Fields[FieldIds.RequestId].InternalName;
			SPQuery val = new SPQuery();
			val.RowLimit = 1u;
			val.Query = string.Format(CultureInfo.InvariantCulture, Strings.camlWhereClause1, new object[3] { internalName, "Guid", reqId });
			SPListItemCollection val2 = null;
			try
			{
				val2 = arl.GetItems(val);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				string output = string.Format(CultureInfo.InvariantCulture, "Exception while querying access request list {0}. Query used was {1}", new object[2]
				{
					((Exception)(object)ex2).Message,
					val.Query
				});
				ULS.SendTraceTag(2101252u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, output);
			}
			if (val2 != null && ((SPBaseCollection)val2).Count > 0)
			{
				retItem = val2[0];
				result = true;
			}
		}
		return result;
	}

	public static bool TryGetSiteSPUserFromId(SPWeb webAsSystem, int userId, out SPUser user)
	{
		user = null;
		try
		{
			user = webAsSystem.SiteUsers.GetByID(userId);
		}
		catch (SPException)
		{
		}
		return user != null;
	}

	public static bool TryParseValueAsInt(object value, out int valueAsInt)
	{
		if (value is int)
		{
			valueAsInt = (int)value;
			return true;
		}
		string s = value?.ToString();
		return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out valueAsInt);
	}

	public static string GetCAMLWhereClause(int slotCount, string orderByFldName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(WrapInWhereClause(GetCAMLNestedClause(slotCount, "And")));
		if (!string.IsNullOrWhiteSpace(orderByFldName))
		{
			stringBuilder.Append(GetOrderByClause(orderByFldName));
		}
		return stringBuilder.ToString();
	}

	private static string WrapInWhereClause(string innerClause)
	{
		return "<Where>" + innerClause + "</Where>";
	}

	private static string GetOrderByClause(string orderByFldName)
	{
		string result = string.Empty;
		if (!string.IsNullOrWhiteSpace(orderByFldName))
		{
			result = string.Format(CultureInfo.InvariantCulture, "<OrderBy><FieldRef Name='{0}' Ascending='FALSE' /></OrderBy>", new object[1] { orderByFldName });
		}
		return result;
	}

	private static string GetCAMLNestedClause(int slotCount, string clauseOperator)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = "";
		string right = "";
		int level = 0;
		checked
		{
			for (int i = 0; i < slotCount - 1; i++)
			{
				text = MergeStr(text, right, ref level, clauseOperator);
			}
			stringBuilder.Append(text);
			return stringBuilder.ToString();
		}
	}

	private static string MergeStr(string left, string right, ref int level, string clauseOperator)
	{
		string text = "<" + clauseOperator + ">";
		string text2 = "</" + clauseOperator + ">";
		if (string.IsNullOrEmpty(left))
		{
			left = GetEqStr(ref level);
		}
		if (string.IsNullOrEmpty(right))
		{
			right = GetEqStr(ref level);
		}
		return text + left + right + text2;
	}

	private static string GetEqStr(ref int level)
	{
		return checked("<Eq><FieldRef Name=\"{" + level++ + "}\" /><Value Type=\"{" + level++ + "}\">{" + level++) + "}</Value></Eq>";
	}

	private static string MergeStr(string left, string right, string clauseOperator)
	{
		int level = 0;
		return MergeStr(left, right, ref level, clauseOperator);
	}

	private static ULSCat GetUlsCat()
	{
		return ULSCat.msoulscat_SPS_Communities;
	}
}
