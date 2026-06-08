using System;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal static class SMPickerValidator
{
	internal enum SMErrorCodes
	{
		SMIncompatibleItemForFolder,
		SMIncompatibleItemForList,
		SMIncompatibleListForFolder,
		SMIncompatibleTargetForItem,
		SMGenericIncompatibleDestination,
		SMIncompatibleBranch,
		SMExpectedUnsuccessfulOperation,
		SMSuccess
	}

	internal const string ErrorPrefix = "Error: ";

	internal const string AlertPrefix = "Alert: ";

	private static readonly string[][] SimpleTypeChecker = new string[6][]
	{
		new string[3] { "Area", "Area", "SPWeb" },
		new string[3] { "SPWeb", "Area", "SPWeb" },
		new string[3] { "SPFolder", "SPList", "SPFolder" },
		new string[3] { "SPList", "Area", "SPWeb" },
		new string[3] { "SPListItem", "SPList", "SPFolder" },
		new string[3] { "SPFile", "Area", "SPWeb" }
	};

	private static string GetErrorFromCode(SMErrorCodes errCode)
	{
		return errCode switch
		{
			SMErrorCodes.SMIncompatibleItemForFolder => Resources.GetString("SMIncompatibleItemForFolder"), 
			SMErrorCodes.SMIncompatibleItemForList => Resources.GetString("SMIncompatibleItemForList"), 
			SMErrorCodes.SMIncompatibleListForFolder => Resources.GetString("SMIncompatibleListForFolder"), 
			SMErrorCodes.SMGenericIncompatibleDestination => Resources.GetString("SMGenericIncompatibleDestination"), 
			SMErrorCodes.SMIncompatibleBranch => Resources.GetString("SMIncompatibleBranch"), 
			SMErrorCodes.SMExpectedUnsuccessfulOperation => Resources.GetString("SMExpectedUnsuccessfulOperation"), 
			_ => null, 
		};
	}

	private static string GetSubType(string type)
	{
		if (string.IsNullOrEmpty(type))
		{
			return string.Empty;
		}
		switch (type)
		{
		case "Area":
		case "SPWeb":
			return Resources.GetString("SmtErrorStringSubSites");
		case "SPList":
		case "SPFolder":
			return Resources.GetString("SmtErrorStringSubFolders");
		default:
			return Resources.GetString("SmtErrorStringSubType");
		}
	}

	private static ObjectSerializer GetParentOfFolder(SPFolder srcFolder)
	{
		ObjectSerializer result = null;
		if (srcFolder.ParentFolder != null)
		{
			if (srcFolder.ContainingDocumentLibrary != Guid.Empty)
			{
				SPList list = srcFolder.ParentWeb.Lists[srcFolder.ContainingDocumentLibrary];
				result = ObjectSerializer.GetObjectSerializer(list);
			}
			else
			{
				result = ObjectSerializer.GetObjectSerializer(srcFolder.ParentFolder);
			}
		}
		else if (srcFolder.ParentWeb != null)
		{
			result = ObjectSerializer.GetObjectSerializer(srcFolder.ParentWeb);
		}
		return result;
	}

	private static SMErrorCodes SMValidateTypes(ObjectSerializer sourceObj, ObjectSerializer destObj)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		string type = sourceObj.Type;
		string type2 = destObj.Type;
		for (int i = 0; i < SimpleTypeChecker.Length; i = checked(i + 1))
		{
			if (!(SimpleTypeChecker[i][0] == type))
			{
				continue;
			}
			for (int j = 1; j < SimpleTypeChecker[i].Length; j = checked(j + 1))
			{
				if (!(type2 == SimpleTypeChecker[i][j]))
				{
					continue;
				}
				if (type == "SPListItem" && type2 == "SPFolder")
				{
					if (!destObj.Folder.Exists)
					{
						return SMErrorCodes.SMIncompatibleItemForFolder;
					}
					if (sourceObj.ListItem.ParentList.BaseType != destObj.Folder.Item.ParentList.BaseType)
					{
						return SMErrorCodes.SMIncompatibleItemForFolder;
					}
				}
				else if (type2 == "SPList")
				{
					switch (type)
					{
					case "SPListItem":
						if (destObj.List.BaseType != sourceObj.ListItem.ParentList.BaseType)
						{
							return SMErrorCodes.SMIncompatibleItemForList;
						}
						break;
					case "SPFile":
						if (destObj.List != null && (int)destObj.List.BaseType != 1)
						{
							return SMErrorCodes.SMIncompatibleItemForList;
						}
						break;
					case "SPFolder":
						if (!destObj.List.EnableFolderCreation)
						{
							return SMErrorCodes.SMIncompatibleListForFolder;
						}
						break;
					}
				}
				return SMErrorCodes.SMSuccess;
			}
		}
		if (type2 == "Area" || type2 == "SPWeb")
		{
			return SMErrorCodes.SMIncompatibleTargetForItem;
		}
		return SMErrorCodes.SMGenericIncompatibleDestination;
	}

	private static bool SMValidateSelectedBranch(ObjectSerializer sourceObj, ObjectSerializer destObj)
	{
		if (sourceObj == null || destObj == null)
		{
			return false;
		}
		ObjectSerializer objectSerializer = null;
		try
		{
			switch (sourceObj.Type)
			{
			case "Area":
			case "SPWeb":
				objectSerializer = ObjectSerializer.GetObjectSerializer(sourceObj.Web.ParentWeb);
				break;
			case "SPList":
				objectSerializer = ObjectSerializer.GetObjectSerializer(sourceObj.List.ParentWeb);
				break;
			case "SPFolder":
				objectSerializer = GetParentOfFolder(sourceObj.Folder);
				break;
			case "SPListItem":
				try
				{
					objectSerializer = ((sourceObj.ListItem.File == null || sourceObj.ListItem.File.ParentFolder == null || !(sourceObj.ListItem.File.ParentFolder.UniqueId != sourceObj.ListItem.ParentList.RootFolder.UniqueId)) ? ObjectSerializer.GetObjectSerializer(sourceObj.ListItem.ParentList) : ObjectSerializer.GetObjectSerializer(sourceObj.ListItem.File.ParentFolder));
				}
				catch (SPException)
				{
					objectSerializer = ObjectSerializer.GetObjectSerializer(sourceObj.ListItem.ParentList);
				}
				break;
			case "SPFile":
				objectSerializer = ObjectSerializer.GetObjectSerializer(sourceObj.Parent);
				break;
			default:
				return false;
			}
			if (objectSerializer.Id == destObj.Id)
			{
				return false;
			}
		}
		catch (ArgumentException)
		{
			return false;
		}
		if (sourceObj.IsContainer)
		{
			return destObj.Url.IndexOf(CommonUtilities.ConcatUrls(sourceObj.Url, "/"), StringComparison.Ordinal) < 0;
		}
		return true;
	}

	private static string SMValidateMove(ObjectSerializer sourceObj)
	{
		string result = string.Empty;
		if ((sourceObj.Type == "SPFile" || sourceObj.Type == "SPListItem") && PublishingWeb.IsPublishingWeb(sourceObj.Web))
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(sourceObj.Web);
			if (!string.IsNullOrEmpty(publishingWeb.DefaultPageUrl) && string.Compare(sourceObj.Url, publishingWeb.DefaultPageUrl, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = "Error: " + Resources.GetFormattedString("SmtWelcomePageMoveError", sourceObj.Url);
			}
		}
		return result;
	}

	internal static string ValidateOperation(SPSite contextSite, string[] sourceSmtObjectIds, string targetObjectId, bool validateType, bool validateBranch, bool validateMove)
	{
		if (sourceSmtObjectIds == null || string.IsNullOrEmpty(targetObjectId))
		{
			return string.Empty;
		}
		string text = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		string value = string.Empty;
		string formattedString = Resources.GetFormattedString("SmtPunctuationStartSingleQuote");
		string formattedString2 = Resources.GetFormattedString("SmtPunctuationEndSingleQuote");
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(contextSite, targetObjectId);
		foreach (string context in sourceSmtObjectIds)
		{
			ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(contextSite, context);
			if (!CheckTargetPermissions(objectSerializer))
			{
				return Resources.GetFormattedString("SmtInadequatePermissionsError", objectSerializer.Title);
			}
			if (objectSerializer2.Web == null)
			{
				continue;
			}
			text = ValidateObjects(objectSerializer2, objectSerializer, validateType, validateBranch, validateMove);
			if (!string.IsNullOrEmpty(text))
			{
				break;
			}
			if (IsOverwrite(objectSerializer2, objectSerializer))
			{
				flag = true;
				if (flag2)
				{
					stringBuilder.Append(value);
				}
				else
				{
					value = Resources.GetFormattedString("SmtPunctuationSemiColon");
					flag2 = true;
				}
				stringBuilder.Append(formattedString + objectSerializer2.Title + formattedString2);
			}
		}
		bool flag3 = string.IsNullOrEmpty(text);
		if (flag && flag3)
		{
			text = Resources.GetFormattedString("SmtOverwriteWarning", objectSerializer.Title, stringBuilder.ToString());
		}
		return text;
	}

	internal static string ValidateObjects(ObjectSerializer sourceObject, ObjectSerializer targetObject, bool validateType, bool validateBranch, bool validateMove)
	{
		CommonUtilities.ConfirmNotNull(sourceObject, "sourceObject");
		CommonUtilities.ConfirmNotNull(targetObject, "targetObject");
		string text = string.Empty;
		if (validateMove)
		{
			text = SMValidateMove(sourceObject);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SMValidateSelection(sourceObject, targetObject, validateType, validateBranch, validateMove);
		}
		if (!string.IsNullOrEmpty(text) && text.IndexOf("Error: ", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			text = text.Substring("Error: ".Length);
		}
		return text;
	}

	private static string SMValidateSelection(ObjectSerializer sourceObj, ObjectSerializer destObj, bool validateType, bool validateBranch, bool validateVariation)
	{
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		if (validateType)
		{
			SMErrorCodes sMErrorCodes = SMValidateTypes(sourceObj, destObj);
			switch (sMErrorCodes)
			{
			case SMErrorCodes.SMIncompatibleTargetForItem:
				return "Error: " + Resources.GetFormattedString("SmtIncompatibleTargetForItems", sourceObj.Title);
			default:
				return "Error: " + GetErrorFromCode(sMErrorCodes);
			case SMErrorCodes.SMSuccess:
				break;
			}
		}
		if (validateBranch && !SMValidateSelectedBranch(sourceObj, destObj))
		{
			return "Error: " + Resources.GetFormattedString("SMIncompatibleBranch", sourceObj.Title, GetSubType(sourceObj.Type));
		}
		try
		{
			if (destObj.Web.Features[FeatureIds.Routing] != null && destObj.IsDropOffZone)
			{
				return "Error: " + Resources.GetString("SMDOZMove");
			}
		}
		catch (ArgumentException)
		{
		}
		if (validateVariation && sourceObj.Type == "Area")
		{
			bool isOnVariationTopWeb = false;
			Guid siteID = sourceObj.Area.Web.Site.ID;
			string sourceWebUrl = sourceObj.Area.Web.Url;
			Guid destWebId = destObj.Web.ID;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(siteID);
				try
				{
					using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
					VariationsPublishingOperationValidator variationsPublishingOperationValidator = new VariationsPublishingOperationValidator(variationSettings, sourceWebUrl, destWebId);
					variationsPublishingOperationValidator.Examine();
					isOnVariationTopWeb = variationsPublishingOperationValidator.IsOnVariationTopWeb;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			if (isOnVariationTopWeb)
			{
				return "Error: " + Resources.GetFormattedString("SMVarTopWebMove", sourceWebUrl);
			}
		}
		return null;
	}

	internal static bool AllowLists(string anchorObjType)
	{
		bool result = false;
		checked
		{
			for (int i = 0; i < SimpleTypeChecker.Length; i++)
			{
				if (!(SimpleTypeChecker[i][0] == anchorObjType))
				{
					continue;
				}
				for (int j = 1; j < SimpleTypeChecker[i].Length; j++)
				{
					if ("SPList" == SimpleTypeChecker[i][j])
					{
						result = true;
						break;
					}
				}
				break;
			}
			return result;
		}
	}

	internal static bool AllowFolders(string anchorObjType)
	{
		bool result = false;
		checked
		{
			for (int i = 0; i < SimpleTypeChecker.Length; i++)
			{
				if (!(SimpleTypeChecker[i][0] == anchorObjType))
				{
					continue;
				}
				for (int j = 1; j < SimpleTypeChecker[i].Length; j++)
				{
					if ("SPFolder" == SimpleTypeChecker[i][j])
					{
						result = true;
						break;
					}
				}
				break;
			}
			return result;
		}
	}

	internal static bool CheckTargetPermissions(ObjectSerializer targetObj)
	{
		if (targetObj == null || targetObj.Web == null || targetObj.Web.CurrentUser == null)
		{
			return false;
		}
		return ((SPSecurableObject)targetObj.Web).DoesUserHavePermissions((SPBasePermissions)1107296256);
	}

	private static bool IsOverwrite(ObjectSerializer sourceObj, ObjectSerializer targetObj)
	{
		string urlFileName = SPUtility.GetUrlFileName(sourceObj.Url);
		string text = CommonUtilities.ConcatUrls(targetObj.Url, urlFileName);
		if (sourceObj.Type == "SPWeb" || sourceObj.Type == "Area")
		{
			urlFileName = sourceObj.Web.Name;
			try
			{
				SPWeb val = targetObj.Web.Webs[urlFileName];
				if (val != null && val.Exists)
				{
					return true;
				}
			}
			catch (SPException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}
		else
		{
			try
			{
				if (sourceObj.File != null)
				{
					object obj = targetObj.Web.GetObject(text);
					if (obj != null)
					{
						return true;
					}
				}
			}
			catch (SPException)
			{
			}
			catch (FileNotFoundException)
			{
			}
		}
		return false;
	}
}
