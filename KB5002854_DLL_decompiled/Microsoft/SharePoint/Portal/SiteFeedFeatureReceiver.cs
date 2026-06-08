using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal sealed class SiteFeedFeatureReceiver : SPFeatureReceiver
{
	private const int MySiteHostWebTemplateID = 54;

	private const int MySitePersonalSiteWebTemplateID = 21;

	private const int ProjectSiteWebTemplateID = 6115;

	private static Guid FollowingContentId = new Guid("A7A2793E-67CD-4dc1-9FD0-43F61581207A");

	private static readonly string[] dependentWebFeatureIDs = new string[1] { "EA23650B-0340-4708-B465-441A41C37AF7" };

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1958811u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: START: SiteFeedFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("SiteFeedFeatureReceiver: the parent of the feature is not an SPWeb as expected.");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		SPServiceContext context = SPServiceContext.GetContext(val.Site);
		if (!UserProfileApplicationProxy.IsAvailable(context))
		{
			throw new InvalidOperationException("SiteFeedFeatureReceiver: can only be enabled on the same farm where MySites are deployed.");
		}
		int webTemplateId = val.WebTemplateId;
		if (webTemplateId == 54 || webTemplateId == 21)
		{
			throw new InvalidOperationException("SiteFeedFeatureReceiver: cannot enable site feed feature on MySiteHost or MySite personal sites.");
		}
		string[] array = dependentWebFeatureIDs;
		foreach (string g in array)
		{
			Guid guid = new Guid(g);
			if (val.Features[guid] == null)
			{
				val.Features.Add(guid, true);
			}
		}
		AutoFollowWeb(val);
		if (SPUtility.ShouldUpdateHomePageWithSiteFeed(val))
		{
			switch (webTemplateId)
			{
			case 1:
				ULS.SendTraceTag(2425482u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Updating home page on Team Site to add Site Feed webpart on Web = [{0}]", val.Url);
				UpdateWikiHomePage(val);
				break;
			case 6115:
				ULS.SendTraceTag(2425483u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Updating home page on Project Site to add Site Feed webpart on Web = [{0}]", val.Url);
				ProjectFunctionalityFeatureReceiver.AddSiteFeedWebPartToProjectHomePage(CreateNewSiteFeedWebPart(), val);
				break;
			}
		}
		else if (64 != val.WebTemplateId)
		{
			ULS.SendTraceTag(2425484u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Not updating home page on Web = [{0}]", val.Url);
			string navigationStructureFilePath = GetNavigationStructureFilePath(properties);
			AddNavBar(navigationStructureFilePath, val);
		}
		ULS.SendTraceTag(1958812u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureActivated: END: SiteFeedFeatureReceiver on Web = [{0}]", val.Url);
	}

	private static void AutoFollowWeb(SPWeb web)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPUser val2 = ((web.CurrentUser == null || ((SPMember)web.CurrentUser).ID == ((SPMember)web.Site.SystemAccount).ID) ? web.Author : web.CurrentUser);
			if (val2 == null || ((SPMember)val2).ID == ((SPMember)web.Site.SystemAccount).ID || web.Features[FollowingContentId] == null)
			{
				return;
			}
			SPServiceContext context = SPServiceContext.GetContext(web.Site);
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(context);
			if (profileLoader != null)
			{
				UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
				if (userProfileManager != null)
				{
					UserProfile userProfile = userProfileManager.GetUserProfile(((SPPrincipal)val2).LoginName);
					FollowedContent followedContent = new FollowedContent(userProfile, context, val2.UserToken);
					followedContent.Follow(new Uri(web.Url), null);
					ULS.SendTraceTag(2409822u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "SiteFeedFeatureReceiver: automatically followed SPWeb '{0}' for user '{1}'", web.Url, ((SPPrincipal)val2).LoginName);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2483802u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: exception thrown while trying to auto-follow the web: {0}", ex.ToString());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1958813u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: START: SiteFeedFeatureReceiver");
		if (properties.Feature.Parent == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new ArgumentException("SiteFeedFeatureReceiver: the parent of the feature is not an SPWeb as expected.");
		}
		object parent = properties.Feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		string[] array = dependentWebFeatureIDs;
		foreach (string g in array)
		{
			val.Features.Remove(new Guid(g), true);
		}
		string[] filesToDelete = new string[1] { "newsfeed.aspx" };
		(from file in ((IEnumerable)val.Files).OfType<SPFile>()
			where filesToDelete.Contains(file.Url, StringComparer.OrdinalIgnoreCase)
			select file).ToList().ForEach(delegate(SPFile file)
		{
			file.Delete();
		});
		string navigationStructureFilePath = GetNavigationStructureFilePath(properties);
		RemoveNavBar(navigationStructureFilePath, val);
		ULS.SendTraceTag(1958814u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "FeatureDeactivating: END: SiteFeedFeatureReceiver on Web = [{0}]", val.Url);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		SPFeature feature = properties.Feature;
		object parent = feature.Parent;
		SPWeb val = (SPWeb)((parent is SPWeb) ? parent : null);
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "FeatureIsNotWebScope", new object[0]));
		}
		string text;
		if ((text = upgradeActionName) != null && text == "SiteFeed_RemoveWhoCanSeeThisWebpart")
		{
			ULS.SendTraceTag(2451280u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeed_RemoveWhoCanSeeThisWebpart: START: SiteFeedFeatureReceiver on Web = [{0}]", val.Url);
			SiteFeed_RemoveWhoCanSeeThisWebpart(val);
			ULS.SendTraceTag(2451281u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeed_RemoveWhoCanSeeThisWebpart: END: SiteFeedFeatureReceiver on Web = [{0}]", val.Url);
		}
	}

	private static void SiteFeed_RemoveWhoCanSeeThisWebpart(SPWeb web)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		if (web == null)
		{
			return;
		}
		SPFile file = web.GetFile("newsfeed.aspx");
		if (file != null && file.Exists)
		{
			ULS.SendTraceTag(2451282u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: Starting to remove WhoCanSeeThis webpart from newsfeed.aspx.");
			if ((int)file.CheckOutType != 2)
			{
				file.UndoCheckOut();
			}
			file.CheckOut();
			try
			{
				SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
				try
				{
					List<WebPart> list = new List<WebPart>();
					foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
					{
						if (item.GetType().ToString() == "Microsoft.SharePoint.Portal.WebControls.WhoCanSeeThisWebPart" || item.GetType().ToString() == "Microsoft.SharePoint.WebPartPages.ErrorWebPart")
						{
							list.Add(item);
						}
					}
					foreach (WebPart item2 in list)
					{
						ULS.SendTraceTag(2451283u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: Deleting WhoCanSeeThis webpart from newsfeed.aspx.");
						limitedWebPartManager.DeleteWebPart(item2);
					}
				}
				finally
				{
					((IDisposable)limitedWebPartManager)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2451284u, ULSCat.msoulscat_SPS_UserProfiles, ex, "SiteFeedFeatureReceiver: exception thrown while trying to remove WhoCanSeeThis webpart.");
				throw;
			}
			finally
			{
				file.CheckIn(string.Empty);
			}
			ULS.SendTraceTag(2451285u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: Successfully removed WhoCanSeeThis webpart from newsfeed.aspx.");
		}
		else
		{
			ULS.SendTraceTag(2451286u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: Could not find newsfeed.aspx.");
		}
		SiteFeed_RemoveWhoCanSeeThisWebpartFromWebpartCatalog(web);
	}

	private static void SiteFeed_RemoveWhoCanSeeThisWebpartFromWebpartCatalog(SPWeb web)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		if (web == null)
		{
			return;
		}
		ULS.SendTraceTag(2451287u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: Start removing WhoCanSeeThis from webpart catalog on site {0}.", web.Url);
		SPDocumentLibrary val = null;
		try
		{
			val = (SPDocumentLibrary)web.GetCatalog((SPListTemplateType)113);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2451288u, ULSCat.msoulscat_SPS_UserProfiles, ex, "SiteFeedFeatureReceiver: Error fetching the webpart catalog on web {0} : {1}.", web.Url, ex.ToString());
		}
		if (val != null)
		{
			List<SPListItem> list = new List<SPListItem>();
			try
			{
				SPQuery val2 = new SPQuery();
				val2.Query = "<Where><Eq><FieldRef Name=\"BaseName\"/><Value Type=\"Text\">WhoCanSeeThis.dwp</Value></Eq></Where>";
				foreach (SPListItem item2 in (SPBaseCollection)((SPList)val).GetItems(val2))
				{
					SPListItem item = item2;
					list.Add(item);
				}
				foreach (SPListItem item3 in list)
				{
					((SPItem)item3).Delete();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(2451289u, ULSCat.msoulscat_SPS_UserProfiles, ex2, "SiteFeedFeatureReceiver: Error deleting the WhoCanSeeThis webpart from the catalog on site {0} : {1}.", web.Url, ex2.ToString());
			}
		}
		ULS.SendTraceTag(2451290u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SiteFeedFeatureReceiver: End removing WhoCanSeeThis from webpart catalog on site {0}.", web.Url);
	}

	private static void UpdateWikiHomePage(SPWeb web)
	{
		SPList val = web.Lists.EnsureSitePagesLibrary();
		if (val != null)
		{
			ULS.SendTraceTag(2425485u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Updating the home page with Site Feed webpart.");
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,WikiPageHomePageName;", "core", web.Language);
			string text = val.RootFolder.ServerRelativeUrl + '/' + localizedString + ".aspx";
			SPFile val2 = web.GetFile(text);
			if (!val2.Exists)
			{
				ULS.SendTraceTag(2425486u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: " + text + " does not exist. Will create a new one.");
				val2 = SPUtility.CreateNewWikiPage(val, text);
			}
			SPUtility.ProvisionWikiPageHomePageWithSiteFeed(val2, (WebPart)(object)CreateNewSiteFeedWebPart());
			ULS.SendTraceTag(2425487u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Successfully updated the home page with Site Feed webpart.");
		}
		else
		{
			ULS.SendTraceTag(2425488u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Monitorable, "SiteFeedFeatureReceiver: Cannot update home page with Site Feed webpart due to missing Site Pages Library.");
		}
	}

	internal static SiteFeedWebPart CreateNewSiteFeedWebPart()
	{
		SiteFeedWebPart siteFeedWebPart = new SiteFeedWebPart();
		((Part)(object)siteFeedWebPart).ChromeType = PartChromeType.None;
		((Part)(object)siteFeedWebPart).Title = "$Resources:spscore,SiteFeed_WebPart_Title;";
		((Part)(object)siteFeedWebPart).Description = "$Resources:spscore,SiteFeed_WebPart_Description;";
		return siteFeedWebPart;
	}

	private static string GetNavigationStructureFilePath(SPFeatureReceiverProperties properties)
	{
		string value = properties.Feature.Properties["NavigationStructure"].Value;
		return Path.Combine(properties.Definition.RootDirectory, value);
	}

	private static XmlDocument ParseNavigationStructureFile(string filePath)
	{
		XmlReader reader = XmlReader.Create(filePath, null);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace(string.Empty, "http://schemas.microsoft.com/sharepoint/");
		return xmlDocument;
	}

	private static XmlNode GetNavBarNode(XmlDocument nav)
	{
		if (nav.FirstChild.FirstChild.ChildNodes.Count != 1)
		{
			throw new InvalidDataException("Unexpected number of NavBar elements.");
		}
		return nav.FirstChild.FirstChild.ChildNodes[0];
	}

	private static void AddNavBar(string filePath, SPWeb web)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		if (web.Navigation == null || web.Navigation.QuickLaunch == null)
		{
			return;
		}
		XmlDocument nav = ParseNavigationStructureFile(filePath);
		XmlNode navBarNode = GetNavBarNode(nav);
		string value = navBarNode.Attributes["Url"].Value;
		foreach (SPNavigationNode item in (SPBaseCollection)web.Navigation.QuickLaunch)
		{
			SPNavigationNode val = item;
			if (val.Url.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
		}
		string value2 = navBarNode.Attributes["Name"].Value;
		SPNavigationNode val2 = new SPNavigationNode(value2, value, false);
		web.Navigation.QuickLaunch.AddAsLast(val2);
		web.Update();
	}

	private static void RemoveNavBar(string filePath, SPWeb web)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (web.Navigation == null || web.Navigation.QuickLaunch == null)
		{
			return;
		}
		XmlDocument nav = ParseNavigationStructureFile(filePath);
		XmlNode navBarNode = GetNavBarNode(nav);
		string value = navBarNode.Attributes["Url"].Value;
		foreach (SPNavigationNode item in (SPBaseCollection)web.Navigation.QuickLaunch)
		{
			SPNavigationNode val = item;
			if (val.Url.EndsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				web.Navigation.QuickLaunch.Delete(val);
				web.Update();
				break;
			}
		}
	}
}
