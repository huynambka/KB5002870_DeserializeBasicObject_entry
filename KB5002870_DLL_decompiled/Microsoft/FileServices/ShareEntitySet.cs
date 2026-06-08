using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Web;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", RequiredRight = ResourceRight.None, ServerTypeId = "20D85089-8C29-470F-B784-5B5DF7A82FBC", ClientLibraryTargets = ClientLibraryTargets.RESTful, CollectionChildItemType = typeof(Share), CollectionIndexerMethodClientName = "GetById", OnRESTfulQueryingMethodName = "GetRESTfulQueryResult")]
internal sealed class ShareEntitySet : IEnumerable<Share>, IEnumerable
{
	private const string GenericAccessDeniedMessage = "The sharing link no longer exists, or you do not have permission to access it.";

	private static readonly Guid ToaaBadgerOnlyIfExternalKillswitch = Guid.Parse("53A516C6-CA36-4B97-99E6-79AB24DE245B");

	private static readonly Guid ConditionalAccessKillswitch = Guid.Parse("24E4D4E7-4296-438F-85D3-A84EFA533D13");

	private static readonly Guid PreviousVersionsKillswitch = Guid.Parse("AA067BF3-107E-434A-9B8A-FC2F7B9A6B89");

	private static readonly Guid SharesGeoRedirectByHostnameKillswitch = Guid.Parse("28045F9D-3E14-4E44-A3AF-BC69FEFFA1ED");

	private static readonly Guid SharesRewriteHostnameKillswitch = Guid.Parse("0145FDAA-2710-4153-A6FD-2AC2C74C9A7C");

	private static readonly Guid SharesHandleMoreExceptionsKillswitch = Guid.Parse("87D1004A-61DD-41D2-B715-BC68F0E29FD8");

	internal ShareEntitySet()
	{
	}

	IEnumerator<Share> IEnumerable<Share>.GetEnumerator()
	{
		return Enumerable.Empty<Share>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<Share>().GetEnumerator();
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Share GetById(string id)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		using (new AzureTelemetryMonitoredScope("ShareEntitySet.GetById"))
		{
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(19771396u), TaggingUtilities.ReserveTag(19771397u), TaggingUtilities.ReserveTag(19771398u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				bool flag = false;
				if (RESTfulOperationContext.Current.RequestProcessor is IRestRequestProcessor restRequestProcessor)
				{
					restRequestProcessor.Headers.TryGetValue("Prefer", out var value);
					if (value != null)
					{
						IEnumerable<string> source = from v in value.Split(',')
							select v.Trim();
						flag = source.Contains("autoredeem", StringComparer.OrdinalIgnoreCase) || source.Contains("redeemsharinglink", StringComparer.OrdinalIgnoreCase) || source.Contains("redeemsharinglinkifnecessary", StringComparer.OrdinalIgnoreCase);
						ULS.SendTraceTag(22558086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetById: prefer header found: {0} => autoredeem: {1}", new object[2] { value, flag });
					}
				}
				if (string.IsNullOrWhiteSpace(id))
				{
					ULS.SendTraceTag(22558087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetById: id is null or whitespace");
					MonitoringData shareEntitySetGetByIdMonitoringData = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
					string message = "A valid share id must be provided.";
					throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
				}
				if (id.StartsWith("u!", StringComparison.Ordinal))
				{
					Share shareByEncodedUrlBasedId = GetShareByEncodedUrlBasedId(id, flag);
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					ULS.SendTraceTag(19771399u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetById: Returning share by the URL based id");
					return shareByEncodedUrlBasedId;
				}
				ULS.SendTraceTag(22558088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetById: Unrecognized share ID pattern");
				MonitoringData shareEntitySetGetByIdMonitoringData2 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message2 = "The provided share id was malformed.";
				throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
			}
			catch (Exception e)
			{
				Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData, e, val);
				if (ex != null)
				{
					throw ex;
				}
				throw;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private static Share GetShareByEncodedUrlBasedId(string id, bool autoredeem)
	{
		//IL_06a5: Expected O, but got Unknown
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected O, but got Unknown
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected I4, but got Unknown
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Invalid comparison between Unknown and I4
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Invalid comparison between Unknown and I4
		string text2;
		string decodedUrl;
		try
		{
			string text = id.Substring(2);
			text2 = SPHttpUtility.Base64UrlDecode(text);
			decodedUrl = RemoveQueryStringsByKey(text2, "tempauth", "api");
		}
		catch (UriFormatException innerException)
		{
			ULS.SendTraceTag(24479488u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Failed to remove tempauth from the query string.");
			MonitoringData shareEntitySetGetByIdMonitoringData = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message = "The provided shares id is not valid.";
			throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, message);
		}
		catch (Exception innerException2)
		{
			ULS.SendTraceTag(22558089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Failed to b64 decode shareID");
			MonitoringData shareEntitySetGetByIdMonitoringData2 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message2 = "The provided share id is not valid B64.";
			throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData2, exposeMessageToClient: true, isExpected: true, innerException2, message2);
		}
		List<SharingLinkFeature> list = new List<SharingLinkFeature>();
		SPSiteWrapper sPSiteWrapper = null;
		SPWebWrapper sPWebWrapper = null;
		try
		{
			string item = null;
			FileServiceHelper.TenantGeoHostnameInfo tenantGeoHostnameInfo = null;
			try
			{
				if (!FeatureHelper.Instance.IsKilled(PreviousVersionsKillswitch, "1/8/2018", "PreviousVersionsKillswitch"))
				{
					Uri uri = new Uri(decodedUrl);
					if (uri.AbsolutePath.Contains("/_vti_history/"))
					{
						list.Add(SharingLinkFeature.Features.PreviousVersion);
						MonitoringData shareEntitySetGetByIdMonitoringData3 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
						string message3 = "Links to previous versions of files cannot be opened.";
						throw new NotSupportedFileServiceException(shareEntitySetGetByIdMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3);
					}
					Uri uri2 = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(uri);
					item = uri2.Host;
					decodedUrl = uri2.AbsoluteUri;
				}
				else
				{
					decodedUrl = UrlConvertHelper.ConvertToSharingLinkUrlIfNecessary(new Uri(decodedUrl)).AbsoluteUri;
				}
				sPSiteWrapper = (FeatureHelper.Instance.IsKilled(SharesGeoRedirectByHostnameKillswitch, "1/26/2018", "SharesGeoRedirectByHostnameKillswitch") ? new SPSiteWrapper(decodedUrl) : new SPSiteWrapper(decodedUrl));
				sPWebWrapper = (SPWebWrapper)sPSiteWrapper.GetWeb();
				if (sPWebWrapper.Url.Equals(decodedUrl, StringComparison.OrdinalIgnoreCase))
				{
					return new Share(text2, null, sPSiteWrapper, sPWebWrapper, null, null);
				}
			}
			catch (UriFormatException innerException3)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData4 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message4 = "The encoded share URI is malformed.";
				throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData4, exposeMessageToClient: true, isExpected: true, innerException3, message4);
			}
			catch (FileNotFoundException innerException4)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData5 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message5 = "The site in the encoded share URI is invalid.";
				throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData5, exposeMessageToClient: true, isExpected: true, innerException4, message5);
			}
			catch (SiteMovedFileServiceException ex)
			{
				if (!FeatureHelper.Instance.IsKilled(SharesRewriteHostnameKillswitch, "4/17/2018", "SharesRewriteHostnameKillswitch") && tenantGeoHostnameInfo.GeoHostnames.Contains(item))
				{
					UriBuilder uriBuilder = new UriBuilder(ex.RedirectUri);
					UriBuilder uriBuilder2 = new UriBuilder(text2);
					uriBuilder2.Host = ex.NewSiteUri.Host;
					string text3 = "u!" + SPHttpUtility.Base64UrlEncode(uriBuilder2.Uri.AbsoluteUri);
					string text4 = "/_api/v2.0/shares/" + id;
					string text5 = "/_api/v2.0/shares/" + text3;
					string path = uriBuilder.Path;
					int num = path.IndexOf(text4);
					if (num >= 0)
					{
						uriBuilder.Path = path.Substring(0, num) + text5 + path.Substring(num + text4.Length);
					}
					else
					{
						SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "ShareEntitySet: Could not find shareId to replace in redirect URL");
					}
					list.Add(SharingLinkFeature.Features.XGeoRedirection);
					throw new SiteMovedFileServiceException(ex.NewSiteUri, uriBuilder.Uri, ex.Message);
				}
				list.Add(SharingLinkFeature.Features.XGeoRedirection);
				throw;
			}
			SharingLinkData linkData = null;
			SPSecurity.RunWithElevatedSiteAndWeb(sPWebWrapper.WrappedWeb, (CodeToRunWithElevatedSite)delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				try
				{
					linkData = elevatedWeb.GetSharingLinkData(decodedUrl);
				}
				catch (FileNotFoundException ex8)
				{
					ULS.SendTraceTag(22558090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: web.getsharingLinkData(decodedUrl) threw FileNotFoundException: {0}", new object[1] { ex8 });
					MonitoringData shareEntitySetGetByIdMonitoringData14 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
					string message14 = "The sharing link no longer exists, or you do not have permission to access it.";
					throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData14, exposeMessageToClient: true, isExpected: true, ex8, message14);
				}
				catch (FormatException ex9)
				{
					ULS.SendTraceTag(22558091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: web.getsharingLinkData(decodedUrl) threw FormatException: {0}", new object[1] { ex9 });
					MonitoringData shareEntitySetGetByIdMonitoringData15 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
					string message15 = "The encoded sharing link is not a supported format.";
					throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData15, exposeMessageToClient: true, isExpected: true, ex9, message15);
				}
			});
			SharingLinkFeature.AddLinkFeaturesFromLinkData(list, linkData, sPWebWrapper.WrappedWeb);
			if (!SPUtilityInternal.IsUserAuthenticated)
			{
				ULS.SendTraceTag(22857434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: User is not authenticated");
				throw new UnauthenticatedFileServiceException(MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData, exposeMessageToClient: true);
			}
			SPListWrapper sPListWrapper = null;
			SPListItemWrapper sPListItemWrapper = null;
			sPSiteWrapper?.Dispose();
			sPWebWrapper?.Dispose();
			try
			{
				using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope("allsites.fullcontrol"))
				{
					sPSiteWrapper = new SPSiteWrapper(decodedUrl);
					sPWebWrapper = (SPWebWrapper)sPSiteWrapper.GetWeb();
					SPSharedObjectType objectType = linkData.ObjectType;
					switch (objectType - 1)
					{
					case 0:
					{
						ULS.SendTraceTag(22558092u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Share is a File");
						SPFile fileBySharingLink = GetFileBySharingLink(sPWebWrapper.WrappedWeb, decodedUrl, autoredeem);
						sPListWrapper = new SPListWrapper((SPList)(object)fileBySharingLink.DocumentLibrary);
						SPListItem item4 = sPWebWrapper.WrappedWeb.GetItem(fileBySharingLink.ServerRelativePath, true, false, true, new string[0]);
						sPListItemWrapper = new SPListItemWrapper(item4);
						break;
					}
					case 1:
						ULS.SendTraceTag(22558093u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Share is a Folder");
						if ((int)linkData.LinkKind != 1)
						{
							SPFolder folderBySharingLink = GetFolderBySharingLink(sPWebWrapper.WrappedWeb, decodedUrl, autoredeem);
							SPDocumentLibrary documentLibrary = folderBySharingLink.DocumentLibrary;
							SPListItem item2 = sPWebWrapper.WrappedWeb.GetItem(folderBySharingLink.ServerRelativePath, false, false, true, new string[0]);
							if (documentLibrary != null && item2 != null)
							{
								sPListWrapper = new SPListWrapper((SPList)(object)documentLibrary);
								sPListItemWrapper = new SPListItemWrapper(item2);
							}
						}
						else
						{
							SPFolder folder = sPWebWrapper.WrappedWeb.GetFolder(linkData.ObjectUniqueId);
							sPListWrapper = new SPListWrapper((SPList)(object)folder.DocumentLibrary);
							SPListItem item3 = sPWebWrapper.WrappedWeb.GetItem(folder.ServerRelativePath, false, false, true, new string[0]);
							sPListItemWrapper = new SPListItemWrapper(item3);
						}
						break;
					case 2:
						sPListWrapper = (SPListWrapper)sPWebWrapper.GetList(decodedUrl);
						sPListItemWrapper = (SPListItemWrapper)sPWebWrapper.GetListItem(decodedUrl);
						break;
					case 3:
						sPListWrapper = (SPListWrapper)sPWebWrapper.GetList(decodedUrl);
						break;
					default:
					{
						ULS.SendTraceTag(22558098u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Unrecognized value for linkData.ObjectType: {0}", new object[1] { ((object)linkData.ObjectType).ToString() });
						MonitoringData shareEntitySetGetByIdMonitoringData6 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
						string message6 = "The encoded sharing link must be for a file or folder";
						throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData6, exposeMessageToClient: true, isExpected: true, null, message6);
					}
					}
				}
				if (sPListWrapper == null || ((int)linkData.ObjectType != 4 && sPListItemWrapper == null))
				{
					ULS.SendTraceTag(22558099u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: listItem is null - user doesn't have access to the item.");
					MonitoringData shareEntitySetGetByIdMonitoringData7 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
					string message7 = "The sharing link no longer exists, or you do not have permission to access it.";
					throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData7, exposeMessageToClient: true, isExpected: true, null, message7);
				}
			}
			catch (AccessDeniedFileServiceException)
			{
				if (linkData.IsAnonymous && sPWebWrapper.WrappedWeb.CurrentUser.IsShareByEmailGuestUser && autoredeem)
				{
					ULS.SendTraceTag(24699728u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Adding RedeemLegacyExternalGuestUser linkFeature to list");
					list.Add(SharingLinkFeature.Features.RedeemLegacyExternalGuestUser);
				}
				throw;
			}
			catch (FileNotFoundException innerException5)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData8 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message8 = "The sharing link no longer exists, or you do not have permission to access it.";
				throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData8, exposeMessageToClient: true, isExpected: true, innerException5, message8);
			}
			catch (SPException ex3)
			{
				SPException ex4 = ex3;
				if (!FeatureHelper.Instance.IsKilled(SharesHandleMoreExceptionsKillswitch, "2/27/2018", "SharesHandleMoreExceptionsKillswitch"))
				{
					switch (ex4.ErrorCode)
					{
					case -2130575130:
					{
						MonitoringData shareEntitySetGetByIdMonitoringData10 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
						string message10 = "A password is required to access this share.";
						throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData10, exposeMessageToClient: true, isExpected: true, null, message10, decodedUrl);
					}
					case -2130575123:
					case -2130575122:
					case -2130575121:
					case -2130575120:
					case -2130575119:
					{
						MonitoringData shareEntitySetGetByIdMonitoringData11 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
						string message11 = ((Exception)(object)ex4).Message;
						throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData11, exposeMessageToClient: true, isExpected: true, null, message11);
					}
					case -2147023636:
						if (!FeatureHelper.Instance.IsKilled(ConditionalAccessKillswitch, "1/5/2018", "ConditionalAccessKillswitch"))
						{
							list.Add(SharingLinkFeature.Features.ConditionalAccess);
							MonitoringData shareEntitySetGetByIdMonitoringData9 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
							string message9 = "The sharing link no longer exists, or you do not have permission to access it.";
							throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData9, exposeMessageToClient: true, isExpected: true, null, message9);
						}
						break;
					}
				}
				else if (ex4.ErrorCode == -2147023636 && !FeatureHelper.Instance.IsKilled(ConditionalAccessKillswitch, "1/5/2018", "ConditionalAccessKillswitch"))
				{
					list.Add(SharingLinkFeature.Features.ConditionalAccess);
					MonitoringData shareEntitySetGetByIdMonitoringData12 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
					string message12 = "The sharing link no longer exists, or you do not have permission to access it.";
					throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData12, exposeMessageToClient: true, isExpected: true, null, message12);
				}
				throw;
			}
			return new Share(text2, linkData, sPSiteWrapper, sPWebWrapper, sPListWrapper, sPListItemWrapper, list.ToArray());
		}
		catch (Exception ex5)
		{
			sPWebWrapper?.Dispose();
			sPSiteWrapper?.Dispose();
			ErrorInstanceAnnotation errorInstanceAnnotation = null;
			if (list != null && list.Count > 0)
			{
				errorInstanceAnnotation = SharingLinkFeature.CreateLinkFeaturesAnnotation(list);
			}
			FileServiceException ex6 = ex5 as FileServiceException;
			if (ex6 != null && errorInstanceAnnotation != null)
			{
				ex6.AddInstanceAnnotation(errorInstanceAnnotation);
			}
			if (ex6 != null || ex5 is UnauthorizedAccessException)
			{
				throw;
			}
			ULS.SendTraceTag(24166801u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: Unexpected exception in catch-all: {0}", new object[1] { ex5.ToString() });
			MonitoringData shareEntitySetGetByIdMonitoringData13 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message13 = "The sharing token is invalid.";
			BadArgumentFileServiceException ex7 = new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData13, exposeMessageToClient: true, isExpected: true, ex5, message13);
			if (errorInstanceAnnotation != null)
			{
				ex7.AddInstanceAnnotation(errorInstanceAnnotation);
			}
			throw ex7;
		}
	}

	private static SPFile GetFileBySharingLink(SPWeb web, string decodedUrl, bool autoRedeem)
	{
		//IL_0055: Expected O, but got Unknown
		//IL_00a8: Expected O, but got Unknown
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Invalid comparison between Unknown and I4
		SPFile val = null;
		SPFileUrlType fileUrlType;
		try
		{
			fileUrlType = SPFile.GetFileUrlType(decodedUrl);
			val = (((int)fileUrlType != 4) ? web.GetFileByUrl(decodedUrl) : web.GetFileByGuestUrl(decodedUrl, autoRedeem));
		}
		catch (FormatException innerException)
		{
			MonitoringData shareEntitySetGetByIdMonitoringData = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message = "The encoded share URI is invalid.";
			throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, message);
		}
		catch (NotImplementedException ex)
		{
			MonitoringData shareEntitySetGetByIdMonitoringData2 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message2 = ex.Message;
			throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData2, exposeMessageToClient: true, isExpected: true, ex, message2);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (FeatureHelper.Instance.IsKilled(SharesHandleMoreExceptionsKillswitch, "2/27/2018", "SharesHandleMoreExceptionsKillswitch") && ex3.ErrorCode == -2130575130)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData3 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message3 = "A password is required to access this share.";
				throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3, decodedUrl);
			}
			throw;
		}
		bool flag = false;
		try
		{
			flag = val.CanOpenFile(false);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			if (ex5.ErrorCode == -2130247151)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData4 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message4 = "The sharing link no longer exists, or you do not have permission to access it.";
				throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData4, exposeMessageToClient: true, isExpected: true, (Exception)(object)ex5, message4);
			}
			throw;
		}
		if (!flag)
		{
			bool flag2 = false;
			try
			{
				flag2 = web.RequestAccessEnabled && ((int)fileUrlType != 4 || !autoRedeem);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(22558101u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Share.GetShareByEncodedUrlBasedId: FixItUrl suppressed because request is not authenticated");
			}
			MonitoringData shareEntitySetGetByIdMonitoringData5 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message5 = "The sharing link no longer exists, or you do not have permission to access it.";
			throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData5, exposeMessageToClient: true, isExpected: true, null, message5, flag2 ? decodedUrl : null);
		}
		return val;
	}

	private static SPFolder GetFolderBySharingLink(SPWeb web, string decodedUrl, bool autoRedeem)
	{
		//IL_0024: Expected O, but got Unknown
		SPFolder val = null;
		try
		{
			return web.GetFolderByGuestUrl(decodedUrl, autoRedeem);
		}
		catch (FormatException innerException)
		{
			MonitoringData shareEntitySetGetByIdMonitoringData = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
			string message = "The encoded share URI is invalid.";
			throw new BadArgumentFileServiceException(shareEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, message);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (FeatureHelper.Instance.IsKilled(SharesHandleMoreExceptionsKillswitch, "2/27/2018", "SharesHandleMoreExceptionsKillswitch") && ex2.ErrorCode == -2130575130)
			{
				MonitoringData shareEntitySetGetByIdMonitoringData2 = MonitoringDataProvider.ShareEntitySetGetByIdMonitoringData;
				string message2 = "A password is required to access this share.";
				throw new AccessDeniedFileServiceException(shareEntitySetGetByIdMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2, decodedUrl);
			}
			throw;
		}
	}

	private static string RemoveQueryStringsByKey(string url, params string[] keys)
	{
		Uri uri = new Uri(url);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		foreach (string name in keys)
		{
			nameValueCollection.Remove(name);
		}
		string leftPart = uri.GetLeftPart(UriPartial.Path);
		if (nameValueCollection.Count <= 0)
		{
			return leftPart;
		}
		return $"{leftPart}?{nameValueCollection}";
	}

	internal void GetRESTfulQueryResult(RESTfulQuery query)
	{
		throw new InvalidRequestFileServiceException(null, exposeMessageToClient: false, isExpected: true, null, "Enumeration is not supported on shares");
	}
}
