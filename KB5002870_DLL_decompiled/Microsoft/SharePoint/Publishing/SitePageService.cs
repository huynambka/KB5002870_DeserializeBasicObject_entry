using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageService", ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{BD3B709A-892E-419B-9D14-56BBEC1169B9}", IsBeta = true, PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SitePageService
{
	public static readonly string SitePageFeatureIdStr = FeatureIds.SitePages.ToString();

	private static Guid guidUseSPResourcePath = new Guid("{5AF83FF3-ABD1-4D69-937F-6A51C0C8BC83}");

	private SitePageCollection pages;

	private CommunicationSite communicationSite;

	[ClientCallable(IsBeta = true)]
	public SitePageCollection Pages
	{
		get
		{
			if (pages == null)
			{
				pages = new SitePageCollection();
			}
			return pages;
		}
	}

	[ClientCallable(IsBeta = true)]
	public CommunicationSite CommunicationSite
	{
		get
		{
			if (communicationSite == null)
			{
				communicationSite = new CommunicationSite();
			}
			return communicationSite;
		}
	}

	[ClientCallableProperty(IsBeta = true, ExcludeFromDefaultRetrieve = true)]
	internal bool CustomContentApprovalEnabled
	{
		get
		{
			if (!isCustomContentApprovalAPIEnabled)
			{
				return false;
			}
			return Pages.CustomContentApprovalEnabled;
		}
		set
		{
			if (!isCustomContentApprovalAPIEnabled)
			{
				throw new NotSupportedException("API Not yet supported");
			}
			Pages.CustomContentApprovalEnabled = value;
		}
	}

	private bool isCustomContentApprovalAPIEnabled => VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSitePagesCustomContentApproval);

	[ClientCallable(IsBeta = true)]
	public SitePageService()
	{
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Update()
	{
	}

	[ClientCallableMethod(Name = "AddImage", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[PoundPercentUnsafe("Use AddImage(string pageName, SPResourcePath imageFilePath, Stream imageStream) instead", "92E3DB9F-1B72-40E3-B39B-2EBAFE113A7C")]
	public SPFile AddImage([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "pageName", RESTfulParameterSource = RESTfulParameterSource.Path)] string pageName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "imageFileName", RESTfulParameterSource = RESTfulParameterSource.Path)] string imageFileName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Default)] Stream imageStream)
	{
		return AddImage(pageName, SPResourcePath.FromLegacyUrl(imageFileName), imageStream);
	}

	[ClientCallableMethod(Name = "AddImage", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public SPFile AddImage([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "pageName", RESTfulParameterSource = RESTfulParameterSource.Path)] string pageName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "imageFilePath", RESTfulParameterSource = RESTfulParameterSource.Path)] SPResourcePath imageFilePath, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)][ClientCallableParameter(RESTfulParameterSource = RESTfulParameterSource.Default)] Stream imageStream)
	{
		return AddImageCore(pageName, imageFilePath, imageStream, null);
	}

	private SPFile AddImageCore(string pageName, SPResourcePath imageFilePath, Stream imageStream, string subFolderName)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected O, but got Unknown
		if (SPResourcePath.IsNullOrEmpty(imageFilePath))
		{
			throw new ArgumentException(Resources.GetString("SitePageAssetInvalidFileName"), "imageFilePath");
		}
		if (string.IsNullOrWhiteSpace(pageName))
		{
			throw new ArgumentException(Resources.GetString("SitePageInvalidName"), "pageName");
		}
		if (imageStream == null)
		{
			throw new ArgumentException(Resources.GetString("SitePageInvalidImageFile"), "imageStream");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageService.AddImage", TaggingUtilities.ReserveTag(18450073u), TaggingUtilities.ReserveTag(18450074u), TaggingUtilities.ReserveTag(18450075u), (SPLogType)0);
		try
		{
			SPWeb web = SPContext.Current.Web;
			SPList val = web.Lists.EnsureSiteAssetsLibrary();
			SPFolder parentFolder = ProvisioningHelper.AddFolder(val.RootFolder, "SitePages");
			pageName = SitePageUtility.GetNameFromTitle(pageName);
			SPFolder val2 = ProvisioningHelper.AddFolder(parentFolder, pageName);
			if (!string.IsNullOrWhiteSpace(subFolderName))
			{
				val2 = ProvisioningHelper.AddFolder(val2, subFolderName);
			}
			SPFile result;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(guidUseSPResourcePath, "1/31/2017", "SitePageService.AddImageKillSwitch"))
			{
				SPFileCollectionAddParameters val3 = new SPFileCollectionAddParameters();
				val3.Overwrite = true;
				result = val2.Files.Add(imageFilePath, imageStream, val3);
			}
			else
			{
				result = val2.Files.Add(imageFilePath.DecodedUrl, imageStream, true);
			}
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18450076u), ex);
			throw;
		}
	}

	[ClientCallableMethod(Name = "AddImageFromExternalUrl", OperationType = OperationType.Default, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public SPFile AddImageFromExternalUrl([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "pageName", RESTfulParameterSource = RESTfulParameterSource.Path)] string pageName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "imageFileName", RESTfulParameterSource = RESTfulParameterSource.Path)] string imageFileName, [ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableParameter(Name = "externalUrl", RESTfulParameterSource = RESTfulParameterSource.Path)] string externalUrl, [ClientCallableParameter(Name = "subFolderName", RESTfulParameterSource = RESTfulParameterSource.Path)] string subFolderName = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexFilePickerImageSearch))
		{
			throw new SPExperimentalFeatureException();
		}
		if (!IsFilePickerExternalImageSearchEnabled())
		{
			throw new InvalidOperationException();
		}
		checked
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageService.AddImageFromExternalUrl", TaggingUtilities.ReserveTag(24478540u), TaggingUtilities.ReserveTag(24478541u), TaggingUtilities.ReserveTag(24478542u), (SPLogType)0);
			try
			{
				using HttpWebResponse httpWebResponse = GetImageExternalUrlResponse(externalUrl);
				if (httpWebResponse.StatusCode == HttpStatusCode.OK && httpWebResponse.ContentType.StartsWith("image", StringComparison.OrdinalIgnoreCase))
				{
					using (Stream stream = httpWebResponse.GetResponseStream())
					{
						int num = (int)httpWebResponse.ContentLength;
						int num2 = 50;
						if (num > num2 * 1024 * 1024)
						{
							throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("SitePageExternalImageUrlTooLarge"), new object[1] { num2 }));
						}
						MemoryStream memoryStream = new MemoryStream(new byte[num]);
						stream.CopyTo(memoryStream);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						SPFile val = AddImageCore(pageName, SPResourcePath.FromLegacyUrl(imageFileName), memoryStream, subFolderName);
						if (val == null || !val.Exists)
						{
							throw new FileNotFoundException();
						}
						sPReliabilityMonitor.Success();
						return val;
					}
				}
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("SitePageInaccessibleExternalImageUrl"), new object[2] { externalUrl, httpWebResponse.StatusCode }), "externalUrl");
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(25298320u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception while trying to add image from external source");
				WebException ex2 = ex as WebException;
				string value = string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[1] { externalUrl });
				if (ex2 != null && ex2.Status == WebExceptionStatus.Timeout)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24478543u), "Timed out downloading an external image for addition to the site", new Dictionary<string, object> { { "ExternalUrl", value } });
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24478544u), ex, new Dictionary<string, object> { { "ExternalUrl", value } });
				}
				throw;
			}
		}
	}

	private static HttpWebResponse GetImageExternalUrlResponse(string url, int redirectCount = 0)
	{
		UriBuilder uriBuilder = new UriBuilder(url);
		HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(uriBuilder.Uri, SPContext.Current);
		httpWebRequest.ReadWriteTimeout = 10000;
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		if ((httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found) && redirectCount < 3)
		{
			string url2 = httpWebResponse.Headers.Get("Location");
			return GetImageExternalUrlResponse(url2, redirectCount = checked(redirectCount + 1));
		}
		return httpWebResponse;
	}

	[ClientCallableMethod(Name = "CanCreatePromotedPage", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	public bool CanCreatePromotedPage()
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.Create", TaggingUtilities.ReserveTag(19953673u), TaggingUtilities.ReserveTag(19953674u), TaggingUtilities.ReserveTag(19953675u), (SPLogType)0))
		{
			try
			{
				bool result = false;
				if (SitePageUtility.IsNewsProvisionedAndActive())
				{
					SPList val = SPContext.Current.Web.Lists.EnsureClientRenderedSitePagesLibrary();
					result = ((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)2);
				}
				sPReliabilityMonitor.Success();
				return result;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(19953676u, ULSCat.msoulscat_CMS_Publishing, ex, "Exception while checking if a news can be created");
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return false;
	}

	[ClientCallableMethod(Name = "GetTimeZone", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static PrimaryCityTime GetTimeZone(string cityName)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageService.GetTimeZone", TaggingUtilities.ReserveTag(19670554u), TaggingUtilities.ReserveTag(19670555u), TaggingUtilities.ReserveTag(19670556u), (SPLogType)0))
		{
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(string.Format(CultureInfo.InvariantCulture, "https://www.bingapis.com/api/v5/search?appId=45B7EC70D49757D5980004762C8A42BE37BD89C7&q=time%20{0}&responseFilter=TimeZone", new object[1] { HttpUtility.UrlEncode(cityName) }));
				httpWebRequest.Method = "GET";
				using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				ULS.SendTraceTag(19670557u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Received response with http status code {0}. Trace Id: {1}.", httpWebResponse.StatusCode, httpWebResponse.Headers["BingAPIs-TraceId"]);
				if (httpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					InvalidOperationException ex = new InvalidOperationException(httpWebResponse.StatusCode.ToString());
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19670558u), ex);
					throw ex;
				}
				using Stream stream = httpWebResponse.GetResponseStream();
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(TimeZoneResponse));
				if (dataContractJsonSerializer.ReadObject(stream) is TimeZoneResponse { TimeZone: not null } timeZoneResponse && timeZoneResponse.TimeZone.PrimaryCityTime != null)
				{
					sPReliabilityMonitor.Success();
					return timeZoneResponse.TimeZone.PrimaryCityTime;
				}
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19670559u), "Response does not contain primary city info");
			}
			catch (Exception ex2)
			{
				if (!(ex2 is InvalidOperationException))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19670560u), ex2);
				}
				throw;
			}
		}
		return null;
	}

	[ClientCallableMethod(Name = "IsFilePickerExternalImageSearchEnabled", OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static bool IsFilePickerExternalImageSearchEnabled()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexFilePickerImageSearch))
		{
			throw new SPExperimentalFeatureException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageCollection.IsFilePickerExternalImageSearchEnabled", TaggingUtilities.ReserveTag(24524422u), TaggingUtilities.ReserveTag(24524423u), TaggingUtilities.ReserveTag(24524424u), (SPLogType)0);
		try
		{
			bool result = SPContext.Current.SiteSubscription.IsFilePickerExternalImageSearchEnabledOnSiteSubscription();
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(24524425u, ULSCat.msoulscat_CMS_Publishing, ex, "FilePickerExternalImageSearchEnabled retrieval exception");
			sPReliabilityMonitor.UnexpectedFailure(ex);
			return true;
		}
	}
}
