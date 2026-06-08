using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class SearchCenterFilesFeatureReceiver : SPFeatureReceiver
{
	private static Dictionary<string, string> querySuggestionsSourceIDs = new Dictionary<string, string> { { "default.aspx", "8413CD39-2156-4E00-B54D-11EFD9ABDB89" } };

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1979459u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SearchCenterFilesFeatureReceiver FeatureActivating: start");
		SPWeb webFromFeatureReceiverProperties = GetWebFromFeatureReceiverProperties(properties);
		try
		{
			SearchProvisionUtils.ProvisionSearchCenterOOBNavNodes(webFromFeatureReceiverProperties);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979460u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureActivating: failed due to exception: {0}-{1}", ex.GetType(), ex.StackTrace);
		}
		ULS.SendTraceTag(1979461u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SearchCenterFilesFeatureReceiver FeatureActivating: end");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		ULS.SendTraceTag(1979462u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SearchCenterFilesFeatureReceiver FeatureUpgrading: start");
		SPWeb webFromFeatureReceiverProperties = GetWebFromFeatureReceiverProperties(properties);
		if (string.IsNullOrEmpty(upgradeActionName))
		{
			throw new ArgumentNullException("upgradeActionName");
		}
		if (upgradeActionName.Equals("ProvisionSearchCenterOOBNavNodes", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				SearchProvisionUtils.ProvisionSearchCenterOOBNavNodes(webFromFeatureReceiverProperties);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979463u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureUpgrading: failed due to exception: {0}-{1}", ex.GetType(), ex.StackTrace);
			}
		}
		else if (upgradeActionName.Equals("AddConversationsToSearchCenterOOBNavNodes", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				AddConversationsToSearchCenterOOBNavNodes(webFromFeatureReceiverProperties);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2168025u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureUpgrading AddConversationsToSearchCenterOOBNavNodes: failed due to exception: {0}-{1}", ex2.GetType(), ex2.StackTrace);
			}
		}
		else if (upgradeActionName.Equals("RemoveConversationsFile", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				RemoveConversationsFile(webFromFeatureReceiverProperties);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2168026u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureUpgrading RemoveConversationsFile: failed due to exception: {0}-{1}", ex3.GetType(), ex3.StackTrace);
			}
		}
		else if (upgradeActionName.Equals("RemoveStartCollapsedFromConversationsFile", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				RemoveStartCollapsedFromConversationsFile(webFromFeatureReceiverProperties);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(2242519u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureUpgrading RemoveStartCollapsedFromConversationsFile: failed due to exception: {0}-{1}", ex4.GetType(), ex4.StackTrace);
				throw ex4;
			}
		}
		else if (upgradeActionName.Equals("SetQuerySuggestionsSourceIDs", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				SetQuerySuggestionsSourceIDs(webFromFeatureReceiverProperties);
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(2394062u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "SearchCenterFilesFeatureReceiver FeatureUpgrading SetQuerySuggestionsSourceIDs: failed due to exception: {0}-{1}", ex5.GetType(), ex5.StackTrace);
				throw ex5;
			}
		}
		ULS.SendTraceTag(1979464u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SearchCenterFilesFeatureReceiver FeatureUpgrading: end");
	}

	private static SPWeb GetWebFromFeatureReceiverProperties(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (properties.Feature == null)
		{
			throw new ArgumentNullException("properties.Feature");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent");
		}
		if (val.Site == null)
		{
			throw new ArgumentNullException("properties.Feature.Parent.Site");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val.Site.WebApplication)
		{
			throw new ArgumentNullException("properties.Feature.Parent.Site.WebApplication");
		}
		return val;
	}

	private void AddConversationsToSearchCenterOOBNavNodes(SPWeb web)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		ULS.SendTraceTag(2168027u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "Begin AddConversationToSearchCenterOOBNavNodes upgrade action.");
		if (web.Navigation == null)
		{
			throw new ArgumentNullException("web.Navigation");
		}
		if (web.Navigation.SearchNav == null)
		{
			throw new ArgumentNullException("web.Navigation.SearchNav");
		}
		foreach (SPNavigationNode item in (SPBaseCollection)web.Navigation.SearchNav)
		{
			SPNavigationNode val = item;
			if (val.Url.ToUpperInvariant().Contains("PEOPLERESULTS.ASPX"))
			{
				ULS.SendTraceTag(2168028u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "AddConversationToSearchCenterOOBNavNodes found peopleresults node; adding conversationresults node.");
				string stringByStringId = StringResourceManager.GetStringByStringId(LocStringId.Nav_Conversations.ToString());
				string text = SPUrlUtility.CombineUrl(SearchProvisionUtils.ResolvePagesListName(web), "conversationresults.aspx");
				SPNavigationNode val2 = new SPNavigationNode(stringByStringId, text);
				web.Navigation.SearchNav.Add(val2, val);
				web.Update();
				break;
			}
		}
		ULS.SendTraceTag(2168029u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "End AddConversationToSearchCenterOOBNavNodes upgrade action.");
	}

	private void RemoveConversationsFile(SPWeb web)
	{
		string text = SPUrlUtility.CombineUrl(web.Url, SPUrlUtility.CombineUrl(SearchProvisionUtils.ResolvePagesListName(web), "conversationresults.aspx"));
		try
		{
			SPFile file = web.GetFile(text);
			if (file == null || !file.Exists)
			{
				ULS.SendTraceTag(2168030u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "RemoveConversationsFile Upgrade: " + text + " does not exist. Skipping page for upgrade.");
				return;
			}
			ULS.SendTraceTag(2168031u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "Begin RemoveConversationsFile Upgrade: Attempting to delete " + text + " page.");
			file.Delete();
			ULS.SendTraceTag(2168032u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "End RemoveConversationsFile Upgrade: Successfully removed the " + text + " page.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2168033u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, "RemoveConversationsFile Upgrade: Could not delete file" + text + ".[ Exception: " + ex.Message + " ]");
			throw;
		}
	}

	private void RemoveStartCollapsedFromConversationsFile(SPWeb web)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		string text = SPUrlUtility.CombineUrl(web.Url, $"{PageUtility.DefaultPagesListName}/conversationresults.aspx");
		try
		{
			SPFile file = web.GetFile(text);
			if (file == null || !file.Exists)
			{
				ULS.SendTraceTag(2242520u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "RemoveStartCollapsedFromConversationsFile Upgrade: " + text + " does not exist. Skipping page for upgrade.");
				return;
			}
			ULS.SendTraceTag(2242521u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "Begin RemoveStartCollapsedFromConversationsFile Upgrade: Attempting to update refinement configuration for " + text + " page.");
			SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
			try
			{
				foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
				{
					WebPart val = item;
					if (val is RefinementScriptWebPart refinementScriptWebPart)
					{
						refinementScriptWebPart.SelectedRefinementControlsJson = refinementScriptWebPart.SelectedRefinementControlsJson.Replace("\"startCollapsed\":false,", "");
						limitedWebPartManager.SaveChanges((WebPart)(object)refinementScriptWebPart);
						ULS.SendTraceTag(2242522u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "RemoveStartCollapsedFromConversationsFile: Successfully upgraded refinement configuration for " + text + " page to " + refinementScriptWebPart.SelectedRefinementControlsJson);
						break;
					}
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
			ULS.SendTraceTag(2242523u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "End RemoveStartCollapsedFromConversationsFile Upgrade: Successfully updated the refinement configuration for <PII page> page.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2242524u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, string.Concat("RemoveStartCollapsedFromConversationsFile Upgrade: Could not update refinement config for page <PII page>.[ Exception: ", ex.GetType(), "-", ex.StackTrace, " ]"));
			throw;
		}
	}

	private void SetQuerySuggestionsSourceIDs(SPWeb web)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		if (querySuggestionsSourceIDs == null)
		{
			ULS.SendTraceTag(2394063u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SetQuerySuggestionsSourceIDs Upgrade: No query suggestions source IDs specified in upgrader");
			return;
		}
		foreach (KeyValuePair<string, string> querySuggestionsSourceID in querySuggestionsSourceIDs)
		{
			string text = SPUrlUtility.CombineUrl(web.Url, SPUrlUtility.CombineUrl(PageUtility.DefaultPagesListName, querySuggestionsSourceID.Key));
			try
			{
				SPFile file = web.GetFile(text);
				if (file == null || !file.Exists)
				{
					ULS.SendTraceTag(2394064u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.High, "SetQuerySuggestionsSourceIDs Upgrade: " + text + " does not exist. Skipping page for upgrade.");
					continue;
				}
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						WebPart val = item;
						if (val is SearchBoxScriptWebPart searchBoxScriptWebPart)
						{
							searchBoxScriptWebPart.QuerySuggestionsSourceID = querySuggestionsSourceID.Value;
							limitedWebPartManager.SaveChanges((WebPart)(object)searchBoxScriptWebPart);
							ULS.SendTraceTag(2394065u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SetQuerySuggestionsSourceIDs Upgrade: Successfully updated query suggestions source id for page <PII pageName>");
							break;
						}
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2394066u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Unexpected, string.Concat("SetQuerySuggestionsSourceIDs Upgrade: Could not update query suggestions source id for page <PII pageName>.[ Exception: ", ex.GetType(), "-", ex.StackTrace, " ]"));
			}
		}
		ULS.SendTraceTag(2394067u, ULSCat.msoulscat_SEARCH_Featurization, ULSTraceLevel.Verbose, "SetQuerySuggestionsSourceIDs Upgrade: Finished attempting to set query suggestions source id for pages in site <PII web.Url>");
	}
}
