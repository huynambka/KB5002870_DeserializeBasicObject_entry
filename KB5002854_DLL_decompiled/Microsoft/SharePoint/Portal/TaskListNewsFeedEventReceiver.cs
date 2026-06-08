using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaskListNewsFeedEventReceiver : SPItemEventReceiver
{
	internal class WMAHint
	{
		public Guid SiteId;

		public Guid WebId;

		public Guid ListId;

		public DateTime CreatedDate;
	}

	private const string ListNameToken = "{TLNFListName}";

	private const string AssignerToken = "{Assigner}";

	private const string SiteNameToken = "{TLNFSiteName}";

	internal const string NewAssignmentPostDefinition = "Microsoft.Sharepoint.Portal.NewsFeedNewAssignment";

	internal const string NewAssignmentFromSyncPostDefinition = "Microsoft.Sharepoint.Portal.NewsFeedNewAssignmentFromSync";

	public override void ItemAdded(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemAdded(properties);
		if (HasAssignedToChanged(properties))
		{
			SPField assignedField = properties.List.Fields[SPBuiltInFieldId.AssignedTo];
			UpdateUserFeed(properties, assignedField);
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		((SPItemEventReceiver)this).ItemUpdated(properties);
		if (HasAssignedToChanged(properties))
		{
			SPField assignedField = properties.List.Fields[SPBuiltInFieldId.AssignedTo];
			if (((IEnumerable)properties.AfterProperties).OfType<DictionaryEntry>().Any((DictionaryEntry property) => property.Key.Equals(assignedField.InternalName)))
			{
				UpdateUserFeed(properties, assignedField);
			}
		}
	}

	private static bool HasAssignedToChanged(SPItemEventProperties properties)
	{
		if (properties.AfterProperties != null)
		{
			object obj = properties.AfterProperties["AssignedTo"];
			if (obj != null)
			{
				return properties.List.Fields.Contains(SPBuiltInFieldId.AssignedTo);
			}
			return false;
		}
		return false;
	}

	private static void UpdateUserFeed(SPItemEventProperties properties, SPField assignedField)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		object obj = ((SPItem)properties.ListItem)[assignedField.InternalName];
		SPFieldUserValueCollection val = (SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null);
		SPFieldUserValueCollection val2 = (SPFieldUserValueCollection)(properties.List.Fields.Contains(SPBuiltInFieldId.PreviouslyAssignedTo) ? /*isinst with value type is only supported in some contexts*/: null);
		if (val == null)
		{
			string text = properties.ListItem[SPBuiltInFieldId.AssignedTo] as string;
			if (!string.IsNullOrEmpty(text))
			{
				val = new SPFieldUserValueCollection(properties.ListItem.ParentList.ParentWeb, text);
			}
		}
		if (val == null || ((List<SPFieldUserValue>)(object)val).Count <= 0)
		{
			return;
		}
		SPServiceContext context = SPServiceContext.GetContext(properties.Site);
		UserProfileManager userProfileManager = new UserProfileManager(context);
		foreach (SPFieldUserValue user in (List<SPFieldUserValue>)(object)val)
		{
			try
			{
				if (val2 != null && ((IEnumerable<SPFieldUserValue>)val2).Any((SPFieldUserValue pa) => pa.User.UserToken.CompareUser(user.User.UserToken)))
				{
					continue;
				}
				string siteLink = SPUtility.ConcatUrls(properties.WebUrl, properties.List.RootFolder.Url);
				UserProfile userProfile = userProfileManager.GetUserProfile(((SPPrincipal)user.User).LoginName);
				if (userProfile != null && (userProfile.PersonalSiteCapabilities & PersonalSiteCapabilities.Social) == PersonalSiteCapabilities.Social)
				{
					SPSocialFeedManager feedManager = new SPSocialFeedManager(userProfile, context, user.User.UserToken);
					if (!HasRecentPost(feedManager, siteLink))
					{
						if (!((SPPrincipal)user.User).LoginName.Equals(properties.UserLoginName, StringComparison.OrdinalIgnoreCase))
						{
							PostToFeed(properties, siteLink, feedManager);
						}
						WriteWMAHint(properties, user.User.UserToken, context, userProfile);
					}
				}
				else
				{
					ULS.SendTraceTag(2429603u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Task List News Feed did not find a user profile for user {0}", ((SPPrincipal)user.User).LoginName);
				}
			}
			catch (UserNotFoundException)
			{
				ULS.SendTraceTag(2404378u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Task List News Feed did not find a user profile for user {0}", ((SPPrincipal)user.User).LoginName);
			}
			catch (TimeoutException)
			{
				ULS.SendTraceTag(2404379u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Task List News Feed could not get the feed manager for user {0}", ((SPPrincipal)user.User).LoginName);
			}
		}
	}

	private static void PostToFeed(SPItemEventProperties properties, string siteLink, SPSocialFeedManager feedManager)
	{
		try
		{
			SPSocialPostCreationData sPSocialPostCreationData = new SPSocialPostCreationData();
			sPSocialPostCreationData.UpdateStatusText = false;
			sPSocialPostCreationData.DefinitionData = new SPSocialPostDefinitionData();
			SPSocialPostCreationData sPSocialPostCreationData2 = sPSocialPostCreationData;
			sPSocialPostCreationData2.DefinitionData.Name = "Microsoft.Sharepoint.Portal.NewsFeedNewAssignmentFromSync";
			List<SPSocialPostDefinitionDataItem> list = new List<SPSocialPostDefinitionDataItem>();
			if (!properties.List.ReadOnlyUI)
			{
				sPSocialPostCreationData2.DefinitionData.Name = "Microsoft.Sharepoint.Portal.NewsFeedNewAssignment";
				list.Add(new SPSocialPostDefinitionDataItem
				{
					PlaceholderName = "{Assigner}",
					AccountName = properties.UserLoginName,
					ItemType = SPSocialPostDefinitionDataItemType.User
				});
			}
			list.Add(new SPSocialPostDefinitionDataItem
			{
				PlaceholderName = "{TLNFSiteName}",
				Text = properties.Web.Title,
				Uri = new UriBuilder(properties.WebUrl).Uri,
				ItemType = SPSocialPostDefinitionDataItemType.Link
			});
			list.Add(new SPSocialPostDefinitionDataItem
			{
				PlaceholderName = "{TLNFListName}",
				Text = properties.List.Title,
				Uri = new UriBuilder(siteLink).Uri,
				ItemType = SPSocialPostDefinitionDataItemType.Link
			});
			sPSocialPostCreationData2.DefinitionData.Items = list.ToArray();
			feedManager.CreatePost(null, sPSocialPostCreationData2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2404380u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Failed to communicate with Social feed. Exception is {0}", ex.Message);
		}
	}

	private static bool HasRecentPost(SPSocialFeedManager feedManager, string siteLink)
	{
		try
		{
			SPSocialFeedOptions sPSocialFeedOptions = new SPSocialFeedOptions();
			sPSocialFeedOptions.NewerThan = DateTime.UtcNow.AddMinutes(-1.0);
			SPSocialFeedOptions options = sPSocialFeedOptions;
			SPSocialFeed mentions = feedManager.GetMentions(clearUnreadMentions: false, options);
			SPSocialThread[] threads = mentions.Threads;
			foreach (SPSocialThread sPSocialThread in threads)
			{
				SPSocialPost rootPost = sPSocialThread.RootPost;
				if (rootPost.Overlays.Any((SPSocialDataOverlay overlay) => overlay.OverlayType == SPSocialDataOverlayType.Link && overlay.LinkUri.AbsoluteUri.Equals(siteLink, StringComparison.OrdinalIgnoreCase)))
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2404381u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Failed to communicate with Social feed. Exception is {0}", ex.Message);
		}
		return false;
	}

	private static void WriteWMAHint(SPItemEventProperties properties, SPUserToken userToken, SPServiceContext siteContext, UserProfile userProfile)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(2429632u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, "Task List News Feed checking wmahint for user {0}, list {1}", userProfile.AccountName, properties.ListId);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					using SPS2SAppExecutionContext sPS2SAppExecutionContext = new SPS2SAppExecutionContext(userProfile, null, siteContext, userToken);
					sPS2SAppExecutionContext.Impersonate(siteContext, userToken);
					if ((!sPS2SAppExecutionContext.IsLocal) ? UpdateHintsRemote(properties, sPS2SAppExecutionContext) : UpdateHintsLocally(sPS2SAppExecutionContext.Web, properties))
					{
						ULS.SendTraceTag(2429633u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Task List News Feed updated wmahint for user {0}, list {1}", userProfile.AccountName, properties.ListId);
					}
					else
					{
						ULS.SendTraceTag(2429634u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Task List News Feed wmahint already exists for user {0}, list {1}", userProfile.AccountName, properties.ListId);
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2429635u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, "Task List News Feed was unable to update wmahint for user {0}, list {1} because: {2}", userProfile.AccountName, properties.ListId, ex.Message);
		}
	}

	private static bool UpdateHintsRemote(SPItemEventProperties properties, SPS2SAppExecutionContext context)
	{
		object value = null;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		List<WMAHint> source = new List<WMAHint>();
		ClientContext clientContext = context.ClientContext;
		PropertyValues allProperties = clientContext.Web.AllProperties;
		((ClientRuntimeContext)clientContext).Load<PropertyValues>(allProperties, new Expression<Func<PropertyValues, object>>[0]);
		((ClientRuntimeContext)clientContext).ExecuteQuery();
		if (allProperties.FieldValues.TryGetValue("wmahint", out value))
		{
			string text = value as string;
			if (!string.IsNullOrEmpty(text))
			{
				source = javaScriptSerializer.Deserialize<List<WMAHint>>(text);
			}
		}
		if (!source.Any((WMAHint hint) => hint.ListId == properties.ListId))
		{
			source = source.Where((WMAHint hint) => hint.CreatedDate >= DateTime.UtcNow.Subtract(new TimeSpan(2, 0, 0, 0))).ToList();
			source.Add(new WMAHint
			{
				SiteId = ((SPEventPropertiesBase)properties).SiteId,
				WebId = properties.Web.ID,
				ListId = properties.ListId,
				CreatedDate = DateTime.UtcNow
			});
			allProperties["wmahint"] = javaScriptSerializer.Serialize(source);
			clientContext.Web.Update();
			((ClientRuntimeContext)clientContext).ExecuteQuery();
			return true;
		}
		return false;
	}

	private static bool UpdateHintsLocally(SPWeb web, SPItemEventProperties properties)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		List<WMAHint> source = new List<WMAHint>();
		Hashtable allProperties = web.AllProperties;
		if (allProperties.ContainsKey("wmahint"))
		{
			string text = allProperties["wmahint"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				source = javaScriptSerializer.Deserialize<List<WMAHint>>(text);
			}
		}
		if (!source.Any((WMAHint hint) => hint.ListId == properties.ListId))
		{
			source = source.Where((WMAHint hint) => hint.CreatedDate >= DateTime.UtcNow.Subtract(new TimeSpan(2, 0, 0, 0))).ToList();
			source.Add(new WMAHint
			{
				SiteId = ((SPEventPropertiesBase)properties).SiteId,
				WebId = properties.Web.ID,
				ListId = properties.ListId,
				CreatedDate = DateTime.UtcNow
			});
			allProperties["wmahint"] = javaScriptSerializer.Serialize(source);
			web.Update();
			return true;
		}
		return false;
	}
}
