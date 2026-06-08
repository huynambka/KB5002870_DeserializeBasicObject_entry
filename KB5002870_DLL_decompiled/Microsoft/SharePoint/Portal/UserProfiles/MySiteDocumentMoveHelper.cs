using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles;

internal class MySiteDocumentMoveHelper
{
	private const string IllegalCharList = "#%&*:<>?/\\{|}\"";

	private const char replacementChar = '_';

	internal const char separator = '/';

	private SPWeb m_web;

	private SPList m_mybrary;

	private string m_sharedWithEveryoneFolderName;

	private string SharedWithEveryoneFolderName
	{
		get
		{
			if (string.IsNullOrEmpty(m_sharedWithEveryoneFolderName))
			{
				m_sharedWithEveryoneFolderName = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_SharedWithEveryoneFolderName;", "core", m_web.Language);
			}
			return m_sharedWithEveryoneFolderName;
		}
	}

	public MySiteDocumentMoveHelper(SPWeb web)
	{
		try
		{
			m_web = web;
			m_mybrary = MySiteDocumentLibraryUtil.GetMySiteDocumentLibrary(m_web);
		}
		catch (Exception ex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Didn't get the mybrary instance during my site document move");
			stringBuilder.Append("Message: ");
			stringBuilder.AppendLine(ex.Message);
			stringBuilder.Append("Stack Trace: ");
			stringBuilder.AppendLine(ex.StackTrace);
			ULS.SendTraceTag(2430168u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
		}
	}

	private static bool DoNotMoveList(string listEntityTypeName)
	{
		string[] array = new string[3] { "Style_x0020_Library", "SiteAssets", "FormServerTemplates" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (listEntityTypeName == text)
			{
				return true;
			}
		}
		return false;
	}

	public bool MoveDocsInMysiteToMybrary()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Invalid comparison between Unknown and I4
		if (m_web == null || m_mybrary == null || m_web.Site.ReadOnly)
		{
			ULS.SendTraceTag(2430169u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "failed to move docs for {0}", (m_web == null) ? "" : m_web.Url);
			return false;
		}
		if (m_mybrary.ItemCount > 1)
		{
			return false;
		}
		if (((SPBaseCollection)m_mybrary.Folders).Count != 1 || m_mybrary.Folders[0].Name != SharedWithEveryoneFolderName)
		{
			return false;
		}
		List<SPList> list = new List<SPList>();
		foreach (SPList item in (SPBaseCollection)m_web.Lists)
		{
			SPList val = item;
			if ((int)val.BaseTemplate == 101 && val.AllowDeletion && !val.Hidden && !DoNotMoveList(val.EntityTypeName) && val.ItemCount > 0)
			{
				ULS.SendTraceTag(2430170u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Move doc lib {0} to mybrary in mysite {1}.", val.Title, m_web.Url);
				list.Add(val);
			}
		}
		bool flag = false;
		foreach (SPList item2 in list)
		{
			try
			{
				if (MoveListItemToMybrary(item2))
				{
					item2.Delete();
					ULS.SendTraceTag(2430171u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Delete doclib {0} from mysite {1}", item2.Title, m_web.Url);
				}
				else
				{
					ULS.SendTraceTag(5800975u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Monitorable, "Not deleting doclib {0} from mysite {1} as MoveListItemToMybrary detected content that could not be moved, such as content with advanced permissions.", item2.Title, m_web.Url);
				}
			}
			catch (Exception ex)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Failed to move document " + item2.Title);
				stringBuilder.Append("Message: ");
				stringBuilder.AppendLine(ex.Message);
				stringBuilder.Append("Stack Trace: ");
				stringBuilder.AppendLine(ex.StackTrace);
				ULS.SendTraceTag(2430172u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
				flag = true;
			}
		}
		ULS.SendTraceTag(5800976u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "MoveDocsInMysiteToMybrary: Finished moving content for Site: [{0}], User: [{1}], Number Of list moves attempted: [{2}]", m_web.Url, ((SPPrincipal)m_web.Site.Owner).LoginName, list.Count);
		return !flag;
	}

	private bool MoveListItemToMybrary(SPList list)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Expected O, but got Unknown
		string newDocFolderName = list.Title;
		SPFolder val = null;
		bool result = true;
		if (string.CompareOrdinal(list.Title, SPUtility.GetLocalizedString("$Resources:core,shareddocuments_Title;", "core", list.ParentWeb.Language)) == 0 && !((SPSecurableObject)list).HasUniqueRoleAssignments)
		{
			newDocFolderName = SharedWithEveryoneFolderName;
			val = m_web.GetFolder("Documents/" + newDocFolderName);
			if (!val.Exists)
			{
				newDocFolderName = list.Title;
			}
		}
		if (val == null || !val.Exists)
		{
			try
			{
				GetNewDocLibFolderName(ref newDocFolderName);
				if (!m_web.GetFolder("Documents/" + newDocFolderName).Exists)
				{
					SPListItem val2 = m_mybrary.Folders.Add("", (SPFileSystemObjectType)1, newDocFolderName);
					((SPItem)val2).Update();
				}
			}
			catch (Exception ex)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Failed to add folder " + newDocFolderName);
				stringBuilder.Append("Message: ");
				stringBuilder.AppendLine(ex.Message);
				stringBuilder.Append("Stack Trace: ");
				stringBuilder.AppendLine(ex.StackTrace);
				ULS.SendTraceTag(2430173u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder.ToString());
				result = false;
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		HashSet<string> hashSet = new HashSet<string>();
		List<SPListItem> list2 = new List<SPListItem>(((SPBaseCollection)list.Folders).Count);
		foreach (SPListItem item2 in (SPBaseCollection)list.Folders)
		{
			SPListItem item = item2;
			list2.Add(item);
		}
		checked
		{
			list2.Sort((SPListItem c1, SPListItem c2) => c1.Url.Length - c2.Url.Length);
			foreach (SPListItem item3 in list2)
			{
				SPFolder folder = item3.Folder;
				if (((SPSecurableObject)item3).HasUniqueRoleAssignments || (folder.ParentFolder != null && hashSet.Contains(folder.ParentFolder.Url)))
				{
					hashSet.Add(folder.Url);
					ULS.SendTraceTag(5800977u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Folder {0} from mysite {1} for user {2} excluded from migration as it has unique role assignments or is descendant of a folder with unique permissions.", folder.Url, m_web.Url, ((SPPrincipal)m_web.Site.Owner).LoginName);
					continue;
				}
				string[] array = folder.Url.Split('/');
				string text = newDocFolderName;
				int num = 0;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					if (num > 0 && num < array.Length)
					{
						text = text + '/' + text2;
						try
						{
							if (!dictionary.ContainsKey(text))
							{
								SPListItem val3 = m_mybrary.Folders.Add("", (SPFileSystemObjectType)1, text);
								((SPItem)val3).Update();
								dictionary.Add(text, null);
							}
						}
						catch (Exception ex2)
						{
							StringBuilder stringBuilder2 = new StringBuilder();
							stringBuilder2.AppendLine("Failed to add folder " + text);
							stringBuilder2.Append("Message: ");
							stringBuilder2.AppendLine(ex2.Message);
							stringBuilder2.Append("Stack Trace: ");
							stringBuilder2.AppendLine(ex2.StackTrace);
							ULS.SendTraceTag(2430174u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder2.ToString());
							result = false;
						}
					}
					num++;
				}
			}
			List<SPFile> list3 = new List<SPFile>();
			foreach (SPListItem item4 in (SPBaseCollection)list.Items)
			{
				SPListItem val4 = item4;
				SPFile file = val4.File;
				if (file != null)
				{
					if (hashSet.Contains(file.ParentFolder.Url))
					{
						result = false;
					}
					else
					{
						list3.Add(file);
					}
				}
			}
			int num3 = 0;
			foreach (SPFile item5 in list3)
			{
				int num4 = item5.Url.IndexOf('/');
				int num5 = item5.Url.LastIndexOf('/');
				string text3 = string.Empty;
				if (num4 > 0 && num5 > num4)
				{
					text3 = item5.Url.Substring(num4 + 1, num5 - num4);
				}
				try
				{
					item5.MoveTo("Documents/" + newDocFolderName + '/' + text3 + item5.Name);
					num3++;
				}
				catch (Exception ex3)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.AppendLine("Failed to move file at " + text3 + '/' + item5.Name);
					stringBuilder3.Append("Message: ");
					stringBuilder3.AppendLine(ex3.Message);
					stringBuilder3.Append("Stack Trace: ");
					stringBuilder3.AppendLine(ex3.StackTrace);
					ULS.SendTraceTag(2430175u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, stringBuilder3.ToString());
					result = false;
				}
			}
			ULS.SendTraceTag(5800978u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "MoveListItemToMybrary: Files move complete. Site: [{0}], Folders Created: [{1}], Total file moves attempted: [{2}], Successful file moves: [{3}].", m_web.Url, dictionary.Count, list3.Count, num3);
			return result;
		}
	}

	private static void GetNewDocLibFolderName(ref string newDocFolderName)
	{
		string text = "#%&*:<>?/\\{|}\"";
		foreach (char oldChar in text)
		{
			newDocFolderName = newDocFolderName.Replace(oldChar, '_');
		}
	}
}
