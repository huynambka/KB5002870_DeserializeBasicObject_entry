using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Compilation;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "E361280D-01DC-431a-9823-4AFACD06418B", FactoryType = typeof(PublishingClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingPage : ScheduledItem
{
	public const string DisconnectedPublishingPageUrl = "http://www.microsoft.com/publishing?DisconnectedPublishingPage=true";

	internal const string VariationNotificationCheckedoutPagedIdsKey = "VariationNotificationCheckedoutPagedIds";

	internal const string VariationIDToVersionDelim = ":";

	internal const string IDDelim = ",";

	internal const int DisabledInterval = 0;

	internal const string PropertyNameRcaSourceDocId = "RcaSourceDocId";

	internal const string PropertyNameRcaPageId = "RcaPageId";

	internal const string PropertyNameRcaContentField = "RcaContentField";

	internal const string PropertyNameRcaStylesField = "RcaStylesField";

	internal const string PropertyNameRcaTransformerId = "RcaTransformerId";

	internal const string PropertyNameRcaPageState = "RcaPageState";

	internal const string ReviewRequestIntervalKey = "ReviewRequestInterval";

	internal const string ReviewRequestIntervalUnitKey = "ReviewRequestIntervalUnit";

	internal const string ScheduleEndNotificationIntervalKey = "ScheduleEndNotificationInterval";

	internal const string ScheduleEndNotificationIntervalUnitKey = "ScheduleEndNotificationIntervalUnit";

	internal const string RequiresRoutingKey = "RequiresRouting";

	internal const string PropertyNamePageLayoutName = "PublishingPageLayoutName";

	internal const string PropertyNameCurrentSpawnSourcePageVersion = "CurrentSpawnSourcePageVersion";

	internal const string PropertyNamePreviousSpawnSourcePageVersion = "PreviousSpawnSourcePageVersion";

	internal const string PropertyNameReconciledSourcePageVersion = "ReconciledVersion";

	private const string PropertyNamePropagatedNavigationTerms = "PropagatedNavigationTerms";

	private const char PropagatedNavigationTermsTermSetSeperator = ';';

	private const char PropagatedNavigationTermsSeperator = ',';

	internal static readonly int MaximumPageNameLength;

	internal static readonly int MaximumPageNameTokenLength;

	private StringCollection variationPageUrls;

	private static readonly UTF8Encoding PageEncoder;

	private static byte[] pageAsBytes;

	internal string CanonicalId => PublishingClientObjectFactory.GetCanonicalId(this);

	public SPContentType ContentType
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			SPContentTypeId val = (SPContentTypeId)base.ListItem[FieldId.ContentTypeId];
			return base.ListItem.ParentList.ContentTypes[val];
		}
	}

	public SPUser CreatedBy => CommonUtilities.GetUserFieldValue(base.ListItem, FieldId.CreatedBy);

	public DateTime CreatedDate
	{
		get
		{
			DateTime date = (DateTime)base.ListItem[FieldId.CreatedDate];
			return ScheduledItem.ConvertDateToUtc(date, base.ListItem.Web, base.IsUtcListItem);
		}
	}

	public string Description
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.Description);
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			CommonUtilities.SetTextFieldValue(base.ListItem, FieldId.Description, value);
		}
	}

	public SPUser LastModifiedBy => CommonUtilities.GetUserFieldValue(base.ListItem, FieldId.LastModifiedBy);

	public string Audience
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.AudienceTargeting);
		}
		set
		{
			CommonUtilities.SetTextFieldValue(base.ListItem, FieldId.AudienceTargeting, value);
		}
	}

	public DateTime LastModifiedDate
	{
		get
		{
			DateTime date = (DateTime)base.ListItem[FieldId.LastModifiedDate];
			return ScheduledItem.ConvertDateToUtc(date, base.ListItem.Web, base.IsUtcListItem);
		}
	}

	public PageLayout Layout
	{
		get
		{
			PageLayout result = null;
			SPFieldUrlValue layoutUrl = LayoutUrl;
			if (layoutUrl != null && !string.IsNullOrEmpty(layoutUrl.Url) && !IsDisconnectedPublishingPageUrl(layoutUrl.Url))
			{
				try
				{
					SPFile fileFromUrl = CommonUtilities.GetFileFromUrl(layoutUrl.Url, base.PublishingWeb.Web.Site.RootWeb);
					if (fileFromUrl.Exists)
					{
						result = new PageLayout(fileFromUrl.Item);
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(947549305u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.get_Layout: file {0} not found in the root web.  Exception: {1}", layoutUrl.Url, ex.ToString());
					result = null;
				}
			}
			return result;
		}
		set
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			CommonUtilities.ConfirmNotNull(value, "value");
			CommonUtilities.ConfirmNotNull(value.File, "value.File");
			SPFieldUrlValue layoutUrl = LayoutUrl;
			SPFieldUrlValue val = new SPFieldUrlValue(value.ServerRelativeUrl);
			if (layoutUrl == null || string.Compare(layoutUrl.Url, val.Url, StringComparison.OrdinalIgnoreCase) != 0)
			{
				val.Description = value.Title;
				LayoutUrl = val;
				PageLayoutName = value.Name;
			}
		}
	}

	internal string PageLayoutName
	{
		get
		{
			string text = CommonUtilities.GetStringProperty(base.ListItem.Properties, "PublishingPageLayoutName", string.Empty);
			if (string.IsNullOrEmpty(text) && Layout != null)
			{
				text = (PageLayoutName = Layout.Name);
			}
			return text;
		}
		set
		{
			CommonUtilities.SetStringProperty(base.ListItem.Properties, "PublishingPageLayoutName", value);
		}
	}

	internal string PageLayoutFileUrl
	{
		get
		{
			string text = LayoutUrl.Url;
			if (!string.IsNullOrEmpty(text))
			{
				text = CommonUtilities.GetSiteRelativeUrlFromFullUrl(text);
			}
			return text;
		}
	}

	internal string PreviousSpawnSourcePageVersion
	{
		get
		{
			return CommonUtilities.GetStringProperty(base.ListItem.Properties, "PreviousSpawnSourcePageVersion", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(base.ListItem.Properties, "PreviousSpawnSourcePageVersion", value);
		}
	}

	internal string CurrentSourcePageVersion
	{
		get
		{
			return CommonUtilities.GetStringProperty(base.ListItem.Properties, "CurrentSpawnSourcePageVersion", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(base.ListItem.Properties, "CurrentSpawnSourcePageVersion", value);
		}
	}

	internal string ReconciledSourcePageVersion
	{
		get
		{
			return CommonUtilities.GetStringProperty(base.ListItem.Properties, "ReconciledVersion", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(base.ListItem.Properties, "ReconciledVersion", value);
		}
	}

	internal string PropagatedNavigationTerms
	{
		get
		{
			return CommonUtilities.GetStringProperty(base.ListItem.Properties, "PropagatedNavigationTerms", string.Empty);
		}
		set
		{
			CommonUtilities.SetStringProperty(base.ListItem.Properties, "PropagatedNavigationTerms", value);
		}
	}

	internal string PageUIVersion => Convert.ToString((int)base.ListItem[SPBuiltInFieldId._UIVersion], CultureInfo.InvariantCulture);

	public bool IsDisconnected
	{
		get
		{
			SPFieldUrlValue layoutUrl = LayoutUrl;
			if (layoutUrl != null)
			{
				return IsDisconnectedPublishingPageUrl(layoutUrl.Url);
			}
			return false;
		}
	}

	internal SPFieldUrlValue LayoutUrl
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			string textFieldValue = CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.PageLayout);
			if (!string.IsNullOrEmpty(textFieldValue))
			{
				return new SPFieldUrlValue(textFieldValue);
			}
			return null;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "");
			base.ListItem[FieldId.PageLayout] = value;
		}
	}

	internal bool IsTemplatedPage
	{
		get
		{
			string empty = string.Empty;
			empty = Uri.LocalPath;
			try
			{
				object obj = BuildManager.CreateInstanceFromVirtualPath(empty, typeof(Page));
				TemplateRedirectionPage templateRedirectionPage = obj as TemplateRedirectionPage;
				return templateRedirectionPage != null;
			}
			catch (InvalidPageLayoutException ex)
			{
				ULS.SendTraceTag(946305388u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.IsTemplatePage: a InvalidPageLayoutException exception is thrown when calling BuildManager.CreateInstanceFromVirtualPath({0}, typeof(System.Web.UI.Page), exception=", empty, ((object)ex).ToString());
				return true;
			}
		}
	}

	internal bool ReviewRequestsEnabled => GetReviewRequestsEnabled(base.ListItem.Properties, base.EndDate);

	internal bool ScheduleEndNotificationsEnabled => GetScheduleEndNotificationsEnabled(base.ListItem.Properties, base.EndDate);

	public string LocalContactEmail
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.LocalContactEmail);
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			SetLocalContactTextField(value, FieldId.LocalContactEmail);
		}
	}

	public string LocalContactImage
	{
		get
		{
			return CommonUtilities.GetUrlFieldValue(base.ListItem, FieldId.LocalContactImage);
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			string text = "";
			if (!string.IsNullOrEmpty(value))
			{
				text = CommonUtilities.ConvertToAbsoluteUrl(value, base.PublishingWeb.Web.Site);
			}
			base.ListItem[FieldId.LocalContactImage] = text;
			if (!string.IsNullOrEmpty(value))
			{
				ClearLookupContact();
			}
		}
	}

	public string LocalContactName
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.LocalContactName);
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			SetLocalContactTextField(value, FieldId.LocalContactName);
		}
	}

	public string Name => base.ListItem.Name;

	public SPUser Contact
	{
		get
		{
			SPUser result = null;
			try
			{
				result = CommonUtilities.GetUserFieldValue(base.ListItem, FieldId.Contact);
			}
			catch (SPException)
			{
			}
			return result;
		}
		set
		{
			base.ListItem[FieldId.Contact] = value;
			if (value != null)
			{
				ClearLocalContact();
			}
		}
	}

	public bool IncludeInGlobalNavigation
	{
		get
		{
			if (base.PublishingWeb.Navigation.GlobalNavigationExcludes.ContainsKey(base.ListItem.UniqueId))
			{
				return !base.PublishingWeb.Navigation.GlobalNavigationExcludes[base.ListItem.UniqueId];
			}
			return true;
		}
		set
		{
			PublishingWeb publishingWeb = base.PublishingWeb;
			if (value)
			{
				publishingWeb.Navigation.IncludeInNavigation(useGlobal: true, base.ListItem.UniqueId);
			}
			else
			{
				publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: true, base.ListItem.UniqueId);
			}
			publishingWeb.Update();
		}
	}

	public bool IncludeInCurrentNavigation
	{
		get
		{
			if (base.PublishingWeb.Navigation.CurrentNavigationExcludes.ContainsKey(base.ListItem.UniqueId))
			{
				return !base.PublishingWeb.Navigation.CurrentNavigationExcludes[base.ListItem.UniqueId];
			}
			return true;
		}
		set
		{
			PublishingWeb publishingWeb = base.PublishingWeb;
			if (value)
			{
				publishingWeb.Navigation.IncludeInNavigation(useGlobal: false, base.ListItem.UniqueId);
			}
			else
			{
				publishingWeb.Navigation.ExcludeFromNavigation(useGlobal: false, base.ListItem.UniqueId);
			}
			publishingWeb.Update();
		}
	}

	public TimeSpan ReviewRequestTimeSpan => GetReviewRequestTimeSpan(base.ListItem.Properties);

	public int ReviewRequestInterval
	{
		get
		{
			return GetReviewRequestInterval(base.ListItem.Properties);
		}
		set
		{
			if (value < 0 || value > 99)
			{
				throw new ArgumentException(Resources.GetString("ErrorReviewRequestIntervalArgument"));
			}
			base.ListItem.Properties["ReviewRequestInterval"] = value;
		}
	}

	public IntervalUnit ReviewRequestIntervalUnit
	{
		get
		{
			return GetReviewRequestIntervalUnit(base.ListItem.Properties);
		}
		set
		{
			base.ListItem.Properties["ReviewRequestIntervalUnit"] = (int)value;
		}
	}

	public TimeSpan ScheduleEndNotificationTimeSpan
	{
		get
		{
			if (base.ListItem.Properties["ScheduleEndNotificationInterval"] != null && base.ListItem.Properties["ScheduleEndNotificationIntervalUnit"] != null)
			{
				int num = (int)base.ListItem.Properties["ScheduleEndNotificationInterval"];
				IntervalUnit intervalUnit = (IntervalUnit)base.ListItem.Properties["ScheduleEndNotificationIntervalUnit"];
				if (num < 1 || intervalUnit == IntervalUnit.Unspecified)
				{
					return TimeSpan.MaxValue;
				}
				return GetTimeSpanFromIntervalUnit(num, intervalUnit);
			}
			return TimeSpan.MaxValue;
		}
	}

	public int ScheduleEndNotificationInterval
	{
		get
		{
			return GetScheduleEndNotificationInterval(base.ListItem.Properties);
		}
		set
		{
			if (value < 0 || value > 99)
			{
				throw new ArgumentException(Resources.GetString("ErrorScheduleEndIntervalArgument"));
			}
			base.ListItem.Properties["ScheduleEndNotificationInterval"] = value;
		}
	}

	public IntervalUnit ScheduleEndNotificationIntervalUnit
	{
		get
		{
			return GetScheduleEndNotificationIntervalUnit(base.ListItem.Properties);
		}
		set
		{
			base.ListItem.Properties["ScheduleEndNotificationIntervalUnit"] = (int)value;
		}
	}

	public string Title
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.Title);
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			CommonUtilities.SetTextFieldValue(base.ListItem, FieldId.Title, value);
		}
	}

	public Uri Uri => new Uri(CommonUtilities.ConvertToAbsoluteUrl(base.ListItem.File.ServerRelativeUrl, base.PublishingWeb.Web.Site));

	public string Url => base.ListItem.Url;

	public StringCollection VariationPageUrls
	{
		get
		{
			if (variationPageUrls == null)
			{
				string pageUrl = CommonUtilities.ConcatUrls(base.ListItem.Web.Url, Url);
				SPWeb rootWeb = VariationContext.RootWeb;
				if (rootWeb == null)
				{
					variationPageUrls = GetGroupedPageUrls(base.ListItem.Web.Site.Url, pageUrl, VariationGroupId);
				}
				else
				{
					variationPageUrls = GetGroupedPageUrlsFromVariationContext(pageUrl, VariationGroupId);
				}
			}
			return variationPageUrls;
		}
	}

	internal StringCollection DeletedVariationPageUrls => GetDeletedPageUrls(VariationGroupId);

	public VariationLabel Label
	{
		get
		{
			if (!string.IsNullOrEmpty(VariationGroupId))
			{
				return base.PublishingWeb.EvaluateLabelBasedOnLocation();
			}
			return null;
		}
	}

	internal VariationLabel LocationLabel => base.PublishingWeb.LocationLabel;

	internal bool IsInVariationSourceHierarchy => base.PublishingWeb.IsMarkedAsInVariationSourceHierarchy;

	internal string VariationGroupId
	{
		get
		{
			return CommonUtilities.GetTextFieldValue(base.ListItem, FieldId.VariationGroupId);
		}
		set
		{
			base.ListItem[FieldId.VariationGroupId] = value;
		}
	}

	internal bool IsOnHold => CommonUtilities.IsOnHold(base.ListItem);

	internal bool IsRecord => CommonUtilities.IsRecord(base.ListItem);

	internal bool IsDefaultPage => string.Compare(Url, base.PublishingWeb.DefaultPageUrl, StringComparison.OrdinalIgnoreCase) == 0;

	internal bool IsFriendlyUrlPage
	{
		get
		{
			return CommonUtilities.GetBooleanValueFromField(base.ListItem, FieldId.IsFurlPage);
		}
		set
		{
			CommonUtilities.SetBoolFieldValue(base.ListItem, FieldId.IsFurlPage, value);
		}
	}

	public bool RequiresRouting
	{
		get
		{
			return CommonUtilities.GetBooleanProperty(base.ListItem.Properties, "RequiresRouting", defaultValue: true);
		}
		set
		{
			CommonUtilities.SetBooleanProperty(base.ListItem.Properties, "RequiresRouting", value);
		}
	}

	public SPFieldCollection Fields => ((SPItem)base.ListItem).Fields;

	internal PublishingPage(SPListItem listItem, bool usedUtcQuery)
		: base(listItem, usedUtcQuery)
	{
	}

	internal PublishingPage(SPListItem listItem)
		: base(listItem, usedUtcQuery: false)
	{
	}

	public void CheckIn(string comment)
	{
		ULS.SendTraceTag(3539657u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FeatureUsageEvent: PublishingPage.Checkin, Checking in the publishing page");
		base.ListItem.File.CheckIn(comment);
	}

	public void CheckOut()
	{
		ULS.SendTraceTag(3539658u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FeatureUsageEvent: PublishingPage.Checkout, Checking out the publishing page");
		Guid uniqueId = base.ListItem.UniqueId;
		base.ListItem.File.CheckOut();
		ResetWrappedListItem(base.ListItem.ParentList.GetItemByUniqueId(uniqueId), usedUtcQuery: false);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string AddFriendlyUrl(string friendlyUrlSegment, NavigationTermSetItem editableParent, bool doAddToNavigation)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(friendlyUrlSegment, "friendlyUrlSegment");
		CommonUtilities.ConfirmNotNull(editableParent, "editableParent");
		string result = FriendlyUrlUtilities.CreateTermAndFriendlyUrl(friendlyUrlSegment, editableParent, this, doCreateFriendlyUrl: true, doAddToNavigation, doAddAsSibling: false);
		IsFriendlyUrlPage = true;
		return result;
	}

	internal static void CopyAllWebParts(string destinationPageUrlServerRelative, SPWeb destinationPageWeb, string sourcePageUrlServerRelative, SPWeb sourcePageWeb, bool shouldOverwriteDestinationWebParts)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(destinationPageUrlServerRelative, "destinationPageUrl");
		CommonUtilities.ConfirmNotNull(destinationPageWeb, "destinationPageWeb");
		CommonUtilities.ConfirmNotNull(sourcePageUrlServerRelative, "sourcePageUrl");
		CommonUtilities.ConfirmNotNull(sourcePageWeb, "sourcePageWeb");
		SPWeb val = null;
		SPWeb val2 = null;
		try
		{
			SPLimitedWebPartManager limitedWebPartManager = destinationPageWeb.GetLimitedWebPartManager(destinationPageUrlServerRelative, PersonalizationScope.Shared);
			SPLimitedWebPartManager limitedWebPartManager2 = sourcePageWeb.GetLimitedWebPartManager(sourcePageUrlServerRelative, PersonalizationScope.Shared);
			val2 = limitedWebPartManager.Web;
			val = limitedWebPartManager2.Web;
			SPLimitedWebPartCollection webParts = limitedWebPartManager2.WebParts;
			SPLimitedWebPartCollection webParts2 = limitedWebPartManager.WebParts;
			if (shouldOverwriteDestinationWebParts && webParts2 != null)
			{
				while (((ReadOnlyCollectionBase)(object)webParts2).Count > 0)
				{
					try
					{
						limitedWebPartManager.DeleteWebPart(webParts2[0]);
					}
					catch (WebPartPageUserException)
					{
						throw new WebPartPageUserException(Resources.GetFormattedString("ErrorCopyWebPartsDelete", destinationPageUrlServerRelative));
					}
				}
			}
			if (((ReadOnlyCollectionBase)(object)webParts).Count <= 0)
			{
				return;
			}
			foreach (WebPart item in (ReadOnlyCollectionBase)(object)webParts)
			{
				if (item.IsClosed)
				{
					continue;
				}
				WebPart webPart2 = webParts2[item.ID];
				if (webPart2 == null)
				{
					string zoneID = limitedWebPartManager2.GetZoneID(item);
					limitedWebPartManager.AddWebPart(item, zoneID, item.ZoneIndex);
					continue;
				}
				if (webPart2.IsClosed)
				{
					limitedWebPartManager.OpenWebPart(webPart2);
				}
				ULS.SendTraceTag(913322296u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.CopyAllWebParts: skip copying web part with id = {0} because a web part with the same id already exists.", item.ID);
			}
		}
		catch (FileNotFoundException)
		{
			if (HttpContext.Current != null)
			{
				throw;
			}
		}
		finally
		{
			if (val != sourcePageWeb && val != null)
			{
				val.Close();
			}
			if (val2 != destinationPageWeb && val2 != null)
			{
				val2.Close();
			}
		}
	}

	internal Dictionary<Guid, List<Guid>> GetPropagatedNavigationTerms()
	{
		string propagatedNavigationTerms = PropagatedNavigationTerms;
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		string[] array = propagatedNavigationTerms.Split(';');
		string[] array2 = array;
		checked
		{
			foreach (string text in array2)
			{
				string[] array3 = text.Split(',');
				if (array3.Length < 2 || !Guid.TryParse(array3[0], out var result))
				{
					continue;
				}
				List<Guid> list = ((!dictionary.ContainsKey(result)) ? new List<Guid>(array3.Length - 1) : dictionary[result]);
				for (int j = 1; j < array3.Length; j++)
				{
					if (Guid.TryParse(array3[j], out var result2) && !list.Contains(result2))
					{
						list.Add(result2);
					}
				}
				if (list.Count > 0 && !dictionary.ContainsKey(result))
				{
					dictionary.Add(result, list);
				}
			}
			return dictionary;
		}
	}

	internal void SetPropagatedNavigationTerms(Dictionary<Guid, List<Guid>> table)
	{
		if (table == null || table.Count == 0)
		{
			PropagatedNavigationTerms = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			foreach (KeyValuePair<Guid, List<Guid>> item in table)
			{
				if (item.Value == null || item.Value.Count == 0)
				{
					continue;
				}
				stringBuilder.Append(item.Key.ToString());
				stringBuilder.Append(',');
				for (int i = 0; i < item.Value.Count; i++)
				{
					stringBuilder.Append(item.Value[i].ToString());
					if (i != item.Value.Count - 1)
					{
						stringBuilder.Append(',');
					}
				}
				stringBuilder.Append(';');
			}
			PropagatedNavigationTerms = stringBuilder.ToString();
		}
	}

	internal static bool IsDisconnectedPublishingPageUrl(string url)
	{
		if (!string.IsNullOrEmpty(url) && string.Compare(url, "http://www.microsoft.com/publishing?DisconnectedPublishingPage=true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	internal static byte[] GeneratePageStreamAsBytes()
	{
		if (pageAsBytes == null)
		{
			byte[] bytes = PageEncoder.GetBytes(CompiledTemplateStrings.templateRedirectionPageMarkup);
			pageAsBytes = new byte[checked(bytes.Length + 3)];
			pageAsBytes[0] = 239;
			pageAsBytes[1] = 187;
			pageAsBytes[2] = 191;
			bytes.CopyTo(pageAsBytes, 3);
		}
		return pageAsBytes;
	}

	internal static bool GetReviewRequestsEnabled(Hashtable properties, DateTime endDateInUtc)
	{
		if (GetReviewRequestInterval(properties) != 0 && GetReviewRequestIntervalUnit(properties) != IntervalUnit.Unspecified && endDateInUtc == ScheduledItem.NeverEndDate)
		{
			return true;
		}
		return false;
	}

	internal static bool GetScheduleEndNotificationsEnabled(Hashtable properties, DateTime endDateInUtc)
	{
		if (GetScheduleEndNotificationInterval(properties) != 0 && GetScheduleEndNotificationIntervalUnit(properties) != IntervalUnit.Unspecified && endDateInUtc != ScheduledItem.NeverEndDate)
		{
			return true;
		}
		return false;
	}

	internal override void HandleScheduling()
	{
		base.HandleScheduling();
		UpdateNotificationList();
	}

	internal static TimeSpan GetReviewRequestTimeSpan(Hashtable properties)
	{
		if (properties["ReviewRequestInterval"] != null && properties["ReviewRequestIntervalUnit"] != null)
		{
			int num = (int)properties["ReviewRequestInterval"];
			IntervalUnit intervalUnit = (IntervalUnit)properties["ReviewRequestIntervalUnit"];
			if (num < 1 || intervalUnit == IntervalUnit.Unspecified)
			{
				return TimeSpan.MaxValue;
			}
			return GetTimeSpanFromIntervalUnit(num, intervalUnit);
		}
		return TimeSpan.MaxValue;
	}

	internal static int GetReviewRequestInterval(Hashtable properties)
	{
		if (properties["ReviewRequestInterval"] != null)
		{
			return (int)properties["ReviewRequestInterval"];
		}
		return 0;
	}

	internal static IntervalUnit GetReviewRequestIntervalUnit(Hashtable properties)
	{
		if (properties["ReviewRequestIntervalUnit"] != null)
		{
			return (IntervalUnit)properties["ReviewRequestIntervalUnit"];
		}
		return IntervalUnit.Unspecified;
	}

	internal static int GetScheduleEndNotificationInterval(Hashtable properties)
	{
		if (properties["ScheduleEndNotificationInterval"] != null)
		{
			return (int)properties["ScheduleEndNotificationInterval"];
		}
		return 0;
	}

	internal static IntervalUnit GetScheduleEndNotificationIntervalUnit(Hashtable properties)
	{
		if (properties["ScheduleEndNotificationIntervalUnit"] != null)
		{
			return (IntervalUnit)properties["ScheduleEndNotificationIntervalUnit"];
		}
		return IntervalUnit.Unspecified;
	}

	public void QuickDeploy()
	{
		string serverRelativeUrlForListItem = CommonUtilities.GetServerRelativeUrlForListItem(base.ListItem);
		ContentDeploymentJob.AddQuickDeployObject(base.ListItem.Web, (SPDeploymentObjectType)4, serverRelativeUrlForListItem);
	}

	public void Update()
	{
		CmsSecurityUtilities.EnsureEvaluationNotExpired();
		((SPItem)base.ListItem).Update();
	}

	[Obsolete("This member is obsolete - use the specialized Office services instead", false)]
	public void UpdateContentFromSourceDocument(PageConversionPriority priority)
	{
		//IL_019d: Expected O, but got Unknown
		//IL_0398: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = null;
		SPSite val2 = null;
		try
		{
			ULS.SendTraceTag(913322297u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateContentFromSourceDocument called on page {0}", Uri.AbsoluteUri);
			string empty = string.Empty;
			string empty2 = string.Empty;
			string resultString = string.Empty;
			string errorString = string.Empty;
			SPFile val3 = null;
			Guid empty3 = Guid.Empty;
			Guid htmlLayoutStylesFieldId = Guid.Empty;
			SPListItem val4 = base.ListItem;
			Guid guid;
			try
			{
				CrossSiteIdentifier crossSiteIdentifier = new CrossSiteIdentifier();
				if (!crossSiteIdentifier.InitializeFromPropertiesOfItem(val4, "RcaSourceDocId"))
				{
					ULS.SendTraceTag(913322337u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "property {0} on {1} doesn't contain a valid identifier", "RcaSourceDocId", val4.Url);
					throw new ArgumentException(Resources.GetFormattedString("ErrorPageNotCreatedFromDocument", val4.Url));
				}
				guid = new Guid(val4.Properties["RcaTransformerId"].ToString());
				empty = val4.Properties["RcaContentField"].ToString();
				empty3 = new Guid(empty);
				val2 = new SPSite(crossSiteIdentifier.SiteId, base.PublishingWeb.Web.Site.UserToken);
				val = val2.OpenWeb(crossSiteIdentifier.WebId);
				val3 = val.GetFile(crossSiteIdentifier.ItemId);
				if (val3 == null || !val3.Exists)
				{
					ULS.SendTraceTag(913322338u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "original source document with GUID {0} not found");
					throw new ArgumentException(Resources.GetFormattedString("ErrorPageSourceFileNotFound", val3.Url));
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(913322339u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "error retrieving RCA properties {0}", ((Exception)(object)ex2).Message);
				throw;
			}
			catch (FormatException ex3)
			{
				ULS.SendTraceTag(913322340u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "format exception in the field Guids: {0}", ex3.Message);
				throw;
			}
			try
			{
				empty2 = val4.Properties["RcaStylesField"].ToString();
				htmlLayoutStylesFieldId = new Guid(empty2);
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(913322341u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "exception {0} retrieving RCA property for the styles field - ignoring", ex4.Message);
			}
			catch (FormatException ex5)
			{
				ULS.SendTraceTag(913322342u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "exception {0} when retrieving Guid from string for the styles field - ignoring", ex5.Message);
			}
			SPContentType contentTypeTemplateFromFile = RcaUtilities.GetContentTypeTemplateFromFile(val3, val);
			RcaContentTypeProperties effectiveRcaProperties = RcaUtilities.GetEffectiveRcaProperties(contentTypeTemplateFromFile, guid);
			string transformationContext = TransformDoneHandler.PreparePostProcessing(empty3, htmlLayoutStylesFieldId, base.ListItem.Web.Site.ID, base.ListItem.Web.ID, Url, isUpdate: true);
			string fullConverterSettingsXmlString = RcaUtilities.GetFullConverterSettingsXmlString(val3.ParentFolder.ServerRelativeUrl, effectiveRcaProperties.ConverterSpecificSettings, transformationContext, val2, guid);
			SPFileConversionResult val5 = (SPFileConversionResult)7;
			long num = Convert.ToInt64(RcaUtilities.GetMaxFileByteLen(val2, guid));
			if (num != 0 && val3.Length > num)
			{
				ULS.SendTraceTag(930046308u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "attempt to convert document {0} with file length {1} > configured max file length {2}", val3.Length, num);
				throw new ArgumentException(Resources.GetString("ErrorPagificationFailedFileSizeExceedsLimits"));
			}
			base.ListItem.Properties["RcaPostProcessError"] = Resources.GetString("PagificationUnspecifiedError");
			((SPItem)base.ListItem).Update();
			RcaUtilities.LogToSqm(guid, priority, effectiveRcaProperties, isUpdate: true);
			try
			{
				val5 = RcaUtilities.DoSyncConversionWithAsyncRetry(val3, guid, fullConverterSettingsXmlString, priority);
			}
			catch (SPException ex6)
			{
				SPException ex7 = ex6;
				ULS.SendTraceTag(913322343u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "Sharepoint exception during conversion: {0}\nat\n{1}", ((Exception)(object)ex7).Message, ((Exception)(object)ex7).StackTrace);
				val5 = (SPFileConversionResult)7;
			}
			if ((int)val5 == 0)
			{
				PublishingPage publishingPage = base.PublishingWeb.GetPublishingPage(base.ListItem.UniqueId);
				ResetWrappedListItem(publishingPage.ListItem, usedUtcQuery: true);
			}
			if (base.ListItem.Properties["ConversionLog"] != null)
			{
				resultString = base.ListItem.Properties["ConversionLog"].ToString();
				base.ListItem.Properties.Remove("ConversionLog");
			}
			if (base.ListItem.Properties["RcaPostProcessError"] != null)
			{
				errorString = base.ListItem.Properties["RcaPostProcessError"].ToString();
				base.ListItem.Properties.Remove("RcaPostProcessError");
			}
			((SPItem)base.ListItem).Update();
			RcaUtilities.CheckAndThrowConversionFailureException(val5, errorString, resultString, this);
			ULS.SendTraceTag(913322346u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "UpdateContentFromSourceDocument: successfully updated {0} from {1}", Uri.AbsoluteUri, val3.Url);
		}
		finally
		{
			if (val != null)
			{
				val.Close();
			}
			if (val2 != null)
			{
				val2.Close();
			}
		}
	}

	public int GetEffectiveAnonymousPageCacheProfileId()
	{
		return GetEffectivePageCacheProfileId(anonUserProfile: true);
	}

	public int GetEffectiveAuthenticatedPageCacheProfileId()
	{
		return GetEffectivePageCacheProfileId(anonUserProfile: false);
	}

	internal int GetEffectivePageCacheProfileId(bool anonUserProfile)
	{
		ULS.SendTraceTag(4067473u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GetEffectivePageCacheProfileId called for page {0}", Url);
		SPSite site = base.PublishingWeb.Web.Site;
		if (site == null)
		{
			ULS.SendTraceTag(4067474u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SpSite is null");
		}
		SiteCacheSettings siteCacheSettings = SiteCacheSettings.GetSiteCacheSettings(site);
		if (siteCacheSettings == null)
		{
			ULS.SendTraceTag(4067475u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteCacheSettings is null");
		}
		if (siteCacheSettings.AllowLayoutPageOverrides)
		{
			ULS.SendTraceTag(4067476u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AllowLayoutPageOverrides is true and ListItem.Web: {0}", base.ListItem.Web);
			ICacheManager manager = CacheManagerFactory.GetManager(base.ListItem.Web.Site);
			if (manager == null)
			{
				ULS.SendTraceTag(4067477u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SiteCacheSettings is null");
			}
			SPFieldUrlValue layoutUrl = LayoutUrl;
			ULS.SendTraceTag(4067478u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Layout is {0} and layoutUrlValue is {1}", Layout, LayoutUrl);
			if (layoutUrl != null && !string.IsNullOrEmpty(layoutUrl.Url))
			{
				Uri uri = new Uri(layoutUrl.Url);
				string localPath = uri.LocalPath;
				ICachedPageLayout cachedPageLayout = manager.ObjectFactory.TryGetObject<ICachedPageLayout>(localPath, base.ListItem.Web);
				if (cachedPageLayout == null)
				{
					cachedPageLayout = manager.ObjectFactory.CreateObject(Layout);
				}
				if (cachedPageLayout != null)
				{
					if (anonUserProfile && cachedPageLayout.AnonymousProfileId > 0)
					{
						ULS.SendTraceTag(4067479u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Early return with AnonymousProfileId");
						return cachedPageLayout.AnonymousProfileId;
					}
					if (!anonUserProfile && cachedPageLayout.AuthenticatedProfileId > 0)
					{
						ULS.SendTraceTag(4067480u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Early return with AuthenticatedProfileId");
						return cachedPageLayout.AuthenticatedProfileId;
					}
				}
			}
		}
		if (siteCacheSettings.AllowPublishingWebPageOverrides)
		{
			ULS.SendTraceTag(4067481u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AllowPublishingWebPageOverrides is true and Publishingweb is {0}", base.PublishingWeb);
			ICachedObjectFactory objectFactory = CacheManagerFactory.GetManager(site).ObjectFactory;
			if (objectFactory == null)
			{
				ULS.SendTraceTag(4067482u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CacheFactory is null");
			}
			ICachedArea cachedArea = objectFactory.CreateObject(base.PublishingWeb);
			int num = 0;
			int num2;
			do
			{
				if (cachedArea == null)
				{
					ULS.SendTraceTag(4067483u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "CachedArea is null");
				}
				num2 = (anonUserProfile ? cachedArea.AnonymousPageCacheProfileId : cachedArea.AuthenticatedPageCacheProfileId);
				if (cachedArea.ParentID == null)
				{
					break;
				}
				num = checked(num + 1);
				cachedArea = cachedArea.Parent as ICachedArea;
			}
			while (num2 == -1);
			ULS.SendTraceTag(4067484u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "AreaCacheProfileId looped {0} times", num);
			if (num2 != -1)
			{
				return num2;
			}
		}
		if (base.ListItem == null)
		{
			ULS.SendTraceTag(4067485u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem is null");
		}
		else if (base.ListItem.ListItems == null)
		{
			ULS.SendTraceTag(4067486u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem.ListItems is null");
		}
		else if (base.ListItem.ListItems.List == null)
		{
			ULS.SendTraceTag(4067487u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem.ListItems.List is null");
		}
		else if (base.ListItem.ListItems.List.Lists == null)
		{
			ULS.SendTraceTag(4067488u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem.ListItems.List.Lists is null");
		}
		else if (base.ListItem.ListItems.List.Lists.Web == null)
		{
			ULS.SendTraceTag(4067489u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem.ListItems.List.Lists.Web is null");
		}
		else if (base.ListItem.ListItems.List.Lists.Web.Site == null)
		{
			ULS.SendTraceTag(4067490u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "ListItem.ListItems.List.Lists.Web.Site is null");
		}
		else
		{
			ULS.SendTraceTag(4067491u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SPSite for site cache profile id is: {0}", base.ListItem.ListItems.List.Lists.Web.Site);
		}
		if (!anonUserProfile)
		{
			return siteCacheSettings.GetAuthenticatedPageCacheProfileId(base.ListItem.ListItems.List.Lists.Web.Site);
		}
		return siteCacheSettings.GetAnonymousPageCacheProfileId(base.ListItem.ListItems.List.Lists.Web.Site);
	}

	private void UpdateNotificationList()
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(913322347u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Updating notification list for page: {0}", Url);
		if (!ReviewRequestsEnabled && !ScheduleEndNotificationsEnabled)
		{
			return;
		}
		SPSite pageSite = base.ListItem.Web.Site;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		try
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0011: Expected O, but got Unknown
						SPSite val2 = new SPSite(pageSite.Url);
						try
						{
							SPWeb rootWeb = val2.RootWeb;
							try
							{
								try
								{
									rootWeb.AllowUnsafeUpdates = true;
									SPList listByUrl = Store.GetListByUrl(rootWeb, "Notification Pages");
									SPQuery camlQuery = CamlHelper.GetCamlQuery(CamlQueryHelper.OperationType.Eq, "PageURL", (SPFieldType)11, Uri.LocalPath);
									camlQuery.RowLimit = 2u;
									SPListItemCollection items = listByUrl.GetItems(camlQuery);
									SPListItem val3 = null;
									if (((SPBaseCollection)items).Count == 1)
									{
										ULS.SendTraceTag(1650616883u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Notification list item already exists for page: {0}", Url);
										val3 = items[0];
									}
									else
									{
										val3 = listByUrl.AddItem();
										val3[FieldId.NotificationListUrl] = Uri.ToString();
									}
									TimeSpan timeSpan = new TimeSpan(1, 0, 0, 0);
									DateTime dateTime = DateTime.MinValue;
									if (ReviewRequestsEnabled)
									{
										dateTime = base.StartDate + ReviewRequestTimeSpan - timeSpan;
									}
									else if (ScheduleEndNotificationsEnabled)
									{
										dateTime = base.EndDate - (ScheduleEndNotificationTimeSpan + timeSpan);
									}
									DateTime dateTime2 = CommonUtilities.GetContextRegionalSettings(base.PublishingWeb.Web).TimeZone.UTCToLocalTime(dateTime);
									if (dateTime2 < ScheduledItem.ImmediateDate)
									{
										dateTime2 = ScheduledItem.ImmediateDate;
									}
									val3[FieldId.NotificationListDeliveryDate] = dateTime2;
									((SPItem)val3).Update();
								}
								finally
								{
									if (rootWeb != null)
									{
										rootWeb.AllowUnsafeUpdates = false;
										rootWeb.Close();
									}
									val2.Close();
								}
							}
							finally
							{
								((IDisposable)rootWeb)?.Dispose();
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
		catch (ArgumentException)
		{
			ULS.SendTraceTag(913322348u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Failed to add/update notification list: Unable to get notification list from root web.");
		}
	}

	public static bool IsPublishingPage(SPListItem sourceListItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(sourceListItem, "sourceListItem");
		CommonUtilities.ConfirmNotNull(sourceListItem.ParentList, "sourceListItem.ParentList");
		if ((int)sourceListItem.FileSystemObjectType == 1)
		{
			return false;
		}
		SPWeb web = sourceListItem.Web;
		ICacheManager managerNoRefresh = CacheManagerFactory.GetManagerNoRefresh(web.Site);
		ICachedArea cachedArea = managerNoRefresh.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(web));
		bool result = false;
		if (cachedArea.IsArea)
		{
			result = sourceListItem.ParentList.ID == cachedArea.PagesListId;
		}
		return result;
	}

	internal static bool IsPagesLibrary(SPList list)
	{
		CommonUtilities.ConfirmNotNull(list, "List");
		SPWeb parentWeb = list.ParentWeb;
		ICacheManager manager = CacheManagerFactory.GetManager(parentWeb.Site);
		ICachedArea cachedArea = manager.ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(parentWeb));
		bool result = false;
		if (cachedArea.IsArea)
		{
			result = list.ID == cachedArea.PagesListId;
		}
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static PublishingPage GetPublishingPage(SPListItem sourceListItem)
	{
		if (sourceListItem == null)
		{
			return null;
		}
		PublishingPage publishingPage = null;
		if (IsPublishingPage(sourceListItem))
		{
			return new PublishingPage(sourceListItem);
		}
		ULS.SendTraceTag(930046310u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "This list item is not a PublishingPage: {0}", sourceListItem.Url);
		throw new ArgumentException(Resources.GetString("ErrorInvalidListItemForPage"));
	}

	internal static PublishingPage TryGetPublishingPage(SPListItem sourceListItem)
	{
		PublishingPage result = null;
		if (sourceListItem != null && ((SPItem)sourceListItem).ID > 0 && IsPublishingPage(sourceListItem))
		{
			result = new PublishingPage(sourceListItem);
		}
		return result;
	}

	internal static PublishingPage GetPublishingPage(string url, SPSite site, out SPWeb webToClose)
	{
		webToClose = null;
		try
		{
			CommonUtilities.ConfirmNotNull(url, "url");
			string text = url;
			if (SPUrlUtility.IsUrlFull(text))
			{
				text = CommonUtilities.GetSiteRelativeUrlFromFullUrl(text);
			}
			webToClose = site.OpenWeb(text, false);
			SPListItem val = webToClose.GetListItem(url);
			if (val != null)
			{
				return new PublishingPage(val);
			}
			return null;
		}
		catch (ArgumentException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (SPException)
		{
			return null;
		}
	}

	internal static PublishingPage GetPublishingPageFromVariationContext(string url, out SPWeb webToClose)
	{
		webToClose = null;
		SPSite rootSite = VariationContext.RootSite;
		return GetPublishingPage(url, rootSite, out webToClose);
	}

	internal static string GetUniquePageName(string nameToken, bool tryNakedToken, PublishingWeb pubWeb)
	{
		return GetUniquePageName(nameToken, tryNakedToken, pubWeb, doRemoveInvalidUrlChars: false, null);
	}

	internal static string GetUniquePageName(string nameToken, bool tryNakedToken, PublishingWeb pubWeb, bool doRemoveInvalidUrlChars)
	{
		return GetUniquePageName(nameToken, tryNakedToken, pubWeb, doRemoveInvalidUrlChars, null);
	}

	internal static string GetUniquePageName(string nameToken, bool tryNakedToken, PublishingWeb pubWeb, bool doRemoveInvalidUrlChars, SPFolder targetFolder)
	{
		string empty = string.Empty;
		empty = ((targetFolder == null || targetFolder == pubWeb.PagesList.RootFolder) ? pubWeb.PagesList.RootFolder.ServerRelativeUrl : targetFolder.ServerRelativeUrl);
		if (nameToken.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			nameToken = nameToken.Remove(checked(nameToken.Length - ".aspx".Length));
		}
		if (!pubWeb.GetBooleanProperty("__AllowSpacesInNewPageName", defaultValue: false))
		{
			nameToken = nameToken.Replace(' ', '-');
		}
		nameToken = nameToken.Replace('.', '-');
		nameToken = nameToken.Replace('+', '-');
		if (doRemoveInvalidUrlChars)
		{
			nameToken = CommonUtilities.ConvertToValidUrlFileName(nameToken, '-', allowPoundPercent: false);
		}
		string text = null;
		if (tryNakedToken)
		{
			if (nameToken.Length > MaximumPageNameLength)
			{
				nameToken = nameToken.Substring(0, MaximumPageNameLength);
			}
			string text2 = nameToken + ".aspx";
			if (!CommonUtilities.DoesFileExistInDocLibFolder(pubWeb.Web, text2, empty))
			{
				text = text2;
			}
		}
		if (text == null)
		{
			do
			{
				if (nameToken.Length > MaximumPageNameTokenLength)
				{
					nameToken = nameToken.Substring(0, MaximumPageNameTokenLength);
				}
				DateTime dateTime = CommonUtilities.GetContextRegionalSettings(pubWeb.Web).TimeZone.UTCToLocalTime(DateTime.UtcNow);
				text = nameToken + dateTime.ToString("MMdd-", CultureInfo.InvariantCulture) + (dateTime.Ticks % 9999).ToString(CultureInfo.InvariantCulture) + ".aspx";
			}
			while (CommonUtilities.DoesFileExistInDocLibFolder(pubWeb.Web, text, empty));
		}
		return text;
	}

	internal string GetBestMatchPageLayoutForVariation(Hashtable pageLayoutTable, VariationLabel targetLabel)
	{
		string text = PageLayoutName;
		string varLabelName = targetLabel.Title.ToLowerInvariant();
		string text2 = PageLayoutName.ToLowerInvariant();
		if (pageLayoutTable == null || targetLabel == null)
		{
			ULS.SendTraceTag(74703u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "GetBestMatchPageLayoutForVariation: Bad arguments. Current page layout {0} will be used", text);
			return text;
		}
		string variationPageLayoutTableKey = PublishingWeb.GetVariationPageLayoutTableKey(varLabelName, text2);
		if (pageLayoutTable.ContainsKey(variationPageLayoutTableKey))
		{
			text = pageLayoutTable[variationPageLayoutTableKey] as string;
			ULS.SendTraceTag(74704u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetBestMatchPageLayoutForVariation: Found layout {0} by key {1}", text, variationPageLayoutTableKey);
		}
		else if (pageLayoutTable.ContainsKey(text2))
		{
			string contentTypeId = pageLayoutTable[text2] as string;
			variationPageLayoutTableKey = PublishingWeb.GetVariationPageLayoutTableCTIdKey(varLabelName, contentTypeId);
			if (pageLayoutTable.ContainsKey(variationPageLayoutTableKey))
			{
				text = pageLayoutTable[variationPageLayoutTableKey] as string;
				ULS.SendTraceTag(74705u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "GetBestMatchPageLayoutForVariation: Found layout {0} by key {1}", text, variationPageLayoutTableKey);
			}
		}
		return text;
	}

	public static PublishingPage Route(PublishingPage originalPage)
	{
		return Route(originalPage, string.Empty);
	}

	public static PublishingPage Route(PublishingPage originalPage, string checkInComments)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(originalPage, "originalPage");
		if (originalPage != null && originalPage.RequiresRouting)
		{
			originalPage.RequiresRouting = false;
			if ((int)originalPage.ListItem.File.CheckOutType != 2)
			{
				originalPage.Update();
			}
			else
			{
				originalPage.ListItem.SystemUpdate();
				if (originalPage.ListItem.ParentList.ForceCheckout)
				{
					ULS.SendTraceTag(1731420521u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.Route: Routing {0} skipped because page is already checked in", originalPage.Url);
					return originalPage;
				}
			}
		}
		PublishingPage result = originalPage;
		string finalDestination = string.Empty;
		Assembly assembly = null;
		try
		{
			string fullName = Assembly.GetExecutingAssembly().FullName;
			fullName = fullName.Replace("Microsoft.SharePoint.Publishing", "Microsoft.Office.Policy");
			assembly = Assembly.Load(fullName);
			string typeName = "Microsoft.Office.RecordsManagement.RecordsRepository.PublishingPageRouter";
			if (assembly.CreateInstance(typeName) is IPublishingPageRouter publishingPageRouter)
			{
				SPWeb web = originalPage.ListItem.Web;
				if (publishingPageRouter.RoutePublishingPage(originalPage, checkInComments, out finalDestination))
				{
					SPListItem sourceListItem = web.GetListItem(finalDestination);
					result = GetPublishingPage(sourceListItem);
				}
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(962885945u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.Route: Exception: {0}", ex.ToString());
		}
		catch (FileLoadException ex2)
		{
			ULS.SendTraceTag(962885985u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingPage.Route: Exception: {0}", ex2.ToString());
		}
		return result;
	}

	internal static PublishingPage RenamePage(PublishingPage originalPage, string newName)
	{
		SPFile file = originalPage.ListItem.File;
		string url = file.Url;
		string[] array = url.Split('/');
		array[checked(array.Length - 1)] = newName;
		string text = string.Join("/", array);
		file.MoveTo(text);
		return GetPublishingPage(file.Item);
	}

	internal void SetContentType(SPContentTypeId listContentTypeId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		base.ListItem[SPBuiltInFieldId.ContentTypeId] = listContentTypeId;
	}

	private void ClearLocalContact()
	{
		base.ListItem[FieldId.LocalContactName] = "";
		base.ListItem[FieldId.LocalContactEmail] = "";
		base.ListItem[FieldId.LocalContactImage] = "";
	}

	private void ClearLookupContact()
	{
		base.ListItem[FieldId.Contact] = "";
	}

	private void SetLocalContactTextField(string newValue, Guid fieldId)
	{
		SetTextField(newValue, fieldId);
		if (!string.IsNullOrEmpty(newValue))
		{
			ClearLookupContact();
		}
	}

	private void SetTextField(string newValue, Guid fieldId)
	{
		if (newValue == null)
		{
			newValue = "";
		}
		ValidateTextLength(newValue, fieldId);
		base.ListItem[fieldId] = newValue;
	}

	private void ValidateTextLength(string value, Guid textFieldId)
	{
		SPField obj = ((SPItem)base.ListItem).Fields[textFieldId];
		SPFieldText textField = (SPFieldText)(object)((obj is SPFieldText) ? obj : null);
		ValidateTextLength(value, textField);
	}

	private static void ValidateTextLength(string value, SPFieldText textField)
	{
		if (value != null && value.Length > textField.MaxLength)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidTextPropertyLength", textField.MaxLength));
		}
	}

	internal Guid EnsureRelationship()
	{
		string variationGroupId = VariationGroupId;
		if (string.IsNullOrEmpty(variationGroupId))
		{
			Guid uniqueId = base.ListItem.UniqueId;
			RegisterRelationship(uniqueId);
			return uniqueId;
		}
		return new Guid(variationGroupId);
	}

	internal void RegisterRelationship(Guid groupId)
	{
		RegisterRelationship(groupId, string.Empty);
	}

	internal void RegisterRelationship(Guid groupId, string sourcePageVersion)
	{
		string strGroupId = groupId.ToString();
		ULS.SendTraceTag(913322349u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "RegisterRelationship, groupId = {0}", strGroupId);
		SPWeb web = base.PublishingWeb.Web;
		string serverRelativeUrl = web.ServerRelativeUrl;
		string text = CommonUtilities.ConcatUrls(serverRelativeUrl, base.ListItem.Url);
		if (!CommonUtilities.IsRecord(base.ListItem))
		{
			string relationshipItemUrl = string.Empty;
			SPWeb rootWeb = VariationContext.RootWeb;
			SPListItem val = RelationshipListUtility.AddRelationshipListEntry(rootWeb, groupId, text, serverRelativeUrl, RelationshipType.SPListItem, sourcePageVersion, Guid.Empty, VariationCreationStatus.Completed);
			relationshipItemUrl = CommonUtilities.ConcatUrls(val.Web.ServerRelativeUrl, val.Url);
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(web, delegate
			{
				base.ListItem[FieldId.VariationRelationshipLink] = relationshipItemUrl;
				VariationGroupId = strGroupId;
				base.ListItem.SystemUpdate();
			});
		}
		else
		{
			ULS.SendTraceTag(1647928694u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "RegisterRelationship, pageServerRelativeUrl = {0} was not updated because the item is a record.", text);
		}
	}

	internal static StringCollection GetGroupedPageUrls(string siteUrl, string pageUrl, string groupId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		CodeToRunElevated val = null;
		StringCollection strCol = new StringCollection();
		if (!string.IsNullOrEmpty(groupId))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(siteUrl, elevatedSite: true);
					SPSite site = variationSettings.Site;
					SPList globalRelationshipList = variationSettings.GlobalRelationshipList;
					bool thisFoundInRelationshipList = false;
					GetGroupedPageUrlsHelper(globalRelationshipList, pageUrl, groupId, ref strCol, out thisFoundInRelationshipList);
					if (!thisFoundInRelationshipList)
					{
						SPWeb webToClose = null;
						PublishingPage elevatedPage = GetPublishingPage(pageUrl, site, out webToClose);
						CmsSecurityUtilities.RunWithAllowUnsafeUpdates(elevatedPage.PublishingWeb.Web, delegate
						{
							elevatedPage.VariationGroupId = string.Empty;
							elevatedPage.ListItem.SystemUpdate();
						});
						webToClose.Close();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return strCol;
	}

	internal static StringCollection GetGroupedPageUrlsFromVariationContext(string pageUrl, string groupId)
	{
		StringCollection strCol = new StringCollection();
		if (!string.IsNullOrEmpty(groupId))
		{
			SPWeb rootWeb = VariationContext.RootWeb;
			SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
			bool thisFoundInRelationshipList = false;
			GetGroupedPageUrlsHelper(relationshipList, pageUrl, groupId, ref strCol, out thisFoundInRelationshipList);
			if (!thisFoundInRelationshipList)
			{
				SPWeb webToClose = null;
				PublishingPage currentPage = GetPublishingPageFromVariationContext(pageUrl, out webToClose);
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(currentPage.PublishingWeb.Web, delegate
				{
					currentPage.VariationGroupId = string.Empty;
					currentPage.ListItem.SystemUpdate();
				});
				if (webToClose != null)
				{
					webToClose.Close();
				}
			}
		}
		return strCol;
	}

	private static void GetGroupedPageUrlsHelper(SPList relationshipList, string pageUrl, string groupId, ref StringCollection strCol, out bool thisFoundInRelationshipList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		SPListItemCollection relationshipListEntriesWithGroupId = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, groupId);
		string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(pageUrl);
		siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
		thisFoundInRelationshipList = false;
		foreach (SPListItem item in (SPBaseCollection)relationshipListEntriesWithGroupId)
		{
			SPListItem val = item;
			string objectUrlProperty = RelationshipListUtility.GetObjectUrlProperty(val);
			string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(objectUrlProperty);
			siteRelativeUrlFromFullUrl2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl2);
			bool deletedProperty = RelationshipListUtility.GetDeletedProperty(val);
			if (string.Compare(siteRelativeUrlFromFullUrl, siteRelativeUrlFromFullUrl2, StringComparison.OrdinalIgnoreCase) == 0)
			{
				thisFoundInRelationshipList = true;
			}
			else if (!deletedProperty && VariationSettings.CanUserAccessPage(objectUrlProperty, val.Web.Site) && !strCol.Contains(objectUrlProperty))
			{
				strCol.Add(objectUrlProperty);
			}
		}
	}

	private StringCollection GetDeletedPageUrls(string groupId)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		StringCollection stringCollection = new StringCollection();
		if (!string.IsNullOrEmpty(groupId))
		{
			SPWeb rootWeb = VariationContext.RootWeb;
			SPList relationshipList = RelationshipListUtility.GetRelationshipList(rootWeb);
			SPListItemCollection relationshipListEntriesWithGroupId = RelationshipListUtility.GetRelationshipListEntriesWithGroupId(relationshipList, groupId);
			string fullUrl = CommonUtilities.ConcatUrls(base.ListItem.Web.Url, Url);
			string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(fullUrl);
			siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
			foreach (SPListItem item2 in (SPBaseCollection)relationshipListEntriesWithGroupId)
			{
				SPListItem item = item2;
				string objectUrlProperty = RelationshipListUtility.GetObjectUrlProperty(item);
				string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(objectUrlProperty);
				siteRelativeUrlFromFullUrl2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl2);
				bool deletedProperty = RelationshipListUtility.GetDeletedProperty(item);
				if (string.Compare(siteRelativeUrlFromFullUrl, siteRelativeUrlFromFullUrl2, StringComparison.OrdinalIgnoreCase) != 0 && deletedProperty && !stringCollection.Contains(objectUrlProperty))
				{
					stringCollection.Add(objectUrlProperty);
				}
			}
		}
		return stringCollection;
	}

	internal string getFolderUrl()
	{
		string url = Url;
		string result = string.Empty;
		int num = url.IndexOf("/", StringComparison.Ordinal);
		int num2 = url.LastIndexOf("/", StringComparison.Ordinal);
		if (num < num2)
		{
			result = url.Substring(num, checked(num2 - num));
		}
		return result;
	}

	internal static string getServerRelativeFolderUrlFromServerRelativePageUrl(string pageUrl)
	{
		string text = pageUrl;
		int num = text.LastIndexOf("/", StringComparison.Ordinal);
		if (num > 0 && num < text.Length)
		{
			return text.Substring(0, num);
		}
		return string.Empty;
	}

	public PublishingPage GetVariation(VariationLabel varlabel)
	{
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		PublishingPage result = null;
		string variationUrl = GetVariationUrl(varlabel);
		if (!string.IsNullOrEmpty(variationUrl))
		{
			SPWeb webToClose = null;
			result = GetPublishingPage(variationUrl, base.PublishingWeb.Web.Site, out webToClose);
			if (webToClose != null)
			{
				webToClose.Close();
			}
		}
		return result;
	}

	internal PublishingPage GetSourceVariation()
	{
		CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(base.PublishingWeb.Web.Site);
		return GetVariation(cachedVariationSettings.SourceLabel);
	}

	internal string GetVariationUrl(VariationLabel varlabel)
	{
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		string result = string.Empty;
		if (!string.IsNullOrEmpty(varlabel.TopWebUrl))
		{
			string siteRelativeUrlFromFullUrl = CommonUtilities.GetSiteRelativeUrlFromFullUrl(varlabel.TopWebUrl);
			siteRelativeUrlFromFullUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl);
			StringEnumerator enumerator = VariationPageUrls.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					string siteRelativeUrlFromFullUrl2 = CommonUtilities.GetSiteRelativeUrlFromFullUrl(current);
					siteRelativeUrlFromFullUrl2 = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(siteRelativeUrlFromFullUrl2);
					if (siteRelativeUrlFromFullUrl2.StartsWith(siteRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
					{
						result = current;
						break;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return result;
	}

	internal bool IsVariantDeleted(VariationLabel varlabel, ref string refVariationPageUrl)
	{
		bool result = false;
		refVariationPageUrl = null;
		string topWebUrl = varlabel.TopWebUrl;
		StringEnumerator enumerator = DeletedVariationPageUrls.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (current.StartsWith(topWebUrl, StringComparison.OrdinalIgnoreCase))
				{
					result = true;
					refVariationPageUrl = current;
					break;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return result;
	}

	internal StringCollection NotifyOrCreateVariations(CachedVariationSettings variationSettings, PropagatePagesPayLoadItem pageWorkItem, IVariationsLog lroLogger, List<VariationCreateUpdateError> errors)
	{
		ULS.SendTraceTag(1651914081u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PublishingPage::NotifyOrCreateVariations(), page = '{0}' .", Uri.ToString());
		if (!IsInVariationSourceHierarchy)
		{
			ULS.SendTraceTag(909259633u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "End PublishingPage::NotifyOrCreateVariations(), page = '{0}' . Early termination because this PublishingPage is not in SourceHierarchy.", Uri.ToString());
			return null;
		}
		bool flag = false;
		string refVariationPageUrl = string.Empty;
		flag = ((variationSettings.SiteCompatibilityLevel >= 15) ? (pageWorkItem.jobType == VariationJobType.SyncPagesEventReceiver && variationSettings.EnableAutoSpawn) : (pageWorkItem.jobType == VariationJobType.SyncPagesButtonClick || variationSettings.EnableAutoSpawn));
		bool flag2 = pageWorkItem.jobType == VariationJobType.SyncPagePullPage;
		ReadOnlyCollection<VariationLabel> readOnlyCollection = (string.IsNullOrEmpty(pageWorkItem.targetVariationLabels) ? variationSettings.SpawnedLabels : VariationWorkItemHelper.DeserializeLabels(pageWorkItem.targetVariationLabels, variationSettings));
		StringCollection stringCollection = new StringCollection();
		foreach (VariationLabel item in readOnlyCollection)
		{
			try
			{
				string variationUrl = GetVariationUrl(item);
				if (flag && string.Compare(LocationLabel.Title, item.Title, StringComparison.OrdinalIgnoreCase) != 0 && string.IsNullOrEmpty(variationUrl))
				{
					ULS.SendTraceTag(129186u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Variations PropagateVariationPageJobDefinition: Creating variation {0} for source page {1}", item.Title, Url);
					bool flag3 = true;
					if (variationSettings.SiteCompatibilityLevel >= 15)
					{
						bool flag4 = IsVariantDeleted(item, ref refVariationPageUrl);
						flag3 = !flag4 || (flag4 && !variationSettings.StopAutoSpawnAfterDelete);
					}
					if (flag3)
					{
						CreateVariationAuto(variationSettings, item, isCreateHierarchies: false, enforceMajorVersion: false, skipIdentityTargetConflictChecks: true, lroLogger, null, null, null);
					}
				}
				else if (!string.IsNullOrEmpty(variationUrl))
				{
					if (item.NotifyOnUpdate && !flag2)
					{
						NotifyVariation(item, variationUrl, variationSettings, pageWorkItem.promotedMinorVersion);
						continue;
					}
					string text = (flag2 ? "page was explicitly pulled" : "label settings was set to automatic update");
					ULS.SendTraceTag(129187u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Page {0} will be synchronized with source page {1} because the {2}.", variationUrl, Url, text);
					stringCollection.Add(variationUrl);
				}
			}
			catch (VariationsOperationException ex)
			{
				ULS.SendTraceTag(947288430u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Monitorable, "PublishingPage::NotifyOrCreateVariations() caught VariationsOperationException: {0}", ex.Message);
				if (ex.VariationsError.ErrorType != VariationCreateUpdateError.Type.PageSpawnTargetPageDeletedAndStopSpawn)
				{
					errors.Add(ex.VariationsError);
				}
			}
		}
		ULS.SendTraceTag(1651914082u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::NotifyOrCreateVariations(), page = '{0}' .", Uri.ToString());
		return stringCollection;
	}

	internal void NotifyVariation(VariationLabel label, string variationPageUrl, CachedVariationSettings cvs, string promotedMinorVersion)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		if (label == null || string.IsNullOrEmpty(variationPageUrl))
		{
			return;
		}
		string pageUIVersion = PageUIVersion;
		ULS.SendTraceTag(129216u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Variations PropagateVariationPageJobDefinition: Variation page {0} exists in label {1} for source page {2}. Page contact will be notified of the update.", variationPageUrl, label.Title, Url);
		SPWeb webToClose = null;
		try
		{
			PublishingPage publishingPage = GetPublishingPage(variationPageUrl, VariationContext.RootSite, out webToClose);
			if (publishingPage == null || publishingPage.ListItem == null)
			{
				ULS.SendTraceTag(129217u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Variations PropagateVariationPageJobDefinition: Variation page {0} does not exist in label {1} for source page {2}.", variationPageUrl, label.Title, Url);
			}
			else if (publishingPage.CurrentSourcePageVersion != pageUIVersion)
			{
				SPFile file = publishingPage.ListItem.File;
				if ((int)file.CheckOutType == 2)
				{
					UpdateVariationCurrentVersion(publishingPage, variationPageUrl, label.Title, pageUIVersion, promotedMinorVersion);
				}
				else
				{
					publishingPage.PostponeVariationVersionUpdateUntilCheckin(pageUIVersion, promotedMinorVersion);
				}
				VariationsEmail.SendPageSuccessEmail(cvs, publishingPage, VariationsEmail.SyncOrCreate.SyncSourceUpdated);
			}
			else
			{
				ULS.SendTraceTag(129221u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Variations PropagateVariationPageJobDefinition: Variation page {0} exists in label {1} for source page {2}. It is up to date with version {3} and no changes were made.", variationPageUrl, label.Title, Url, pageUIVersion);
			}
		}
		finally
		{
			if (webToClose != null)
			{
				webToClose.Close();
			}
		}
	}

	internal void UpdateVariationCurrentVersion(PublishingPage variationPage, string variationPageUrl, string labelTitle, string currentVersion, string promotedMinorVersion)
	{
		if (variationPage == null || string.IsNullOrEmpty(currentVersion))
		{
			return;
		}
		variationPage.CurrentSourcePageVersion = currentVersion;
		if (string.IsNullOrEmpty(variationPage.ReconciledSourcePageVersion))
		{
			if (string.IsNullOrEmpty(variationPage.PreviousSpawnSourcePageVersion))
			{
				ULS.SendTraceTag(295703u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "NotifyVariation: There was no version stored on the variant page {0}. This indicates that this is an upgraded page. Unable to identify known version for this page.", variationPageUrl);
			}
			else
			{
				ULS.SendTraceTag(295704u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "NotifyVariation: There was no version stored on the variant page {0}. This indicates that this is an upgraded page. Setting known version to {1}.", variationPageUrl, variationPage.PreviousSpawnSourcePageVersion);
				variationPage.ReconciledSourcePageVersion = variationPage.PreviousSpawnSourcePageVersion;
			}
		}
		else if (!string.IsNullOrEmpty(promotedMinorVersion) && variationPage.ReconciledSourcePageVersion.Equals(promotedMinorVersion, StringComparison.OrdinalIgnoreCase))
		{
			variationPage.ReconciledSourcePageVersion = currentVersion;
		}
		variationPage.ListItem.SystemUpdate();
		ULS.SendTraceTag(129218u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "Variations PropagateVariationPageJobDefinition: Variation page {0} exists in label {1} for source page {2}. It was updated with version {3}.", variationPageUrl, labelTitle, Url, currentVersion);
	}

	internal void PostponeVariationVersionUpdateUntilCheckin(string currentVersion, string promotedMinorVersion)
	{
		if (string.IsNullOrEmpty(currentVersion))
		{
			return;
		}
		SPList parentList = base.ListItem.ParentList;
		Hashtable properties = parentList.RootFolder.Properties;
		string text = ((SPItem)base.ListItem).ID.ToString(NumberFormatInfo.InvariantInfo);
		string text2 = text + ":" + currentVersion;
		if (!string.IsNullOrEmpty(promotedMinorVersion))
		{
			text2 = text2 + ":" + promotedMinorVersion;
		}
		if (properties.ContainsKey("VariationNotificationCheckedoutPagedIds"))
		{
			string text3 = CheckForExistingIdAndRemove(properties["VariationNotificationCheckedoutPagedIds"] as string, text);
			ULS.SendTraceTag(129219u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "{0} was checked out. Appending the id to the list of existing checked out ids on the parent list {1}", Url, text3);
			if (!string.IsNullOrEmpty(text3))
			{
				text3 += ",";
			}
			text3 += text2;
			properties["VariationNotificationCheckedoutPagedIds"] = text3;
		}
		else
		{
			ULS.SendTraceTag(129220u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "{0} was checkedout. Page will be updated on checkin", Url);
			properties["VariationNotificationCheckedoutPagedIds"] = text2;
		}
		parentList.RootFolder.Update();
	}

	internal static string CheckForExistingIdAndRemove(string checkedOutPageIds, string idToCheck)
	{
		if (string.IsNullOrEmpty(checkedOutPageIds))
		{
			return string.Empty;
		}
		string text = "," + idToCheck + ":";
		string value = idToCheck + ":";
		int num = checkedOutPageIds.IndexOf(text, StringComparison.OrdinalIgnoreCase);
		int num2 = checkedOutPageIds.IndexOf(value, StringComparison.OrdinalIgnoreCase);
		checked
		{
			if (num >= 0)
			{
				int num3 = checkedOutPageIds.IndexOf(",", num + 1, StringComparison.OrdinalIgnoreCase);
				if (num3 < 0)
				{
					num3 = checkedOutPageIds.Length;
				}
				checkedOutPageIds = checkedOutPageIds.Remove(num, num3 - text.Length);
			}
			else if (num2 == 0)
			{
				int num4 = checkedOutPageIds.IndexOf(",", num2, StringComparison.OrdinalIgnoreCase);
				checkedOutPageIds = ((num4 >= 0) ? checkedOutPageIds.Remove(num2, num4 + 1) : string.Empty);
			}
			return checkedOutPageIds.Trim(",".ToCharArray());
		}
	}

	internal void CreateVariationAuto(CachedVariationSettings variationSettings, VariationLabel varlabel, bool isCreateHierarchies, bool enforceMajorVersion, bool skipIdentityTargetConflictChecks, IVariationsLog lroLogger, PublishingWeb targetArea, PageLayout[] targetAreaAvailablePageLayouts, Hashtable variationPageLayoutTable)
	{
		CommonUtilities.ConfirmNotNull(varlabel, "varlabel");
		ULS.SendTraceTag(926442864u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PublishingPage::CreateVariationAuto(), page = '{0}', varlabel = '{1}' .", Uri.ToString(), varlabel.Title);
		CreateVariationInner(varlabel, null, Name, null, null, overrideStopUpdate: false, isCreateHierarchies, enforceMajorVersion, skipIdentityTargetConflictChecks, variationSettings, lroLogger, targetArea, targetAreaAvailablePageLayouts, variationPageLayoutTable);
		ULS.SendTraceTag(1651914083u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::CreateVariationAuto(), page = '{0}', varlabel = '{1}' .", Uri.ToString(), varlabel.Title);
	}

	internal Uri CreateVariationInner(VariationLabel varlabel, string pageLayoutName, string destPageName, string title, string description, bool overrideStopUpdate, bool isCreateHierarchies, bool enforceMajorVersion, bool skipIdentityTargetConflictChecks, CachedVariationSettings cvs, IVariationsLog lroLogger, PublishingWeb targetArea, PageLayout[] targetAreaAvailablePageLayouts, Hashtable variationPageLayoutTable)
	{
		//IL_04cb: Expected O, but got Unknown
		bool flag = false;
		Uri result = null;
		PublishingPage publishingPage = null;
		bool flag2 = false;
		VariationCreateUpdateError variationCreateUpdateError = null;
		ULS.SendTraceTag(926442865u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Begin PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' .", Uri.ToString(), varlabel.Title);
		SPWeb webToClose = null;
		try
		{
			VariationCreateUpdateError variationCreateUpdateError2 = IsValidVariationSource(varlabel, overrideStopUpdate, isCreateHierarchies, enforceMajorVersion, skipIdentityTargetConflictChecks, cvs.StopAutoSpawnAfterDelete);
			BehaviorPointData val = VariationSettings.bihConsumer.BehaveAndGetData("Page_CreateVariationInner_RetErrorNotNull");
			if (val != null && val.IntData.HasValue)
			{
				variationCreateUpdateError2 = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestNotInSourceHierarchy);
				val = null;
			}
			if (variationCreateUpdateError2 != null)
			{
				throw new VariationsOperationException(variationCreateUpdateError2);
			}
			if (targetArea == null)
			{
				targetArea = base.PublishingWeb.GetVariation(varlabel);
				flag2 = true;
			}
			VariationSettings.bihConsumer.BehaveAndGetData("Page_CreateVariationInner_TargetAreaNull");
			if (val != null && val.IntData.HasValue)
			{
				targetArea = null;
				val = null;
			}
			if (targetArea == null)
			{
				ULS.SendTraceTag(926442870u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' . Early termination because the target PublishingWeb cannot be determined.", Uri.ToString(), varlabel.Title);
				flag = true;
				if (cvs.SiteCompatibilityLevel < 15)
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnNoTargetSite);
					variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, Uri.ToString()) + " " + Resources.GetString("ErrorCreateVariationPageBuddyWeb");
				}
				else
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnNoTargetSite, cvs.SiteCompatibilityLevel, varlabel.TopWebUrl, Uri.ToString(), varlabel.Title);
				}
				throw new VariationsOperationException(variationCreateUpdateError);
			}
			targetArea.EnsureWebProperties();
			string firstPart = CommonUtilities.ConcatUrls(targetArea.PagesListName, getFolderUrl());
			firstPart = CommonUtilities.ConcatUrls(firstPart, destPageName);
			string text = CommonUtilities.ConcatUrls(targetArea.Url, firstPart);
			publishingPage = targetArea.GetPublishingPage(text);
			VariationSettings.bihConsumer.BehaveAndGetData("Page_CreateVariationInner_TargetPageaNull");
			if (val != null && val.IntData.HasValue)
			{
				publishingPage = new PublishingPage(base.ListItem);
				val = null;
			}
			if (publishingPage != null)
			{
				ULS.SendTraceTag(947156090u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' . Early termination because the target PublishingPage '{2}' already exists.", Uri.ToString(), varlabel.Title, text);
				flag = true;
				if (cvs.SiteCompatibilityLevel < 15)
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTargetPageExists);
					variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("ErrorVariationTargetPageExists", text);
				}
				else
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTargetPageExists, cvs.SiteCompatibilityLevel, targetArea.Uri.ToString(), Uri.ToString(), varlabel.Title);
				}
				throw new VariationsOperationException(variationCreateUpdateError);
			}
			if (pageLayoutName == null)
			{
				if (variationPageLayoutTable != null)
				{
					pageLayoutName = GetBestMatchPageLayoutForVariation(variationPageLayoutTable, varlabel);
				}
				else
				{
					PageLayout createVariationLayout = GetCreateVariationLayout(varlabel.Title);
					if (createVariationLayout != null)
					{
						pageLayoutName = createVariationLayout.Name;
					}
				}
			}
			SPSite rootSite = VariationContext.RootSite;
			DeploymentWrapper deploymentWrapper = new DeploymentWrapper(rootSite);
			publishingPage = deploymentWrapper.CreateVariantPage(this, targetArea, firstPart, pageLayoutName, title, description, enforceMajorVersion, out webToClose, targetAreaAvailablePageLayouts);
			List<VariationCreateUpdateError> list = ((lroLogger != null) ? new List<VariationCreateUpdateError>() : null);
			publishingPage.PropagateNewNavigationTermsFromPage(this, list);
			publishingPage.FixupNavigationPropertiesForVariation(this, list);
			if (lroLogger != null)
			{
				foreach (VariationCreateUpdateError item in list)
				{
					lroLogger.AddError(item.ErrorMessage);
				}
			}
			lroLogger?.AddSuccess(Resources.GetFormattedString("VariationSuccessfulPageCreationText", publishingPage.Name, targetArea.Url));
			if (cvs.SendNotificationEmail && !isCreateHierarchies)
			{
				if (string.IsNullOrEmpty(varlabel.Owners) && (targetArea.DefaultPage == null || targetArea.DefaultPage.Item == null))
				{
					ULS.SendTraceTag(1668952676u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "PublishingPage::CreateVariationInner(): page = '{0}', varlabel = '{1}'. Fail to send a success email because the default page on the target web '{2}' is null.", Uri.ToString(), varlabel.Title, targetArea.Url);
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnFailedSendSuccessEmail, cvs.SiteCompatibilityLevel, Uri.ToString(), varlabel.Title, targetArea.Url);
					throw new VariationsOperationException(variationCreateUpdateError);
				}
				VariationsEmail.SendPageSuccessEmail(cvs, publishingPage, VariationsEmail.SyncOrCreate.Create);
			}
			result = publishingPage.Uri;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(1651914084u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' catches SPException.", Uri.ToString(), varlabel.Title);
			flag = true;
			if (cvs.SiteCompatibilityLevel < 15)
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
				variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, Uri.ToString()) + " " + ((Exception)(object)ex2).Message;
			}
			else
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnUnknownException, cvs.SiteCompatibilityLevel, Uri.ToString(), varlabel.Title);
			}
			throw new VariationsOperationException(variationCreateUpdateError);
		}
		finally
		{
			if (flag && cvs.SendNotificationEmail && !isCreateHierarchies)
			{
				VariationsEmail.SendPageSynchronizationFailureEmail(cvs, VariationCreateUpdateError.Type.NonVariationsException, this, publishingPage);
			}
			if (webToClose != null)
			{
				webToClose.Close();
			}
			if (flag2)
			{
				targetArea?.Close();
			}
		}
		ULS.SendTraceTag(926442871u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' .", Uri.ToString(), varlabel.Title);
		return result;
	}

	private VariationCreateUpdateError IsValidPageFile(string itemUrl, VariationLabel varlabel, bool enforceMajorVersion, int siteCompatibilityLevel)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		SPFile val = null;
		int num = 0;
		VariationCreateUpdateError variationCreateUpdateError = null;
		try
		{
			val = ((base.ListItem != null) ? base.ListItem.File : null);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(74706u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.High, "PublishingWeb::IsValidVariationSource(): source page does not exist, page is '{0}'. ", itemUrl);
			if (siteCompatibilityLevel < 15)
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageNotExists);
				variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, itemUrl) + " " + Resources.GetString("ErrorCreateVariationPageSourcePageNotExist");
			}
			else
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageNotExists, siteCompatibilityLevel, itemUrl);
			}
			val = null;
		}
		if (val != null)
		{
			num = val.MajorVersion;
			if ((int)val.CheckOutType != 2)
			{
				ULS.SendTraceTag(1702131252u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Skipping because the Source PublishingPage is Checked out by {2}.", itemUrl, varlabel.Title, ((SPPrincipal)val.CheckedOutByUser).LoginName);
				variationCreateUpdateError = ((siteCompatibilityLevel >= 15) ? new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsCheckedOut, siteCompatibilityLevel, itemUrl) : new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsCheckedOut));
				bool flag = false;
			}
			else if (enforceMajorVersion && num <= 0)
			{
				ULS.SendTraceTag(74707u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Skipping because the Source PublishingPage has no major version.", itemUrl, varlabel.Title);
				variationCreateUpdateError = ((siteCompatibilityLevel >= 15) ? new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsUnpublished, siteCompatibilityLevel, itemUrl) : new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsUnpublished));
			}
		}
		return variationCreateUpdateError;
	}

	internal VariationCreateUpdateError IsValidVariationSource(VariationLabel varlabel, bool overrideStopUpdate, bool isCreateHierarchies, bool enforceMajorVersion, bool skipIdentityTargetConflictChecks, bool stopAutoSpawnAfterDelete)
	{
		//IL_040b: Expected O, but got Unknown
		SPWeb web = base.PublishingWeb.Web;
		int compatibilityLevel = web.Site.CompatibilityLevel;
		string text = SPUtility.ConcatUrls(web.Url, base.ListItem.Url);
		VariationCreateUpdateError variationCreateUpdateError = IsValidPageFile(text, varlabel, enforceMajorVersion, compatibilityLevel);
		if (variationCreateUpdateError != null)
		{
			return variationCreateUpdateError;
		}
		try
		{
			if (!isCreateHierarchies && !IsInVariationSourceHierarchy)
			{
				ULS.SendTraceTag(926442866u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . PublishingPage is not in SourceHierarchy.", text, varlabel.Title);
				if (compatibilityLevel < 15)
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestNotInSourceHierarchy);
					variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, text) + " " + Resources.GetString("ErrorCreateVariationPageNotSourceHierarchy");
				}
				else
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestNotInSourceHierarchy, compatibilityLevel, text);
				}
				return variationCreateUpdateError;
			}
			if (IsOnHold)
			{
				ULS.SendTraceTag(1681088825u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Source PublishingPage is On Hold.", text, varlabel.Title);
				if (compatibilityLevel < 15)
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageOnHold);
					variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, text) + " " + Resources.GetString("ErrorCreateVariationPageSourcePageOnHold");
				}
				else
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestNotInSourceHierarchy, compatibilityLevel, varlabel.Title, text);
				}
				return variationCreateUpdateError;
			}
			if (IsRecord)
			{
				ULS.SendTraceTag(1681088865u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Source PublishingPage is a Record.", text, varlabel.Title);
				if (compatibilityLevel < 15)
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsRecord);
					variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, text) + " " + Resources.GetString("ErrorCreateVariationPageSourcePageIsRecord");
				}
				else
				{
					variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnSourcePageIsRecord, compatibilityLevel, varlabel.Title, text);
				}
				return variationCreateUpdateError;
			}
			if (!skipIdentityTargetConflictChecks)
			{
				if (LocationLabel.Title.Equals(varlabel.Title, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(926442867u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Early termination because the requested Variant label is the same label of the current PublishingPage.", text, varlabel.Title);
					if (compatibilityLevel < 15)
					{
						variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestSameLabel);
						variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, text) + " " + Resources.GetString("ErrorCreateVariationPageSameLabel");
					}
					else
					{
						variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnRequestSameLabel, compatibilityLevel, text);
					}
					return variationCreateUpdateError;
				}
				string variationUrl = GetVariationUrl(varlabel);
				if (!string.IsNullOrEmpty(variationUrl))
				{
					ULS.SendTraceTag(926442868u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' . Early termination because the Variant PublishingPage already exists.", text, varlabel.Title);
					if (compatibilityLevel < 15)
					{
						variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTargetPageExists);
						variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("ErrorVariationTargetPageExists", variationUrl);
					}
					else
					{
						variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTargetPageExists, compatibilityLevel, variationUrl, text, varlabel.Title);
					}
					return variationCreateUpdateError;
				}
			}
			if (!isCreateHierarchies)
			{
				string refVariationPageUrl = null;
				if (stopAutoSpawnAfterDelete && !overrideStopUpdate && IsVariantDeleted(varlabel, ref refVariationPageUrl))
				{
					ULS.SendTraceTag(926442869u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "End PublishingPage::CreateVariationInner(), page = '{0}', varlabel = '{1}' . Early termination because the Variant PublishingPage was deleted and Variation Settings stops spawning.", text, varlabel.Title);
					return new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTargetPageDeletedAndStopSpawn);
				}
			}
			variationCreateUpdateError = null;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(74708u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' catches SPException.", text, varlabel.Title);
			if (compatibilityLevel < 15)
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.NonVariationsException);
				variationCreateUpdateError.ErrorMessage = Resources.GetFormattedString("VariationFailedPageCreationText", varlabel.Title, text) + " " + ((Exception)(object)ex2).Message;
			}
			else
			{
				variationCreateUpdateError = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnUnknownException, compatibilityLevel, text, varlabel.Title);
			}
			return variationCreateUpdateError;
		}
		ULS.SendTraceTag(74709u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "End PublishingPage::IsValidVariationSource(), page = '{0}', varlabel = '{1}' .", text, varlabel.Title);
		return variationCreateUpdateError;
	}

	internal string GetContactEmail()
	{
		if (Contact != null && !string.IsNullOrEmpty(Contact.Email))
		{
			return Contact.Email;
		}
		if (!string.IsNullOrEmpty(LocalContactEmail))
		{
			return LocalContactEmail;
		}
		if (LastModifiedBy != null && !string.IsNullOrEmpty(LastModifiedBy.Email))
		{
			return LastModifiedBy.Email;
		}
		return null;
	}

	internal static string GetContactEmailOnListItem(SPListItem item)
	{
		string text = string.Empty;
		if (item != null)
		{
			SPUser val = null;
			try
			{
				val = CommonUtilities.GetUserFieldValue(item, FieldId.Contact);
			}
			catch (ArgumentException)
			{
			}
			catch (SPException)
			{
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(1731225457u, ULSCat.msoulscat_CMS_Publishing, ex3, "PublishingPage::GetContactEmailOnListItem, try to get field value of Contact on the ListItem.");
			}
			if (val != null && !string.IsNullOrEmpty(val.Email))
			{
				text = val.Email;
			}
			else
			{
				try
				{
					text = CommonUtilities.GetTextFieldValue(item, FieldId.LocalContactEmail);
				}
				catch (ArgumentException)
				{
				}
				catch (Exception ex5)
				{
					ULS.SendExceptionTag(1731225458u, ULSCat.msoulscat_CMS_Publishing, ex5, "PublishingPage::GetContactEmailOnListItem, try to get field value of LocalContactEmail on the ListItem.");
				}
				if (string.IsNullOrEmpty(text))
				{
					SPUser val2 = null;
					try
					{
						val2 = CommonUtilities.GetUserFieldValue(item, FieldId.LastModifiedBy);
					}
					catch (ArgumentException)
					{
					}
					catch (SPException)
					{
					}
					catch (Exception ex8)
					{
						ULS.SendExceptionTag(1731225459u, ULSCat.msoulscat_CMS_Publishing, ex8, "PublishingPage::GetContactEmailOnListItem, try to get field value of LastModifiedBy on the ListItem.");
					}
					if (val2 != null && !string.IsNullOrEmpty(val2.Email))
					{
						text = val2.Email;
					}
				}
			}
		}
		return text;
	}

	private PageLayout GetCreateVariationLayout(string varLabelTitleToMatch)
	{
		if (Layout != null)
		{
			SPContentType associatedContentType = Layout.AssociatedContentType;
			PublishingSite publishingSite = new PublishingSite(base.PublishingWeb.Web.Site);
			PageLayoutCollection pageLayouts = publishingSite.GetPageLayouts(associatedContentType, excludeObsolete: true);
			foreach (PageLayout item in pageLayouts)
			{
				string textFieldValue = CommonUtilities.GetTextFieldValue(item.ListItem, FieldId.AssociatedVariations);
				string[] array = textFieldValue.Split(',');
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (string.Compare(text.Trim(), varLabelTitleToMatch, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return item;
					}
				}
			}
		}
		return Layout;
	}

	private static string HandleFixUpLinksForVariationListItems(SPListItem linkedItem, PublishingWeb correspondingPubWeb, PublishingWeb parentWeb)
	{
		string result = string.Empty;
		SPList parentList = linkedItem.ParentList;
		MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(parentList);
		if (multiLingualResourceList.MultiLingualResource)
		{
			PublishingPage publishingPage = TryGetPublishingPage(linkedItem);
			if (publishingPage != null)
			{
				PublishingPage variation = publishingPage.GetVariation(parentWeb.Label);
				if (variation != null)
				{
					result = CommonUtilities.GetServerRelativeUrlForListItem(variation.ListItem);
				}
			}
			else
			{
				SPList variation2 = multiLingualResourceList.GetVariation(correspondingPubWeb, parentWeb.Label);
				if (variation2 != null)
				{
					Guid peerItemId = MultiLingualResourceList.GetPeerItemId(linkedItem, variation2);
					SPListItem val = null;
					try
					{
						val = variation2.GetItemByUniqueId(peerItemId);
					}
					catch (ArgumentException)
					{
					}
					if (val != null)
					{
						result = CommonUtilities.GetServerRelativeUrlForListItem(val);
					}
				}
			}
		}
		return result;
	}

	private static string HandleFixUpLinksForVariationLists(object linkedObj, SPWeb linkedWeb, PublishingWeb correspondingPubWeb, PublishingWeb parentWeb)
	{
		string result = string.Empty;
		SPFolder val = (SPFolder)((linkedObj is SPFolder) ? linkedObj : null);
		if (val == null)
		{
			SPFile val2 = (SPFile)((linkedObj is SPFile) ? linkedObj : null);
			val = val2.ParentFolder;
		}
		if (val != null)
		{
			if (!val.ParentListId.Equals(Guid.Empty))
			{
				SPList val3 = linkedWeb.Lists[val.ParentListId];
				if (val3 != null)
				{
					MultiLingualResourceList multiLingualResourceList = new MultiLingualResourceList(val3);
					if (multiLingualResourceList.MultiLingualResource)
					{
						SPList variation = multiLingualResourceList.GetVariation(correspondingPubWeb, parentWeb.Label);
						if (variation != null)
						{
							result = variation.RootFolder.ServerRelativeUrl;
						}
					}
				}
			}
			else
			{
				result = correspondingPubWeb.Url;
			}
		}
		return result;
	}

	internal bool FixUpLinksForVariation(string variationSourceRootAbsoluteUrl, PublishingWeb parentWeb, PublishingWeb sourcePubWeb)
	{
		CommonUtilities.ConfirmNotNull(parentWeb, "parentWeb");
		CommonUtilities.ConfirmNotNull(sourcePubWeb, "targetPubWeb");
		string serverRelativeUrlFromFullUrl = CommonUtilities.GetServerRelativeUrlFromFullUrl(variationSourceRootAbsoluteUrl);
		string serverRelativeUrl = sourcePubWeb.Web.ServerRelativeUrl;
		string serverRelativeUrl2 = parentWeb.Web.ServerRelativeUrl;
		if (string.IsNullOrEmpty(serverRelativeUrl) || string.IsNullOrEmpty(serverRelativeUrl2) || base.ListItem == null)
		{
			ULS.SendTraceTag(74710u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "FixUpLinksForVariation(): Links were not fixed up because of null parameters");
			return false;
		}
		string url = base.ListItem.Url;
		bool flag = false;
		SPLinkCollection forwardLinks = base.ListItem.ForwardLinks;
		if (forwardLinks == null || ((SPBaseCollection)forwardLinks).Count <= 0)
		{
			return flag;
		}
		FixUpFurlLinksForVariation(parentWeb, sourcePubWeb);
		checked
		{
			for (int num = ((SPBaseCollection)forwardLinks).Count - 1; num >= 0; num--)
			{
				SPLink val = forwardLinks[num];
				_ = val.WebId;
				if (val.WebId != Guid.Empty && !string.IsNullOrEmpty(val.ServerRelativeUrl) && val.ServerRelativeUrl.StartsWith(serverRelativeUrlFromFullUrl, StringComparison.OrdinalIgnoreCase))
				{
					string text = string.Empty;
					SPWeb val2 = parentWeb.Web.Site.OpenWeb(val.WebId);
					try
					{
						PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val2);
						if (publishingWeb != null)
						{
							PublishingWeb variation = publishingWeb.GetVariation(parentWeb.Label);
							if (variation != null)
							{
								object obj = val2.GetObject(val.ServerRelativeUrl);
								SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
								text = ((val3 == null) ? HandleFixUpLinksForVariationLists(obj, val2, variation, parentWeb) : HandleFixUpLinksForVariationListItems(val3, variation, parentWeb));
							}
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(74712u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixUpLinksForVariation(): Deploying item {0}: Fixing up link {1}", url, val.ServerRelativeUrl);
						if (!flag)
						{
							flag = true;
						}
						base.ListItem.ReplaceLink(val.ServerRelativeUrl, text);
						ULS.SendTraceTag(74713u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixUpLinksForVariation(): Deploying item {0}: link {1} was fixed up with {2}", url, val.ServerRelativeUrl, text);
					}
					else
					{
						ULS.SendTraceTag(1897113u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixUpLinksForVariation(): Deploying item {0}: link {1} was not fixed up to point to target because no corresponding entries were found", url, val.ServerRelativeUrl);
					}
				}
			}
			return flag;
		}
	}

	internal void FixUpFurlLinksForVariation(PublishingWeb targetWeb, PublishingWeb sourceWeb)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		string url = base.ListItem.Url;
		ULS.SendTraceTag(1382492u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixUpLinksForVariation(): Deploying item {0}: Fixing up friendly URLs", url);
		TaxonomyNavigation.ForceCheckForTaxonomyChanges(sourceWeb.Web);
		SPFieldCollection fields = ((SPItem)base.ListItem).Fields;
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if (!val.TypeAsString.Equals("HTML"))
			{
				continue;
			}
			object obj = base.ListItem[val.Id];
			string text = obj as string;
			if (!string.IsNullOrEmpty(text))
			{
				text = TaxonomyNavUrlFixup.RewriteUrlsInHtml(text, (string sourceUrl) => ChangeFixupUrl(sourceUrl, sourceWeb, targetWeb));
				val.ParseAndSetValue(base.ListItem, text);
			}
		}
		base.ListItem.SystemUpdate();
	}

	internal static string ChangeFixupUrl(string sourceUrl, PublishingWeb sourceArea, PublishingWeb targetArea)
	{
		if (!TaxonomyNavUrlFixup.TryParseFixupUrl(sourceUrl, out var webId, out var termSetId, out var termId, out var remainingUrlSegments, out var queryString))
		{
			return sourceUrl;
		}
		if (remainingUrlSegments != null && remainingUrlSegments.Length > 0)
		{
			return sourceUrl;
		}
		SPSite site = sourceArea.Web.Site;
		CachedAreaLookupBase cachedAreaLookupBase = null;
		CachedAreaLookupBase cachedAreaLookupBase2;
		if (webId == sourceArea.Web.ID)
		{
			cachedAreaLookupBase2 = new CachedAreaLookupBase(sourceArea.Web);
			cachedAreaLookupBase = new CachedAreaLookupBase(targetArea.Web);
		}
		else
		{
			cachedAreaLookupBase2 = new CachedAreaLookupBase(site, webId);
		}
		ICachedArea cachedAreaOrNull = cachedAreaLookupBase2.GetCachedAreaOrNull();
		if (cachedAreaOrNull == null || !cachedAreaOrNull.IsMarkedAsInVariationSourceHierarchy)
		{
			return sourceUrl;
		}
		if (cachedAreaLookupBase == null)
		{
			if (!VariationsPropagationHelpers.TryGetVariationCachedArea(site, cachedAreaOrNull, targetArea.Label, out var variation))
			{
				return sourceUrl;
			}
			cachedAreaLookupBase = new CachedAreaLookupBase(site, variation);
		}
		if (!VariationsPropagationHelpers.TryGetTargetNavigationTermSetAndWebId(termId, cachedAreaLookupBase2, termSetId, cachedAreaLookupBase, out var targetTermSetId, out var targetWebId))
		{
			return sourceUrl;
		}
		string text = TaxonomyNavUrlFixup.CreateFixupUrl(site, targetWebId, targetTermSetId, termId, queryString, remainingUrlSegments);
		ULS.SendTraceTag(1382493u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "FixUpLinksForVariation(): Link {0} was fixed up with {1}", sourceUrl, text);
		return text;
	}

	internal bool FixWebPartUrlsForVariation()
	{
		//IL_0189: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		SPLimitedWebPartManager val = null;
		bool result = false;
		try
		{
			SPListItem val2 = base.ListItem;
			if (val2 != null && ((SPItem)val2).ID != 0)
			{
				SPFile file = val2.File;
				if (file != null)
				{
					string url = file.Url;
					bool flag = false;
					while (true)
					{
						IL_0034:
						val = val2.Web.GetLimitedWebPartManager(val2.Url, PersonalizationScope.Shared);
						foreach (WebPart item in (ReadOnlyCollectionBase)(object)val.WebParts)
						{
							if (!(item is IWebPartVariationUpdate webPartVariationUpdate))
							{
								continue;
							}
							if (!flag && (int)file.CheckOutType == 2)
							{
								flag = true;
								file.CheckOut();
								ULS.SendTraceTag(942831973u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Variation WebPart Fixup: The page {0} was checked out for WebPart updates.", url);
								if (val.Web != null)
								{
									val.Web.Close();
								}
								val.Dispose();
								goto IL_0034;
							}
							PublishingWeb publishingWeb = base.PublishingWeb;
							webPartVariationUpdate.Update(publishingWeb);
							val.SaveChanges(item);
							result = true;
							ULS.SendTraceTag(942831974u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Variation WebPart Fixup: The WebPart [{0}, {1}] on page {2} was updated.", item.ID, item.Title, url);
						}
						break;
					}
					if (flag)
					{
						file.CheckIn(Resources.GetString("VariationWebPartUpdateCheckin"));
						ULS.SendTraceTag(942831975u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Variation WebPart Fixup: The page {0} was checked in after WebPart updates.", url);
					}
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(942831976u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Variation WebPart Fixup: An SPException was thrown.  Message: {0}", ((Exception)(object)ex2).Message);
			ULS.SendTraceTag(942831977u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Variation WebPart Fixup: Stack Trace: {0}", ((Exception)(object)ex2).StackTrace);
		}
		finally
		{
			if (val != null)
			{
				if (val.Web != null)
				{
					val.Web.Close();
				}
				val.Dispose();
			}
		}
		return result;
	}

	internal bool PropagateNewNavigationTermsFromPage(PublishingPage sourcePage, List<VariationCreateUpdateError> errors = null)
	{
		CommonUtilities.ConfirmNotNull(sourcePage, "sourcePage");
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets = sourcePage.PublishingWeb.GetCachedNavigationTermSets(includeInheritedSettings: true, updateTaxonomyCache: true);
		Dictionary<string, NavigationTermSet> dictionary = ((cachedNavigationTermSets != null && cachedNavigationTermSets.Count != 0) ? base.PublishingWeb.GetCachedNavigationTermSets(includeInheritedSettings: true) : null);
		VariationsPropagationHelpers.RemoveCommonTermSets(cachedNavigationTermSets, dictionary);
		if (cachedNavigationTermSets != null && cachedNavigationTermSets.Count == 0)
		{
			dictionary = null;
		}
		if (dictionary != null && dictionary.Count != 0)
		{
			Dictionary<Guid, NavigationTermSetLookup> termSetLookups = new Dictionary<Guid, NavigationTermSetLookup>();
			return PropagateNewNavigationTermsFromPage(sourcePage, cachedNavigationTermSets, dictionary, termSetLookups, errors);
		}
		return false;
	}

	internal bool PropagateNewNavigationTermsFromPage(PublishingPage sourcePage, Dictionary<string, NavigationTermSet> sourceTermSets, Dictionary<string, NavigationTermSet> targetTermSets, Dictionary<Guid, NavigationTermSetLookup> termSetLookups, List<VariationCreateUpdateError> errors = null)
	{
		CommonUtilities.ConfirmNotNull(sourcePage, "sourcePage");
		CommonUtilities.ConfirmNotNull(termSetLookups, "termSetLookups");
		if (sourceTermSets == null || sourceTermSets.Count == 0 || targetTermSets == null || targetTermSets.Count == 0)
		{
			return false;
		}
		bool flag = false;
		Dictionary<Guid, List<Guid>> propagatedNavigationTerms = GetPropagatedNavigationTerms();
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(base.PublishingWeb.Web);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			using (TaxonomyNavigation.BeginReaderElevationForTermStores(taxonomySession))
			{
				foreach (KeyValuePair<string, NavigationTermSet> sourceTermSet in sourceTermSets)
				{
					NavigationTermSet value = sourceTermSet.Value;
					if (value == null || !targetTermSets.TryGetValue(sourceTermSet.Key, out var value2) || value2 == null)
					{
						continue;
					}
					TermSet taxonomyTermSet = value2.GetTaxonomyTermSet(taxonomySession);
					if (taxonomyTermSet == null)
					{
						continue;
					}
					NavigationTermSetLookup navigationTermSetLookup = RetrieveOrCreateLookup(value, termSetLookups);
					List<NavigationTerm> list = navigationTermSetLookup.FindTermsForListItem(sourcePage.ListItem);
					if (list == null || list.Count == 0)
					{
						continue;
					}
					if (!propagatedNavigationTerms.ContainsKey(value2.Id))
					{
						propagatedNavigationTerms.Add(value2.Id, new List<Guid>());
					}
					List<Guid> list2 = propagatedNavigationTerms[value2.Id];
					int count = list2.Count;
					NavigationTermSetLookup navigationTermSetLookup2 = RetrieveOrCreateLookup(value2, termSetLookups);
					List<NavigationTerm> list3 = navigationTermSetLookup2.FindTermsForListItem(base.ListItem);
					if (list3 == null)
					{
						list3 = new List<NavigationTerm>();
					}
					List<NavigationTerm> list4 = SelectNewNavigationTerms(list, list3, list2);
					if (list4 != null && list4.Count != 0)
					{
						try
						{
							foreach (NavigationTerm item2 in list4)
							{
								PropagateNavigationTerm(item2.GetTaxonomyTerm(taxonomySession), taxonomyTermSet, list2, errors);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1364169u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PropagateNewNavigationTerms: Navigation propagation for page {0} failed due to unexpected term store exception: {1}.", Url, ex);
							if (CommonUtilities.IsFatalException(ex))
							{
								throw;
							}
							if (errors != null)
							{
								VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTermStoreOperationException, base.PublishingWeb.Web.Site.CompatibilityLevel, Url, ex.Message);
								errors.Add(item);
							}
						}
					}
					if (count != list2.Count)
					{
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			SetPropagatedNavigationTerms(propagatedNavigationTerms);
			base.ListItem.SystemUpdate();
		}
		return flag;
	}

	internal void FixupNavigationPropertiesForVariation(PublishingPage sourcePage, List<VariationCreateUpdateError> errors = null)
	{
		CommonUtilities.ConfirmNotNull(sourcePage, "sourcePage");
		Dictionary<string, NavigationTermSet> cachedNavigationTermSets = sourcePage.PublishingWeb.GetCachedNavigationTermSets(includeInheritedSettings: true, updateTaxonomyCache: true);
		Dictionary<string, NavigationTermSet> dictionary = null;
		IDisposable disposable = null;
		try
		{
			if (cachedNavigationTermSets != null && cachedNavigationTermSets.Count != 0)
			{
				TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(base.PublishingWeb.Web);
				disposable = TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession);
				dictionary = base.PublishingWeb.GetEditableNavigationTermSets(includeInheritedSettings: true, taxonomySession);
			}
			VariationsPropagationHelpers.RemoveCommonTermSets(cachedNavigationTermSets, dictionary);
			if (cachedNavigationTermSets != null && cachedNavigationTermSets.Count == 0)
			{
				dictionary = null;
			}
			if (dictionary != null && dictionary.Count != 0)
			{
				Dictionary<Guid, NavigationTermSetLookup> termSetLookups = new Dictionary<Guid, NavigationTermSetLookup>();
				FixupNavigationPropertiesForVariation(sourcePage, cachedNavigationTermSets, dictionary, termSetLookups, errors);
			}
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	internal void FixupNavigationPropertiesForVariation(PublishingPage sourcePage, Dictionary<string, NavigationTermSet> sourceTermSets, Dictionary<string, NavigationTermSet> targetTermSets, Dictionary<Guid, NavigationTermSetLookup> termSetLookups, List<VariationCreateUpdateError> errors = null)
	{
		CommonUtilities.ConfirmNotNull(sourcePage, "sourcePage");
		CommonUtilities.ConfirmNotNull(termSetLookups, "termSetLookups");
		if (sourceTermSets == null || sourceTermSets.Count == 0 || targetTermSets == null || targetTermSets.Count == 0)
		{
			return;
		}
		Dictionary<Guid, List<Guid>> propagatedNavigationTerms = GetPropagatedNavigationTerms();
		TaxonomySession taxonomySession = TaxonomyNavigation.CreateTaxonomySessionForEdit(base.PublishingWeb.Web);
		using (TaxonomyNavigation.BeginElevationIfAuthorized(taxonomySession))
		{
			foreach (KeyValuePair<string, NavigationTermSet> targetTermSet in targetTermSets)
			{
				NavigationTermSet value = targetTermSet.Value;
				if (value == null || !sourceTermSets.TryGetValue(targetTermSet.Key, out var value2) || value2 == null)
				{
					continue;
				}
				TermSet taxonomyTermSet = value.GetTaxonomyTermSet(taxonomySession);
				if (taxonomyTermSet == null)
				{
					continue;
				}
				NavigationTermSetLookup navigationTermSetLookup = RetrieveOrCreateLookup(value2, termSetLookups);
				NavigationTermSetLookup navigationTermSetLookup2 = RetrieveOrCreateLookup(value, termSetLookups);
				propagatedNavigationTerms.TryGetValue(value.Id, out var value3);
				Dictionary<string, string> previousResults = new Dictionary<string, string>();
				try
				{
					if (value3 != null)
					{
						foreach (Guid item2 in value3)
						{
							NavigationTerm navigationTerm = navigationTermSetLookup.FindTermForId(item2);
							if (navigationTerm != null)
							{
								NavigationTerm navigationTerm2 = navigationTermSetLookup2.FindTermForId(item2);
								if (navigationTerm2 != null)
								{
									VariationsPropagationHelpers.FixupNavigationPropertiesForVariation(navigationTerm, navigationTerm2, sourcePage.PublishingWeb, base.PublishingWeb, previousResults);
								}
							}
						}
					}
					List<NavigationTerm> list = navigationTermSetLookup2.FindTermsForPropertyItem(sourcePage.ListItem);
					List<NavigationTerm> list2 = navigationTermSetLookup.FindTermsForPropertyItem(sourcePage.ListItem);
					if (list2 != null)
					{
						if (list == null)
						{
							list = new List<NavigationTerm>();
						}
						foreach (NavigationTerm item3 in list2)
						{
							NavigationTerm navigationTerm3 = navigationTermSetLookup2.FindTermForId(item3.Id);
							if (navigationTerm3 != null && !list.Contains(navigationTerm3))
							{
								list.Add(navigationTerm3);
							}
						}
					}
					if (list == null)
					{
						continue;
					}
					foreach (NavigationTerm item4 in list)
					{
						NavigationTerm navigationTerm4 = navigationTermSetLookup.FindTermForId(item4.Id);
						if (navigationTerm4 != null)
						{
							VariationsPropagationHelpers.FixupNavigationPropertiesForVariation(navigationTerm4, item4, sourcePage.PublishingWeb, base.PublishingWeb, previousResults);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1364170u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "FixupNavigationPropertiesForVariation: Navigation propagation for page {0} failed due to unexpected term store exception: {1}.", Url, ex);
					if (CommonUtilities.IsFatalException(ex))
					{
						throw;
					}
					if (errors != null)
					{
						VariationCreateUpdateError item = new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTermStoreOperationException, base.PublishingWeb.Web.Site.CompatibilityLevel, Url, ex.Message);
						errors.Add(item);
					}
				}
			}
		}
	}

	private static NavigationTermSetLookup RetrieveOrCreateLookup(NavigationTermSet termSet, Dictionary<Guid, NavigationTermSetLookup> lookups)
	{
		CommonUtilities.ConfirmNotNull(termSet, "termSet");
		CommonUtilities.ConfirmNotNull(lookups, "lookups");
		if (!lookups.TryGetValue(termSet.Id, out var value))
		{
			value = new NavigationTermSetLookup(termSet);
			lookups.Add(termSet.Id, value);
		}
		return value;
	}

	private static List<NavigationTerm> SelectNewNavigationTerms(List<NavigationTerm> sourceTerms, List<NavigationTerm> targetTerms, List<Guid> propagatedTerms)
	{
		CommonUtilities.ConfirmNotNull(sourceTerms, "sourceTerms");
		CommonUtilities.ConfirmNotNull(targetTerms, "targetTerms");
		CommonUtilities.ConfirmNotNull(propagatedTerms, "propagatedTerms");
		Dictionary<Guid, NavigationTerm> dictionary = new Dictionary<Guid, NavigationTerm>();
		foreach (NavigationTerm targetTerm in targetTerms)
		{
			if (!dictionary.ContainsKey(targetTerm.Id))
			{
				dictionary.Add(targetTerm.Id, targetTerm);
			}
		}
		List<NavigationTerm> list = new List<NavigationTerm>();
		foreach (NavigationTerm sourceTerm in sourceTerms)
		{
			if (!propagatedTerms.Contains(sourceTerm.Id))
			{
				if (dictionary.ContainsKey(sourceTerm.Id))
				{
					propagatedTerms.Add(sourceTerm.Id);
				}
				else
				{
					list.Add(sourceTerm);
				}
			}
		}
		return list;
	}

	private Term PropagateNavigationTerm(Term sourceTerm, TermSet targetTermSet, List<Guid> propagatedTerms, List<VariationCreateUpdateError> errors = null)
	{
		CommonUtilities.ConfirmNotNull(targetTermSet, "targetTermSet");
		CommonUtilities.ConfirmNotNull(propagatedTerms, "propagatedTerms");
		if (sourceTerm == null)
		{
			return null;
		}
		Term term = targetTermSet.GetTerm(sourceTerm.Id);
		if (term != null)
		{
			ULS.SendTraceTag(1364171u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PropagateNavigationTerm: Attempted to propagate term {0} ({1}) to term set {2} ({3}), but term already exists.", sourceTerm.Name, sourceTerm.Id, targetTermSet.Name, targetTermSet.Id);
			return term;
		}
		if (sourceTerm.IsPinned && sourceTerm.Parent != null && sourceTerm.Parent.IsPinned)
		{
			ULS.SendTraceTag(1364172u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PropagateNavigationTerm: Skipping propagation for term {0} ({1}) to term set {2} ({3}), because it is pinned and not the root of the pinned tree.", sourceTerm.Name, sourceTerm.Id, targetTermSet.Name, targetTermSet.Id);
			return term;
		}
		Term parent = sourceTerm.Parent;
		Term term2 = null;
		while (parent != null && term2 == null)
		{
			term2 = targetTermSet.GetTerm(parent.Id);
			parent = parent.Parent;
		}
		Dictionary<Guid, Term> dictionary = new Dictionary<Guid, Term>();
		for (Term term3 = term2; term3 != null; term3 = term3.Parent)
		{
			dictionary.Add(term3.Id, term3);
		}
		TermSetItem termSetItem = term2;
		if (termSetItem == null)
		{
			termSetItem = targetTermSet;
		}
		term = VariationsPropagationHelpers.ReuseNavigationTerm(sourceTerm, termSetItem, delegate(VariationCreateUpdateError.Type errorType)
		{
			if (errors != null)
			{
				errors.Add(new VariationCreateUpdateError(errorType, base.PublishingWeb.Web.Site.CompatibilityLevel, sourceTerm.Name, Url));
			}
		});
		if (term != null)
		{
			targetTermSet.TermStore.CommitAll();
			propagatedTerms.Add(term.Id);
			foreach (Term term5 in sourceTerm.Terms)
			{
				Term term4 = targetTermSet.GetTerm(term5.Id);
				if (term4 == null || (term4.Parent != null && !dictionary.ContainsKey(term4.Parent.Id)) || (term4.Parent != null && term4.Parent.IsPinned))
				{
					continue;
				}
				if (VariationsPropagationHelpers.AreDefaultLabelsUniqueInParent(term, term4))
				{
					ULS.SendTraceTag(1364173u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PropagateNavigationTerm: Moving child term {0} ({1}) under new term {2} ({3}).", term4.Name, term4.Id, term.Name, term.Id);
					term4.Move(term);
					targetTermSet.TermStore.CommitAll();
					continue;
				}
				ULS.SendTraceTag(1364174u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "PropagateNavigationTerm: Child term {0} ({1}) could not be moved under new term {2} ({3}) due to naming conflict.", term4.Name, term4.Id, term.Name, term.Id);
				if (errors != null)
				{
					errors.Add(new VariationCreateUpdateError(VariationCreateUpdateError.Type.PageSpawnTermMoveNamingConflict, base.PublishingWeb.Web.Site.CompatibilityLevel, sourceTerm.Name, Url, term4.Name));
				}
			}
		}
		return term;
	}

	private static TimeSpan GetTimeSpanFromIntervalUnit(int interval, IntervalUnit unit)
	{
		DateTime minValue = DateTime.MinValue;
		DateTime dateTime = minValue;
		switch (unit)
		{
		case IntervalUnit.Day:
			dateTime = dateTime.AddDays(interval);
			break;
		case IntervalUnit.Week:
			dateTime = dateTime.AddDays(checked(interval * 7));
			break;
		case IntervalUnit.Month:
			dateTime = dateTime.AddMonths(interval);
			break;
		case IntervalUnit.Year:
			dateTime = dateTime.AddYears(interval);
			break;
		}
		return dateTime - minValue;
	}

	static PublishingPage()
	{
		checked
		{
			MaximumPageNameLength = 128 - ".aspx".Length;
			MaximumPageNameTokenLength = MaximumPageNameLength - 9;
			PageEncoder = new UTF8Encoding();
		}
	}
}
