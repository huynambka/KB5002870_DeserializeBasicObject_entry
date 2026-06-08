using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help;

internal class SiteHelpFeatureReceiver : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		using SPSite sPSite = properties.Feature.Parent as SPSite;
		using SPWeb sPWeb = sPSite.RootWeb;
		SPList sPList = null;
		try
		{
			SPListTemplate sPListTemplate = null;
			foreach (SPListTemplate listTemplate in sPWeb.ListTemplates)
			{
				if (listTemplate.InternalName.Equals("HelpLibrary", StringComparison.OrdinalIgnoreCase))
				{
					sPListTemplate = listTemplate;
				}
			}
			string title = "$Resources:core,HelpSiteHelpLibraryName;";
			string description = "$Resources:core,HelpSiteHelpLibraryDescription;";
			string featureId = sPListTemplate.FeatureId.ToString();
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,lists_Folder;", "core", sPWeb.Language);
			string text = localizedString + "/" + SPUtility.GetLocalizedString("$Resources:core,HelpSiteHelpLibraryFolder;", "core", sPWeb.Language);
			try
			{
				sPList = sPWeb.GetList(sPWeb.GetServerRelativeUrlFromUrl(text));
			}
			catch (ArgumentException)
			{
				sPList = null;
			}
			catch (IOException)
			{
				sPList = null;
			}
			if (sPList == null)
			{
				Guid uniqueID = sPWeb.Lists.Add(title, description, text, featureId, (int)sPListTemplate.Type, Convert.ToString(sPListTemplate.Type, CultureInfo.InvariantCulture));
				sPList = sPWeb.Lists[uniqueID];
				sPList.EnableAttachments = false;
				sPList.ContentTypesEnabled = true;
				sPList.EnableFolderCreation = false;
				sPList.ForceCheckout = true;
				sPList.OnQuickLaunch = false;
				sPList.EnableVersioning = true;
				sPList.EnableSchemaCaching = true;
				sPList.Update();
			}
			if (sPList.Fields.ContainsField("HelpCollectionIsOnByDefault"))
			{
				SPField fieldByInternalName = sPList.Fields.GetFieldByInternalName("HelpCollectionIsOnByDefault");
				fieldByInternalName.DefaultValue = "TRUE";
				fieldByInternalName.Hidden = true;
				fieldByInternalName.Update(pushChangesToLists: true);
			}
			sPList.EventReceivers.Add(SPEventReceiverType.ItemAdding, typeof(HelpLibraryEventReceiver).Assembly.FullName, typeof(HelpLibraryEventReceiver).FullName);
			sPList.EventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(HelpLibraryEventReceiver).Assembly.FullName, typeof(HelpLibraryEventReceiver).FullName);
			sPList.Update();
			string webRelativeUrlFromUrl = sPWeb.GetWebRelativeUrlFromUrl(sPList.RootFolderUrl);
			HelpContextManager.SetWebHelpUrl(sPWeb, webRelativeUrlFromUrl);
		}
		catch
		{
			if (sPList != null)
			{
				sPWeb.Lists.Delete(sPList.ID);
			}
			throw;
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		using SPSite sPSite = properties.Feature.Parent as SPSite;
		using SPWeb web = sPSite.RootWeb;
		string webHelpUrl = HelpContextManager.GetWebHelpUrl(web);
		if (string.IsNullOrEmpty(webHelpUrl) || string.Compare(webHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			HelpContextManager.DeleteSiteHelpUrl(web);
		}
	}
}
