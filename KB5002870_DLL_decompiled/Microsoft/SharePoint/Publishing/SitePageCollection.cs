using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.Publishing.GlobalEnums;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageCollection", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{2F94EC4F-F009-497D-BF0C-B520E0619EDF}", CollectionChildItemType = typeof(SitePage), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SitePageCollection : IEnumerable<SitePage>, IEnumerable
{
	internal static readonly SPContentTypeId SitePageContentTypeId = ContentTypeId.SitePageContentTypeId;

	internal static readonly string CustomContentApprovalCheck = "isCustomContentApprovalEnabled";

	private SPList pagesLibrary;

	private SPListItem sourceItem;

	private static Guid guidUseSPResourcePath = new Guid("{9DA80CED-F048-4352-AFA0-542FC9DE66F5}");

	private static Guid KillSwitchForSitePagesContentType = new Guid("{f45012ed-a3c9-46e1-b8f8-db36f363da99}");

	internal bool CustomContentApprovalEnabled
	{
		get
		{
			try
			{
				return CommonUtilities.GetBooleanProperty(pagesLibrary.RootFolder.Properties, CustomContentApprovalCheck, defaultValue: false);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(37042209u), ULSCat.msoulscat_CMS_Provisioning, ex);
				throw;
			}
		}
		set
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.EnsureCustomContentApproval", TaggingUtilities.ReserveTag(36741256u), TaggingUtilities.ReserveTag(36741257u), TaggingUtilities.ReserveTag(36741258u), SPComponentId.Publishing, SPFeatureId.SharePoint_SitePage, SPOperationId.SharePoint_SitePage_SetCustomContentApproval, (SPLogType)0);
			try
			{
				bool booleanProperty = CommonUtilities.GetBooleanProperty(pagesLibrary.RootFolder.Properties, CustomContentApprovalCheck, defaultValue: false);
				if (booleanProperty != value)
				{
					CommonUtilities.SetBooleanProperty(pagesLibrary.RootFolder.Properties, CustomContentApprovalCheck, value);
					pagesLibrary.RootFolder.Update();
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
	}

	[ClientCallable(IsBeta = true)]
	public SitePageCollection()
	{
		pagesLibrary = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
	}

	internal SitePageCollection(SPWeb web)
	{
		pagesLibrary = web.Lists.EnsureClientRenderedSitePagesLibrary();
	}

	internal SitePageCollection(SPListItem copiedFromItem)
	{
		pagesLibrary = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
		sourceItem = copiedFromItem;
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, IsBeta = true)]
	internal SitePage Create(SitePageCreationInfo sitePageInfo = null)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		PromotedState promotedState = PromotedState.NotPromoted;
		string text = null;
		string text2 = "Article";
		string pageName = GetRandomPageName();
		string text3 = null;
		if (sitePageInfo != null)
		{
			promotedState = sitePageInfo.PromotedState;
			if (promotedState != PromotedState.NotPromoted)
			{
				SitePageUtility.ThrowIfNewsNotAvailable();
			}
			text = sitePageInfo.CanvasContent1;
			if (!string.IsNullOrEmpty(sitePageInfo.PageLayoutType))
			{
				text2 = sitePageInfo.PageLayoutType;
			}
			if (!string.IsNullOrEmpty(sitePageInfo.Name))
			{
				pageName = sitePageInfo.Name;
			}
			if (SitePageUtility.IsNewsDigestFlightEnabled)
			{
				text3 = sitePageInfo.LayoutWebpartsContent;
			}
		}
		bool flag = SitePageUtility.IsNewsReliabilityScenario(promotedState);
		uint startTag = (flag ? TaggingUtilities.ReserveTag(20252160u) : TaggingUtilities.ReserveTag(18617166u));
		uint successTag = (flag ? TaggingUtilities.ReserveTag(20252161u) : TaggingUtilities.ReserveTag(18617167u));
		uint unexpectedFailureTag = (flag ? TaggingUtilities.ReserveTag(20252162u) : TaggingUtilities.ReserveTag(18617168u));
		SitePage sitePage = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.Create", startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		try
		{
			CheckPermissionToAddListItem(pagesLibrary, sitePageInfo.WebRelativeFolderPath);
			SPFile val = null;
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				val = CreatePageFile(pagesLibrary, pageName, sitePageInfo.ContentTypeId, sitePageInfo.WebRelativeFolderPath);
				if (!string.Equals(text2, "Home", StringComparison.OrdinalIgnoreCase))
				{
					((SPItem)val.Item)["CanvasContent1"] = text ?? "<div></div>";
				}
				if (!string.IsNullOrEmpty(sitePageInfo.Title))
				{
					((SPItem)val.Item)["Title"] = sitePageInfo.Title;
				}
				((SPItem)val.Item)["PageLayoutType"] = text2;
				try
				{
					((SPItem)val.Item)["PromotedState"] = (int)promotedState;
					if (!string.IsNullOrEmpty(text3))
					{
						((SPItem)val.Item)["LayoutWebpartsContent"] = ContentSerializer.ToHtml(text3);
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(24446434u, ULSCat.msoulscat_CMS_Provisioning, ex, "Failed to update field.");
				}
				if (SitePageUtility.IsPageCloneFlightEnabled && sitePageInfo.SourceItemId > 0)
				{
					SitePage.CopyFields(sourceItem, val.Item);
				}
				val.Item.SystemUpdate(false);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			sitePage = new SitePage(val.Item);
			sPReliabilityMonitor.Success();
			return sitePage;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(18450072u, ULSCat.msoulscat_CMS_Provisioning, ex2, "Exception while creating a new site page.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18617169u), ex2);
			throw;
		}
	}

	internal static SPFile CreatePageFile(SPList pagesLibrary, string pageName, string contentTypeId = null, string webRelativeFolderPath = null)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(webRelativeFolderPath))
		{
			SPFolder folder = pagesLibrary.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(webRelativeFolderPath));
			if (!folder.Exists)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(540655960u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Folder path to create a page is incorrect");
				ClientServiceException ex = new ClientServiceException();
				ex.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.NotAcceptable,
					Message = Resources.GetString("InvalidFolderPath")
				};
				throw ex;
			}
			empty = CommonUtilities.ConcatUrls(webRelativeFolderPath, pageName);
		}
		else
		{
			empty = CommonUtilities.ConcatUrls(pagesLibrary.RootFolder.ServerRelativeUrl, pageName);
		}
		SPFile val = null;
		SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
		val2.AutoCheckoutOnInvalidData = true;
		val2.CheckRequiredFields = true;
		val2.Overwrite = false;
		val2.ForceRequiredCheckout = true;
		SPFileCollectionAddParameters val3 = val2;
		val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(guidUseSPResourcePath, "1/31/2017", "SitePageCollection.CreateKillSwitchId")) ? pagesLibrary.RootFolder.Files.Add(empty, SitePageGlobals.GetDefaultPageMarkupAsBytes(), val3) : pagesLibrary.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl(empty), SitePageGlobals.GetDefaultPageMarkupAsBytes(), val3));
		val = SitePageGlobals.EnsureSitePageContentType(val, SitePageContentTypeId);
		val.Item[SPBuiltInFieldId.ContentTypeId] = SitePageContentTypeId;
		if (!string.IsNullOrEmpty(contentTypeId))
		{
			SPContentTypeId val4 = default(SPContentTypeId);
			((SPContentTypeId)(ref val4))._002Ector(contentTypeId);
			if (!((SPContentTypeId)(ref val4)).IsChildOf(SitePageContentTypeId) && !(val4 == SitePageContentTypeId))
			{
				ULS.SendTraceTag(36705933u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "SitePageCollection.CreatePageFile. Custom ContentTypeId {0} is not a site page.", contentTypeId);
				ClientServiceException ex2 = new ClientServiceException();
				ex2.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.NotAcceptable,
					Message = Resources.GetString("NotASitePage")
				};
				throw ex2;
			}
			val.Item[SPBuiltInFieldId.ContentTypeId] = val4;
			ULS.SendTraceTag(36705932u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SitePageCollection.CreatePageFile. Custom ContentTypeId {0}", contentTypeId);
		}
		((SPItem)val.Item)["ClientSideApplicationId"] = SitePageService.SitePageFeatureIdStr;
		return val;
	}

	private static string GetRandomPageName()
	{
		Random random = new Random();
		return new string((from s in Enumerable.Repeat("0123456789abcdefghijklmnopqrstuvwxyz", 8)
			select s[random.Next(s.Length)]).ToArray()) + ".aspx";
	}

	private static bool IsSitePage(SPListItem listItem)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (listItem == null)
		{
			ULS.SendTraceTag(20067229u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "listItem is null");
			return false;
		}
		if (listItem.ContentType == null)
		{
			ULS.SendTraceTag(20067230u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "listItem.ContentType is null");
			return false;
		}
		_ = listItem.ContentType.Id;
		SPContentTypeId id = listItem.ContentType.Id;
		return ((SPContentTypeId)(ref id)).IsChildOf(SitePageContentTypeId);
	}

	private static void ValidateExists(SPFile file)
	{
		if (file != null && file.Exists)
		{
			return;
		}
		ClientServiceException ex = new ClientServiceException();
		ex.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotFound
		};
		throw ex;
	}

	internal static void CheckPermissionToAddListItem(SPList pagesLibrary, string webRelativeFolderPath)
	{
		if (string.IsNullOrEmpty(webRelativeFolderPath))
		{
			((SPSecurableObject)pagesLibrary).CheckPermissions((SPBasePermissions)2);
			return;
		}
		SPFolder folder = pagesLibrary.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrl(webRelativeFolderPath));
		if (folder != null && folder.UniqueId == pagesLibrary.RootFolder.UniqueId)
		{
			((SPSecurableObject)pagesLibrary).CheckPermissions((SPBasePermissions)2);
			return;
		}
		SPListItem listItemFields = pagesLibrary.ParentWeb.GetListItemFields(SPResourcePath.FromDecodedUrl(webRelativeFolderPath), new string[1] { "FSObjType" });
		if (listItemFields == null)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(540655962u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Folder not found at " + webRelativeFolderPath);
			ClientServiceException ex = new ClientServiceException();
			ex.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.NotAcceptable,
				Message = Resources.GetString("InvalidFolderPath")
			};
			throw ex;
		}
		if (listItemFields.ParentList.ID != pagesLibrary.ID)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(540655961u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Folder path to create a page is not a part of the parent lib");
			ClientServiceException ex2 = new ClientServiceException();
			ex2.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.NotAcceptable,
				Message = Resources.GetString("InvalidFolderPath")
			};
			throw ex2;
		}
		((SPSecurableObject)listItemFields).CheckPermissions((SPBasePermissions)2);
	}

	internal static void ValidateSitePageContentType(SPListItem listItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (IsSitePage(listItem))
		{
			return;
		}
		SPWeb web = listItem.Web;
		SPContentType val = ((web != null) ? web.AvailableContentTypes[SitePageContentTypeId] : null);
		if (val != null)
		{
			SitePageGlobals.DoesLibraryHaveSitePageContentTypeWithWrongId(val, listItem.ParentList);
		}
		ClientServiceException ex = new ClientServiceException();
		ex.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = HttpStatusCode.NotAcceptable,
			Message = Resources.GetString("NotASitePage")
		};
		throw ex;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePage GetById(int id)
	{
		SitePage sitePage = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.GetById", TaggingUtilities.ReserveTag(18952608u), TaggingUtilities.ReserveTag(18952609u), TaggingUtilities.ReserveTag(18952610u), (SPLogType)0);
		try
		{
			SPListItem itemById = pagesLibrary.GetItemById(id);
			ValidateSitePageContentType(itemById);
			sitePage = new SitePage(itemById);
			sPReliabilityMonitor.Success();
			return sitePage;
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(20260366u, ULSCat.msoulscat_CMS_Publishing, ex, $"Exception while getting a page by Id {id}");
			if (ex.Message != null && ex.Message.Contains(Resources.GetString("ItemGone")))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20260367u), ex);
				ClientServiceException ex2 = new ClientServiceException();
				ex2.ErrorInformation = new ErrorInformation
				{
					HttpStatusCode = HttpStatusCode.NotFound,
					Message = ex.Message
				};
				throw ex2;
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20260368u), ex);
			throw;
		}
		catch (ClientServiceException ex3)
		{
			ULS.SendExceptionTag(18952611u, ULSCat.msoulscat_CMS_Publishing, ex3, $"Exception while getting a page by Id {id}");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18952640u), ex3);
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendExceptionTag(18952641u, ULSCat.msoulscat_CMS_Publishing, ex4, $"Exception while getting a page by Id {id}");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18952642u), ex4);
			throw;
		}
	}

	internal void ExpandWelcomePageUrl(ref string url)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.GetByUrl-ResolveUrl", TaggingUtilities.ReserveTag(18986141u), TaggingUtilities.ReserveTag(18986142u), TaggingUtilities.ReserveTag(18986143u), (SPLogType)0);
		if (string.IsNullOrEmpty(url))
		{
			url = pagesLibrary.ParentWeb.RootFolder.WelcomePage;
		}
		int num = url.IndexOf('?');
		if (num != -1)
		{
			url = url.Substring(0, num);
		}
		if (!".ASPX".Equals(Path.GetExtension(url), StringComparison.OrdinalIgnoreCase))
		{
			if (Uri.TryCreate(url, UriKind.RelativeOrAbsolute, out var result) && result.IsAbsoluteUri)
			{
				url = result.LocalPath;
			}
			if (url.Equals(pagesLibrary.ParentWeb.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				url = pagesLibrary.ParentWeb.RootFolder.WelcomePage;
			}
		}
		sPReliabilityMonitor.Success();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal SitePage GetByUrl(string url)
	{
		ExpandWelcomePageUrl(ref url);
		SitePage sitePage = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.GetByUrl", TaggingUtilities.ReserveTag(18952643u), TaggingUtilities.ReserveTag(18952644u), TaggingUtilities.ReserveTag(18952645u), (SPLogType)0);
		try
		{
			SPFile fileByUrl = pagesLibrary.ParentWeb.GetFileByUrl(url);
			ValidateExists(fileByUrl);
			ValidateSitePageContentType(fileByUrl.Item);
			sitePage = new SitePage(fileByUrl.Item);
			sPReliabilityMonitor.Success();
			return sitePage;
		}
		catch (ClientServiceException ex)
		{
			ULS.SendExceptionTag(18952646u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception while getting a page by url");
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18952647u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(18952648u, ULSCat.msoulscat_CMS_Publishing, ex2, "Exception while getting a page by url");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18952649u), ex2);
			throw;
		}
	}

	[ClientCallableMethod(IsBeta = true, RequiredRight = ResourceRight.None, OperationType = OperationType.Read)]
	internal SitePageMetadataCollection Feed(int promotedState = -1, bool published = false, string metadataFilter = null)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.Feed", TaggingUtilities.ReserveTag(19711808u), TaggingUtilities.ReserveTag(19711809u), TaggingUtilities.ReserveTag(19711810u), (SPLogType)0);
		try
		{
			SitePageMetadataCollection result = new SitePageMetadataCollection(promotedState, published, metadataFilter);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool IsSitePage(string url)
	{
		ExpandWelcomePageUrl(ref url);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.IsSitePage", TaggingUtilities.ReserveTag(19683169u), TaggingUtilities.ReserveTag(19683170u), TaggingUtilities.ReserveTag(19683171u), (SPLogType)0);
		try
		{
			SPFile fileByUrl = pagesLibrary.ParentWeb.GetFileByUrl(url);
			SPListItem item = fileByUrl.Item;
			return item != null && IsSitePage(item);
		}
		catch (ClientServiceException ex)
		{
			ULS.SendExceptionTag(19683200u, ULSCat.msoulscat_CMS_Publishing, ex);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19683201u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(19683202u, ULSCat.msoulscat_CMS_Publishing, ex2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19683203u), ex2);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void EnsureTitleResource()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		SPWeb val = ((pagesLibrary != null) ? pagesLibrary.ParentWeb : null);
		if (val == null || val.TitleResource == null)
		{
			return;
		}
		string valueForUICulture = val.TitleResource.GetValueForUICulture(val.UICulture);
		if (string.IsNullOrEmpty(valueForUICulture) || !(val.Title != valueForUICulture))
		{
			return;
		}
		try
		{
			GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)1073741824);
			try
			{
				val.AllowUnsafeUpdates = true;
				val.Title = valueForUICulture;
				val.Update();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(23709273u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception while updating web title for the current langauge {0} with default language {1}", CultureInfo.CurrentUICulture, val.UICulture);
			throw;
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal PageColumnState GetPageColumnState(string url)
	{
		ExpandWelcomePageUrl(ref url);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.GetPageColumnState", TaggingUtilities.ReserveTag(23863623u), TaggingUtilities.ReserveTag(23863624u), TaggingUtilities.ReserveTag(23863625u), (SPLogType)0);
		try
		{
			SPFile fileByUrl = pagesLibrary.ParentWeb.GetFileByUrl(url);
			SPListItem item = fileByUrl.Item;
			if (item != null && IsSitePage(item))
			{
				string text = ContentSerializer.ToJson(((SPItem)fileByUrl.Item)["CanvasContent1"] as string);
				IEnumerable<JToken> source = ((JToken)JArray.Parse(text)).SelectTokens("$[?(@.position.sectionFactor!=12)].position.sectionFactor");
				return (source.Count() == 0) ? PageColumnState.SingleColumn : PageColumnState.MultiColumn;
			}
			return PageColumnState.NotSitePage;
		}
		catch (ClientServiceException ex)
		{
			ULS.SendExceptionTag(23863626u, ULSCat.msoulscat_CMS_Publishing, ex);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23863627u), ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(23863628u, ULSCat.msoulscat_CMS_Publishing, ex2);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23863629u), ex2);
			throw;
		}
	}

	public IEnumerator<SitePage> GetEnumerator()
	{
		foreach (SPListItem item2 in (SPBaseCollection)pagesLibrary.Items)
		{
			SPListItem item = item2;
			yield return new SitePage(item);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
