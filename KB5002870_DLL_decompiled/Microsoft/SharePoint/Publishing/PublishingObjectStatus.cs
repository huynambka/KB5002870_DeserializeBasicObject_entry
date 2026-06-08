using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingObjectStatus
{
	private PublishingObjectType objectType;

	private string url;

	private string publishingUrl;

	private string pathName;

	private decimal lastMajorVersion;

	private DateTime lastMajorModifiedTime;

	private decimal lastMinorVersion;

	private DateTime lastMinorModifiedTime;

	private DateTime scheduledStartTime;

	private DateTime scheduledEndTime;

	private SPModerationStatusType moderationStatus;

	private string description;

	public PublishingObjectType ObjectType
	{
		get
		{
			return objectType;
		}
		set
		{
			objectType = value;
		}
	}

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			url = value;
		}
	}

	public string PublishingUrl
	{
		get
		{
			return publishingUrl;
		}
		set
		{
			publishingUrl = value;
		}
	}

	public string PathName
	{
		get
		{
			return pathName;
		}
		set
		{
			pathName = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public decimal LastMajorVersion
	{
		get
		{
			return lastMajorVersion;
		}
		set
		{
			lastMajorVersion = value;
		}
	}

	public DateTime LastMajorModifiedTime
	{
		get
		{
			return lastMajorModifiedTime;
		}
		set
		{
			lastMajorModifiedTime = value;
		}
	}

	public decimal LastMinorVersion
	{
		get
		{
			return lastMinorVersion;
		}
		set
		{
			lastMinorVersion = value;
		}
	}

	public DateTime LastMinorModifiedTime
	{
		get
		{
			return lastMinorModifiedTime;
		}
		set
		{
			lastMinorModifiedTime = value;
		}
	}

	public DateTime ScheduledStartTime
	{
		get
		{
			return scheduledStartTime;
		}
		set
		{
			scheduledStartTime = value;
		}
	}

	public DateTime ScheduledEndTime
	{
		get
		{
			return scheduledEndTime;
		}
		set
		{
			scheduledEndTime = value;
		}
	}

	public SPModerationStatusType ModerationStatus
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return moderationStatus;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			moderationStatus = value;
		}
	}

	internal static PublishingObjectStatus GetObjectStatus(SPFile file, string fullUrl)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Invalid comparison between Unknown and I4
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(file, "file");
		if (!file.Exists)
		{
			return FileNotFoundStatus(fullUrl, file);
		}
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.objectType = PublishingObjectType.File;
		string empty = string.Empty;
		try
		{
			empty = file.UIVersionLabel;
		}
		catch (FileNotFoundException)
		{
			return FileNotFoundStatus(fullUrl, file);
		}
		catch (ArgumentException)
		{
			return UncontrolledFileStatus(fullUrl);
		}
		SPListItem val = null;
		try
		{
			val = file.Item;
		}
		catch (SPException)
		{
			return UncontrolledFileStatus(fullUrl);
		}
		string text = fullUrl;
		string urlForPublishing = GetUrlForPublishing(val, isReusableContent: false);
		if (!string.IsNullOrEmpty(urlForPublishing))
		{
			text = urlForPublishing;
		}
		publishingObjectStatus.Url = fullUrl;
		publishingObjectStatus.PublishingUrl = text;
		if (val != null && PublishingPage.IsPublishingPage(val))
		{
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(val);
			publishingObjectStatus.scheduledStartTime = publishingPage.StartDate;
			publishingObjectStatus.scheduledEndTime = publishingPage.EndDate;
		}
		else
		{
			publishingObjectStatus.scheduledStartTime = DateTime.MinValue;
			publishingObjectStatus.scheduledEndTime = DateTime.MaxValue;
		}
		if (val != null && val.ModerationInformation != null)
		{
			publishingObjectStatus.ModerationStatus = val.ModerationInformation.Status;
		}
		bool flag = true;
		if (val != null && val.ListItems != null)
		{
			SPList list = val.ListItems.List;
			if (list != null)
			{
				flag = list.EnableMinorVersions;
			}
		}
		if (flag)
		{
			if (CommonUtilities.IsMajorVersion(empty))
			{
				publishingObjectStatus.lastMajorVersion = CommonUtilities.GetFullVersionFromUIVersion(empty);
				publishingObjectStatus.lastMinorVersion = 0m;
				publishingObjectStatus.lastMajorModifiedTime = file.TimeLastModified;
				publishingObjectStatus.lastMinorModifiedTime = DateTime.MinValue;
			}
			else
			{
				publishingObjectStatus.lastMajorVersion = 0m;
				publishingObjectStatus.lastMinorVersion = CommonUtilities.GetFullVersionFromUIVersion(empty);
				publishingObjectStatus.lastMajorModifiedTime = DateTime.MinValue;
				publishingObjectStatus.lastMinorModifiedTime = file.TimeLastModified;
			}
		}
		else if ((int)file.Level == 1)
		{
			publishingObjectStatus.lastMajorVersion = CommonUtilities.GetFullVersionFromUIVersion(empty);
			publishingObjectStatus.lastMinorVersion = 0m;
			publishingObjectStatus.lastMajorModifiedTime = file.TimeLastModified;
			publishingObjectStatus.lastMinorModifiedTime = DateTime.MinValue;
		}
		else
		{
			publishingObjectStatus.lastMajorVersion = 0m;
			publishingObjectStatus.lastMinorVersion = new decimal(0.1);
			publishingObjectStatus.lastMajorModifiedTime = DateTime.MinValue;
			publishingObjectStatus.lastMinorModifiedTime = file.TimeLastModified;
		}
		int num = 0;
		SPFileVersion val2 = null;
		int num2 = 0;
		SPFileVersion val3 = null;
		foreach (SPFileVersion item in (SPBaseCollection)file.Versions)
		{
			SPFileVersion val4 = item;
			if (CommonUtilities.IsMajorVersion(val4.VersionLabel))
			{
				if (val4.ID > num)
				{
					num = val4.ID;
					val2 = val4;
				}
			}
			else if (val4.ID > num2)
			{
				num2 = val4.ID;
				val3 = val4;
			}
		}
		if (val2 != null)
		{
			decimal majorVersionFromUIVersion = CommonUtilities.GetMajorVersionFromUIVersion(val2.VersionLabel);
			if (majorVersionFromUIVersion > publishingObjectStatus.lastMajorVersion)
			{
				publishingObjectStatus.lastMajorVersion = majorVersionFromUIVersion;
				publishingObjectStatus.lastMajorModifiedTime = val2.Created;
			}
		}
		if (flag && val3 != null)
		{
			decimal fullVersionFromUIVersion = CommonUtilities.GetFullVersionFromUIVersion(val3.VersionLabel);
			if (fullVersionFromUIVersion > publishingObjectStatus.LastMinorVersion)
			{
				publishingObjectStatus.lastMinorVersion = fullVersionFromUIVersion;
				publishingObjectStatus.lastMinorModifiedTime = val3.Created;
			}
		}
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus GetObjectStatus(SPListItem listItem, string fullUrl)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(listItem, "listItem");
		CommonUtilities.ConfirmNotNull(listItem[FieldId.LastModifiedDate], "listItem[FieldId.LastModifiedDate]");
		if (listItem.File != null)
		{
			return GetObjectStatus(listItem.File, fullUrl);
		}
		bool isReusableContent = listItem.ContentType != null && listItem.ContentType.Parent != null && (listItem.ContentType.Parent.Id == ContentTypeId.ReusableText || listItem.ContentType.Parent.Id == ContentTypeId.ReusableHtml);
		string text = fullUrl;
		string urlForPublishing = GetUrlForPublishing(listItem, isReusableContent);
		if (!string.IsNullOrEmpty(urlForPublishing))
		{
			text = urlForPublishing;
		}
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.Url = text;
		publishingObjectStatus.objectType = PublishingObjectType.ListItem;
		publishingObjectStatus.lastMajorVersion = 0m;
		publishingObjectStatus.lastMajorModifiedTime = DateTime.Parse(listItem[FieldId.LastModifiedDate].ToString(), CultureInfo.CurrentCulture);
		publishingObjectStatus.lastMinorVersion = 0m;
		publishingObjectStatus.lastMinorModifiedTime = DateTime.MinValue;
		int num = 0;
		SPListItemVersion val = null;
		int num2 = 0;
		SPListItemVersion val2 = null;
		foreach (SPListItemVersion item in (SPBaseCollection)listItem.Versions)
		{
			SPListItemVersion val3 = item;
			if (val3.VersionId > num)
			{
				num = val3.VersionId;
				val = val3;
			}
			if (val3.VersionId > num2 && (int)val3.Level == 1)
			{
				num2 = val3.VersionId;
				val2 = val3;
			}
		}
		if (val != null)
		{
			decimal num3 = ((val2 != null) ? CommonUtilities.GetMajorVersionFromUIVersion(val2.VersionLabel) : 0m);
			decimal majorVersionFromUIVersion = CommonUtilities.GetMajorVersionFromUIVersion(val.VersionLabel);
			if (num3 > publishingObjectStatus.lastMajorVersion)
			{
				publishingObjectStatus.lastMajorVersion = num3;
				publishingObjectStatus.LastMajorModifiedTime = val2.Created;
			}
			if (majorVersionFromUIVersion > num3)
			{
				publishingObjectStatus.lastMinorVersion = decimal.Parse(num3.ToString(CultureInfo.InvariantCulture) + "." + (majorVersionFromUIVersion - num3).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
				publishingObjectStatus.lastMinorModifiedTime = val.Created;
			}
		}
		if (PublishingPage.IsPublishingPage(listItem))
		{
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(listItem);
			publishingObjectStatus.scheduledStartTime = publishingPage.StartDate;
			publishingObjectStatus.scheduledEndTime = publishingPage.EndDate;
		}
		else
		{
			publishingObjectStatus.scheduledStartTime = DateTime.MinValue;
			publishingObjectStatus.scheduledEndTime = DateTime.MaxValue;
		}
		if (listItem != null && listItem.ModerationInformation != null)
		{
			publishingObjectStatus.ModerationStatus = listItem.ModerationInformation.Status;
		}
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus GetObjectStatus(string url)
	{
		return GetObjectStatus(url, null, excludeMatches: true);
	}

	internal static PublishingObjectStatus GetObjectStatus(string url, SPFile thisPageFile, bool excludeMatches)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		SPSecurity.CatchAccessDeniedException = false;
		if (ConsoleUtilities.IsJavascriptUrl(url) || ConsoleUtilities.IsMailtoUrl(url) || ConsoleUtilities.IsNewsUrl(url))
		{
			return UncontrolledFileStatus(url);
		}
		SPSite val = null;
		SPWeb val2 = null;
		try
		{
			try
			{
				val = new SPSite(url);
			}
			catch (FileNotFoundException)
			{
				return FileNotFoundStatus(url, null);
			}
			catch (UriFormatException)
			{
				try
				{
					object obj = SPContext.Current.Site.RootWeb.GetObject(url);
					SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
					if (val3 != null)
					{
						return GetObjectStatus(val3, url);
					}
					return UncontrolledFileStatus(url);
				}
				catch (UriFormatException)
				{
					return UncontrolledFileStatus(url);
				}
				catch (FileNotFoundException)
				{
					string text = SPContext.Current.Site.MakeFullUrl(url);
					try
					{
						val = new SPSite(text);
					}
					catch (FileNotFoundException)
					{
						return UncontrolledFileStatus(url);
					}
					catch (UriFormatException)
					{
						throw;
					}
				}
				catch (SPException)
				{
					ULS.SendTraceTag(913799533u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Trying to create SPSite from URL, but got COMException: {0}", url);
					return UncontrolledFileStatus(url);
				}
			}
			try
			{
				val2 = val.OpenWeb();
			}
			catch (FileNotFoundException)
			{
				return UncontrolledFileStatus(url);
			}
			string hostName = SPContext.GetContext(HttpContext.Current).Site.HostName;
			SPFile file;
			try
			{
				file = val2.GetFile(url);
			}
			catch (FileNotFoundException)
			{
				return UncontrolledFileStatus(url);
			}
			catch (ArgumentException)
			{
				try
				{
					string welcomePage = val2.RootFolder.WelcomePage;
					if (!(val.HostName == hostName))
					{
						return UncontrolledFileStatus(url);
					}
					file = val2.GetFile(welcomePage);
				}
				catch (ArgumentException)
				{
					return UncontrolledFileStatus(url);
				}
			}
			catch (IndexOutOfRangeException)
			{
				try
				{
					string welcomePage2 = val2.RootFolder.WelcomePage;
					if (!(val.HostName == hostName))
					{
						return UncontrolledFileStatus(url);
					}
					file = val2.GetFile(welcomePage2);
				}
				catch (IndexOutOfRangeException)
				{
					return UncontrolledFileStatus(url);
				}
				catch (ArgumentException)
				{
					return UncontrolledFileStatus(url);
				}
			}
			if (!file.Exists)
			{
				SPFolder folder = val2.GetFolder(url);
				if (!folder.Exists)
				{
					return FileNotFoundStatus(url, file);
				}
				return UncontrolledFileStatus(url);
			}
			if (file != null)
			{
				string text2 = file.ServerRelativeUrl;
				try
				{
					Uri uri = new Uri(url);
					text2 = uri.AbsolutePath;
				}
				catch (UriFormatException)
				{
				}
				catch (ArgumentNullException)
				{
				}
				if (excludeMatches && thisPageFile != null && string.CompareOrdinal(text2.ToUpperInvariant(), new Uri(thisPageFile.ParentFolder.ParentWeb.Site.MakeFullUrl(thisPageFile.ServerRelativeUrl)).AbsolutePath.ToUpperInvariant()) == 0)
				{
					return UncontrolledFileStatus(url);
				}
				return GetObjectStatus(file, url);
			}
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return UnauthorizedFileStatus(url);
		}
		finally
		{
			if (val2 != null)
			{
				val2.Dispose();
			}
			if (val != null)
			{
				val.Dispose();
			}
		}
	}

	internal static Collection<PublishingObjectStatus> GetDeploymentObjectStatusCollection(string sourceObjectUrl)
	{
		CommonUtilities.ConfirmNotNull(sourceObjectUrl, "sourceObjectUrl");
		Collection<PublishingObjectStatus> collection = new Collection<PublishingObjectStatus>();
		ContentDeploymentPathCollection allPaths = ContentDeploymentPath.GetAllPaths();
		foreach (ContentDeploymentPath item in allPaths)
		{
			string sourceSiteUrl = item.SourceSiteUrl;
			if (sourceObjectUrl.StartsWith(sourceSiteUrl, StringComparison.OrdinalIgnoreCase))
			{
				string objectUrl = CommonUtilities.ConcatUrls(item.DestinationSiteUrl, sourceObjectUrl.Remove(0, sourceSiteUrl.Length));
				using PublishingServiceClient publishingServiceClient = new PublishingServiceClient(item.DestinationSiteUrl);
				publishingServiceClient.Credentials = item.GetCredentialCache(item.DestinationSiteUrl);
				publishingServiceClient.PreAuthenticate = true;
				PublishingObjectStatus objectStatus = publishingServiceClient.GetObjectStatus(objectUrl);
				objectStatus.pathName = item.Name;
				collection.Add(objectStatus);
			}
		}
		return collection;
	}

	internal static PublishingObjectStatus UncontrolledFileStatus(string url)
	{
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.ObjectType = PublishingObjectType.Undefined;
		publishingObjectStatus.url = url;
		publishingObjectStatus.lastMajorVersion = 1m;
		publishingObjectStatus.lastMinorVersion = 0m;
		publishingObjectStatus.lastMajorModifiedTime = DateTime.MinValue;
		publishingObjectStatus.lastMinorModifiedTime = DateTime.MinValue;
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus MisunderstoodFileStatus(string url)
	{
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.ObjectType = PublishingObjectType.Undefined;
		publishingObjectStatus.url = url;
		publishingObjectStatus.lastMajorVersion = 0m;
		publishingObjectStatus.LastMinorVersion = new decimal(0.1);
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus CatastrophicFailure(string url, string message)
	{
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.ObjectType = PublishingObjectType.UnrecoverableFailure;
		publishingObjectStatus.Url = url;
		publishingObjectStatus.Description = message;
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus UnauthorizedFileStatus(string url)
	{
		PublishingObjectStatus publishingObjectStatus = new PublishingObjectStatus();
		publishingObjectStatus.ObjectType = PublishingObjectType.AccessDenied;
		publishingObjectStatus.url = url;
		publishingObjectStatus.lastMajorVersion = 0m;
		publishingObjectStatus.LastMinorVersion = new decimal(0.1);
		return publishingObjectStatus;
	}

	internal static PublishingObjectStatus FileNotFoundStatus(string url, SPFile file)
	{
		PublishingObjectStatus publishingObjectStatus = null;
		if (file != null)
		{
			if (CommonUtilities.IsLayoutsUrl(file.Url) || ConsoleUtilities.IsWebResourceUrl(file.Url))
			{
				publishingObjectStatus = UncontrolledFileStatus(url);
			}
		}
		else if (url != null)
		{
			try
			{
				Uri uri = new Uri(url);
				if (CommonUtilities.IsLayoutsUrl(uri.PathAndQuery) || ConsoleUtilities.IsWebResourceUrl(uri.PathAndQuery))
				{
					publishingObjectStatus = UncontrolledFileStatus(url);
				}
			}
			catch (UriFormatException)
			{
			}
		}
		if (publishingObjectStatus == null)
		{
			publishingObjectStatus = new PublishingObjectStatus();
			publishingObjectStatus.ObjectType = PublishingObjectType.FileNotFound;
			publishingObjectStatus.url = url;
			publishingObjectStatus.lastMajorVersion = 0m;
			publishingObjectStatus.LastMinorVersion = new decimal(0.1);
		}
		return publishingObjectStatus;
	}

	internal static string GetUrlForPublishing(SPListItem listItem, bool isReusableContent)
	{
		string empty = string.Empty;
		if (listItem == null || PublishingPage.IsPublishingPage(listItem))
		{
			return empty;
		}
		return GetUrlForListItemEditPage(listItem, isReusableContent, editMode: false);
	}

	internal static string GetUrlForListItemEditPage(SPListItem listItem, bool isReusableContent, bool editMode)
	{
		string empty = string.Empty;
		empty = "/" + listItem.ParentList.ParentWeb.ServerRelativeUrl.TrimEnd('/').TrimStart('/');
		empty = empty.TrimEnd('/') + "/";
		empty += listItem.ParentList.RootFolder.Url.TrimEnd('/').TrimStart('/');
		if (!isReusableContent)
		{
			empty = empty.TrimEnd('/') + "/Forms";
		}
		if (editMode)
		{
			return empty.TrimEnd('/') + "/EditForm.aspx?ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)listItem).ID);
		}
		return empty.TrimEnd('/') + "/DispForm.aspx?ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)listItem).ID);
	}
}
