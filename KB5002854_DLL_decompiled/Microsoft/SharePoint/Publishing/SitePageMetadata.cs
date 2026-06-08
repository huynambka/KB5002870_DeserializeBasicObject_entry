using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SitePageMetadata", ServerTypeId = "{47B3A86A-7F8A-4AF8-8D31-C6064B62E03B}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SitePageMetadata
{
	private const long FileTimeMinValueToTicksUtc = 504911232000000000L;

	private const long TicksPerDay = 864000000000L;

	internal const string PromotedStateFieldName = "PromotedState";

	internal const string FirstPublishedDateFieldName = "FirstPublishedDate";

	internal static readonly Guid PromotedStateFieldId = new Guid("{F5AD16A2-85BE-46B2-B5F0-2BB8B4A5074A}");

	internal static readonly Guid FirstPublishedDateFieldId = new Guid("{C84F8697-331E-457D-884A-C4FB8F30EA74}");

	internal readonly SPListItemVersion ListItemVersion;

	private SPListItem listItem;

	internal string newTitle;

	internal bool updateNeeded;

	[ClientCallable(IsBeta = true)]
	[PoundPercentUnsafe("Use Path instead", "3A76052C-A2A9-40C9-A35A-8153ECE3F32F")]
	[SuppressPoundPercentUnsafeRef(new string[] { "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	internal string Url => ListItem.Url;

	[ClientCallable(IsBeta = true)]
	internal SPResourcePath Path => ListItem.Path;

	[ClientCallable(IsBeta = true)]
	internal DateTime Modified => listItem.File.TimeLastModified;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal string ModifiedRelativeTime => GetRelativeDateTimeJavaScriptString(Modified);

	[ClientCallable(IsBeta = true)]
	[SuppressPoundPercentUnsafeRef(new string[] { "75e6afcb-c3c8-46ca-b73a-22d40f900486" })]
	internal bool IsWebWelcomePage
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected O, but got Unknown
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
			try
			{
				return string.Compare(SPContext.Current.Web.RootFolder.WelcomePage, Url, StringComparison.OrdinalIgnoreCase) == 0;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	internal bool SocialBarOnSitePagesDisabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("{95C6137E-F93D-4E99-821C-C43CABD75130}"), "4/20/2018", "SocialBarOnSitePagesDisabled"))
			{
				return true;
			}
			return true;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[JsonProperty]
	internal bool CommentsDisabled
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("{AB1B790A-0041-420A-8C7C-9239EFA8004E}"), "4/20/2018", "CommentsDisabled"))
			{
				return ListItem.EffectiveCommentsDisabled;
			}
			return true;
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string AbsoluteUrl => CommonUtilities.ConcatUrls(ListItem.ParentList.ParentWeb.Url, ListItem.Url);

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string BannerImageUrl
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPFieldUrlValue val = new SPFieldUrlValue(GetFieldByName("BannerImageUrl") as string);
			if (val != null)
			{
				return val.Url;
			}
			return string.Empty;
		}
		set
		{
			ThrowIfReadOnly();
			object obj = ((SPItem)ListItem)["BannerImageUrl"];
			if (obj as string != value)
			{
				updateNeeded = true;
			}
			((SPItem)ListItem)["BannerImageUrl"] = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal string PageLayoutType => GetFieldByName("PageLayoutType") as string;

	[ClientCallable(IsBeta = true)]
	internal bool DoesUserHaveEditPermission => ((SPSecurableObject)ListItem).DoesUserHavePermissions((SPBasePermissions)4);

	[ClientCallable(IsBeta = true)]
	internal bool IsPageCheckedOutToCurrentUser => SitePageUtility.IsItemCheckedOutByCurrentUser(listItem);

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string Title
	{
		get
		{
			object fieldById = GetFieldById(SPBuiltInFieldId.Title);
			return fieldById as string;
		}
		set
		{
			ThrowIfReadOnly();
			object obj = ListItem[SPBuiltInFieldId.Title];
			if (obj as string != value)
			{
				updateNeeded = true;
			}
			newTitle = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string FileName => ListItem.Name;

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal int Id => ((SPItem)ListItem).ID;

	[ClientCallable(IsBeta = true)]
	internal string Version
	{
		get
		{
			if (ListItemVersion != null)
			{
				return ListItemVersion.VersionLabel;
			}
			return ListItem.Versions[0].VersionLabel;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal SitePageVersionInfo VersionInfo => SitePageUtility.GetPreviousVersionInfo(ListItem);

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal UserInfo CreatedBy
	{
		get
		{
			object fieldById = GetFieldById(SPBuiltInFieldId.Author);
			return SitePageUtility.GetUserInfo(fieldById, ListItem.Web);
		}
	}

	[ClientCallable(IsBeta = true)]
	internal UserInfo LastModifiedBy
	{
		get
		{
			object fieldById = GetFieldById(SPBuiltInFieldId.Editor);
			return SitePageUtility.GetUserInfo(fieldById, ListItem.Web);
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string Description
	{
		get
		{
			try
			{
				object fieldById = GetFieldById(SPBuiltInFieldId.Description);
				return fieldById as string;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(19711811u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePageMetadata: Description field doesn't exist");
			}
			return string.Empty;
		}
		set
		{
			ThrowIfReadOnly();
			if (((SPItem)ListItem).Fields.Contains(SPBuiltInFieldId.Description))
			{
				object obj = ListItem[SPBuiltInFieldId.Description];
				if (obj as string != value)
				{
					updateNeeded = true;
				}
				ListItem[SPBuiltInFieldId.Description] = value;
			}
			else
			{
				ULS.SendTraceTag(20017176u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePageMetadata: Description field doesn't exist");
			}
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal DateTime FirstPublished
	{
		get
		{
			try
			{
				object fieldById = GetFieldById(FirstPublishedDateFieldId);
				if (fieldById != null)
				{
					return (DateTime)fieldById;
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(19711812u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePageMetadata: FirstPublishedDate field doesn't exist");
			}
			return DateTime.MinValue;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[JsonProperty]
	internal string FirstPublishedRelativeTime => GetRelativeDateTimeJavaScriptString(FirstPublished);

	[ClientCallable(IsBeta = true)]
	internal PromotedState PromotedState
	{
		get
		{
			try
			{
				object fieldById = GetFieldById(PromotedStateFieldId);
				return (PromotedState)Convert.ToInt32(fieldById, CultureInfo.InvariantCulture);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(19711813u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "SitePageMetadata: PromotedState field doesn't exist");
			}
			return PromotedState.NotPromoted;
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal Guid UniqueId => ListItem.UniqueId;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	[JsonProperty]
	internal Guid ListId
	{
		get
		{
			if (!SPKillSwitch.IsActivated(new Guid("{034E3411-04A4-4B2F-94C9-A10DAD57F7AE}"), "3/16/2018", "SitePageMetadataListId"))
			{
				return ListItem.ParentList.ID;
			}
			return Guid.Empty;
		}
	}

	[ClientCallable(IsBeta = true)]
	[JsonProperty]
	internal string ContentTypeId { get; set; }

	internal SPListItem ListItem
	{
		get
		{
			return listItem;
		}
		private set
		{
			listItem = value;
		}
	}

	internal SitePageMetadata(SPListItem sourceListItem)
	{
		listItem = sourceListItem;
	}

	internal SitePageMetadata(SPListItem sourceListItem, SPListItemVersion version)
	{
		listItem = sourceListItem;
		ListItemVersion = version;
	}

	internal void ThrowIfReadOnly()
	{
		if (ListItemVersion != null)
		{
			throw new InvalidOperationException();
		}
	}

	internal object GetFieldByName(string fieldName)
	{
		if (ListItemVersion != null)
		{
			return ListItemVersion[fieldName];
		}
		return ((SPItem)ListItem)[fieldName];
	}

	internal object GetFieldById(Guid fieldId)
	{
		if (ListItemVersion != null)
		{
			object obj = ListItemVersion[fieldId];
			if (obj != null && obj is DateTime value)
			{
				obj = DateTime.SpecifyKind(value, DateTimeKind.Utc);
			}
			return obj;
		}
		object obj2 = ListItem[fieldId];
		if (obj2 != null && obj2 is DateTime dateTime)
		{
			SPTimeZone timeZone = SPContext.Current.RegionalSettings.TimeZone;
			obj2 = timeZone.LocalTimeToUTC(dateTime);
		}
		return obj2;
	}

	private string GetRelativeDateTimeJavaScriptString(DateTime utcTime)
	{
		if (ListItem.Web == null || SPContext.Current == null)
		{
			return string.Empty;
		}
		if (utcTime.Ticks < 504912096000000000L)
		{
			return string.Empty;
		}
		return SPRelativeDateTime.GetRelativeDateTimeJavaScriptString(ListItem.Web, DateTime.UtcNow, SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(utcTime), true);
	}
}
