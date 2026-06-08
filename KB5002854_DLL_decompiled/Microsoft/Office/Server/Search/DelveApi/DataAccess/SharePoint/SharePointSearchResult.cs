using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.Tags;
using Microsoft.Office.Server.Search.DelveApi.REST;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

[DataContract]
internal abstract class SharePointSearchResult
{
	private static readonly List<ContentItemType> ExchangeSupportedPreviewItemTypes = new List<ContentItemType>
	{
		ContentItemType.Word,
		ContentItemType.PowerPoint,
		ContentItemType.Pdf
	};

	private static readonly Regex YammerVideoRegex = MiddleTierUtils.CreateCompiledRegex("\\.");

	private static readonly string YammerVideoRegexReplace = "%2E";

	private static readonly Regex SPDocumentLibraryRegex = MiddleTierUtils.CreateCompiledRegex("^(.+/)[^/]+$");

	private static readonly Regex SPDocumentLibraryStoryRegex = MiddleTierUtils.CreateCompiledRegex("^([^\\?]+)\\?.*$");

	private static readonly Regex ActionUrlRegex = MiddleTierUtils.CreateCompiledRegex("([?|&]action=)[^\\&]+");

	private static readonly string ActionUrlRegexReplace = "$1view";

	private string owaRootUri;

	private string sharepointUri;

	private bool videoTemplatesLookupDone;

	private string videoPlayerUrlTemplate;

	private string videoChannelUrlTemplate;

	private ProfileUrlBuilder profileUrlBuilder;

	protected string SharePointUri
	{
		get
		{
			if (ApiContext == null)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ContextNotSet, "Api context is not set.");
			}
			if (string.IsNullOrEmpty(sharepointUri))
			{
				Uri sharePointServerUrl = ApiContext.SharePointServerUrl;
				sharepointUri = string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { sharePointServerUrl.Scheme, sharePointServerUrl.Authority });
			}
			return sharepointUri;
		}
	}

	protected string OwaRootUri
	{
		get
		{
			if (ApiContext == null)
			{
				throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ContextNotSet, "Api context is not set.");
			}
			if (string.IsNullOrEmpty(owaRootUri))
			{
				Uri uri = null;
				if (!ApiContext.ClientPlatform.IsWebClient())
				{
					uri = ApiContext.ExchangeServerUrl;
				}
				owaRootUri = ((null == uri) ? string.Empty : string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { uri.Scheme, uri.Authority }));
			}
			return owaRootUri;
		}
	}

	private ProfileUrlBuilder ProfileUrlBuider
	{
		get
		{
			if (profileUrlBuilder == null)
			{
				if (ApiContext == null)
				{
					throw new MiddleTierInternalServerErrorException(DelveApiErrorCode.ContextNotSet, "Api context is not set.");
				}
				profileUrlBuilder = new ProfileUrlBuilder(ApiContext);
			}
			return profileUrlBuilder;
		}
	}

	protected IDelveApiContext ApiContext { get; set; }

	public IList<string> AdditionalSelectProperties { get; set; }

	public Func<VideoTemplates> GetVideoTemplates { get; set; }

	public DocumentPreviewProvider PreviewProvider { get; set; }

	public int ResultCount { get; set; }

	public int TotalResultCount { get; set; }

	public abstract IList<User> ParsePeople();

	public abstract IList<ContentItem> ParseContentItems(bool processEdges = true);

	public abstract IList<ActivityTag> ParseActivityTags();

	public abstract IDictionary<ulong, IList<string>> ParseTags();

	public abstract IList<Edge> ParseTagEdges();

	public abstract ulong? ParseActivityTagId();

	public abstract void ParseOrgData(User user, SharePointPersonProperties personProperties);

	public void SetApiContext(IDelveApiContext apiContext)
	{
		ApiContext = apiContext;
	}

	protected abstract string GetStringValue(object source, string propertyName, bool safeExtract = true);

	protected abstract bool GetBooleanValue(object source, string propertyName, bool defaultValue);

	protected abstract long GetLongValue(object source, string propertyName);

	protected abstract DateTime GetDateTimeValue(object source, string propertyName);

	protected abstract bool SafeGetObjectValue(object source, string propertyName, out object o, StringComparison propertyComparison = StringComparison.InvariantCulture);

	private string GenerateExchangePreviewUrl(string listItemId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string absoluteUri = ApiContext.ApiRootUrl.AbsoluteUri;
		stringBuilder.Append(absoluteUri);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "/documents/preview?listItemId={0}&clienttype={1}", new object[2]
		{
			WebUtility.UrlEncode(listItemId),
			WebUtility.UrlEncode(ApiContext.ClientType)
		});
		return stringBuilder.ToString();
	}

	private static IList<T> SafeAddToCollection<T>(IList<T> collection, T item) where T : class, new()
	{
		if (collection == null)
		{
			collection = new List<T>();
		}
		collection.Add(item);
		return collection;
	}

	protected ActivityTag CreateActivityTagFromSearchRow(object fields)
	{
		ActivityTag activityTag = new ActivityTag();
		activityTag.Id = (ulong)GetLongValue(fields, BasicProperties.DocId.ToString());
		activityTag.Title = GetStringValue(fields, DocumentSelectProperties.Title.ToString());
		return activityTag;
	}

	protected ContentItem CreateContentItemFromSearchRow(object fields)
	{
		int num = 0;
		ulong num2 = 0uL;
		try
		{
			num2 = (ulong)GetLongValue(fields, BasicProperties.DocId.ToString());
			num = 1;
			if (num2 == 0)
			{
				return null;
			}
			string siteAddress = null;
			string previewUrl = null;
			string address = ExtractFirstParsableUri(fields, DocumentSelectProperties.OriginalPath.ToString());
			num = 2;
			string stringValue = GetStringValue(fields, DocumentSelectProperties.ContentClass.ToString());
			string stringValue2 = GetStringValue(fields, DocumentSelectProperties.Title.ToString());
			string stringValue3 = GetStringValue(fields, DocumentSelectProperties.SiteTitle.ToString());
			string stringValue4 = GetStringValue(fields, DocumentSelectProperties.FileType.ToString());
			string text = GetStringValue(fields, DocumentSelectProperties.ListId.ToString());
			string text2 = GetStringValue(fields, DocumentSelectProperties.ListItemId.ToString());
			string text3 = GetStringValue(fields, DocumentSelectProperties.FileExtension.ToString());
			string stringValue5 = GetStringValue(fields, DocumentSelectProperties.SecondaryFileExtension.ToString());
			int views = (int)GetLongValue(fields, DocumentSelectProperties.ViewCountLifeTime.ToString());
			string stringValue6 = GetStringValue(fields, DocumentSelectProperties.AuthorOwsUser.ToString());
			string stringValue7 = GetStringValue(fields, DocumentSelectProperties.EditorOwsUser.ToString());
			num = 3;
			DateTime dateTimeValue = GetDateTimeValue(fields, DocumentSelectProperties.LastModifiedTime.ToString());
			num = 4;
			DateTime dateTimeValue2 = GetDateTimeValue(fields, DocumentSelectProperties.Created.ToString());
			num = 5;
			string stringValue8 = GetStringValue(fields, BasicProperties.Edges.ToString());
			string stringValue9 = GetStringValue(fields, DocumentSelectProperties.ContentTypeId.ToString());
			string stringValue10 = GetStringValue(fields, DocumentSelectProperties.SiteId.ToString());
			string stringValue11 = GetStringValue(fields, DocumentSelectProperties.ServerRedirectedURL.ToString());
			string stringValue12 = GetStringValue(fields, DocumentSelectProperties.DefaultEncodingURL.ToString());
			num = 6;
			string descriptionForItem = GetDescriptionForItem(stringValue5, fields);
			num = 7;
			bool flag = IsFallbackItemInSPList(stringValue12, text3, stringValue5, stringValue9);
			if (flag)
			{
				text3 = stringValue5;
			}
			ContentItemType contentItemType = GetContentItemType(stringValue, stringValue4, text3, stringValue5, stringValue9);
			ContentItemSource contentItemSource = ((!(stringValue == "ExchangeAttachment")) ? ContentItemSource.SharePoint : ContentItemSource.Exchange);
			if (contentItemSource == ContentItemSource.Exchange)
			{
				text = text ?? GetStringValue(fields, "ListID");
				text2 = text2 ?? GetStringValue(fields, "ListItemID");
			}
			num = 8;
			if (contentItemSource == ContentItemSource.Exchange && !GenerateOwaAttachmentUrls(contentItemType, text, text2, text3, stringValue2, out address, out siteAddress, out previewUrl))
			{
				ULS.SendTraceTag(7201043u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Unable to generate OWA attachment URLs for docId={0} from listId={1}, listItemId={2} fileExtension={3}", num2, text, text2, text3);
				return null;
			}
			if (address == null)
			{
				ULS.SendTraceTag(7201044u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "No document address for docId={0}", num2);
				return null;
			}
			ContentItem contentItem = new ContentItem();
			contentItem.DocId = num2;
			contentItem.Address = address;
			contentItem.Title = stringValue2;
			contentItem.Summary = descriptionForItem;
			contentItem.SiteTitle = stringValue3;
			contentItem.Counts = new ActivityCounts
			{
				Views = views
			};
			contentItem.ItemType = contentItemType;
			contentItem.ItemSource = contentItemSource;
			contentItem.LastModified = dateTimeValue.ToUniversalTime();
			ContentItem contentItem2 = contentItem;
			if (siteAddress == null)
			{
				Uri rootUri = MiddleTierUtils.GetRootUri(contentItem2);
				if (rootUri != null)
				{
					contentItem2.SiteAddress = rootUri.AbsoluteUri;
				}
			}
			else
			{
				contentItem2.SiteAddress = siteAddress;
			}
			if (contentItem2.ItemSource == ContentItemSource.Exchange)
			{
				if (!string.IsNullOrEmpty(previewUrl))
				{
					contentItem2.PreviewInfo = new PreviewInfo
					{
						Address = previewUrl
					};
				}
			}
			else
			{
				num = 9;
				string stringValue13 = GetStringValue(fields, DocumentSelectProperties.WebId.ToString());
				string stringValue14 = GetStringValue(fields, DocumentSelectProperties.UniqueId.ToString());
				string stringValue15 = GetStringValue(fields, DocumentSelectProperties.PictureThumbnailURL.ToString());
				string stringValue16 = GetStringValue(fields, DocumentSelectProperties.ServerRedirectedPreviewURL.ToString());
				string stringValue17 = GetStringValue(fields, DocumentSelectProperties.DocumentPreviewMetadata.ToString());
				string documentType = DetermineFileExtension(stringValue4, text3, stringValue5);
				num = 10;
				contentItem2.PreviewInfo = PreviewProvider.GeneratePreviewInfo(stringValue10, stringValue13, stringValue14, num2, documentType, stringValue9, stringValue15, stringValue16, stringValue17);
			}
			if (contentItem2.ItemType == ContentItemType.Video)
			{
				EnsureVideoTemplates();
				if (!IsVideoReadyForPlay(fields))
				{
					ULS.SendTraceTag(18952659u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "CreateContentItemFromSearchRow - Video Docid {0}", num2);
					return null;
				}
			}
			contentItem2.RedirectAddress = (ApiContext.ClientPlatform.IsWebClient() ? GetRedirectAddressForWebClient(address, stringValue11, stringValue12, flag, videoPlayerUrlTemplate, contentItemType) : GetRedirectAddress(address, fields, videoPlayerUrlTemplate, contentItemType));
			num = 11;
			List<ActivityDataEdge> list = new List<ActivityDataEdge>();
			foreach (Edge edge in GetEdges(stringValue8))
			{
				EdgeType action;
				try
				{
					action = (EdgeType)edge.Properties.Action;
				}
				catch (InvalidCastException)
				{
					continue;
				}
				if (action == EdgeType.ModifiedTidbit || action == EdgeType.LikedTidbit || action == EdgeType.ViewedTidbit || action == EdgeType.Modified || action == EdgeType.ActivityTagFollow)
				{
					ActivityDataEdge activityDataEdge = new ActivityDataEdge();
					activityDataEdge.Action = action;
					activityDataEdge.ActorId = edge.ActorId;
					activityDataEdge.Time = DateTime.Parse(edge.Properties.Time).ToUniversalTime();
					activityDataEdge.Weight = edge.Properties.Weight;
					ActivityDataEdge activityDataEdge2 = activityDataEdge;
					if (action == EdgeType.ViewedTidbit)
					{
						activityDataEdge2.ViewCount = MiddleTierUtils.GetViewCountFromBlob(edge.Properties.Blob);
						if (contentItem2.Counts.Views < activityDataEdge2.ViewCount)
						{
							contentItem2.Counts.Views = activityDataEdge2.ViewCount;
						}
					}
					else
					{
						activityDataEdge2.OtherActorId = MiddleTierUtils.GetActorIdFromBlob(edge.Properties.Blob);
					}
					if (action == EdgeType.ActivityTagFollow)
					{
						contentItem2.FavoritedAt = activityDataEdge2.Time;
					}
					list.Add(activityDataEdge2);
				}
				else if (SearchResultsFederator.SpoEdgesToFederate != null && SearchResultsFederator.SpoEdgesToFederate.Contains(action))
				{
					ActivityDataEdge activityDataEdge3 = new ActivityDataEdge();
					activityDataEdge3.Action = action;
					activityDataEdge3.ActorId = edge.ActorId;
					activityDataEdge3.Time = DateTime.Parse(edge.Properties.Time).ToUniversalTime();
					activityDataEdge3.Weight = edge.Properties.Weight;
					ActivityDataEdge item = activityDataEdge3;
					list.Add(item);
				}
				if (action == EdgeType.Liked)
				{
					contentItem2.LikedByMe = true;
				}
			}
			MiddleTierUtils.GetNameAndEmailAddressFromUserProperty(stringValue6, out var name, out var email);
			MiddleTierUtils.GetNameAndEmailAddressFromUserProperty(stringValue7, out var name2, out var email2);
			contentItem2.InternalActivityData = new ActivityData
			{
				AuthorEmail = email,
				AuthorName = name,
				EditorEmail = email2,
				EditorName = name2,
				LastModified = contentItem2.LastModified,
				Created = dateTimeValue2.ToUniversalTime(),
				Edges = list
			};
			IList<ContentItemProperty> list2 = new List<ContentItemProperty>();
			if (ApiContext.ClientPlatform.IsWebClient())
			{
				list2.Add(new ContentItemProperty(ExtraProperties.IsFallbackItemInSPList.ToString(), flag));
				string stringValue18 = GetStringValue(fields, DocumentSelectProperties.SitePath.ToString());
				list2.Add(new ContentItemProperty(ExtraProperties.SPDocumentLibraryAddress.ToString(), GetSPDocumentLibraryAddress(address, stringValue10, stringValue18, videoChannelUrlTemplate, contentItem2.ItemType)));
				list2.Add(new ContentItemProperty(ExtraProperties.YammerAddress.ToString(), GetYammerAddress(address, stringValue12, stringValue11, flag, videoPlayerUrlTemplate, contentItem2.ItemType)));
				string stringValue19 = GetStringValue(fields, DocumentSelectProperties.SPWebUrl.ToString());
				num = 12;
				list2.Add(new ContentItemProperty(ExtraProperties.SPWebAddress.ToString(), GetSPWebAddress(stringValue19, stringValue11, address)));
			}
			if (AdditionalSelectProperties != null)
			{
				foreach (string additionalSelectProperty in AdditionalSelectProperties)
				{
					num = 13;
					if (SafeGetObjectValue(fields, additionalSelectProperty, out var o, StringComparison.InvariantCultureIgnoreCase))
					{
						list2.Add(new ContentItemProperty(additionalSelectProperty, o));
					}
				}
				num = 14;
			}
			if (list2.Count > 0)
			{
				ContentItemProperty contentItemProperty = list2.FirstOrDefault((ContentItemProperty x) => string.Equals(x.Name, ExtraProperties.SPDocumentLibraryAddress.ToString(), StringComparison.OrdinalIgnoreCase));
				if (contentItemProperty != null && contentItemProperty.Value != null)
				{
					contentItemProperty.Value = contentItemProperty.Value.Replace("%20", " ");
				}
				contentItem2.Properties = list2;
			}
			return contentItem2;
		}
		catch (InvalidCastException ex2)
		{
			ULS.SendTraceTag(20313815u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "CreateContentItemFromSearchRow - InvalidCastException. DocId:{0}, ParsingStage:{1}, Exception:{2}", num2, num, ex2);
			return null;
		}
		catch (NullReferenceException)
		{
			if (!(fields is DataRow dataRow))
			{
				throw;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (DataColumn column in dataRow.Table.Columns)
			{
				if (!string.IsNullOrEmpty(column.ColumnName) && dataRow.IsNull(column.ColumnName))
				{
					hashSet.Add(column.ColumnName);
				}
			}
			ULS.SendTraceTag(20481225u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "CreateContentItemFromSearchRow - NRE. DocId:{0}, Null properties: {1}", num2, string.Join(",", hashSet));
			return null;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20481226u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "CreateContentItemFromSearchRow - Exception. DocId:{0}, Exception: {1}", num2, ex4);
			return null;
		}
	}

	private string GetDescriptionForItem(string secondaryFileExtension, object fields)
	{
		string stringValue = GetStringValue(fields, DocumentSelectProperties.HitHighlightedSummary.ToString());
		string text = ((secondaryFileExtension == "mp4") ? GetStringValue(fields, DocumentSelectProperties.Description.ToString()) : null);
		if (string.IsNullOrWhiteSpace(text) && stringValue != null)
		{
			text = (ApiContext.ClientPlatform.IsWebClient() ? stringValue : WebUtility.HtmlDecode(stringValue).Replace("<ddd/>", "…").Replace("<c0>", string.Empty)
				.Replace("</c0>", string.Empty)
				.Replace("\r", string.Empty)
				.Replace("\n", " "));
		}
		return text;
	}

	private bool IsVideoReadyForPlay(object fields)
	{
		string stringValue = GetStringValue(fields, DocumentSelectProperties.VideoProcessingStatus.ToString());
		ULS.SendTraceTag(18952660u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "IsVideoReadyForPlay - videoProcessingStatus: {0} videoPlayerUrlTemplate: {1}", stringValue, videoPlayerUrlTemplate);
		if (!string.IsNullOrEmpty(videoPlayerUrlTemplate))
		{
			return "2".Equals(stringValue);
		}
		return false;
	}

	private string GetRedirectAddress(string address, object fields, string template, ContentItemType type)
	{
		string text = ExtractFirstParsableUri(fields, DocumentSelectProperties.ServerRedirectedURL.ToString(), DocumentSelectProperties.DefaultEncodingURL.ToString());
		return type switch
		{
			ContentItemType.Video => string.Format(CultureInfo.InvariantCulture, template, new object[1] { text }), 
			ContentItemType.Pdf => address, 
			_ => text, 
		};
	}

	private bool GenerateOwaAttachmentUrls(ContentItemType contentItemType, string listId, string listItemId, string fileExtension, string title, out string address, out string siteAddress, out string previewUrl)
	{
		if (listId == null || listItemId == null || fileExtension == null)
		{
			address = null;
			siteAddress = null;
			previewUrl = null;
			return false;
		}
		address = string.Format(CultureInfo.InvariantCulture, "{0}/owa/?viewmodel=IAttachmentViewModelPopoutFactory&AttachmentId={1}&ItemId={2}&AttachmentName={3}.{4}", OwaRootUri, WebUtility.UrlEncode(listItemId), WebUtility.UrlEncode(listId), WebUtility.UrlEncode(title), WebUtility.UrlEncode(fileExtension));
		siteAddress = string.Format(CultureInfo.InvariantCulture, "{0}/owa/?viewmodel=ReadMessageItem&ItemID={1}", new object[2]
		{
			OwaRootUri,
			WebUtility.UrlEncode(listId)
		});
		if (ExchangeSupportedPreviewItemTypes.Contains(contentItemType))
		{
			if (ApiContext.LegacyExoPreviewAddressOverride)
			{
				previewUrl = string.Format(CultureInfo.InvariantCulture, "{0}/owa/service.svc/s/GetAttachmentPreview?id={1}", new object[2]
				{
					OwaRootUri,
					WebUtility.UrlEncode(listItemId)
				});
			}
			else
			{
				previewUrl = GenerateExchangePreviewUrl(listItemId);
			}
		}
		else
		{
			previewUrl = null;
		}
		return true;
	}

	private string ExtractFirstParsableUri(object fields, params string[] uriFieldNames)
	{
		foreach (string propertyName in uriFieldNames)
		{
			string stringValue = GetStringValue(fields, propertyName);
			string text = ParseIntoAbsoluteUri(stringValue);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	private string ParseIntoAbsoluteUri(string uri)
	{
		if (!string.IsNullOrEmpty(uri))
		{
			try
			{
				return new Uri(uri, UriKind.Absolute).AbsoluteUri;
			}
			catch (Exception)
			{
				try
				{
					return new Uri(SharePointUri + "/" + uri, UriKind.Absolute).AbsoluteUri;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(7201045u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to parse URI into absolute URI: {0}", ex2.Message);
				}
			}
		}
		return null;
	}

	private void EnsureVideoTemplates()
	{
		if (videoTemplatesLookupDone)
		{
			return;
		}
		videoTemplatesLookupDone = true;
		try
		{
			VideoTemplates videoTemplates = GetVideoTemplates();
			if (videoTemplates != null)
			{
				videoPlayerUrlTemplate = videoTemplates.PlayerUrl;
				videoChannelUrlTemplate = videoTemplates.ChannelUrl;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8938122u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Could not get video URL templates - Error: {0}, StackTrace: {1}", ex.Message, ex.StackTrace);
		}
	}

	private static IList<Edge> GetEdges(string edgesJson)
	{
		if (string.IsNullOrEmpty(edgesJson))
		{
			return new List<Edge>();
		}
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(IList<Edge>), new Type[2]
		{
			typeof(Edge),
			typeof(EdgeProperties)
		});
		byte[] bytes = Encoding.UTF8.GetBytes(edgesJson);
		using MemoryStream stream = new MemoryStream(bytes);
		return (IList<Edge>)dataContractJsonSerializer.ReadObject(stream);
	}

	internal static ContentItemType GetContentItemType(string contentClass, string fileType, string fileExtension, string secondaryFileExtension, string contentTypeId)
	{
		ContentItemType contentItemType = ContentItemType.Unknown;
		if (!string.IsNullOrEmpty(contentTypeId) && contentTypeId.StartsWith("0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.Story;
		}
		else if (!string.IsNullOrEmpty(contentTypeId) && contentTypeId.StartsWith("0x010100F3754F12A9B6490D9622A01FE9D8F012", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.Video;
		}
		else if (!string.IsNullOrEmpty(contentClass) && contentClass.Equals("externallink", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.ExternalContent;
		}
		if (contentItemType == ContentItemType.Other || contentItemType == ContentItemType.Unknown)
		{
			contentItemType = ContentItemTypeHelper.GetTypeFromContentClass(contentClass);
		}
		if (contentItemType == ContentItemType.Other || contentItemType == ContentItemType.Unknown)
		{
			contentItemType = ContentItemTypeHelper.GetTypeFromFileExtension(DetermineFileExtension(fileType, fileExtension, secondaryFileExtension));
		}
		return contentItemType;
	}

	internal static bool IsFallbackItemInSPList(string defaultEncodingUrl, string primaryFileExtension, string secondaryFileExtension, string contentTypeId)
	{
		if ((string.IsNullOrEmpty(contentTypeId) || (!contentTypeId.StartsWith("0x010100F3754F12A9B6490D9622A01FE9D8F012") && !contentTypeId.StartsWith("0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D"))) && !string.IsNullOrWhiteSpace(primaryFileExtension) && !string.IsNullOrWhiteSpace(defaultEncodingUrl) && primaryFileExtension.ToUpper() == "ASPX" && primaryFileExtension != secondaryFileExtension)
		{
			return !defaultEncodingUrl.EndsWith("_.000");
		}
		return false;
	}

	internal static string GetRedirectAddressForWebClient(string address, string serverRedirectedUrl, string defaultEncodingUrl, bool isFallbackItemInSPList, string videoPlayerUrlTemplate, ContentItemType type)
	{
		if (type == ContentItemType.Video && !string.IsNullOrEmpty(defaultEncodingUrl))
		{
			if (videoPlayerUrlTemplate == null)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, videoPlayerUrlTemplate, new object[1] { Uri.EscapeDataString(defaultEncodingUrl) });
		}
		if (isFallbackItemInSPList)
		{
			return defaultEncodingUrl;
		}
		if (type == ContentItemType.Pdf || string.IsNullOrEmpty(serverRedirectedUrl))
		{
			return address;
		}
		return ActionUrlRegex.Replace(serverRedirectedUrl, ActionUrlRegexReplace);
	}

	internal static string GetYammerAddress(string address, string defaultEncodingUrl, string serverRedirectedUrl, bool isFallbackItemInSPList, string videoPlayerUrlTemplate, ContentItemType type)
	{
		if (type == ContentItemType.Video && !string.IsNullOrEmpty(defaultEncodingUrl))
		{
			if (videoPlayerUrlTemplate == null)
			{
				return null;
			}
			string input = Uri.EscapeDataString(WebUtility.UrlDecode(defaultEncodingUrl));
			string text = YammerVideoRegex.Replace(input, YammerVideoRegexReplace);
			return string.Format(CultureInfo.InvariantCulture, videoPlayerUrlTemplate, new object[1] { text });
		}
		if (isFallbackItemInSPList)
		{
			return defaultEncodingUrl;
		}
		if (string.IsNullOrEmpty(address))
		{
			return null;
		}
		string text2 = Uri.EscapeUriString(WebUtility.UrlDecode(address));
		if (!string.IsNullOrEmpty(serverRedirectedUrl))
		{
			text2 += "?Web=1";
		}
		return text2;
	}

	internal static string GetSPDocumentLibraryAddress(string address, string siteId, string sitePath, string videoChannelUrlTemplate, ContentItemType type)
	{
		if (type == ContentItemType.ExternalContent && !string.IsNullOrEmpty(sitePath))
		{
			return sitePath.Split(';')[0];
		}
		Regex regex;
		switch (type)
		{
		case ContentItemType.Video:
			if (videoChannelUrlTemplate == null)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, videoChannelUrlTemplate, new object[1] { siteId });
		default:
			regex = SPDocumentLibraryRegex;
			break;
		case ContentItemType.Story:
			regex = SPDocumentLibraryStoryRegex;
			break;
		}
		Regex regex2 = regex;
		if (!regex2.IsMatch(address))
		{
			return null;
		}
		return regex2.Match(address).Groups[1].Value;
	}

	internal static string GetSPWebAddress(string webUrl, string serverRedirectedUrl, string address)
	{
		if (!string.IsNullOrEmpty(webUrl))
		{
			return webUrl;
		}
		if (string.IsNullOrEmpty(serverRedirectedUrl) && string.IsNullOrEmpty(address))
		{
			return null;
		}
		string text = (string.IsNullOrEmpty(serverRedirectedUrl) ? address : serverRedirectedUrl);
		int num = text.IndexOf("_layouts/", StringComparison.Ordinal);
		if (num == -1)
		{
			return null;
		}
		return text.Substring(0, num);
	}

	private static string DetermineFileExtension(string fileType, string fileExtension, string secondaryFileExtension)
	{
		return secondaryFileExtension ?? fileType ?? fileExtension;
	}

	protected void CreateTagsFromSearchRow(object fields, Dictionary<ulong, IList<string>> tagsMap)
	{
		string stringValue = GetStringValue(fields, BasicProperties.Edges.ToString());
		foreach (Edge edge in GetEdges(stringValue))
		{
			EdgeProperties properties = edge.Properties;
			int action = properties.Action;
			if (action == 1046)
			{
				ulong actorId = edge.ActorId;
				string stringFromBlobContent = MiddleTierUtils.GetStringFromBlobContent(edge.Properties.BlobContent);
				if (!tagsMap.ContainsKey(actorId))
				{
					tagsMap.Add(actorId, new List<string> { stringFromBlobContent });
				}
				else
				{
					tagsMap[actorId].Add(stringFromBlobContent);
				}
			}
		}
	}

	protected IList<Edge> CreateTagEdgesFromSearchRow(object fields)
	{
		string stringValue = GetStringValue(fields, BasicProperties.Edges.ToString());
		return (from e in GetEdges(stringValue)
			where e.Properties.Action == 1046
			select e).ToList();
	}

	protected ulong? CreateActivityTagIdFromSearchRow(object fields)
	{
		ulong longValue = (ulong)GetLongValue(fields, BasicProperties.DocId.ToString());
		if (longValue == 0)
		{
			return null;
		}
		return longValue;
	}

	protected User CreateUserFromSearchRow(object fields)
	{
		ulong num = 0uL;
		try
		{
			num = (ulong)GetLongValue(fields, BasicProperties.DocId.ToString());
			string stringValue = GetStringValue(fields, PersonSelectProperties.AADObjectID.ToString());
			if (num == 0)
			{
				ULS.SendTraceTag(7206083u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "The user object returned from search contained no doc ID");
				return null;
			}
			if (!Guid.TryParse(stringValue, out var result))
			{
				ULS.SendTraceTag(8938123u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "The user object returned from search contained no AadObjectID, or it was in invalid format: {0}", stringValue);
			}
			string stringValue2 = GetStringValue(fields, PersonSelectProperties.PreferredName.ToString());
			string stringValue3 = GetStringValue(fields, PersonSelectProperties.Department.ToString());
			string stringValue4 = GetStringValue(fields, PersonSelectProperties.Jobtitle.ToString());
			string stringValue5 = GetStringValue(fields, PersonSelectProperties.UserName.ToString());
			string stringValue6 = GetStringValue(fields, PersonSelectProperties.OfficeNumber.ToString());
			string stringValue7 = GetStringValue(fields, PersonSelectProperties.WorkPhone.ToString());
			string stringValue8 = GetStringValue(fields, PersonSelectProperties.SipAddress.ToString());
			string stringValue9 = GetStringValue(fields, PersonSelectProperties.AccountName.ToString());
			string stringValue10 = GetStringValue(fields, PersonSelectProperties.WorkEmail.ToString());
			string profileImageAddress = ProfileUrlBuider.BuildProfileImageUrl(stringValue5);
			bool booleanValue = GetBooleanValue(fields, PersonSelectProperties.OfficeGraphEnabled.ToString(), defaultValue: true);
			User user = new User();
			user.ActorId = num;
			user.FullName = stringValue2;
			user.Email = stringValue5;
			user.UserName = stringValue5;
			user.Department = stringValue3;
			user.JobTitle = stringValue4;
			user.ProfileImageAddress = profileImageAddress;
			user.OfficeLocation = stringValue6;
			user.AadObjectId = result;
			user.WorkEmail = stringValue10;
			user.HasOptedOut = !booleanValue;
			user.WorkPhone = stringValue7;
			user.SipAddress = stringValue8;
			user.AccountName = stringValue9;
			return user;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7206084u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Failed to create user object from doc ID {0}: {1}", num, ex);
			return null;
		}
	}

	protected void AddUserOrgDataFromSearchRow(object fields, User user, SharePointPersonProperties personProperties)
	{
		User user2 = CreateUserFromSearchRow(fields);
		if (user2 == null)
		{
			return;
		}
		string stringValue = GetStringValue(fields, BasicProperties.Edges.ToString());
		foreach (Edge edge in GetEdges(stringValue))
		{
			EdgeProperties properties = edge.Properties;
			if (properties == null)
			{
				continue;
			}
			switch ((EdgeType)properties.Action)
			{
			case EdgeType.OrgColleague:
				if (personProperties.HasFlag(SharePointPersonProperties.Peers))
				{
					user.Peers = SafeAddToCollection(user.Peers, user2);
				}
				break;
			case EdgeType.OrgDirect:
				if (personProperties.HasFlag(SharePointPersonProperties.Directs))
				{
					user.Directs = SafeAddToCollection(user.Directs, user2);
				}
				break;
			case EdgeType.OrgManager:
				if (personProperties.HasFlag(SharePointPersonProperties.Manager))
				{
					user.Managers = SafeAddToCollection(user.Managers, user2);
				}
				break;
			case EdgeType.PeopleRelation:
				user2.SocialWeight = edge.Properties.Weight;
				if (user.ActorId == user2.ActorId)
				{
					user.SocialWeight = user2.SocialWeight;
				}
				if (personProperties.HasFlag(SharePointPersonProperties.RelatedPeople) && user.IsMe)
				{
					User user5 = new User(user2);
					user5.SortRank = edge.Properties.Weight;
					User item3 = user5;
					user.RelatedPeople = SafeAddToCollection(user.RelatedPeople, item3);
				}
				break;
			case EdgeType.WorkingWith:
			{
				if (user2.ActorId == user.ActorId)
				{
					break;
				}
				if (personProperties.HasFlag(SharePointPersonProperties.BothWorkWith) && edge.ActorId != user.ActorId && user2.ActorId != user.ActorId)
				{
					User user3 = new User(user2);
					user3.SortRank = edge.Properties.Weight;
					User item = user3;
					user.CommonColleagues = SafeAddToCollection(user.CommonColleagues, item);
					break;
				}
				User user4 = new User(user2);
				user4.SortRank = edge.Properties.Weight;
				User item2 = user4;
				if (user.IsMe || edge.ActorId == user.ActorId)
				{
					user.WorkingWith = SafeAddToCollection(user.WorkingWith, item2);
				}
				break;
			}
			}
		}
	}
}
