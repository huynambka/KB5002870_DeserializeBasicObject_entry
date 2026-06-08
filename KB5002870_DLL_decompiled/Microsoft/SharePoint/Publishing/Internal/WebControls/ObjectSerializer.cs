using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class ObjectSerializer
{
	public sealed class ItemLockedException : Exception
	{
		public ItemLockedException(string message)
			: base(message)
		{
		}

		public ItemLockedException()
			: base(Resources.GetString("GenericLockExceptionMessage"))
		{
		}

		public ItemLockedException(SPListItem item)
			: base(CommonUtilities.IsRecord(item) ? Resources.GetString("RecordItemNoCheckOut") : Resources.GetString("HeldItemNoCheckOut"))
		{
		}
	}

	internal class ObjectSerializerCache
	{
		private const string UrlSessionCacheKey = "__SmtUrlCacheKey";

		private const string SessionCacheKey = "smtSessionCache";

		private const string ContainerGuidMapKey = "smtContainerGuidContextMap";

		internal static Dictionary<string, ObjectSerializer> ObjectCache
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return smtThreadCache;
				}
				return smtSessionCache;
			}
		}

		internal static Dictionary<string, string> UrlCache
		{
			get
			{
				if (HttpContext.Current != null)
				{
					return urlSessionCache;
				}
				return null;
			}
		}

		private static Dictionary<string, string> urlSessionCache
		{
			get
			{
				Dictionary<string, string> dictionary = HttpContext.Current.Items["__SmtUrlCacheKey"] as Dictionary<string, string>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, string>();
					HttpContext.Current.Items["__SmtUrlCacheKey"] = dictionary;
				}
				return dictionary;
			}
		}

		private static Dictionary<string, ObjectSerializer> smtSessionCache
		{
			get
			{
				Dictionary<string, ObjectSerializer> dictionary = HttpContext.Current.Items["smtSessionCache"] as Dictionary<string, ObjectSerializer>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, ObjectSerializer>();
					HttpContext.Current.Items["smtSessionCache"] = dictionary;
				}
				return dictionary;
			}
		}

		private static Dictionary<string, ObjectSerializer> smtThreadCache
		{
			get
			{
				if (threadOwnedCache == null)
				{
					threadOwnedCache = new Dictionary<Thread, Dictionary<string, ObjectSerializer>>();
				}
				Dictionary<string, ObjectSerializer> dictionary;
				if (threadOwnedCache.ContainsKey(Thread.CurrentThread))
				{
					dictionary = threadOwnedCache[Thread.CurrentThread];
				}
				else
				{
					dictionary = new Dictionary<string, ObjectSerializer>();
					threadOwnedCache.Add(Thread.CurrentThread, dictionary);
				}
				return dictionary;
			}
		}

		internal static Dictionary<Guid, string> ContainerGuidMap
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return smtThreadContainerGuidMap;
				}
				return smtSessionContainerGuidMap;
			}
		}

		private static Dictionary<Guid, string> smtSessionContainerGuidMap
		{
			get
			{
				Dictionary<Guid, string> dictionary = HttpContext.Current.Items["smtContainerGuidContextMap"] as Dictionary<Guid, string>;
				if (dictionary == null)
				{
					dictionary = new Dictionary<Guid, string>();
					HttpContext.Current.Items["smtContainerGuidContextMap"] = dictionary;
				}
				return dictionary;
			}
		}

		private static Dictionary<Guid, string> smtThreadContainerGuidMap
		{
			get
			{
				if (threadOwnedMap == null)
				{
					threadOwnedMap = new Dictionary<Thread, Dictionary<Guid, string>>();
				}
				Dictionary<Guid, string> dictionary;
				if (threadOwnedMap.ContainsKey(Thread.CurrentThread))
				{
					dictionary = threadOwnedMap[Thread.CurrentThread];
				}
				else
				{
					dictionary = new Dictionary<Guid, string>();
					threadOwnedMap.Add(Thread.CurrentThread, dictionary);
				}
				return dictionary;
			}
		}

		private ObjectSerializerCache()
		{
		}
	}

	private const string TypeToIDSeparator = ":";

	private const string ObjectsSeparator = "?";

	private const string PrefixSpWeb = "SPWeb:";

	private const string PrefixArea = "Area:";

	private const string PrefixSpList = "SPList:";

	private const string PrefixSpFolder = "SPFolder:";

	private const string PrefixSpFile = "SPFile:";

	private const string PrefixSpListItem = "SPListItem:";

	private const string PrefixExternalObject = "External:";

	private const string SystemFormsFolder = "Forms";

	private const string SystemAttachmentsFolder = "Attachments";

	private const string SystemRootList = "Lists";

	internal const int CacheTrimThreshold = 200;

	internal const string SmtObjectTypeWeb = "SPWeb";

	internal const string SmtObjectTypeArea = "Area";

	internal const string SmtObjectTypeList = "SPList";

	internal const string SmtObjectTypeFolder = "SPFolder";

	internal const string SmtObjectTypeFile = "SPFile";

	internal const string SmtObjectTypeListItem = "SPListItem";

	internal const string SmtObjectTypeCachedItem = "CachedItem";

	internal const string SmtObjectTypeExternal = "SmtExternalObject";

	internal const string SmtObjectTypeUnknown = "SmtObjectTypeUnknown";

	private static Dictionary<Thread, Dictionary<string, ObjectSerializer>> threadOwnedCache;

	private static Dictionary<Thread, Dictionary<Guid, string>> threadOwnedMap;

	private ulong references;

	private string url;

	private string title = string.Empty;

	private bool evaluatedCheckOut;

	private bool ischeckedOut;

	private SPUser filecheckoutby;

	private string smtObjectType;

	private string smtObjectId;

	private string userData;

	private SPWeb web;

	private PublishingWeb area;

	private ICachedList cachedList;

	private SPList list;

	private SPFolder folder;

	private SPFile file;

	private SPListItem listItem;

	private ICachedListItem cachedItem;

	private string automationId = string.Empty;

	private string iconUrl;

	private string assetIconToolTip;

	private string assetIconUrl;

	private string iconToolTip;

	private SPSite site;

	private static string IconWeb => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/SharePointFoundation16.png");

	private static string IconArea => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/cat.gif");

	private static string IconVariant => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/sitevariation.gif");

	private static string IconVariantRoot => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/variationhome.gif");

	private static string IconFolder => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/folder.gif");

	private static string IconUnknown => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("Images/warn_lg.gif");

	private static string IconBase => CommonUtilities.EnsureUrlStartsAndEndsWithSlash(SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "images"));

	private static string RetryNavigateUrl => CommonUtilities.PrependContextLayoutsFolderWithStartSlash("longrunningoperationprogress.aspx");

	internal static string CacheReport
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder("Smt Cache Report - Start");
			stringBuilder.Append(Console.Out.NewLine);
			foreach (ObjectSerializer value in ObjectSerializerCache.ObjectCache.Values)
			{
				stringBuilder.Append(value.ToString());
				stringBuilder.Append(Console.Out.NewLine);
			}
			stringBuilder.Append(Console.Out.NewLine);
			stringBuilder.Append("Smt Cache Report - End");
			return stringBuilder.ToString();
		}
	}

	internal static int CacheCount => ObjectSerializerCache.ObjectCache.Count;

	internal Guid UniqueId
	{
		get
		{
			if (!DoesObjectExist)
			{
				return Guid.Empty;
			}
			return Type switch
			{
				"Area" => Area.Web.ID, 
				"SPWeb" => Web.ID, 
				"SPList" => List.ID, 
				"SPFolder" => Folder.UniqueId, 
				"SPListItem" => ListItem.UniqueId, 
				"SPFile" => File.UniqueId, 
				_ => Guid.Empty, 
			};
		}
	}

	internal string Url
	{
		get
		{
			if (string.IsNullOrEmpty(url))
			{
				url = string.Empty;
				switch (Type)
				{
				case "Area":
					if (Area != null && Area.Web != null)
					{
						url = Area.Web.ServerRelativeUrl;
					}
					break;
				case "SPWeb":
					if (Web != null)
					{
						url = Web.ServerRelativeUrl;
					}
					break;
				case "SPList":
					if (List != null)
					{
						url = List.RootFolder.ServerRelativeUrl;
					}
					break;
				case "SPFolder":
					if (Folder != null)
					{
						url = Folder.ServerRelativeUrl;
					}
					break;
				case "SPListItem":
					if (ListItem != null)
					{
						url = ListItem.Url;
					}
					break;
				case "SPFile":
					if (File != null)
					{
						url = File.ServerRelativeUrl;
					}
					break;
				}
			}
			return url;
		}
	}

	internal bool IsContainer
	{
		get
		{
			switch (Type)
			{
			case "Area":
			case "SPWeb":
			case "SPFolder":
			case "SPList":
				return true;
			default:
				return false;
			}
		}
	}

	internal string Title
	{
		get
		{
			if (string.IsNullOrEmpty(title))
			{
				if (!DoesObjectExist)
				{
					return string.Empty;
				}
				try
				{
					switch (Type)
					{
					case "Area":
						title = Area.Web.Title;
						break;
					case "SPWeb":
						title = Web.Title;
						break;
					case "SPList":
						title = List.Title;
						break;
					case "SPFolder":
						title = Folder.Name;
						break;
					case "SPFile":
						title = File.Name;
						break;
					case "SPListItem":
						title = ListItem.Name;
						break;
					default:
						title = string.Empty;
						break;
					}
				}
				catch (ArgumentException)
				{
					return string.Empty;
				}
				catch (NullReferenceException)
				{
					ULS.SendTraceTag(946305127u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Title - Null reference. Could not find '{0}'.", smtObjectId);
					return string.Empty;
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(946305128u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Title - File not found. Could not find '{0}'.", smtObjectId);
					return string.Empty;
				}
			}
			return title;
		}
	}

	internal bool IsAtRoot
	{
		get
		{
			bool result = false;
			switch (Type)
			{
			case "Area":
				if (Area != null && Area.Web.IsRootWeb)
				{
					result = true;
				}
				break;
			case "SPWeb":
				if (Web != null && Web.IsRootWeb)
				{
					result = true;
				}
				break;
			}
			return result;
		}
	}

	internal bool IsLogicalRoot
	{
		get
		{
			bool result = false;
			switch (Type)
			{
			case "Area":
				if (Area != null && Area.Web.IsRootWeb)
				{
					result = true;
				}
				else if (Area != null && HttpContext.Current != null && HttpContext.Current.Request.RawUrl.StartsWith(Area.Web.ServerRelativeUrl, StringComparison.Ordinal))
				{
					result = true;
				}
				break;
			case "SPWeb":
				if (Web != null && Web.IsRootWeb)
				{
					result = true;
				}
				else if (Web != null && HttpContext.Current != null && HttpContext.Current.Request.RawUrl.StartsWith(Web.ServerRelativeUrl, StringComparison.Ordinal))
				{
					result = true;
				}
				break;
			}
			return result;
		}
	}

	internal bool IsDefaultPage
	{
		get
		{
			bool result = false;
			if (DoesObjectExist)
			{
				switch (Type)
				{
				case "SPListItem":
					if (ListItem.Url.Equals(ListItem.ParentList.ParentWeb.RootFolder.WelcomePage))
					{
						result = true;
					}
					break;
				case "SPFile":
					if (File.Url.Equals(File.ParentFolder.WelcomePage))
					{
						result = true;
					}
					break;
				}
			}
			return result;
		}
	}

	internal bool IsInPagesList
	{
		get
		{
			SPList val = null;
			switch (Type)
			{
			case "SPListItem":
				val = List;
				break;
			case "SPFile":
				val = List;
				break;
			default:
				return false;
			}
			if (val == null)
			{
				return false;
			}
			bool result = false;
			if (PublishingWeb.IsPublishingWeb(val.ParentWeb))
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val.ParentWeb);
				if (publishingWeb.PagesListId.Equals(val.ID))
				{
					result = true;
				}
			}
			return result;
		}
	}

	internal bool IsModerated
	{
		get
		{
			bool result = false;
			if (DoesObjectExist)
			{
				switch (Type)
				{
				case "SPFolder":
					_ = Folder.ParentListId;
					if (!Folder.ParentListId.Equals(Guid.Empty))
					{
						SPList val = Folder.ParentWeb.Lists[Folder.ParentListId];
						if (val.EnableModeration)
						{
							result = true;
						}
					}
					break;
				case "SPListItem":
					if (ListItem.ParentList.EnableModeration)
					{
						result = true;
					}
					break;
				case "SPFile":
					if (File.InDocumentLibrary && File.Item != null && File.Item.ParentList.EnableModeration)
					{
						result = true;
					}
					break;
				case "SPList":
					if (List != null && List.EnableModeration)
					{
						result = true;
					}
					break;
				}
			}
			return result;
		}
	}

	internal bool IsWorkflowEnabled
	{
		get
		{
			//IL_0137: Expected O, but got Unknown
			bool result = false;
			if (DoesObjectExist)
			{
				switch (Type)
				{
				case "SPList":
					if (!List.DefaultContentApprovalWorkflowId.Equals(Guid.Empty))
					{
						result = true;
					}
					break;
				case "SPListItem":
					if (!listItem.ParentList.DefaultContentApprovalWorkflowId.Equals(Guid.Empty))
					{
						result = true;
					}
					break;
				case "SPFolder":
					_ = Folder.ContainingDocumentLibrary;
					if (!Folder.ContainingDocumentLibrary.Equals(Guid.Empty))
					{
						SPList val = Folder.ParentWeb.Lists[Folder.ContainingDocumentLibrary];
						if (!val.DefaultContentApprovalWorkflowId.Equals(Guid.Empty))
						{
							result = true;
						}
						break;
					}
					try
					{
						if (!Folder.ParentWeb.Lists[Folder.ParentListId].DefaultContentApprovalWorkflowId.Equals(Guid.Empty))
						{
							return true;
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(943289702u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "ObjectSerializer.IsWorkflowEnabled - Could not find folder Item = '{0}'", ((Exception)(object)ex2).Message);
						result = false;
					}
					break;
				}
			}
			return result;
		}
	}

	internal bool DoesUserHaveAddItemPerms
	{
		get
		{
			//IL_00e0: Expected O, but got Unknown
			switch (Type)
			{
			case "Area":
			case "SPWeb":
				return ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)2);
			case "SPList":
				return ((SPSecurableObject)List).DoesUserHavePermissions((SPBasePermissions)2);
			case "SPFolder":
				try
				{
					if (Folder.Item != null)
					{
						return Folder.Exists && ((SPSecurableObject)Folder.Item).DoesUserHavePermissions((SPBasePermissions)2);
					}
					if (CommonUtilities.TryGetListByUrl(Web, Folder.ServerRelativeUrl, out var val))
					{
						return ((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)2);
					}
					return false;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(929459827u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveAddItemPerms - Could not find folder Item = '{0}'", ((Exception)(object)ex2).Message);
					return false;
				}
				catch (FileNotFoundException ex3)
				{
					ULS.SendTraceTag(929459828u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveAddItemPerms - Could not find folder Perms = '{0}'", ex3.Message);
					return false;
				}
				catch (ArgumentException ex4)
				{
					ULS.SendTraceTag(929459829u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveAddItemPerms - Could not find folder Item = '{0}'", ex4.Message);
					return false;
				}
			case "SPListItem":
				return ((SPSecurableObject)ListItem).DoesUserHavePermissions((SPBasePermissions)2);
			default:
				return false;
			}
		}
	}

	internal bool AllowsDocumentOperations
	{
		get
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Invalid comparison between Unknown and I4
			bool result = false;
			switch (Type)
			{
			case "SPFolder":
				_ = Folder.ContainingDocumentLibrary;
				if (!Folder.ContainingDocumentLibrary.Equals(Guid.Empty))
				{
					result = true;
				}
				break;
			case "SPList":
				if ((int)List.BaseType == 1)
				{
					result = true;
				}
				break;
			case "SPListItem":
				result = true;
				break;
			case "SPFile":
				try
				{
					if (File != null && File.Item != null)
					{
						result = true;
					}
				}
				catch (SPException)
				{
					result = false;
				}
				break;
			}
			return result;
		}
	}

	internal bool AllowsVersioning
	{
		get
		{
			bool result = false;
			switch (Type)
			{
			case "SPFolder":
				_ = Folder.ContainingDocumentLibrary;
				if (!Folder.ContainingDocumentLibrary.Equals(Guid.Empty))
				{
					SPList val2 = Folder.ParentWeb.Lists[Folder.ContainingDocumentLibrary];
					result = val2.EnableVersioning;
				}
				break;
			case "SPList":
				result = List.EnableVersioning;
				break;
			case "SPListItem":
				result = ListItem.ParentList.EnableVersioning;
				break;
			case "SPFile":
				if (File.InDocumentLibrary && File.ParentFolder != null)
				{
					SPList val = File.ParentFolder.ParentWeb.Lists[File.ParentFolder.ContainingDocumentLibrary];
					result = val.EnableVersioning;
				}
				break;
			}
			return result;
		}
	}

	internal bool IsDropOffZone
	{
		get
		{
			switch (Type)
			{
			case "SPList":
			case "SPFolder":
			{
				string text = SPUrlUtility.CombineUrl("/", UrlName.GetDOZUrl(Web));
				if (!Url.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return Url.Contains(SPUrlUtility.CombineUrl(text, "/"));
				}
				return true;
			}
			default:
				return true;
			}
		}
	}

	internal bool IsCheckedOut
	{
		get
		{
			if (!evaluatedCheckOut)
			{
				evaluatecheckoutInfo();
				evaluatedCheckOut = true;
			}
			return ischeckedOut;
		}
	}

	internal SPUser FileCheckedOutBy
	{
		get
		{
			if (!evaluatedCheckOut)
			{
				evaluatecheckoutInfo();
				evaluatedCheckOut = true;
			}
			return filecheckoutby;
		}
	}

	internal string ModerationStatusAsString
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Expected I4, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			SPModerationStatusType val = (SPModerationStatusType)3;
			if (!IsModerated)
			{
				return "0";
			}
			switch (Type)
			{
			case "SPListItem":
				val = ListItem.ModerationInformation.Status;
				break;
			case "SPFile":
				if (File.InDocumentLibrary)
				{
					val = File.Item.ModerationInformation.Status;
				}
				break;
			case "SPFolder":
				val = Folder.Item.ModerationInformation.Status;
				break;
			default:
				return "0";
			}
			SPModerationStatusType val2 = val;
			return (int)val2 switch
			{
				3 => "1", 
				2 => "2", 
				0 => "3", 
				1 => "4", 
				4 => "5", 
				_ => "0", 
			};
		}
	}

	internal string VersionLabel
	{
		get
		{
			string result = string.Empty;
			if (File != null)
			{
				result = File.UIVersionLabel;
			}
			return result;
		}
	}

	internal string VersionCount
	{
		get
		{
			string result = string.Empty;
			if (File != null && File.Versions != null)
			{
				result = ((SPBaseCollection)File.Versions).Count.ToString(CultureInfo.InvariantCulture);
			}
			return result;
		}
	}

	internal bool HasCheckedInVersions
	{
		get
		{
			bool result = true;
			if (IsCheckedOut && File != null && File.InDocumentLibrary && File.Versions != null)
			{
				result = AllowsDocumentOperations && string.Compare(VersionCount, "0", StringComparison.OrdinalIgnoreCase) != 0;
			}
			return result;
		}
	}

	internal DateTime TimeLastModified
	{
		get
		{
			try
			{
				return Type switch
				{
					"Area" => Area.Web.LastItemModifiedDate, 
					"SPWeb" => Web.LastItemModifiedDate, 
					"SPList" => List.LastItemModifiedDate, 
					"SPFile" => File.TimeLastModified, 
					"SPListItem" => (ListItem.File != null) ? ListItem.File.TimeLastModified : DateTime.MinValue, 
					_ => DateTime.MinValue, 
				};
			}
			catch (ArgumentException)
			{
				return DateTime.MinValue;
			}
		}
	}

	internal string CreatedBy
	{
		get
		{
			//IL_002f: Expected O, but got Unknown
			string result = string.Empty;
			try
			{
				if (File != null && File.Author != null)
				{
					result = ((SPPrincipal)File.Author).Name;
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1698063473u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "The user who created the file no longer exists : %s", ((Exception)(object)ex2).Message);
			}
			return result;
		}
	}

	internal int RunningWorkflowCount
	{
		get
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Invalid comparison between Unknown and I4
			int num = 0;
			if (Type == "SPList" && CachedList.WorkflowAssociationsCount > 0)
			{
				SPWorkflowCollection val = new SPWorkflowCollection(List);
				if (val != null)
				{
					foreach (SPWorkflow item in (SPBaseCollection)val)
					{
						SPWorkflow val2 = item;
						if ((val2.InternalState & 2) == 2)
						{
							num = checked(num + 1);
						}
					}
				}
			}
			ULS.SendTraceTag(943289706u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "ObjectSerializer.RunningWorkflowCount - SPList '{0}' has '{1}' running workflows.", Id, num.ToString(CultureInfo.InvariantCulture));
			return num;
		}
	}

	internal string Type
	{
		get
		{
			if (smtObjectType == null)
			{
				smtObjectType = evaluateType(Id);
			}
			return smtObjectType;
		}
	}

	internal ICollection ChildNodeCollection
	{
		get
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			ArrayList arrayList = null;
			switch (Type)
			{
			case "SPWeb":
			case "Area":
			{
				SPWebCollection val = ((Type == "Area") ? Area.Web.GetSubwebsForCurrentUser() : Web.GetSubwebsForCurrentUser());
				arrayList = new ArrayList(((SPBaseCollection)val).Count);
				foreach (SPWeb item in (SPBaseCollection)val)
				{
					SPWeb val2 = item;
					arrayList.Add(GetObjectSerializer(val2));
				}
				break;
			}
			default:
				arrayList = new ArrayList(0);
				break;
			}
			return arrayList;
		}
	}

	internal string Id
	{
		get
		{
			if (smtObjectId == null)
			{
				switch (Type)
				{
				case "SPWeb":
					smtObjectId = evaluateId(Web);
					break;
				case "Area":
					smtObjectId = evaluateId(Area);
					break;
				case "SPList":
					smtObjectId = evaluateId(List);
					break;
				case "SPFolder":
					smtObjectId = evaluateId(Folder);
					break;
				case "SPFile":
					smtObjectId = evaluateId(File);
					break;
				case "SPListItem":
					smtObjectId = evaluateId(ListItem);
					break;
				case "CachedItem":
					smtObjectId = evaluateId(CachedItem);
					break;
				default:
					return string.Empty;
				}
			}
			return smtObjectId;
		}
	}

	internal string UserData
	{
		get
		{
			if (userData == null && smtObjectId != null)
			{
				int num = smtObjectId.LastIndexOf(":", StringComparison.Ordinal);
				int num2 = smtObjectId.IndexOf(":", StringComparison.Ordinal);
				if (num != num2)
				{
					string text = smtObjectId.Substring(checked(num + 1));
					if (text.Length > 0)
					{
						userData = text;
					}
				}
			}
			return userData;
		}
		set
		{
			if (!(value != UserData))
			{
				return;
			}
			userData = value;
			if (smtObjectId != null)
			{
				int num = smtObjectId.LastIndexOf(":", StringComparison.Ordinal);
				int num2 = smtObjectId.IndexOf(":", StringComparison.Ordinal);
				if (num != num2)
				{
					smtObjectId = smtObjectId.Substring(0, num);
				}
				smtObjectId = smtObjectId + ":" + ((value == null) ? "" : value);
			}
		}
	}

	internal SPWeb Web
	{
		get
		{
			if (web == null)
			{
				web = evaluateWeb();
			}
			return web;
		}
	}

	internal PublishingWeb Area
	{
		get
		{
			if (area == null && Type == "Area")
			{
				area = evaluateArea();
			}
			return area;
		}
	}

	internal ICachedList CachedList
	{
		get
		{
			if (cachedList == null)
			{
				ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
				ICachedObjectFactory objectFactory = managerForContextSite.ObjectFactory;
				int num = Id.IndexOf("SPList:", StringComparison.OrdinalIgnoreCase);
				if (num <= -1)
				{
					throw new ArgumentException();
				}
				string text = Id.Substring(checked(num + 7), 36);
				string id = WebServerRelativeUrl + "|" + text;
				cachedList = objectFactory.CreateListFromId(id);
			}
			return cachedList;
		}
	}

	internal SPList List
	{
		get
		{
			if (list == null)
			{
				if (Type == "SPList")
				{
					list = evaluateList();
				}
				else if (Type == "SPFolder")
				{
					list = evaluateFolderList();
				}
				else if (Type == "SPListItem")
				{
					list = evaluateList();
				}
				else if (Type == "SPFile")
				{
					list = evaluateList();
				}
			}
			return list;
		}
	}

	internal SPFolder Folder
	{
		get
		{
			if (folder == null && Type == "SPFolder")
			{
				folder = evaluateFolder();
			}
			return folder;
		}
	}

	internal SPFile File
	{
		get
		{
			if (file == null)
			{
				if (Type == "SPFile")
				{
					file = evaluateFile();
				}
				if (Type == "SPListItem")
				{
					try
					{
						file = ListItem.File;
					}
					catch (SPException)
					{
						file = null;
					}
				}
			}
			return file;
		}
	}

	internal SPListItem ListItem
	{
		get
		{
			if (listItem == null && Type == "SPListItem")
			{
				listItem = evaluateListItem();
			}
			return listItem;
		}
	}

	internal ICachedListItem CachedItem => cachedItem;

	internal string AutomationId
	{
		get
		{
			if (string.IsNullOrEmpty(automationId))
			{
				switch (Type)
				{
				case "SPWeb":
					automationId = evaluateTestAutomationId(Web);
					break;
				case "Area":
					automationId = evaluateTestAutomationId(Area);
					break;
				case "SPList":
					automationId = evaluateTestAutomationId(CachedList);
					break;
				case "SPFolder":
					automationId = evaluateTestAutomationId(Folder);
					break;
				case "SPListItem":
					automationId = evaluateTestAutomationId(ListItem);
					break;
				default:
					automationId = string.Empty;
					break;
				}
			}
			return automationId;
		}
	}

	internal string WebServerRelativeUrl => Type switch
	{
		"SPWeb" => Web.ServerRelativeUrl, 
		"Area" => Area.Web.ServerRelativeUrl, 
		"SPList" => List.ParentWeb.ServerRelativeUrl, 
		"SPFolder" => Folder.ParentWeb.ServerRelativeUrl, 
		_ => string.Empty, 
	};

	internal string Parent
	{
		get
		{
			string text = Id;
			ObjectSerializer objectSerializer = null;
			SPFolder val = null;
			bool flag = false;
			switch (Type)
			{
			case "SPWeb":
				if (Web.ParentWeb != null)
				{
					text = evaluateWebId(Web.ParentWeb.ID);
				}
				break;
			case "Area":
				if (Area != null && Area.ParentPublishingWeb != null)
				{
					text = evaluateWebId(Area.ParentPublishingWeb.Web.ID);
				}
				else if (Web != null && Web.ParentWeb != null)
				{
					text = evaluateWebId(Web.ParentWeb.ID);
				}
				break;
			case "SPList":
				if (Web != null)
				{
					text = evaluateWebId(Web.ID);
				}
				break;
			case "SPFolder":
				if (Folder == null)
				{
					text = string.Empty;
					break;
				}
				val = Folder.ParentFolder;
				text = string.Empty;
				if (Guid.Empty != Folder.ParentListId)
				{
					objectSerializer = GetObjectSerializer(Web.Lists[Folder.ParentListId]);
					text = objectSerializer.Id;
				}
				if (val != null && val.Exists && (objectSerializer == null || string.Compare(objectSerializer.Url, val.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0))
				{
					text = evaluateFolderId(val.UniqueId, Folder.ParentWeb.ID);
				}
				break;
			case "SPFile":
				try
				{
					SPListItem item = File.Item;
					text = string.Empty;
					if (item != null)
					{
						objectSerializer = GetObjectSerializer(item.ParentList);
						text = objectSerializer.Id;
					}
					val = File.ParentFolder;
					if (val != null && val.Exists && (objectSerializer == null || string.Compare(objectSerializer.Url, val.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0))
					{
						text = evaluateId(val);
					}
				}
				catch (SPException)
				{
					text = string.Empty;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = evaluateWebId(File.Web.ID);
				}
				break;
			case "SPListItem":
				if (ListItem == null)
				{
					break;
				}
				text = string.Empty;
				if (ListItem.ParentList != null)
				{
					objectSerializer = GetObjectSerializer(ListItem.ParentList);
					text = objectSerializer.Id;
				}
				try
				{
					SPFile val2 = ListItem.File;
					if (val2 != null)
					{
						val = val2.ParentFolder;
						if (val != null && val.Exists && (objectSerializer == null || string.Compare(objectSerializer.Url, val.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0))
						{
							text = evaluateId(val);
						}
					}
				}
				catch (SPException)
				{
				}
				break;
			default:
				text = string.Empty;
				break;
			}
			return text;
		}
	}

	internal string IconUrl
	{
		get
		{
			if (iconUrl == null)
			{
				evaluateIconInfo();
			}
			return iconUrl;
		}
	}

	internal string AssetIconToolTip
	{
		get
		{
			if (assetIconToolTip == null)
			{
				evaluateGenericIconInfo();
			}
			return assetIconToolTip;
		}
	}

	internal string AssetIconUrl
	{
		get
		{
			if (assetIconUrl == null)
			{
				evaluateGenericIconInfo();
			}
			return assetIconUrl;
		}
	}

	internal string IconToolTip
	{
		get
		{
			if (iconToolTip == null)
			{
				evaluateIconInfo();
			}
			return iconToolTip;
		}
	}

	internal SPSite Site
	{
		get
		{
			if (site == null)
			{
				site = SPContext.GetContext(HttpContext.Current).Site;
			}
			return site;
		}
		set
		{
			site = value;
		}
	}

	internal bool DoesObjectExist
	{
		get
		{
			bool result = false;
			switch (Type)
			{
			case "Area":
				result = Area != null;
				break;
			case "SPWeb":
				result = Web != null;
				break;
			case "SPList":
				result = List != null;
				break;
			case "SPFolder":
				result = Folder != null;
				break;
			case "SPListItem":
				result = ListItem != null;
				break;
			case "SPFile":
				result = File != null;
				break;
			}
			return result;
		}
	}

	internal bool IsLayoutsFolder
	{
		get
		{
			if (Type == "SPFolder" && Folder.ServerRelativeUrl.StartsWith(CommonUtilities.EnsureUrlStartsAndEndsWithSlash(SPUtility.ContextLayoutsFolder), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	internal static ObjectSerializer GetObjectSerializer(string context)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ObjectCache.ContainsKey(context))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[context];
		}
		else
		{
			objectSerializer = new ObjectSerializer(context);
			ObjectSerializerCache.ObjectCache.Add(context, objectSerializer);
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPWeb web)
	{
		return GetObjectSerializer(web, null);
	}

	internal static ObjectSerializer GetObjectSerializer(SPWeb web, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(web.ID))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[web.ID]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(web, userDefinedData) : new ObjectSerializer(web));
			ObjectSerializerCache.ContainerGuidMap.Add(web.ID, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		int num = TrimCache();
		if (num > 0)
		{
			ULS.SendTraceTag(913275442u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "ObjectSerializer.GetObjectSerializer(web): trimed {0} objects from cache", num);
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(PublishingWeb area)
	{
		return GetObjectSerializer(area, null);
	}

	internal static ObjectSerializer GetObjectSerializer(PublishingWeb area, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(area.Web.ID))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[area.Web.ID]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(area, userDefinedData) : new ObjectSerializer(area));
			ObjectSerializerCache.ContainerGuidMap.Add(area.Web.ID, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		int num = TrimCache();
		if (num > 0)
		{
			ULS.SendTraceTag(913275443u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "ObjectSerializer.GetObjectSerializer(area): trimed {0} objects from cache", num);
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPList list)
	{
		return GetObjectSerializer(list, null);
	}

	internal static ObjectSerializer GetObjectSerializer(SPList list, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(list.ID))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[list.ID]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(list, userDefinedData) : new ObjectSerializer(list));
			ObjectSerializerCache.ContainerGuidMap.Add(list.ID, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPFolder folder)
	{
		return GetObjectSerializer(folder, null);
	}

	internal static ObjectSerializer GetObjectSerializer(SPFolder folder, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(folder.UniqueId))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[folder.UniqueId]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(folder, userDefinedData) : new ObjectSerializer(folder));
			ObjectSerializerCache.ContainerGuidMap.Add(folder.UniqueId, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPFile file)
	{
		return GetObjectSerializer(file, null);
	}

	internal static ObjectSerializer GetObjectSerializer(SPFile file, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(file.UniqueId))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[file.UniqueId]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(file, userDefinedData) : new ObjectSerializer(file));
			ObjectSerializerCache.ContainerGuidMap.Add(file.UniqueId, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPListItem item)
	{
		return GetObjectSerializer(item, null);
	}

	internal static ObjectSerializer GetObjectSerializer(SPListItem item, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(item.UniqueId))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[item.UniqueId]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(item, userDefinedData) : new ObjectSerializer(item));
			ObjectSerializerCache.ContainerGuidMap.Add(item.UniqueId, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(ICachedListItem cachedItem)
	{
		return GetObjectSerializer(cachedItem, null);
	}

	internal static ObjectSerializer GetObjectSerializer(ICachedListItem item, string userDefinedData)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(item.UniqueId))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[ObjectSerializerCache.ContainerGuidMap[item.UniqueId]];
		}
		else
		{
			objectSerializer = ((!string.IsNullOrEmpty(userDefinedData)) ? new ObjectSerializer(item, userDefinedData) : new ObjectSerializer(item));
			ObjectSerializerCache.ContainerGuidMap.Add(item.UniqueId, objectSerializer.Id);
			if (!ObjectSerializerCache.ObjectCache.ContainsKey(objectSerializer.Id))
			{
				ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
			}
		}
		return objectSerializer;
	}

	internal static ObjectSerializer GetObjectSerializer(SPSite site, string context)
	{
		ObjectSerializer objectSerializer;
		if (ObjectSerializerCache.ObjectCache.ContainsKey(context))
		{
			objectSerializer = ObjectSerializerCache.ObjectCache[context];
		}
		else
		{
			objectSerializer = new ObjectSerializer(site, context);
			ObjectSerializerCache.ObjectCache.Add(objectSerializer.Id, objectSerializer);
		}
		return objectSerializer;
	}

	internal static string GetObjectSerializerId(ICachedListItem item)
	{
		return evaluateId(item);
	}

	internal static string GetObjectSerializerId(ICachedList list)
	{
		return evaluateId(list);
	}

	internal static void ClearCache()
	{
		lock (typeof(ObjectSerializer))
		{
			ObjectSerializerCache.ContainerGuidMap.Clear();
			foreach (ObjectSerializer value in ObjectSerializerCache.ObjectCache.Values)
			{
				switch (value.smtObjectType)
				{
				case "SPListItem":
					if (value.listItem != null)
					{
						value.listItem.Web.Close();
					}
					break;
				case "Area":
					if (value.area != null)
					{
						value.area.Web.Close();
					}
					break;
				case "SPWeb":
					if (value.web != null)
					{
						value.web.Close();
					}
					break;
				}
			}
			foreach (ObjectSerializer value2 in ObjectSerializerCache.ObjectCache.Values)
			{
				if (SPContext.Current != null && value2.site != null && SPContext.Current.Site.ID != value2.site.ID)
				{
					value2.site.Close();
				}
			}
			ObjectSerializerCache.ObjectCache.Clear();
		}
	}

	internal static int TrimCache()
	{
		return 0;
	}

	internal static void Remove(string smtContext)
	{
		lock (typeof(ObjectSerializer))
		{
			if (ObjectSerializerCache.ObjectCache.ContainsKey(smtContext))
			{
				ObjectSerializer objectSerializer = ObjectSerializerCache.ObjectCache[smtContext];
				if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(objectSerializer.UniqueId))
				{
					ObjectSerializerCache.ContainerGuidMap.Remove(objectSerializer.UniqueId);
				}
				ObjectSerializerCache.ObjectCache.Remove(smtContext);
			}
		}
	}

	internal static string SmtObjectTypeDisplayValue(string smtobjecttype)
	{
		return smtobjecttype switch
		{
			"Area" => Resources.GetString("SmtTypePublishingSite"), 
			"SPWeb" => Resources.GetString("SmtTypeWeb"), 
			"SPFolder" => Resources.GetString("SmtTypeFolder"), 
			"SPList" => Resources.GetString("SmtTypeList"), 
			"SPListItem" => Resources.GetString("SmtTypeListItem"), 
			"SPFile" => Resources.GetString("SmtTypeFile"), 
			_ => string.Empty, 
		};
	}

	private ObjectSerializer(string smtObjectId)
	{
		this.smtObjectId = smtObjectId;
		validateContextId(smtObjectId);
		AddRef();
	}

	private ObjectSerializer(SPSite site, string smtObjectId)
	{
		this.smtObjectId = smtObjectId;
		validateContextId(smtObjectId);
		Site = site;
		AddRef();
	}

	private ObjectSerializer(SPWeb web)
		: this(web, string.Empty)
	{
	}

	private ObjectSerializer(SPWeb web, string userData)
	{
		this.web = web;
		site = web.Site;
		PublishingWeb publishingWeb = castAsArea(web);
		if (publishingWeb == null)
		{
			smtObjectType = "SPWeb";
		}
		else
		{
			smtObjectType = "Area";
			area = publishingWeb;
		}
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(PublishingWeb area)
		: this(area, string.Empty)
	{
	}

	private ObjectSerializer(PublishingWeb area, string userData)
	{
		smtObjectType = "Area";
		this.area = area;
		site = area.Web.Site;
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(SPList list)
		: this(list, string.Empty)
	{
	}

	private ObjectSerializer(SPList list, string userData)
	{
		smtObjectType = "SPList";
		this.list = list;
		site = list.ParentWeb.Site;
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(SPFolder folder)
		: this(folder, string.Empty)
	{
	}

	private ObjectSerializer(SPFolder folder, string userData)
	{
		smtObjectType = "SPFolder";
		this.folder = folder;
		site = folder.ParentWeb.Site;
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(SPFile file)
		: this(file, string.Empty)
	{
	}

	private ObjectSerializer(SPFile file, string userData)
	{
		smtObjectType = "SPFile";
		this.file = file;
		site = file.ParentFolder.ParentWeb.Site;
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(SPListItem listItem)
		: this(listItem, string.Empty)
	{
	}

	private ObjectSerializer(SPListItem listItem, string userData)
	{
		smtObjectType = "SPListItem";
		this.listItem = listItem;
		site = listItem.ParentList.ParentWeb.Site;
		this.userData = userData;
		AddRef();
	}

	private ObjectSerializer(ICachedListItem cachedItem)
		: this(cachedItem, string.Empty)
	{
	}

	private ObjectSerializer(ICachedListItem cachedItem, string userData)
	{
		smtObjectType = "CachedItem";
		this.cachedItem = cachedItem;
		this.userData = userData;
		AddRef();
	}

	private void AddRef()
	{
		references = 0uL;
	}

	internal void Release()
	{
		if (references != 0)
		{
			references = 0uL;
		}
	}

	internal static bool IsObjectExternal(string context)
	{
		if (!string.IsNullOrEmpty(context))
		{
			return context.StartsWith("External:", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static void Release(SPWeb web)
	{
		if (web != null)
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(web);
			objectSerializer.Release();
		}
	}

	internal static void Release(SPList list)
	{
		if (list != null)
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(list);
			objectSerializer.Release();
		}
	}

	internal static void Release(SPFolder folder)
	{
		if (folder != null)
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(folder);
			objectSerializer.Release();
		}
	}

	internal static void Release(SPListItem item)
	{
		if (item != null)
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(item);
			objectSerializer.Release();
		}
	}

	public override string ToString()
	{
		return automationId + title;
	}

	internal bool DoesUserHaveThesePerms(SPBasePermissions perms)
	{
		//IL_00dc: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		switch (Type)
		{
		case "Area":
		case "SPWeb":
			return ((SPSecurableObject)Web).DoesUserHavePermissions(perms);
		case "SPList":
			return ((SPSecurableObject)List).DoesUserHavePermissions(perms);
		case "SPFolder":
			try
			{
				if (Folder.Item != null)
				{
					return Folder.Exists && ((SPSecurableObject)Folder.Item).DoesUserHavePermissions(perms);
				}
				SPList val = Web.GetList(Folder.ServerRelativeUrl);
				if (val != null)
				{
					return ((SPSecurableObject)val).DoesUserHavePermissions(perms);
				}
				return false;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(943289703u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveThesePerms - Could not find folder Item = '{0}'", ((Exception)(object)ex2).Message);
				return false;
			}
			catch (FileNotFoundException ex3)
			{
				ULS.SendTraceTag(943289704u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveThesePerms - Could not find folder Perms = '{0}'", ex3.Message);
				return false;
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(943289705u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DoesUserHaveThesePerms - Could not find folder Item = '{0}'", ex4.Message);
				return false;
			}
		case "SPListItem":
			return ((SPSecurableObject)ListItem).DoesUserHavePermissions(perms);
		default:
			return false;
		}
	}

	internal bool Delete()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		switch (Type)
		{
		case "Area":
			if (Area == null)
			{
				return false;
			}
			DeleteArea();
			break;
		case "SPWeb":
			if (Web == null)
			{
				return false;
			}
			DeleteWeb();
			break;
		case "SPList":
			if (List == null)
			{
				return false;
			}
			DeleteList();
			break;
		case "SPFolder":
			if (Folder == null)
			{
				return false;
			}
			DeleteFolder();
			break;
		case "SPFile":
			if (File == null)
			{
				return false;
			}
			DeleteFile();
			break;
		case "SPListItem":
			if (ListItem == null)
			{
				return false;
			}
			DeleteListItem();
			break;
		default:
			return false;
		}
		return true;
	}

	private static string GetTrimmedUrlOrNull(string returnUrl, string webName)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(returnUrl, "returnUrl");
		CommonUtilities.ConfirmNotNullOrEmptyString(webName, "webName");
		webName = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(webName);
		string value = CommonUtilities.EnsureUrlStartsWithSlash(SPUtility.ContextLayoutsFolder);
		int num = returnUrl.LastIndexOf(webName, StringComparison.OrdinalIgnoreCase);
		int num2 = returnUrl.IndexOf(value, StringComparison.OrdinalIgnoreCase);
		if (num < 0 || num >= num2)
		{
			return null;
		}
		return returnUrl.Remove(num, checked(num2 - num));
	}

	internal static string RemoveDeletedWebFromUrl(string returnUrl, string webName)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(returnUrl, "returnUrl");
		CommonUtilities.ConfirmNotNullOrEmptyString(webName, "webName");
		string trimmedUrlOrNull = GetTrimmedUrlOrNull(returnUrl, webName);
		if (!string.IsNullOrEmpty(trimmedUrlOrNull))
		{
			return trimmedUrlOrNull;
		}
		return returnUrl;
	}

	private void DeleteArea()
	{
		if (Area != null)
		{
			SmtInvokeCommonOperations.DeleteSite(Id);
		}
	}

	private void DeleteWeb()
	{
		if (Web != null)
		{
			SmtInvokeCommonOperations.DeleteSite(Id);
		}
	}

	private void DeleteList()
	{
		if (List != null && List.AllowDeletion && RunningWorkflowCount == 0)
		{
			Remove(Id);
			if (Site.WebApplication.RecycleBinEnabled)
			{
				List.Recycle();
			}
			else
			{
				List.Delete();
			}
			ULS.SendTraceTag(946305129u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.DeleteList - deleted or recycled list '{0}'", List.Title);
		}
	}

	private void DeleteFolder()
	{
		Remove(Id);
		if (Folder != null)
		{
			if (Site.WebApplication.RecycleBinEnabled)
			{
				Folder.Recycle();
			}
			else
			{
				Folder.Delete();
			}
			ULS.SendTraceTag(946305130u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.DeleteFolder - deleted or recycled folder '{0}'", Folder.Url);
		}
	}

	private void DeleteFile()
	{
		Remove(Id);
		if (File != null)
		{
			if (Site.WebApplication.RecycleBinEnabled)
			{
				File.Recycle();
			}
			else
			{
				File.Delete();
			}
			ULS.SendTraceTag(946305131u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.DeleteFile - deleted or recycled file '{0}'", File.Url);
		}
	}

	private void DeleteListItem()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		SPListItem val = ListItem;
		if (val == null)
		{
			return;
		}
		SPList parentList = val.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		parentWeb.Lists.IncludeRootFolder = true;
		SPBaseType baseType = parentList.BaseType;
		if ((int)baseType == 1)
		{
			string empty = string.Empty;
			if (val.File != null && val.File.Exists)
			{
				empty = val.File.Url;
				if (DeleteAllowed(checkPermissions: true))
				{
					Remove(Id);
					if (Site.WebApplication.RecycleBinEnabled)
					{
						parentWeb.GetFile(empty).Recycle();
					}
					else
					{
						parentWeb.GetFile(empty).Delete();
					}
				}
			}
			else if (val.Folder != null && val.Folder.Exists)
			{
				Remove(Id);
				empty = val.Folder.Url;
				if (Site.WebApplication.RecycleBinEnabled)
				{
					parentWeb.GetFolder(empty).Recycle();
				}
				else
				{
					parentWeb.GetFolder(empty).Delete();
				}
			}
			else
			{
				ULS.SendTraceTag(946305132u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.DeleteListItem - Could not find Url = '{0}'", empty);
			}
			object[] data = new object[3] { parentWeb.ServerRelativeUrl, parentList.Title, empty };
			ULS.SendTraceTag(946305133u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.DeleteListItem - deleted or recycled '{0}/{1}/{2}'", data);
		}
		else
		{
			Remove(Id);
			if (Site.WebApplication.RecycleBinEnabled)
			{
				val.Recycle();
			}
			else
			{
				((SPItem)val).Delete();
			}
			object[] data2 = new object[3] { parentWeb.ServerRelativeUrl, parentList.Title, Id };
			ULS.SendTraceTag(946305134u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.DeleteListItem - deleted or recycled '{0}/{1} - {2}'", data2);
		}
	}

	internal bool DeleteAllowed(bool checkPermissions)
	{
		//IL_0171: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Invalid comparison between Unknown and I4
		if (DoesObjectExist)
		{
			switch (Type)
			{
			case "SPWeb":
				if (!checkPermissions)
				{
					return true;
				}
				return ((SPSecurableObject)Web).DoesUserHavePermissions((SPBasePermissions)1073741824);
			case "Area":
				if (!checkPermissions)
				{
					return true;
				}
				return ((SPSecurableObject)Area.Web).DoesUserHavePermissions((SPBasePermissions)1073741824);
			case "SPList":
			{
				bool result = !checkPermissions || CachedList.UserHasRights(SPContext.Current.Web, (SPBasePermissions)2048);
				if (CachedList.AllowDeletion && RunningWorkflowCount == 0)
				{
					return result;
				}
				return false;
			}
			case "SPFolder":
				return true;
			case "SPFile":
				return true;
			case "SPListItem":
				if (PublishingPage.IsPublishingPage(ListItem))
				{
					PublishingPage publishingPage = new PublishingPage(ListItem);
					if (publishingPage.IsDefaultPage)
					{
						return false;
					}
				}
				if (CommonUtilities.IsOnHold(ListItem) || CommonUtilities.IsRecord(ListItem) || CommonUtilities.IsLocked(ListItem))
				{
					return false;
				}
				if ((int)ListItem.ParentList.BaseTemplate == 116)
				{
					try
					{
						if (ListItem.BackwardLinks != null && ((SPBaseCollection)ListItem.BackwardLinks).Count > 0)
						{
							return false;
						}
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						ULS.SendTraceTag(959997234u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer::DeleteAllowed through SPException accessing BackWardLinks for {0}: {1}", ListItem.Url, ((Exception)(object)ex2).StackTrace);
					}
				}
				if (!checkPermissions)
				{
					return true;
				}
				return ((SPSecurableObject)ListItem).DoesUserHavePermissions((SPBasePermissions)8);
			}
		}
		return false;
	}

	internal static bool IsListContext(string context)
	{
		if (!string.IsNullOrEmpty(context))
		{
			if (context.IndexOf("SPList:", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return context.IndexOf("SPFolder:", StringComparison.OrdinalIgnoreCase) == 0;
			}
			return true;
		}
		return false;
	}

	internal static void LogElapsedTime(string introMessage, DateTime startTime)
	{
		try
		{
			LogElapsedTime("Current user", introMessage, startTime, DateTime.Now);
		}
		catch (NullReferenceException)
		{
			ULS.SendTraceTag(929459830u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.LogElapsedTime: Could not get user from context");
			LogElapsedTime("Unknown User", introMessage, startTime, DateTime.Now);
		}
	}

	internal static void LogElapsedTime(string currentUser, string introMessage, DateTime startTime)
	{
		LogElapsedTime(currentUser, introMessage, startTime, DateTime.Now);
	}

	internal static void LogElapsedTime(string currentUser, string introMessage, DateTime startTime, DateTime endTime)
	{
		TimeSpan timeSpan = endTime.Subtract(startTime);
		introMessage = ((introMessage == null) ? string.Empty : introMessage);
		string output = string.Format(CultureInfo.InvariantCulture, "SmtPerf: {0}({1}) - Elapsed time={2,17}", new object[3] { introMessage, currentUser, timeSpan });
		ULS.SendTraceTag(913275444u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, output);
	}

	internal void CheckOut()
	{
		switch (Type)
		{
		case "SPListItem":
			CheckOut(ListItem);
			break;
		case "SPFile":
			CheckOut(File);
			break;
		case "SPFolder":
			break;
		}
	}

	private static void CheckOut(SPListItem item)
	{
		CommonUtilities.ConfirmNotNull(item, "item");
		if (CommonUtilities.IsLocked(item))
		{
			throw new ItemLockedException(item);
		}
		CheckOut(item.File);
	}

	private static void CheckOut(SPFile file)
	{
		//IL_0020: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(file, "file");
		if (file != null && (int)file.CheckOutType == 2)
		{
			try
			{
				file.CheckOut();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				object[] data = new object[2]
				{
					file.Item.Url,
					((Exception)(object)ex2).Message
				};
				ULS.SendTraceTag(896218988u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.CheckOut - Checking out '{0}' Encountered exception: '{1}'", data);
			}
		}
	}

	internal void UndoCheckOut()
	{
		switch (Type)
		{
		case "SPListItem":
			UndoCheckOut(ListItem);
			break;
		case "SPFile":
			UndoCheckOut(File);
			break;
		case "SPFolder":
			break;
		}
	}

	private static void UndoCheckOut(SPListItem item)
	{
		UndoCheckOut(item.File);
	}

	private static void UndoCheckOut(SPFile file)
	{
		//IL_0015: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (file != null && (int)file.CheckOutType != 2)
		{
			try
			{
				file.UndoCheckOut();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				object[] data = new object[2]
				{
					file.Url,
					((Exception)(object)ex2).Message
				};
				ULS.SendTraceTag(896218990u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.UndoCheckOut - Undoing check out of '{0}' Encountered exception: '{1}'", data);
			}
		}
	}

	internal void CheckIn(string comment)
	{
		switch (Type)
		{
		case "SPListItem":
			CheckIn(ListItem, comment);
			break;
		case "SPFile":
			CheckIn(File, Site.RootWeb.CurrentUser, comment);
			break;
		case "SPFolder":
			break;
		}
	}

	private void CheckIn(SPListItem item, string comment)
	{
		CheckIn(item.File, Site.RootWeb.CurrentUser, comment);
	}

	internal static void CheckIn(SPFile file, SPUser user, string comment)
	{
		//IL_0086: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (file == null || user == null || (int)file.CheckOutType == 2)
		{
			return;
		}
		try
		{
			if (file.Item != null && file.Item.MissingRequiredFields)
			{
				ULS.SendTraceTag(946549365u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.CheckIn - Checking in '{0}' failed because list item is missing required properties.", file.Url);
			}
			else if (string.IsNullOrEmpty(comment))
			{
				file.CheckIn(Resources.GetFormattedString("SmtCheckInComment", ((SPPrincipal)user).Name));
			}
			else
			{
				file.CheckIn(comment);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(896218992u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.CheckIn - Checking in '{0}' Encountered exception: '{1}'", data);
		}
	}

	internal void Deny(string comment, string sourceParam)
	{
		switch (Type)
		{
		case "SPFolder":
			Deny(Folder, SPContext.Current.Web.CurrentUser, comment, sourceParam);
			break;
		case "SPListItem":
			Deny(ListItem, comment, sourceParam);
			break;
		case "SPFile":
			Deny(File, SPContext.Current.Web.CurrentUser, comment, sourceParam);
			break;
		}
	}

	private static void Deny(SPFolder folder, SPUser user, string comment, string sourceParam)
	{
		//IL_00c6: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (folder == null || !folder.Exists || folder.Item == null || user == null || !folder.Item.ParentList.EnableModeration)
		{
			return;
		}
		SPModerationInformation moderationInformation = folder.Item.ModerationInformation;
		if ((int)moderationInformation.Status != 2)
		{
			ULS.SendTraceTag(1681012342u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.Deny - Cannot deny folder {0} because its status is not Pending", folder.Url);
			return;
		}
		try
		{
			if (IsItemInActiveApprovalWorkFlow(folder.Item))
			{
				ApprovalWorkflowRedirect(folder.Item, sourceParam);
				return;
			}
			if (!string.IsNullOrEmpty(comment))
			{
				comment = Resources.GetFormattedString("SmtDenyComment", ((SPPrincipal)user).Name);
			}
			moderationInformation.Comment = comment;
			moderationInformation.Status = (SPModerationStatusType)1;
			((SPItem)folder.Item).Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				folder.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(1681012343u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Deny - Deny folder '{0}' Encountered exception: '{1}'", data);
		}
	}

	private static void Deny(SPListItem item, string comment, string sourceParam)
	{
		if (item.Folder != null && item.Folder.Exists)
		{
			Deny(item.Folder, SPContext.Current.Web.CurrentUser, comment, sourceParam);
		}
		else
		{
			Deny(item.File, SPContext.Current.Web.CurrentUser, comment, sourceParam);
		}
	}

	internal static void Deny(SPFile file, SPUser user, string comment, string sourceParam)
	{
		//IL_00d3: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected I4, but got Unknown
		if (user == null || file == null || file.Item == null || !file.Item.ParentList.EnableModeration)
		{
			return;
		}
		if ((int)file.CheckOutType != 2)
		{
			ULS.SendTraceTag(929459831u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.Deny - Cannot Deny '{0}' because it is checked out.", file.Url);
			return;
		}
		try
		{
			SPModerationStatusType status = file.Item.ModerationInformation.Status;
			switch ((int)status)
			{
			case 2:
				if (IsItemInActiveApprovalWorkFlow(file.Item))
				{
					ApprovalWorkflowRedirect(file.Item, sourceParam);
				}
				else if (string.IsNullOrEmpty(comment))
				{
					file.Deny(Resources.GetFormattedString("SmtDenyComment", ((SPPrincipal)user).Name));
				}
				else
				{
					file.Deny(comment);
				}
				break;
			case 0:
			case 1:
			case 3:
			case 4:
				break;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(929459832u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Deny - Denying '{0}' Encountered exception: '{1}'", data);
		}
	}

	internal void Approve(string comment, string sourceParam)
	{
		switch (Type)
		{
		case "SPFolder":
			Approve(Folder, SPContext.Current.Web.CurrentUser, comment, sourceParam);
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		case "SPListItem":
			Approve(ListItem, comment, sourceParam);
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		case "SPFile":
			Approve(File, SPContext.Current.Web.CurrentUser, comment, sourceParam);
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		}
	}

	private static void Approve(SPFolder folder, SPUser user, string comment, string sourceParam)
	{
		//IL_00c6: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (folder == null || !folder.Exists || folder.Item == null || user == null || !folder.Item.ParentList.EnableModeration)
		{
			return;
		}
		SPModerationInformation moderationInformation = folder.Item.ModerationInformation;
		if ((int)moderationInformation.Status != 2)
		{
			ULS.SendTraceTag(1681012344u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.Approve - Cannot approve folder {0} because its status is not Pending", folder.Url);
			return;
		}
		try
		{
			if (IsItemInActiveApprovalWorkFlow(folder.Item))
			{
				ApprovalWorkflowRedirect(folder.Item, sourceParam);
				return;
			}
			if (!string.IsNullOrEmpty(comment))
			{
				comment = Resources.GetFormattedString("SmtApproveComment", ((SPPrincipal)user).Name);
			}
			moderationInformation.Comment = comment;
			moderationInformation.Status = (SPModerationStatusType)0;
			((SPItem)folder.Item).Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				folder.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(1681012345u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Approve - Approving folder '{0}' Encountered exception: '{1}'", data);
		}
	}

	private static void Approve(SPListItem item, string comment, string sourceParam)
	{
		if (item.Folder != null && item.Folder.Exists)
		{
			Approve(item.Folder, SPContext.Current.Web.CurrentUser, comment, sourceParam);
		}
		else
		{
			Approve(item.File, SPContext.Current.Web.CurrentUser, comment, sourceParam);
		}
	}

	private static void Approve(SPFile file, SPUser user, string comment, string sourceParam)
	{
		//IL_00c7: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (file == null || file.Item == null || user == null || !file.Item.ParentList.EnableModeration)
		{
			return;
		}
		if ((int)file.CheckOutType != 2)
		{
			ULS.SendTraceTag(896218993u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.Approve - Cannot Approve '{0}' because it is checked out.", file.Url);
			return;
		}
		try
		{
			if (IsItemInActiveApprovalWorkFlow(file.Item))
			{
				ApprovalWorkflowRedirect(file.Item, sourceParam);
			}
			else if (PublishingPage.IsPublishingPage(file.Item))
			{
				PublishingPage publishingPage = PublishingPage.GetPublishingPage(file.Item);
				publishingPage.Schedule();
			}
			else if (string.IsNullOrEmpty(comment))
			{
				file.Approve(Resources.GetFormattedString("SmtApproveComment", ((SPPrincipal)user).Name));
			}
			else
			{
				file.Approve(comment);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(896218995u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.Approve - Approving '{0}' Encountered exception: '{1}'", data);
		}
	}

	private static bool IsItemInActiveApprovalWorkFlow(SPListItem item)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		bool result = false;
		SPList parentList = item.ParentList;
		if (!parentList.DefaultContentApprovalWorkflowId.Equals(Guid.Empty))
		{
			SPWorkflowCollection workflows = item.Workflows;
			if (workflows != null)
			{
				foreach (SPWorkflow item2 in (SPBaseCollection)workflows)
				{
					SPWorkflow val = item2;
					if (val.AssociationId == parentList.DefaultContentApprovalWorkflowId && (val.InternalState & 2) == 2)
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	private static void ApprovalWorkflowRedirect(SPListItem item, string sourceParam)
	{
		if (item == null || sourceParam == null)
		{
			ULS.SendTraceTag(1681012346u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.ApprovalWorkflowRedirect - cannot redirect if item or sourceParam are null.");
			return;
		}
		string text = sourceParam.Substring(checked(sourceParam.IndexOf("Source=", StringComparison.OrdinalIgnoreCase) + 7));
		text = SPHttpUtility.UrlPathDecode(text, false);
		ICachedWorkflowTask currentUserApprovalTaskWrapper = GetCurrentUserApprovalTaskWrapper(item);
		if (currentUserApprovalTaskWrapper != null)
		{
			ICachedList parentList = currentUserApprovalTaskWrapper.ParentList;
			ConsoleUtilities.CleanRedirect(SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowTask, item.Web) + "?List=" + SPHttpUtility.UrlKeyValueEncode(parentList.UniqueId.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(currentUserApprovalTaskWrapper.ListItemId.ToString(CultureInfo.InvariantCulture)) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text));
		}
		else
		{
			ULS.SendTraceTag(1681012528u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.ApprovalWorkflowRedirect - Could not redirect for item '{0}' since there was no corresponding approval task", item.Url);
		}
	}

	private static ICachedWorkflowTask GetCurrentUserApprovalTaskWrapper(SPListItem item)
	{
		//IL_009a: Expected O, but got Unknown
		try
		{
			ICachedObjectFactory objectFactory = CacheManagerFactory.GetManagerForContextSite().ObjectFactory;
			if (objectFactory == null)
			{
				return null;
			}
			string text = CommonUtilities.ConcatUrls(item.Web.ServerRelativeUrl, item.Url);
			ICachedListItem cachedListItem = objectFactory.CreateListItemFromUrl(text, item.Web);
			if (cachedListItem == null)
			{
				ULS.SendTraceTag(6685075u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.GetCurrentUserApprovalTaskWrapper - List item {0} has a null entry in cache. Refetching.", item.Url);
				objectFactory.FlushCache(logFlush: true);
				cachedListItem = objectFactory.CreateListItemFromUrl(text, item.Web);
			}
			if (cachedListItem != null && cachedListItem.ListItemId != 0)
			{
				return WorkflowUtilities.GetCurrentUserApprovalTask(cachedListItem);
			}
			return null;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(959997237u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.GetCurrentUserApprovalTaskWrapper - threw SPException for {0}: {1} Stack Trace: {2}", item.Url, ((Exception)(object)ex2).Message, ((Exception)(object)ex2).StackTrace);
			return null;
		}
	}

	internal void SubmitForApproval(string comment, string sourceParam)
	{
		switch (Type)
		{
		case "SPFolder":
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		case "SPListItem":
			SubmitForApproval(ListItem, comment, sourceParam);
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		case "SPFile":
			SubmitForApproval(File, Site.RootWeb.CurrentUser, comment, sourceParam);
			ObjectSerializerCache.ObjectCache.Remove(Id);
			break;
		}
	}

	private void SubmitForApproval(SPListItem item, string comment, string sourceParam)
	{
		if (item != null)
		{
			SubmitForApproval(item.File, Site.RootWeb.CurrentUser, comment, sourceParam);
		}
	}

	private static void SubmitForApproval(SPFile file, SPUser user, string comment, string sourceParam)
	{
		//IL_0182: Expected O, but got Unknown
		if (file == null || file.Item == null || user == null || !file.Item.ParentList.EnableModeration)
		{
			return;
		}
		if (string.IsNullOrEmpty(sourceParam))
		{
			sourceParam = string.Empty;
		}
		CheckIn(file, user, comment);
		try
		{
			string text = sourceParam.Substring(checked(sourceParam.IndexOf("Source=", StringComparison.OrdinalIgnoreCase) + 7));
			text = SPHttpUtility.UrlPathDecode(text, false);
			Guid defaultContentApprovalWorkflowId = file.Item.ParentList.DefaultContentApprovalWorkflowId;
			if (!defaultContentApprovalWorkflowId.Equals(Guid.Empty))
			{
				ConsoleUtilities.CleanRedirect(SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowInitiation, file.Item.ParentList.ParentWeb) + "?List=" + SPHttpUtility.UrlKeyValueEncode(file.Item.ParentList.ID.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)file.Item).ID.ToString(CultureInfo.InvariantCulture)) + "&TemplateId=" + SPHttpUtility.UrlKeyValueEncode(defaultContentApprovalWorkflowId.ToString()) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text));
			}
			else if (file.Item.ParentList.EnableVersioning)
			{
				if (string.IsNullOrEmpty(comment))
				{
					file.Publish(Resources.GetFormattedString("SmtPublishComment", ((SPPrincipal)user).Name));
				}
				else
				{
					file.Publish(comment);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(896218998u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.SubmitForApproval - Submitting '{0}' Encountered exception: '{1}'", data);
		}
	}

	internal void Publish(string comment, string sourceParam)
	{
		switch (Type)
		{
		case "SPListItem":
			Publish(ListItem, comment, sourceParam);
			break;
		case "SPFile":
			Publish(File, Site.RootWeb.CurrentUser, comment, sourceParam);
			break;
		case "SPFolder":
			break;
		}
	}

	private void Publish(SPListItem item, string comment, string sourceParam)
	{
		if (item != null)
		{
			Publish(item.File, Site.RootWeb.CurrentUser, comment, sourceParam);
		}
	}

	private static void Publish(SPFile file, SPUser user, string comment, string sourceParam)
	{
		//IL_01da: Expected O, but got Unknown
		if (file == null || file.Item == null || user == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(sourceParam))
		{
			sourceParam = string.Empty;
		}
		try
		{
			CheckIn(file, user, comment);
			if (file.Item.ParentList.EnableVersioning)
			{
				if (string.IsNullOrEmpty(comment))
				{
					file.Publish(Resources.GetFormattedString("SmtPublishComment", ((SPPrincipal)user).Name));
				}
				else
				{
					file.Publish(comment);
				}
			}
			string text = sourceParam.Substring(checked(sourceParam.IndexOf("Source=", StringComparison.OrdinalIgnoreCase) + 7));
			text = SPHttpUtility.UrlPathDecode(text, false);
			Guid defaultContentApprovalWorkflowId = file.Item.ParentList.DefaultContentApprovalWorkflowId;
			if (!defaultContentApprovalWorkflowId.Equals(Guid.Empty))
			{
				string text2 = SiteAdminUrls.GetUrl(SiteAdminPages.WorkflowInitiation, file.Item.ParentList.ParentWeb) + "?List=" + SPHttpUtility.UrlKeyValueEncode(file.Item.ParentList.ID.ToString()) + "&ID=" + SPHttpUtility.UrlKeyValueEncode(((SPItem)file.Item).ID.ToString(CultureInfo.InvariantCulture)) + "&TemplateId=" + SPHttpUtility.UrlKeyValueEncode(defaultContentApprovalWorkflowId.ToString()) + "&Source=" + SPHttpUtility.UrlKeyValueEncode(text);
				ConsoleUtilities.CleanRedirect(text2);
			}
			else if (file.Item.ParentList.EnableModeration)
			{
				if (PublishingPage.IsPublishingPage(file.Item))
				{
					PublishingPage publishingPage = PublishingPage.GetPublishingPage(file.Item);
					publishingPage.Schedule();
				}
				else if (string.IsNullOrEmpty(comment))
				{
					file.Approve(Resources.GetFormattedString("SmtApproveComment", ((SPPrincipal)user).Name));
				}
				else
				{
					file.Approve(comment);
				}
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				file.Url,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(929459833u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.Publish - Publishing '{0}' Encountered exception: '{1}'", data);
		}
	}

	internal void UnPublish(string comment)
	{
		switch (Type)
		{
		case "Area":
			UnPublish(Area.DefaultPage, Site.RootWeb.CurrentUser, comment);
			break;
		case "SPWeb":
			if (!string.IsNullOrEmpty(Web.RootFolder.WelcomePage))
			{
				SPFile fileInFolder = ContentIterator.GetFileInFolder(Web.RootFolder, Web.RootFolder.WelcomePage);
				UnPublish(fileInFolder, Site.RootWeb.CurrentUser, comment);
			}
			break;
		case "SPListItem":
			UnPublish(ListItem, comment);
			break;
		case "SPFile":
			UnPublish(File, Site.RootWeb.CurrentUser, comment);
			break;
		case "SPFolder":
			break;
		}
	}

	private void UnPublish(SPListItem item, string comment)
	{
		if (item != null)
		{
			UnPublish(item.File, Site.RootWeb.CurrentUser, comment);
		}
	}

	private static void UnPublish(SPFile file, SPUser user, string comment)
	{
		//IL_0096: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (file == null || file.Item == null)
		{
			return;
		}
		if ((int)file.CheckOutType != 2)
		{
			ULS.SendTraceTag(896218999u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "ObjectSerializer.UnPublish - Cannot UnPublish '{0}' because it is checked out.", file.Url);
		}
		else
		{
			if (!file.Item.ParentList.EnableMinorVersions && !file.Item.ParentList.EnableVersioning)
			{
				return;
			}
			try
			{
				if (string.IsNullOrEmpty(comment))
				{
					file.UnPublish(Resources.GetFormattedString("SmtUnpublishComment", ((SPPrincipal)user).Name));
				}
				else
				{
					file.UnPublish(comment);
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				object[] data = new object[2]
				{
					file.Url,
					((Exception)(object)ex2).Message
				};
				ULS.SendTraceTag(896219001u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.UnPublish - UnPublishing '{0}' Encountered exception: '{1}'", data);
			}
		}
	}

	private string extractSubIdForType(string smtNodeType)
	{
		int length = smtObjectId.LastIndexOf(":", StringComparison.Ordinal);
		string text = smtObjectId.Substring(0, length);
		string text2 = smtNodeType + ":";
		int num = text.IndexOf(text2, StringComparison.Ordinal);
		if (num < 0)
		{
			return null;
		}
		checked
		{
			int num2 = num + text2.Length;
			int num3 = 0;
			int num4 = text.IndexOf("?", num2, StringComparison.Ordinal);
			num3 = ((num4 >= 0) ? (num4 - num2) : (text.Length - num2));
			return text.Substring(num2, num3);
		}
	}

	private void validateContextId(string contextId)
	{
		if (!string.IsNullOrEmpty(contextId))
		{
			evaluateType(contextId);
			if (Type == null || Type == "SmtObjectTypeUnknown")
			{
				throw new ArgumentException(Resources.GetFormattedString("SmtInvalidContext", contextId));
			}
		}
	}

	internal static bool IsUserFolder(SPFolder folder)
	{
		//IL_005d: Expected O, but got Unknown
		try
		{
			if (folder.ContainingDocumentLibrary.Equals(Guid.Empty) && folder.ParentListId.Equals(Guid.Empty))
			{
				return false;
			}
			if (folder.Name == "Forms" || folder.Name == "Attachments")
			{
				return false;
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(947467115u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.IsUserFolder: accessing this folder has issues: '{0}'\n ", ((Exception)(object)ex2).StackTrace);
			return false;
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(947467116u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.IsUserFolder: accessing this folder has issues: '{0}'\n ", ex3.StackTrace);
			return false;
		}
		return true;
	}

	internal static bool IsValidContext(string contextId)
	{
		if (string.IsNullOrEmpty(contextId))
		{
			return false;
		}
		return contextId.Contains("SPWeb:");
	}

	private static PublishingWeb castAsArea(SPWeb web)
	{
		if (web != null && PublishingWeb.IsPublishingWeb(web))
		{
			return PublishingWeb.GetPublishingWeb(web);
		}
		return null;
	}

	internal static bool IsPagesList(SPList list)
	{
		bool result = false;
		if (PublishingWeb.IsPublishingWeb(list.ParentWeb))
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(list.ParentWeb);
			if (publishingWeb.PagesListId.Equals(list.ID))
			{
				result = true;
			}
		}
		return result;
	}

	internal static void GetIdsFromSerializedId(string serializedId, out Guid listId, out Guid webId)
	{
		listId = Guid.Empty;
		webId = Guid.Empty;
		string[] array = serializedId.Split("?".ToCharArray());
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(":".ToCharArray());
			switch (array3[0] + ":")
			{
			case "SPList:":
				if (!Guid.TryParse(array3[1], out listId))
				{
					listId = Guid.Empty;
				}
				break;
			case "SPWeb:":
				if (!Guid.TryParse(array3[1], out webId))
				{
					webId = Guid.Empty;
				}
				break;
			}
		}
	}

	private string evaluateType(string smtObjectId)
	{
		if (smtObjectId.IndexOf("SPWeb:", StringComparison.Ordinal) == 0)
		{
			return "SPWeb";
		}
		if (smtObjectId.IndexOf("Area:", StringComparison.Ordinal) == 0)
		{
			return "Area";
		}
		if (smtObjectId.IndexOf("SPList:", StringComparison.Ordinal) == 0)
		{
			return "SPList";
		}
		if (smtObjectId.IndexOf("SPFolder:", StringComparison.Ordinal) == 0)
		{
			return "SPFolder";
		}
		if (smtObjectId.IndexOf("SPFile:", StringComparison.Ordinal) == 0)
		{
			return "SPFile";
		}
		if (smtObjectId.IndexOf("SPListItem:", StringComparison.Ordinal) == 0)
		{
			return "SPListItem";
		}
		if (smtObjectId.IndexOf("External:", StringComparison.Ordinal) == 0)
		{
			return "SmtExternalObject";
		}
		return "SmtObjectTypeUnknown";
	}

	private string evaluatesiteObjId(string prefix, string objId)
	{
		if (prefix != "Area:" && prefix != "SPWeb:")
		{
			return string.Empty;
		}
		Guid key = new Guid(objId);
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(key))
		{
			return ObjectSerializerCache.ContainerGuidMap[key];
		}
		string text = string.Empty;
		if (prefix == "Area:")
		{
			text += "Area:?";
		}
		return text + "SPWeb:" + objId + ":" + ((userData == null) ? "" : userData);
	}

	private string evaluatelistObjId(string listId, string webId)
	{
		if (string.IsNullOrEmpty(listId) || string.IsNullOrEmpty(webId))
		{
			return string.Empty;
		}
		Guid key = new Guid(listId);
		if (ObjectSerializerCache.ContainerGuidMap.ContainsKey(key))
		{
			return ObjectSerializerCache.ContainerGuidMap[key];
		}
		return "SPList:" + listId + "?" + evaluatesiteObjId("SPWeb:", webId);
	}

	private string evaluateId(SPWeb web)
	{
		return evaluateWebId(web.ID);
	}

	private string evaluateWebId(Guid webID)
	{
		return "SPWeb:" + webID.ToString() + ":" + ((userData == null) ? "" : userData);
	}

	private string evaluateTestAutomationId(SPWeb web)
	{
		return "SPWeb:" + web.ID.ToString();
	}

	private string evaluateId(PublishingWeb area)
	{
		return "Area:?" + evaluateId(area.Web);
	}

	private static string evaluateTestAutomationId(ICachedArea cachedArea)
	{
		return "Area:?SPWeb:" + cachedArea.UniqueId.ToString();
	}

	private string evaluateTestAutomationId(PublishingWeb area)
	{
		return "Area:?" + evaluateTestAutomationId(area.Web);
	}

	private string evaluateId(SPList list)
	{
		return evaluateListID(list.ID, list.ParentWeb.ID);
	}

	private string evaluateListID(Guid listID, Guid webID)
	{
		return string.Concat("SPList:", listID, "?", evaluateWebId(webID));
	}

	private static string evaluateId(ICachedList cachedList)
	{
		return "SPList:" + cachedList.ListID.ToString() + "?SPWeb:" + cachedList.WebId.ToString() + ":";
	}

	private string evaluateTestAutomationId(ICachedList cachedListToEval)
	{
		return "SPList:" + cachedListToEval.ListID.ToString() + "?" + evaluateTestAutomationId(cachedListToEval.Parent as ICachedArea);
	}

	private string evaluateTestAutomationId(SPList list)
	{
		return "SPList:" + list.ID.ToString() + "?" + evaluateTestAutomationId(list.ParentWeb);
	}

	private string evaluateId(SPFolder folder)
	{
		return evaluateFolderId(folder.UniqueId, folder.ParentWeb.ID);
	}

	private string evaluateFolderId(Guid folderID, Guid webID)
	{
		return string.Concat("SPFolder:", folderID, "?", evaluateWebId(webID));
	}

	private string evaluateId(SPFile file)
	{
		return evaluateFileID(file.UniqueId, file.Web.ID);
	}

	private string evaluateFileID(Guid fileID, Guid webID)
	{
		return string.Concat("SPFile:", fileID, "?", evaluateWebId(webID));
	}

	private string evaluateTestAutomationId(SPFolder folder)
	{
		return "SPFolder:" + folder.Url + "?" + evaluateTestAutomationId(folder.ParentWeb);
	}

	private string evaluateId(SPListItem listItem)
	{
		return evaluateItemId(((SPItem)listItem).ID, listItem.ParentList);
	}

	private string evaluateItemId(int listItemID, SPList parentList)
	{
		return "SPListItem:" + listItemID.ToString(CultureInfo.InvariantCulture) + "?" + evaluateId(parentList);
	}

	private string evaluateTestAutomationId(SPListItem listItem)
	{
		return "SPListItem:" + ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture) + "?" + evaluateTestAutomationId(listItem.ParentList);
	}

	private static string evaluateId(ICachedListItem cachedItem)
	{
		return "SPListItem:" + cachedItem.ListItemId.ToString(CultureInfo.InvariantCulture) + "?" + evaluateId(cachedItem.ParentList);
	}

	private SPWeb evaluateWeb()
	{
		string text = extractSubIdForType("SPWeb");
		SPWeb result = null;
		if (!string.IsNullOrEmpty(text))
		{
			bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
			SPSecurity.CatchAccessDeniedException = false;
			try
			{
				string text2 = evaluatesiteObjId("SPWeb:", text);
				if (!Id.Equals(text2))
				{
					ObjectSerializer objectSerializer = GetObjectSerializer(Site, text2);
					result = objectSerializer.Web;
				}
				else
				{
					Guid guid = new Guid(text);
					result = Site.OpenWeb(guid);
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (FileNotFoundException ex2)
			{
				object[] data = new object[2] { text, ex2.Message };
				ULS.SendTraceTag(879846754u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Looking for a web that does not exist: '{0}'\n ", data);
				result = null;
			}
			catch (ObjectDisposedException ex3)
			{
				object[] data2 = new object[2] { text, ex3.Message };
				ULS.SendTraceTag(947288175u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Context site has been disposed: '{0}'\n ", data2);
				result = null;
			}
			finally
			{
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
			}
		}
		return result;
	}

	private PublishingWeb evaluateArea()
	{
		string objId = extractSubIdForType("SPWeb");
		ObjectSerializer objectSerializer = GetObjectSerializer(Site, evaluatesiteObjId("SPWeb:", objId));
		SPWeb val = objectSerializer.Web;
		if (val == null)
		{
			return null;
		}
		return PublishingWeb.GetPublishingWeb(val);
	}

	private SPList evaluateList()
	{
		//IL_0069: Expected O, but got Unknown
		SPList result = null;
		string objId = extractSubIdForType("SPWeb");
		try
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(Site, evaluatesiteObjId("SPWeb:", objId));
			SPWeb val = objectSerializer.Web;
			if (val == null)
			{
				return null;
			}
			SPListCollection lists = val.Lists;
			string text = extractSubIdForType("SPList");
			if (!string.IsNullOrEmpty(text))
			{
				result = lists[new Guid(text)];
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				Id,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(876114804u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateList for Id '{0}' failed:\n{1}", data);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(946305135u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateList for Id '{0}' failed:\n{1}", Id, ex3.Message);
		}
		return result;
	}

	private SPListItem evaluateListItem()
	{
		//IL_0078: Expected O, but got Unknown
		SPListItem result = null;
		try
		{
			string listId = extractSubIdForType("SPList");
			string webId = extractSubIdForType("SPWeb");
			string text = evaluatelistObjId(listId, webId);
			SPList val = null;
			if (!string.IsNullOrEmpty(text))
			{
				ObjectSerializer objectSerializer = GetObjectSerializer(Site, text);
				val = objectSerializer.List;
			}
			else
			{
				val = evaluateList();
			}
			if (val != null)
			{
				int num = Convert.ToInt32(extractSubIdForType("SPListItem"), CultureInfo.InvariantCulture);
				result = val.GetItemById(num);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				Id,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(876114805u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateListItem for Id '{0}' failed:\n{1}", data);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(946305136u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateListItem for Id '{0}' failed:\n{1}", Id, ex3.Message);
		}
		return result;
	}

	private SPFolder evaluateFolder()
	{
		//IL_0054: Expected O, but got Unknown
		SPFolder result = null;
		string objId = extractSubIdForType("SPWeb");
		try
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(Site, evaluatesiteObjId("SPWeb:", objId));
			SPWeb val = objectSerializer.Web;
			if (val == null)
			{
				return null;
			}
			string g = extractSubIdForType("SPFolder");
			result = val.GetFolder(new Guid(g));
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				Id,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(876114806u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateFolder for Id '{0}' failed:\n{1}", data);
		}
		return result;
	}

	private SPList evaluateFolderList()
	{
		//IL_003e: Expected O, but got Unknown
		if (Folder.ContainingDocumentLibrary.Equals(Guid.Empty))
		{
			try
			{
				return Folder.ParentWeb.Lists[Folder.ParentListId];
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				object[] data = new object[2]
				{
					Id,
					((Exception)(object)ex2).Message
				};
				ULS.SendTraceTag(929459834u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateFolderList for Id '{0}' failed:\n{1}", data);
				return null;
			}
		}
		return Folder.ParentWeb.Lists[Folder.ContainingDocumentLibrary];
	}

	private SPFile evaluateFile()
	{
		//IL_008f: Expected O, but got Unknown
		SPFile result = null;
		string objId = extractSubIdForType("SPWeb");
		try
		{
			ObjectSerializer objectSerializer = GetObjectSerializer(Site, evaluatesiteObjId("SPWeb:", objId));
			SPWeb val = objectSerializer.Web;
			if (val == null)
			{
				return null;
			}
			string text = extractSubIdForType("SPFile");
			if (text == null)
			{
				ULS.SendTraceTag(929460016u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateFile for Id '{0}' encountered null fileId.", Id);
				throw new ArgumentNullException();
			}
			Guid guid = new Guid(text);
			result = val.GetFile(guid);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			object[] data = new object[2]
			{
				Id,
				((Exception)(object)ex2).Message
			};
			ULS.SendTraceTag(876114807u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluateFile for Id '{0}' failed:\n{1}", data);
		}
		return result;
	}

	private void evaluateIconInfo()
	{
		SPWeb val = null;
		if (!DoesObjectExist)
		{
			return;
		}
		switch (Type)
		{
		case "SPWeb":
		{
			Pair pair = SPUtility.MapWebToIcon(Web);
			if (pair != null)
			{
				iconUrl = CommonUtilities.ConcatUrls(IconBase, (string)pair.First);
				iconToolTip = (string)pair.Second;
			}
			else
			{
				iconUrl = IconWeb;
				iconToolTip = Resources.GetString("SmtTooltipWeb");
			}
			break;
		}
		case "Area":
			if (Area.IsInVariationHierarchy)
			{
				iconUrl = IconVariant;
				if (Area.Label != null)
				{
					iconToolTip = Resources.GetFormattedString("Variation", Area.Label.DisplayName);
				}
				else
				{
					iconToolTip = Resources.GetString("SmtTooltipArea");
				}
			}
			else if (Area.IsVariationHome)
			{
				iconUrl = IconVariantRoot;
				iconToolTip = Resources.GetString("SmtToolTipVariationHome");
			}
			else
			{
				iconUrl = IconArea;
				iconToolTip = Resources.GetString("SmtTooltipArea");
			}
			break;
		case "SPList":
			iconUrl = List.ImageUrl;
			iconToolTip = Resources.GetString("SmtTooltipList");
			break;
		case "SPFolder":
			getFolderIconAndTooltip(isGeneric: true);
			break;
		case "SPFile":
		{
			val = File.ParentFolder.ParentWeb;
			string empty = string.Empty;
			try
			{
				empty = ((File.ProgID == null) ? string.Empty : File.ProgID);
			}
			catch (SPException)
			{
				empty = string.Empty;
			}
			iconUrl = CommonUtilities.ConcatUrls(IconBase, SPUtility.MapToIcon(val, File.ServerRelativeUrl, empty));
			if (IsInPagesList)
			{
				iconToolTip = Resources.GetString("SmtTooltipPage");
			}
			else
			{
				iconToolTip = ((File.Name.LastIndexOf(".", StringComparison.Ordinal) > 0) ? File.Name.Substring(checked(File.Name.LastIndexOf(".", StringComparison.Ordinal) + 1)) : Resources.GetString("SmtTooltipFile"));
			}
			break;
		}
		case "SPListItem":
			getListItemIconAndTooltip(isGeneric: true);
			break;
		case "SmtExternalObject":
			iconUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/link.gif");
			iconToolTip = Resources.GetString("SmtExternalImageToolTip");
			break;
		default:
			iconUrl = IconUnknown;
			iconToolTip = Resources.GetString("SmtUnknownObjectTooltip");
			break;
		}
	}

	private void evaluateGenericIconInfo()
	{
		SPWeb val = null;
		if (!DoesObjectExist)
		{
			return;
		}
		switch (Type)
		{
		case "SPWeb":
		case "Area":
		{
			Pair pair = SPUtility.MapWebToIcon(Web);
			if (pair != null)
			{
				assetIconUrl = CommonUtilities.ConcatUrls(IconBase, (string)pair.First);
				assetIconToolTip = (string)pair.Second;
			}
			else
			{
				assetIconUrl = IconWeb;
				assetIconToolTip = Resources.GetString("SmtTooltipWeb");
			}
			break;
		}
		case "SPList":
			assetIconUrl = List.ImageUrl;
			assetIconToolTip = Resources.GetString("SmtTooltipList");
			break;
		case "SPFolder":
			getFolderIconAndTooltip(isGeneric: false);
			break;
		case "SPFile":
		{
			val = File.ParentFolder.ParentWeb;
			string empty = string.Empty;
			try
			{
				empty = ((File.ProgID == null) ? string.Empty : File.ProgID);
			}
			catch (SPException)
			{
				empty = string.Empty;
			}
			assetIconUrl = CommonUtilities.ConcatUrls(IconBase, SPUtility.MapToIcon(val, File.ServerRelativeUrl, empty));
			if (IsInPagesList)
			{
				assetIconToolTip = Resources.GetString("SmtTooltipPage");
			}
			else
			{
				assetIconToolTip = ((File.Name.LastIndexOf(".", StringComparison.Ordinal) > 0) ? File.Name.Substring(checked(File.Name.LastIndexOf(".", StringComparison.Ordinal) + 1)) : Resources.GetString("SmtTooltipFile"));
			}
			break;
		}
		case "SPListItem":
			getListItemIconAndTooltip(isGeneric: false);
			break;
		default:
			assetIconUrl = IconUnknown;
			assetIconToolTip = Resources.GetString("SmtUnknownObjectTooltip");
			break;
		}
	}

	private void getListItemIconAndTooltip(bool isGeneric)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = ListItem.ParentList.ParentWeb;
		bool isDocumentSet = false;
		string listItemProgId = GetListItemProgId(ListItem, out isDocumentSet);
		string text = CommonUtilities.ConcatUrls(IconBase, SPUtility.MapToIcon(parentWeb, ListItem.Url, listItemProgId));
		string text2 = null;
		text2 = (isDocumentSet ? GetIconToolTipForDocumentSet(ListItem.ContentTypeId, null) : ((!IsInPagesList) ? ((listItem.File != null && ListItem.File.Name.LastIndexOf(".", StringComparison.Ordinal) > 0) ? ListItem.File.Name.Substring(checked(ListItem.File.Name.LastIndexOf(".", StringComparison.Ordinal) + 1)) : Resources.GetString("SmtTooltipFile")) : Resources.GetString("SmtTooltipPage")));
		if (isGeneric)
		{
			iconUrl = text;
			iconToolTip = text2;
		}
		else
		{
			assetIconUrl = text;
			assetIconToolTip = text2;
		}
	}

	private void getFolderIconAndTooltip(bool isGeneric)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SPWeb parentWeb = Folder.ParentWeb;
		bool flag = !string.IsNullOrEmpty(Folder.ProgID) && SiteManagerUtils.IsDocumentSetProgId(Folder.ProgID);
		string text = (flag ? CommonUtilities.ConcatUrls(IconBase, SPUtility.MapToIcon(parentWeb, Folder.Url, Folder.ProgID)) : IconFolder);
		string text2 = (flag ? GetIconToolTipForDocumentSet(SPContentTypeId.Empty, Folder.ProgID) : Resources.GetString("SmtTooltipFolder"));
		if (isGeneric)
		{
			iconUrl = text;
			iconToolTip = text2;
		}
		else
		{
			assetIconUrl = text;
			assetIconToolTip = text2;
		}
	}

	private unsafe static string GetIconToolTipForDocumentSet(SPContentTypeId contentTypeId, string folderProgId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		string resourceName = "SmtTooltipDocumentSet";
		object obj = SPContentTypeId.Empty;
		if ((!((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).Equals(obj) && ((SPContentTypeId)(ref contentTypeId)).IsChildOf(ContentTypeIds.VideoSet)) || "Sharepoint.VideoSet".Equals(folderProgId, StringComparison.OrdinalIgnoreCase))
		{
			resourceName = "SmtTooltipVideoSet";
		}
		return Resources.GetString(resourceName);
	}

	private void evaluatecheckoutInfo()
	{
		//IL_006d: Expected O, but got Unknown
		//IL_00df: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		ischeckedOut = false;
		filecheckoutby = null;
		switch (Type)
		{
		case "SPListItem":
			if (ListItem != null && ListItem.File != null)
			{
				try
				{
					filecheckoutby = ListItem.File.CheckedOutByUser;
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(959931701u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluatecheckoutInfo - id='{0}' exception = '{1}'", Id, ((Exception)(object)ex4).Message);
					filecheckoutby = null;
				}
				ischeckedOut = (int)ListItem.File.CheckOutType != 2;
			}
			break;
		case "SPFile":
			if (File != null)
			{
				try
				{
					filecheckoutby = File.CheckedOutByUser;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(959931702u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "ObjectSerializer.evaluatecheckoutInfo - id='{0}' exception = '{1}'", Id, ((Exception)(object)ex2).Message);
					filecheckoutby = null;
				}
				ischeckedOut = (int)File.CheckOutType != 2;
			}
			break;
		}
	}

	private static string GetListItemProgId(SPListItem listItem, out bool isDocumentSet)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		isDocumentSet = false;
		try
		{
			isDocumentSet = SiteManagerUtils.IsDocumentSetContentTypeId(listItem.ContentTypeId);
			if (isDocumentSet)
			{
				return listItem.ProgId;
			}
			return (listItem.File == null || listItem.File.ProgID == null) ? string.Empty : listItem.File.ProgID;
		}
		catch (SPException)
		{
			return string.Empty;
		}
	}
}
