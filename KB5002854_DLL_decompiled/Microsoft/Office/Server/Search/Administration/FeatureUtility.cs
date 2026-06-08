using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Administration;

internal class FeatureUtility
{
	public static void CopyFile(SPWeb web, string sourceFileName, string targetFileName)
	{
		if (web != null && !string.IsNullOrWhiteSpace(sourceFileName) && !string.IsNullOrWhiteSpace(targetFileName))
		{
			SPFile file = GetFile(web, sourceFileName);
			if (file != null)
			{
				ULS.SendTraceTag(1372739u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Copying source file '{0}' to target file '{1}' in web '{2}'...", "<PII sourceFileName>", "<PII targetFileName>", "<PII web.ServerRelativeUrl>");
				file.CopyTo(targetFileName, true);
			}
		}
	}

	public static void Ensure14Folder(SPFolder folder)
	{
		if (folder == null || !folder.Exists)
		{
			return;
		}
		ULS.SendTraceTag(1372740u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Ensure14Folder for '{0}'.", "<PII folder.ServerRelativeUrl>");
		SPFolderCollection subFolders = folder.SubFolders;
		if (subFolders != null)
		{
			SPFolder val = null;
			try
			{
				val = subFolders["14"];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1372741u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Looking for folder '14' in folder '{0}' failed: {1}", "<PII folder.ServerRelativeUrl>", ex.GetType());
			}
			if (val != null && val.Exists)
			{
				ULS.SendTraceTag(1372742u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "The '14' folder already exists in folder '{0}'. Skipping...", "<PII folder.ServerRelativeUrl>");
			}
			else
			{
				ULS.SendTraceTag(1372743u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Creating the '14' folder in folder '{0}'...", "<PII folder.ServerRelativeUrl>");
				subFolders.Add("14");
			}
		}
	}

	public static void EnsureCheckedOut(SPFile file)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		if (file != null)
		{
			ULS.SendTraceTag(1372744u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureCheckedOut file '{0}'.", "<PII folder.ServerRelativeUrl>");
			EnsureCheckedIn(file);
			if (file.RequiresCheckout && (int)file.CheckOutType == 2)
			{
				ULS.SendTraceTag(1372745u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking out file '{0}'...", "<PII folder.ServerRelativeUrl>");
				file.CheckOut();
			}
		}
	}

	public static void EnsureCheckedIn(SPFile file)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if (file == null)
		{
			return;
		}
		ULS.SendTraceTag(1372746u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureCheckedIn file '{0}'.", "<PII folder.ServerRelativeUrl>");
		if ((int)file.CheckOutType != 2)
		{
			ULS.SendTraceTag(1372747u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Checking in file '{0}'...", "<PII folder.ServerRelativeUrl>");
			try
			{
				file.CheckIn(string.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1372748u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Checking in file '{0}' failed. {1}-{2}", "<PII folder.ServerRelativeUrl>", ex.GetType(), ex.StackTrace);
				ULS.SendTraceTag(1372749u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Undoing checkout of file '{0}'...", "<PII folder.ServerRelativeUrl>");
				file.UndoCheckOut();
			}
		}
	}

	public static void EnsurePublished(SPFile file)
	{
		if (file == null)
		{
			return;
		}
		ULS.SendTraceTag(1372750u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsurePublished file '{0}'.", "<PII folder.ServerRelativeUrl>");
		EnsureCheckedIn(file);
		if (file.InDocumentLibrary)
		{
			SPListItem item = file.Item;
			if (item != null && item.ParentList.EnableMinorVersions)
			{
				ULS.SendTraceTag(1372751u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Publishing file '{0}'...", "<PII folder.ServerRelativeUrl>");
				file.Publish(string.Empty);
			}
		}
	}

	public static void EnsureApproved(SPFile file)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (file == null)
		{
			return;
		}
		ULS.SendTraceTag(1372752u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureApproved file '{0}'.", "<PII folder.ServerRelativeUrl>");
		EnsurePublished(file);
		if (file.InDocumentLibrary)
		{
			SPListItem item = file.Item;
			if (item != null && item.ParentList.EnableModeration && item.ModerationInformation != null && (int)item.ModerationInformation.Status != 0)
			{
				ULS.SendTraceTag(1372753u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Approving file '{0}'...", "<PII folder.ServerRelativeUrl>");
				file.Approve(string.Empty);
			}
		}
	}

	public static void EnsureCustomized(SPFile file, string fileContent, SPWeb web, string pageUrl, string backupPageUrl)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if (file != null && !string.IsNullOrWhiteSpace(fileContent) && !string.IsNullOrWhiteSpace(backupPageUrl))
		{
			ULS.SendTraceTag(1372754u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureCustomized file '{0}'.", "<PII folder.ServerRelativeUrl>");
			if ((int)file.CustomizedPageStatus == 2)
			{
				ULS.SendTraceTag(1372755u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "File '{0}' is already customized. Making a backup...", "<PII folder.ServerRelativeUrl>");
				string targetFileName = backupPageUrl.Replace(".aspx", "Customized.aspx");
				CopyFile(web, pageUrl, targetFileName);
			}
			byte[] bytes = Encoding.UTF8.GetBytes(fileContent);
			using MemoryStream memoryStream = new MemoryStream(bytes);
			file.SaveBinary((Stream)memoryStream);
		}
	}

	public static SPFile GetFile(SPWeb web, string fileUrl)
	{
		if (web != null && !string.IsNullOrWhiteSpace(fileUrl))
		{
			try
			{
				SPFile file = web.GetFile(fileUrl);
				if (file != null && file.Exists)
				{
					return file;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1372756u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Getting file '{0}' from web '{1}' failed. {2}", "<PII fileUrl>", "<PII folder.ServerRelativeUrl>", ex.GetType());
			}
		}
		return null;
	}

	public static SPEventReceiverDefinition EnsureRemoved(Type receiverType, SPEventReceiverType eventType, SPEventReceiverDefinitionCollection receivers)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (receiverType != null && receivers != null)
		{
			string fullName = receiverType.FullName;
			ULS.SendTraceTag(1372757u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureRemoved receiver class:'{0}'...", fullName);
			SPEventReceiverDefinition val = FindReceiver(fullName, eventType, receivers);
			if (val != null)
			{
				ULS.SendTraceTag(1372758u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Removing receiver name: '{0}' assembly: '{1}' class:'{2}'...", val.Name, val.Assembly, val.Class);
				val.Delete();
				return val;
			}
		}
		return null;
	}

	public static void EnsureAdded(SPEventReceiverDefinition receiver, SPEventReceiverDefinitionCollection receivers)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (receiver != null && receivers != null)
		{
			ULS.SendTraceTag(1372759u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "EnsureAdded receiver class:'{0}'...", receiver.Class);
			SPEventReceiverDefinition val = FindReceiver(receiver.Class, receiver.Type, receivers);
			if (val != null)
			{
				ULS.SendTraceTag(1372760u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found existing receiver name: '{0}' assembly: '{1}' class:'{2}' Skipping ...", val.Name, val.Assembly, val.Class);
				return;
			}
			ULS.SendTraceTag(1372761u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Adding receiver name: '{0}' assembly: '{1}' class:'{2}'...", receiver.Name, receiver.Assembly, receiver.Class);
			SPEventReceiverDefinition val2 = receivers.Add();
			val2.Name = receiver.Name;
			val2.Type = receiver.Type;
			val2.Assembly = receiver.Assembly;
			val2.Class = receiver.Class;
			val2.Data = receiver.Data;
			val2.Filter = receiver.Filter;
			val2.SequenceNumber = receiver.SequenceNumber;
			val2.Update();
		}
	}

	public static void FixWebparts(SPFile file, SPFolder baseFolder)
	{
		if (file == null || baseFolder == null)
		{
			return;
		}
		ULS.SendTraceTag(1372762u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Fix webparts....");
		string serverRelativeUrl = baseFolder.ServerRelativeUrl;
		SPLimitedWebPartManager limitedWebPartManager = file.GetLimitedWebPartManager(PersonalizationScope.Shared);
		if (limitedWebPartManager == null)
		{
			return;
		}
		ULS.SendTraceTag(1372763u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Searching for webparts....");
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)limitedWebPartManager.WebParts)
		{
			if (item == null)
			{
				continue;
			}
			string zoneID = limitedWebPartManager.GetZoneID(item);
			ULS.SendTraceTag(1372764u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found webpart '{0}' in zone '{1}'.", item.Title, zoneID);
			if (item is SearchBoxEx searchBoxEx)
			{
				ULS.SendTraceTag(1372765u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchBoxEx.AdvancedSearchPageURL is '{0}'", "<PII sb.AdvancedSearchPageURL>");
				string text = "advanced.aspx";
				if (string.Compare(searchBoxEx.AdvancedSearchPageURL, SearchFeaturesUtility.ConcatUrls(serverRelativeUrl, text), StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(1372766u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing SearchBoxEx.AdvancedSearchPageURL from '{0}' to '{1}'...", "<PII sb.AdvancedSearchPageURL>", text);
					searchBoxEx.AdvancedSearchPageURL = text;
					limitedWebPartManager.SaveChanges((WebPart)(object)searchBoxEx);
				}
			}
			if (item is AdvancedSearchBox advancedSearchBox)
			{
				ULS.SendTraceTag(1372767u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "AdvancedSearchBox.SearchResultPageURL is '{0}'", "<PII asb.SearchResultPageURL>");
				string text2 = "results.aspx";
				if (string.Compare(advancedSearchBox.SearchResultPageURL, SearchFeaturesUtility.ConcatUrls(serverRelativeUrl, text2), StringComparison.OrdinalIgnoreCase) == 0)
				{
					ULS.SendTraceTag(1372768u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing AdvancedSearchBox.SearchResultPageURL from '{0}' to '{1}'...", "<PII asb.SearchResultPageURL>", text2);
					advancedSearchBox.SearchResultPageURL = text2;
					limitedWebPartManager.SaveChanges((WebPart)(object)advancedSearchBox);
				}
			}
			PeopleSearchBoxEx val = (PeopleSearchBoxEx)(object)((item is PeopleSearchBoxEx) ? item : null);
			if (val != null)
			{
				ULS.SendTraceTag(1372769u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "PeopleSearchBoxEx.SearchResultPageUrl is '{0}'", ((SearchBoxEx)(object)val).SearchResultPageURL);
				if (string.Compare(((SearchBoxEx)(object)val).SearchResultPageURL, "peopleresults.aspx", StringComparison.OrdinalIgnoreCase) == 0 && file.Url.EndsWith("/people.aspx", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(1372770u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Changing PeopleSearchBoxEx.SearchResultPageURL from '{0}' to '{1}'...", "<PII psb.SearchResultPageURL>", "14/peopleresults.aspx");
					((SearchBoxEx)(object)val).SearchResultPageURL = "14/peopleresults.aspx";
					limitedWebPartManager.SaveChanges((WebPart)(object)val);
				}
			}
		}
	}

	private static SPEventReceiverDefinition FindReceiver(string className, SPEventReceiverType eventType, SPEventReceiverDefinitionCollection receivers)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(className) && receivers != null)
		{
			ULS.SendTraceTag(1372771u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Looking for receiver class: '{0}'...", className);
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)receivers)
			{
				SPEventReceiverDefinition val = item;
				if (val != null && string.Compare(val.Class, className, StringComparison.Ordinal) == 0 && val.Type == eventType)
				{
					ULS.SendTraceTag(1372800u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Found receiver name: '{0}' assembly: '{1}' class:'{2}'...", val.Name, val.Assembly, val.Class);
					return val;
				}
			}
		}
		return null;
	}
}
