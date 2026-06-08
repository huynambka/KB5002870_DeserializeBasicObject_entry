using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaxonomyItemAsyncEventReceiver : SPItemEventReceiver
{
	private static bool AreTagsAndNotesDeprecated => VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TagsAndNotesDeprecation);

	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (!AreTagsAndNotesDeprecated)
		{
			UpdateSocialTags(properties);
		}
		((SPItemEventReceiver)this).ItemAdded(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		if (!AreTagsAndNotesDeprecated)
		{
			UpdateSocialTags(properties);
		}
		((SPItemEventReceiver)this).ItemUpdated(properties);
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "3067afc8-5e8e-44c3-a4e3-21e7c229af83", "bf217e6e-5f10-48d3-8027-d90262c941c3" })]
	private static void UpdateSocialTags(SPItemEventProperties properties)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		try
		{
			if (properties.BeforeProperties["TaxCatchAll"] == properties.AfterProperties["TaxCatchAll"])
			{
				string text = properties.BeforeProperties["TaxCatchAll"] as string;
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(1731292535u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No work to do in social push.  CatchAll field is empty");
					return;
				}
				ULS.SendTraceTag(1731292536u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "No work to do in social push.  CatchAll field is {0}", text);
				return;
			}
			ULS.SendTraceTag(1731354979u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Starting social push.");
			SPServiceContext context;
			SPServiceContextScope val = new SPServiceContextScope(context = SPServiceContext.GetContext(properties.Site));
			try
			{
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				TaxonomySession taxonomySession = null;
				SocialTagManager socialTagManager = null;
				Uri uri = null;
				UserProfile owner = null;
				if (properties.AfterUrl != null)
				{
					uri = new Uri(SPUrlUtility.CombineUrl(properties.WebUrl, properties.AfterUrl));
				}
				if (properties.BeforeProperties["TaxCatchAll"] != null)
				{
					SPFieldLookupValueCollection val2 = new SPFieldLookupValueCollection((string)properties.BeforeProperties["TaxCatchAll"]);
					foreach (SPFieldLookupValue item in (List<SPFieldLookupValue>)(object)val2)
					{
						dictionary[item.LookupId] = false;
					}
				}
				if (properties.AfterProperties["TaxCatchAll"] != null)
				{
					SPFieldLookupValueCollection val3 = new SPFieldLookupValueCollection((string)properties.AfterProperties["TaxCatchAll"]);
					foreach (SPFieldLookupValue item2 in (List<SPFieldLookupValue>)(object)val3)
					{
						Guid termId;
						if (dictionary.ContainsKey(item2.LookupId))
						{
							dictionary[item2.LookupId] = true;
						}
						else if (TaxonomyField.GetGuidOfWssId(properties.OpenSite(), item2.LookupId, out termId))
						{
							if (taxonomySession == null)
							{
								taxonomySession = new TaxonomySession(properties.OpenSite());
							}
							Term term = taxonomySession.GetTerm(termId);
							if (term == null || term.TermSet.Group.IsSiteCollectionGroup)
							{
								continue;
							}
							if (uri == null)
							{
								uri = new Uri(properties.Web.Url + '/' + properties.ListItem.Url);
							}
							if (socialTagManager == null)
							{
								if (!UserProfileApplicationProxy.IsAvailable(context))
								{
									return;
								}
								if (!CanUserDoSocialPush(context, properties.UserLoginName, ref owner))
								{
									ULS.SendTraceTag(4281366u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "User '{0}' does not have necessary permissions for social push, so exiting.", properties.UserLoginName);
									return;
								}
								socialTagManager = new SocialTagManager(context);
							}
							string itemName = GetItemName(properties, uri);
							socialTagManager.AddTag(uri, term, string.IsNullOrEmpty(itemName) ? null : itemName, owner);
							ULS.SendTraceTag(1731292537u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Pushing value {0} for {1} to social store.", term.Name, uri.ToString());
						}
						else
						{
							ULS.SendTraceTag(1731354980u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Couldn't find taxonomy ID {0} in Social Push.", item2.LookupId);
						}
					}
				}
				foreach (KeyValuePair<int, bool> item3 in dictionary)
				{
					if (item3.Value || !TaxonomyField.GetGuidOfWssId(properties.OpenSite(), item3.Key, out var termId2))
					{
						continue;
					}
					if (taxonomySession == null)
					{
						taxonomySession = new TaxonomySession(properties.OpenSite());
					}
					Term term2 = taxonomySession.GetTerm(termId2);
					if (term2 == null)
					{
						continue;
					}
					if (uri == null)
					{
						uri = new Uri(properties.Web.Url + '/' + properties.ListItem.Url);
					}
					if (socialTagManager == null)
					{
						if (!UserProfileApplicationProxy.IsAvailable(context))
						{
							break;
						}
						if (!CanUserDoSocialPush(context, properties.UserLoginName, ref owner))
						{
							ULS.SendTraceTag(4281367u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "User '{0}' does not have necessary permissions for social push, so exiting.", properties.UserLoginName);
							break;
						}
						socialTagManager = new SocialTagManager(context);
					}
					socialTagManager.DeleteTag(owner, uri, term2);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UserProfileException ex)
		{
			ULS.SendTraceTag(1667381356u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1634165553u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, ex2.ToString());
			throw;
		}
	}

	private static string GetItemName(SPItemEventProperties properties, Uri uri)
	{
		string text = null;
		if (properties.AfterProperties["vti_title"] != null)
		{
			text = properties.AfterProperties["vti_title"].ToString();
		}
		if (string.IsNullOrEmpty(text))
		{
			text = uri.Segments[checked(uri.Segments.Length - 1)];
		}
		return text;
	}

	private static bool CanUserDoSocialPush(SPServiceContext serviceContext, string userLoginName, ref UserProfile owner)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		bool originalUserHasSocialPermissions = false;
		UserProfile tempOwner = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UserProfileManager userProfileManager = new UserProfileManager(serviceContext);
			if (userProfileManager != null)
			{
				UserProfile userProfile = userProfileManager.GetUserProfile(userLoginName);
				originalUserHasSocialPermissions = userProfile != null && (userProfile.PersonalSiteCapabilities.HasFlag(PersonalSiteCapabilities.Social) || userProfile.CanUseMicrobloggingAndFollowing);
				if (originalUserHasSocialPermissions)
				{
					tempOwner = userProfile;
				}
			}
		});
		owner = tempOwner;
		return originalUserHasSocialPermissions;
	}
}
