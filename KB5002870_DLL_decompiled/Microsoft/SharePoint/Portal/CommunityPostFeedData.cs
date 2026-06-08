using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal class CommunityPostFeedData
{
	private static readonly Regex atMentionAliasRegex = new Regex("<span[^>]*\\s+data-atmention=\\\"([^\\\"]*)\\\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex atMentionDisplayRegex = new Regex("<span[^>]*\\s+data-atname=\\\"([^\\\"]*)\\\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex hashTagAliasRegex = new Regex("<span[^>]*\\s+data-hashtag=\\\"([^\\\"]*)\\\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex hashTagNameRegex = new Regex("<span[^>]*\\s+data-hashname=\\\"([^\\\"]*)\\\"", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private List<Term> resolvedTerms;

	private SPSite site;

	internal List<string> MentionAlias { get; private set; }

	internal List<string> MentionDisplayName { get; private set; }

	internal List<string> TagIds { get; private set; }

	private List<string> TagNames { get; set; }

	internal List<Term> TagTerms
	{
		get
		{
			//IL_0264: Expected O, but got Unknown
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Expected O, but got Unknown
			if (resolvedTerms == null)
			{
				try
				{
					TaxonomySession taxonomySession = new TaxonomySession(site);
					TermStore defaultKeywordsTermStore = taxonomySession.DefaultKeywordsTermStore;
					if (defaultKeywordsTermStore != null && defaultKeywordsTermStore.IsOnline)
					{
						List<Guid> list = new List<Guid>();
						bool flag = false;
						for (int i = 0; i < TagIds.Count; i = checked(i + 1))
						{
							if (Guid.TryParse(TagIds[i], out var result))
							{
								if (result == Guid.Empty)
								{
									string text = ((i < TagNames.Count) ? TagNames[i] : string.Empty);
									if (!string.IsNullOrEmpty(text))
									{
										TermCollection terms = defaultKeywordsTermStore.HashTagsTermSet.GetTerms(text, trimUnavailable: false);
										if (terms != null && terms.Count >= 1)
										{
											Term term = terms[0];
											if (term.IsAvailableForTagging)
											{
												TagIds[i] = term.Id.ToString();
												result = term.Id;
											}
											else
											{
												ULS.SendTraceTag(2476116u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPostFeedData. Tag {0} is not available for tagging", text);
											}
										}
										else
										{
											try
											{
												ULS.SendTraceTag(2476117u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Verbose, "CommunityPostFeedData - creating hash tag {0}", text);
												Term term2 = defaultKeywordsTermStore.HashTagsTermSet.CreateTerm(text, defaultKeywordsTermStore.DefaultLanguage);
												TagIds[i] = term2.Id.ToString();
												result = term2.Id;
												flag = true;
											}
											catch (TermStoreOperationException ex)
											{
												ULS.SendTraceTag(2476118u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, ex.Message);
											}
											catch (Exception ex2)
											{
												ULS.SendTraceTag(2476119u, ULSCat.msoulscat_SPS_Microfeeds, ULSTraceLevel.Unexpected, ex2.Message);
											}
										}
									}
								}
								list.Add(result);
							}
							if (flag)
							{
								SPMonitoredScope val = new SPMonitoredScope("CommunityPostFeedData - server side hashtag creation");
								try
								{
									defaultKeywordsTermStore.CommitAll();
								}
								finally
								{
									((IDisposable)val)?.Dispose();
								}
							}
						}
						Guid id = defaultKeywordsTermStore.HashTagsTermSet.Id;
						Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
						dictionary[id] = list;
						List<TermCollection> terms2 = defaultKeywordsTermStore.GetTerms(dictionary);
						resolvedTerms = terms2[0].ToList();
					}
					else
					{
						ULS.SendTraceTag(2418118u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "CommunityPostFeedData.TagTerms(): Unable to resolve terms with TermStore offline");
					}
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					ULS.SendTraceTag(2418119u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunityPostFeedData.TagTerms(): Exception while resolving the terms in the post: {0}", ((object)ex4).ToString());
				}
			}
			return resolvedTerms ?? (resolvedTerms = new List<Term>());
		}
	}

	internal static CommunityPostFeedData ParseFromHtml(SPSite site, string html)
	{
		CommunityPostFeedData communityPostFeedData = new CommunityPostFeedData();
		communityPostFeedData.site = site;
		CommunityPostFeedData communityPostFeedData2 = communityPostFeedData;
		if (!string.IsNullOrEmpty(html))
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
			{
				ULS.SendTraceTag(9237832u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityPostFeedData.ParseFromHtml: begin parsing html data for @mention");
			}
			ExtractValuesIntoList(html, atMentionAliasRegex, communityPostFeedData2.MentionAlias);
			ExtractValuesIntoList(html, atMentionDisplayRegex, communityPostFeedData2.MentionDisplayName);
			if (communityPostFeedData2.MentionAlias.Count != communityPostFeedData2.MentionDisplayName.Count)
			{
				communityPostFeedData2.MentionAlias.Clear();
				communityPostFeedData2.MentionDisplayName.Clear();
			}
			ExtractValuesIntoList(html, hashTagAliasRegex, communityPostFeedData2.TagIds);
			ExtractValuesIntoList(html, hashTagNameRegex, communityPostFeedData2.TagNames);
		}
		return communityPostFeedData2;
	}

	private static void ExtractValuesIntoList(string html, Regex regex, List<string> list)
	{
		MatchCollection matchCollection = regex.Matches(html);
		if (matchCollection == null)
		{
			return;
		}
		foreach (Match item in matchCollection)
		{
			if (!item.Success || item.Groups.Count <= 1)
			{
				continue;
			}
			string value = item.Groups[1].Value;
			if (!string.IsNullOrEmpty(value))
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
				{
					ULS.SendTraceTag(9237833u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityPostFeedData.ExtractValuesIntoList: alias / display name extracted is {0}", value);
				}
				list.Add(SPHttpUtility.HtmlDecode(value));
			}
		}
	}

	private CommunityPostFeedData()
	{
		MentionAlias = new List<string>();
		MentionDisplayName = new List<string>();
		TagIds = new List<string>();
		TagNames = new List<string>();
	}

	internal void UpdateTagsField(SPListItem listItem)
	{
		//IL_007a: Expected O, but got Unknown
		if (listItem == null)
		{
			return;
		}
		try
		{
			List<Term> tagTerms = TagTerms;
			if (tagTerms != null && tagTerms.Count != 0 && ((SPItem)listItem).Fields[CommunityUtils.HashTagsFieldGuid] is TaxonomyField taxonomyField)
			{
				taxonomyField.SetFieldValue(listItem, TagTerms);
				listItem.SystemUpdate(false);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(2418116u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunityPostFeedData.UpdateTagsField(): Keywords field was not found in the list: {0}", ex.ToString());
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(2418117u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "CommunityPostFeedData.UpdateTagsField(): Exception updating the keywords field in the post: {0}", ((object)ex3).ToString());
		}
	}

	public SPSocialPostCreationData CreateSocialPost(SPWeb web, SPListItem listItem, bool isReply)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
		{
			ULS.SendTraceTag(9237834u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityPostFeedData.CreateSocialPost: Creating Social Post to attach it to the record for the event handler");
		}
		SPSocialPostCreationData sPSocialPostCreationData = new SPSocialPostCreationData();
		sPSocialPostCreationData.ContentText = BuildPostContentText();
		sPSocialPostCreationData.ContentItems = BuildPostContentItems();
		sPSocialPostCreationData.DefinitionData = BuildPostDefinition(web, listItem, isReply, out var securityUri);
		SPSocialPostCreationData sPSocialPostCreationData2 = sPSocialPostCreationData;
		sPSocialPostCreationData2.SecurityUris = new Uri[1] { securityUri };
		return sPSocialPostCreationData2;
	}

	private static SPSocialPostDefinitionData BuildPostDefinition(SPWeb web, SPListItem listItem, bool isReply, out Uri securityUri)
	{
		List<SPSocialPostDefinitionDataItem> list = new List<SPSocialPostDefinitionDataItem>();
		list.Add(CommonFeedNotificationUtils.GetDataItemForListItem(web, listItem, out var securityUrl, "{Post}", null, useTopicTitle: true));
		list.Add(CommonFeedNotificationUtils.GetDataItemForSite(web));
		List<SPSocialPostDefinitionDataItem> list2 = list;
		securityUri = new Uri(securityUrl);
		SPSocialPostDefinitionData sPSocialPostDefinitionData = new SPSocialPostDefinitionData();
		sPSocialPostDefinitionData.Name = ((!isReply) ? "Microsoft.SharePoint.Microfeed.NewDiscussionPost" : "Microsoft.SharePoint.Microfeed.NewDiscussionReply");
		sPSocialPostDefinitionData.Items = list2.ToArray();
		return sPSocialPostDefinitionData;
	}

	private SPSocialDataItem[] BuildPostContentItems()
	{
		List<SPSocialDataItem> list = new List<SPSocialDataItem>();
		List<string> mentionAlias = MentionAlias;
		List<Term> tagTerms = TagTerms;
		for (int i = 0; i < mentionAlias.Count; i = checked(i + 1))
		{
			string text = mentionAlias[i];
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
			{
				ULS.SendTraceTag(9237835u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "CommunityPostFeedData.BuildPostContentItems: Post Content Item has the following mention {0} ", text);
			}
			SPSocialDataItem sPSocialDataItem = new SPSocialDataItem();
			sPSocialDataItem.ItemType = SPSocialDataItemType.User;
			sPSocialDataItem.Text = MentionDisplayName[i];
			sPSocialDataItem.AccountName = text;
			SPSocialDataItem item = sPSocialDataItem;
			list.Add(item);
		}
		foreach (Term item3 in tagTerms)
		{
			SPSocialDataItem sPSocialDataItem2 = new SPSocialDataItem();
			sPSocialDataItem2.ItemType = SPSocialDataItemType.Tag;
			sPSocialDataItem2.Text = item3.Name;
			sPSocialDataItem2.TagGuid = item3.Id;
			SPSocialDataItem item2 = sPSocialDataItem2;
			list.Add(item2);
		}
		return list.ToArray();
	}

	private string BuildPostContentText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int count = MentionAlias.Count;
		checked
		{
			int num = count + TagTerms.Count;
			for (int i = 0; i < num; i++)
			{
				stringBuilder.Append((i < count) ? "@" : "");
				stringBuilder.Append(BuildPlaceHolderNameForIndex(i));
				if (i < num - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}
	}

	private static string BuildPlaceHolderNameForIndex(int currentIndex)
	{
		return "{" + currentIndex.ToString(CultureInfo.InvariantCulture) + "}";
	}
}
