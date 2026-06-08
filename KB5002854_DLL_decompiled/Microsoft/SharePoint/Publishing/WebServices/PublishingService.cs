using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Services;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebServices;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public sealed class PublishingService : WebService
{
	internal static string GetWebServiceUrl(string siteUrl)
	{
		Uri uri = new Uri(siteUrl);
		string uriString = CommonUtilities.ConcatUrls(uri.ToString(), "/_vti_bin/PublishingService.asmx");
		Uri uri2 = new Uri(uriString);
		return uri2.ToString();
	}

	[WebMethod]
	public PublishingObjectStatus GetObjectStatus(string objectUrl)
	{
		try
		{
			ValidateRequest(HttpContext.Current);
			if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, objectUrl))
			{
				ULS.SendTraceTag(1447585u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetObjectStatus: Failed to validate domain compatibility between SPAlternateUrl.ContextUri.AbsoluteUri and objectUrl.");
				throw new InvalidOperationException();
			}
			return PublishingObjectStatus.GetObjectStatus(objectUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public Collection<PublishingObjectStatus> GetObjectStatusCollection(string[] objectUrls)
	{
		throw PublishingSoapException.MakeSoapException(Resources.GetString("PublishingWebServiceUnknownException"));
	}

	[WebMethod]
	public Collection<PublishingObjectStatus> GetObjectStatusCollectionWithExclusions(string[] objectUrls, string thisPageUrl)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		SPSite val = null;
		SPWeb web = null;
		SPFile file = null;
		Collection<PublishingObjectStatus> collection = new Collection<PublishingObjectStatus>();
		try
		{
			ValidateRequest(HttpContext.Current);
			if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, thisPageUrl))
			{
				ULS.SendTraceTag(1634692193u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.GetObjectStatusCollectionWithExclusions: Failed to validate domain compatibility between SPAlternateUrl.ContextUri.AbsoluteUri and thisPageUrl.");
				throw new InvalidOperationException();
			}
			if (!string.IsNullOrEmpty(thisPageUrl))
			{
				BindToFile(thisPageUrl, out val, out web, out file);
			}
			bool flag = true;
			if (val == null)
			{
				try
				{
					val = new SPSite(thisPageUrl);
				}
				catch (UriFormatException ex)
				{
					ULS.SendTraceTag(946352227u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unapproved Resources: This page could not have resources analyzed due to a UriFormatException.  This probably occurred because of certain international characters in the domain name, which cause the System.Uri constructor to fail.  Page URL: {0}.  Exception message: {1}.  Stack trace: {2}", thisPageUrl, ex.Message, ex.StackTrace);
					ULSEvent.eventCmsUnpublishedResourcesIdnUriFormatError_sss.Send(thisPageUrl, ex.Message, ex.StackTrace);
					collection.Add(PublishingObjectStatus.CatastrophicFailure(thisPageUrl, Resources.GetString("UnpublishedResourcesUncheckableDueToIdn")));
					flag = false;
				}
				catch (FileNotFoundException ex2)
				{
					ULS.SendTraceTag(946352229u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unapproved Resources: This page could not have resources analyzed due to a FileNotFoundException.  This could have occurred because the URL of the current site was not recognized in the list of Alternate Access Mappings.  This can happen when a non-ASCII character is capitalized in the AAM list but is lower-case when passed to the SPSite constructor.  Page URL: {0}.  Exception message: {1}.  Stack trace: {2}", thisPageUrl, ex2.Message, ex2.StackTrace);
					ULSEvent.eventCmsUnpublishedResourcesIdnFileNotFoundError_sss.Send(thisPageUrl, ex2.Message, ex2.StackTrace);
					collection.Add(PublishingObjectStatus.CatastrophicFailure(thisPageUrl, Resources.GetString("UnpublishedResourcesUncheckableDueToIdn")));
					flag = false;
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(946352231u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unapproved Resources: This page could not have resources analyzed due to an ArugmentException.  Page URL: {0}.  Exception message: {1}.  Stack trace: {2}", thisPageUrl, ex3.Message, ex3.StackTrace);
					ULSEvent.eventCmsUnpublishedResourcesIdnGenericError_sss.Send(thisPageUrl, ex3.Message, ex3.StackTrace);
					collection.Add(PublishingObjectStatus.CatastrophicFailure(thisPageUrl, Resources.GetString("UnpublishedResourcesUncheckableDueToIdn")));
					flag = false;
				}
				catch (IndexOutOfRangeException ex4)
				{
					ULS.SendTraceTag(946352233u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Unapproved Resources: This page could not have resources analyzed due to an IndexOutOfRangeException.  Page URL: {0}.  Exception message: {1}.  Stack trace: {2}", thisPageUrl, ex4.Message, ex4.StackTrace);
					ULSEvent.eventCmsUnpublishedResourcesIdnGenericError_sss.Send(thisPageUrl, ex4.Message, ex4.StackTrace);
					collection.Add(PublishingObjectStatus.CatastrophicFailure(thisPageUrl, Resources.GetString("UnpublishedResourcesUncheckableDueToIdn")));
					flag = false;
				}
			}
			if (flag)
			{
				foreach (string text in objectUrls)
				{
					try
					{
						PublishingObjectStatus objectStatus = PublishingObjectStatus.GetObjectStatus(text, file, excludeMatches: true);
						collection.Add(objectStatus);
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(926443126u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unapproved Resources: An exception was thrown while analyzing the resource: {0}.  Requested page: {1}. Exception message: {2}.  Stack trace: {3}", text, thisPageUrl, ex5.Message, ex5.StackTrace);
						collection.Add(PublishingObjectStatus.MisunderstoodFileStatus(text));
					}
				}
			}
		}
		catch (Exception ex6)
		{
			throw SoapServerException.HandleException(ex6);
		}
		finally
		{
			file = null;
			if (web != null)
			{
				web.Dispose();
				web = null;
			}
			if (val != null)
			{
				val.Dispose();
				val = null;
			}
		}
		return collection;
	}

	[WebMethod]
	public string CreatePageLayout(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNullOrEmpty(pageLayoutName, "pageLayoutName");
		CommonUtilities.ConfirmNotNullOrEmpty(associatedContentTypeId, "associatedContentTypeId");
		CommonUtilities.ConfirmNotNullOrEmpty(siteUrl, "siteUrl");
		if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, siteUrl))
		{
			ULS.SendTraceTag(1634692198u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.CreatePageLayout: Failed to validate domain compatibility between SPAlternateUrl.ContextUri.AbsoluteUri and siteUrl.");
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(913323379u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.CreatePageLayout({0}, {1},{2}) starts", pageLayoutName, associatedContentTypeId, siteUrl);
		string empty = string.Empty;
		SPSite val = new SPSite(siteUrl);
		try
		{
			SPUtility.EnsureAuthentication(val.RootWeb);
			SPContentTypeId associatedContentTypeId2 = default(SPContentTypeId);
			((SPContentTypeId)(ref associatedContentTypeId2))._002Ector(associatedContentTypeId);
			PublishingSite publishingSite = new PublishingSite(val);
			ULS.SendTraceTag(913323380u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PublishingService.CreatePageLayout() create page layout", pageLayoutName, associatedContentTypeId, siteUrl);
			PageLayout pageLayout = publishingSite.PageLayouts.Add(pageLayoutName, associatedContentTypeId2, null);
			bool flag = false;
			if (!string.IsNullOrEmpty(title))
			{
				pageLayout.Title = title;
				flag = true;
			}
			if (!string.IsNullOrEmpty(description))
			{
				pageLayout.Description = description;
				flag = true;
			}
			if (flag)
			{
				pageLayout.Update();
			}
			empty = val.MakeFullUrl(pageLayout.ServerRelativeUrl);
			ULS.SendTraceTag(913323381u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService.CreatePageLayout() ends");
			return empty;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	[WebMethod]
	public void DisconnectPageLayout(string pageUrl)
	{
		ValidateRequest(HttpContext.Current);
		CommonUtilities.ConfirmNotNullOrEmpty(pageUrl, "pageUrl");
		AlterPageLayoutConnection(pageUrl, disconnect: true);
	}

	[WebMethod]
	public string ReconnectPageLayout(string pageUrl)
	{
		ValidateRequest(HttpContext.Current);
		CommonUtilities.ConfirmNotNullOrEmpty(pageUrl, "pageUrl");
		return AlterPageLayoutConnection(pageUrl, disconnect: false);
	}

	internal static string AlterPageLayoutConnection(string pageUrl, bool disconnect)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		SPSite val = null;
		SPWeb web = null;
		SPFile file = null;
		PageLayout pageLayout = null;
		PublishingPage publishingPage = null;
		byte[] array = null;
		byte[] array2 = null;
		checked
		{
			try
			{
				BindToFile(pageUrl, out val, out web, out file);
				if (file.Item == null)
				{
					ULS.SendTraceTag(930046580u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - The file has a null Item property.");
					throw new InvalidOperationException();
				}
				((SPSecurableObject)file.Item).CheckPermissions((SPBasePermissions)262144);
				if (!PublishingWeb.IsPublishingWeb(web))
				{
					ULS.SendTraceTag(930046581u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService::AlterPageLayoutConnection - The URL refers to a valid web but it is not compatible with a Publishing Web.");
					throw new InvalidOperationException(Resources.GetString(ResourceFileType.Satellite, "ErrorUrlIsNotAPublishingSite"));
				}
				publishingPage = PublishingPage.TryGetPublishingPage(file.Item);
				if (publishingPage == null)
				{
					ULS.SendTraceTag(930046582u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService::AlterPageLayoutConnection - The URL refers to a valid file but it is not compatible with a Publishing Page.");
					throw new InvalidOperationException(Resources.GetString(ResourceFileType.Satellite, "ErrorUrlIsNotAPublishingPage"));
				}
				string result = null;
				SPFieldUrlValue val2 = new SPFieldUrlValue();
				if (disconnect)
				{
					if (publishingPage.IsDisconnected)
					{
						ULS.SendTraceTag(930046583u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService::AlterPageLayoutConnection - The URL refers to a page but it is already an untemplated page. We can't disconnect it because it's already disconnected.");
						throw new InvalidOperationException(Resources.GetString(ResourceFileType.Satellite, "ErrorUrlIsNotAPublishingPage"));
					}
					pageLayout = publishingPage.Layout;
					if (pageLayout == null)
					{
						ULS.SendTraceTag(930046584u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - The PublishingPage object has a null Layout property.");
						throw new InvalidOperationException();
					}
					if (pageLayout.ListItem == null)
					{
						ULS.SendTraceTag(930046585u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - The PageLayout has a null ListItem property.");
						throw new InvalidOperationException();
					}
					if (pageLayout.ListItem.File == null)
					{
						ULS.SendTraceTag(930046586u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - The PageLayout.ListItem has a null File property.");
						throw new InvalidOperationException();
					}
					byte[] array3 = pageLayout.ListItem.File.OpenBinary();
					if (array3 == null)
					{
						ULS.SendTraceTag(930046768u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - A null stream was returned from the PageLayout.");
						throw new InvalidOperationException();
					}
					UTF8Encoding uTF8Encoding = new UTF8Encoding();
					byte[] bytes = uTF8Encoding.GetBytes("<%@ Reference VirtualPath=\"~masterurl/custom.master\" %>\r\n");
					byte[] array4 = new byte[3] { 239, 187, 191 };
					array = new byte[array4.Length + bytes.Length + array3.Length];
					int num = 0;
					array4.CopyTo(array, num);
					num += array4.Length;
					bytes.CopyTo(array, num);
					num += bytes.Length;
					bool flag = false;
					if (array3.Length >= array4.Length)
					{
						flag = true;
						for (int i = 0; i < array4.Length; i++)
						{
							if (array3[i] != array4[i])
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						for (int j = array4.Length; j < array3.Length; j++)
						{
							array[num++] = array3[j];
						}
					}
					else
					{
						array3.CopyTo(array, num);
						num += array3.Length;
					}
					val2.Url = "http://www.microsoft.com/publishing?DisconnectedPublishingPage=true";
					val2.Description = publishingPage.LayoutUrl.Url;
					result = string.Empty;
				}
				else
				{
					if (!publishingPage.IsDisconnected)
					{
						ULS.SendTraceTag(930046769u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingService::AlterPageLayoutConnection - The URL refers to a page but it is already a templated page. We can't reconnect it because it's already connected.");
						throw new InvalidOperationException(Resources.GetString(ResourceFileType.Satellite, "ErrorPageIsConnectedToAPageLayout"));
					}
					PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
					if (publishingWeb == null)
					{
						ULS.SendTraceTag(930046770u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - Constructing a PublishingWeb from the Web returned null.");
						throw new InvalidOperationException();
					}
					array2 = PublishingPage.GeneratePageStreamAsBytes();
					bool flag2 = false;
					if (!string.IsNullOrEmpty(publishingPage.LayoutUrl.Description))
					{
						string description = publishingPage.LayoutUrl.Description;
						SPFile val3 = BindToFile(description, val.RootWeb);
						if (val3 != null && val3.Exists)
						{
							pageLayout = new PageLayout(val3.Item);
							if (pageLayout != null)
							{
								publishingPage.Layout = pageLayout;
								val2 = publishingPage.LayoutUrl;
								flag2 = true;
								result = "1," + val3.Url;
							}
						}
					}
					if (!flag2)
					{
						PageLayout[] availablePageLayouts = publishingWeb.GetAvailablePageLayouts(publishingPage.ContentType.Parent.Id);
						bool flag3 = false;
						if (availablePageLayouts != null)
						{
							PageLayout[] array5 = availablePageLayouts;
							foreach (PageLayout pageLayout2 in array5)
							{
								if (pageLayout2 != null)
								{
									publishingPage.Layout = pageLayout2;
									val2 = publishingPage.LayoutUrl;
									flag3 = true;
									result = "2," + pageLayout2.File.Url;
									break;
								}
							}
							if (!flag3)
							{
								ULS.SendTraceTag(930046771u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - Unable to find a page layout that matches the content type of the page.");
								throw new InvalidOperationException();
							}
						}
					}
				}
				if (array != null || array2 != null)
				{
					file.Properties["PublishingPageLayout"] = ((object)val2).ToString();
					if (array != null)
					{
						file.ParentFolder.Files.Add(file.Url, array, file.Properties, true);
					}
					else if (array2 != null)
					{
						file.ParentFolder.Files.Add(file.Url, array2, file.Properties, true);
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930046772u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingService::AlterPageLayoutConnection - An unhandled exception was thrown: {0}", ex.ToString());
				throw;
			}
			finally
			{
				file = null;
				if (web != null)
				{
					web.Close();
					web = null;
				}
				if (val != null)
				{
					val.Close();
					val = null;
				}
			}
		}
	}

	[WebMethod]
	public ContentSlice[] GetAllContentSlices()
	{
		return FriendlyUrlCrawlerService.GetAllContentSlices();
	}

	[WebMethod]
	public FriendlyUrlBasedWeb[] GetFriendlyUrlBasedWebs(Guid contentPartitionId, ref string pagingToken)
	{
		return FriendlyUrlCrawlerService.GetFriendlyUrlBasedWebs(contentPartitionId, ref pagingToken);
	}

	[WebMethod]
	public FriendlyUrlBasedWeb[] GetChangedFriendlyUrlBasedWebs(Guid contentPartitionId, string changeToken, ref string pagingToken)
	{
		return FriendlyUrlCrawlerService.GetChangedFriendlyUrlBasedWebs(contentPartitionId, changeToken, ref pagingToken);
	}

	[WebMethod]
	public FriendlyUrl[] GetAllFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		return FriendlyUrlCrawlerService.GetAllFriendlyUrls(siteId, webId, ref pagingToken);
	}

	[WebMethod]
	public FriendlyUrl[] GetChangedFriendlyUrls(Guid siteId, Guid webId, ref string pagingToken)
	{
		return FriendlyUrlCrawlerService.GetChangedFriendlyUrls(siteId, webId, ref pagingToken);
	}

	[WebMethod]
	public FriendlyUrl GetFriendlyUrl(string url)
	{
		return FriendlyUrlCrawlerService.GetFriendlyUrl(url);
	}

	private static void ValidateRequest(HttpContext context)
	{
		CommonUtilities.EnsureAuthentication(context);
	}

	private static void BindToFile(string fileUrl, out SPSite site, out SPWeb web, out SPFile file)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNullOrEmpty(fileUrl, "fileUrl");
		site = null;
		web = null;
		file = null;
		try
		{
			if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, fileUrl))
			{
				ULS.SendTraceTag(1634692200u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublishingService.BindToFile: Failed to validate domain compatibility between SPAlternateUrl.ContextUri.AbsoluteUri and fileUrl.");
				throw new InvalidOperationException();
			}
			site = new SPSite(fileUrl);
			web = site.OpenWeb();
			file = BindToFile(fileUrl, web);
		}
		catch (FileNotFoundException)
		{
			site = null;
			web = null;
			file = null;
		}
		catch (UriFormatException)
		{
			site = null;
			web = null;
			file = null;
		}
		catch (ArgumentException)
		{
			site = null;
			web = null;
			file = null;
		}
		catch (IndexOutOfRangeException)
		{
			site = null;
			web = null;
			file = null;
		}
	}

	private static SPFile BindToFile(string fileUrl, SPWeb web)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(fileUrl, "fileUrl");
		CommonUtilities.ConfirmNotNull(web, "web");
		SPFile val = null;
		try
		{
			return web.GetFile(fileUrl);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (UriFormatException)
		{
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (IndexOutOfRangeException)
		{
			return null;
		}
	}
}
