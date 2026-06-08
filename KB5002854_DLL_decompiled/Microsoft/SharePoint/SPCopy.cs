using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class SPCopy
{
	private class FieldHolder
	{
		public SPField Field;

		public ArrayList List;
	}

	[ThreadStatic]
	private static bool CopyingInSameSite = false;

	private static Guid useSPCopyDecodedUrlKillSwitch = new Guid("1F5525D6-DEE7-4330-B84C-3F4B398DBFAB");

	internal static void CopyIntoItem(string srcUrl, string targetUrl)
	{
		SPResourcePath srcPath = SPResourcePath.FromNonCanonicalUrl(srcUrl);
		SPResourcePath targetPath = SPResourcePath.FromNonCanonicalUrl(targetUrl);
		CopyIntoItem(srcPath, targetPath);
	}

	internal static void CopyIntoItem(SPResourcePath srcPath, SPResourcePath targetPath)
	{
		ULS.SendTraceTag(18395976u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - Copying item from {0}", srcPath.DecodedUrl);
		ULS.SendTraceTag(18658777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - Copying item to {0}", targetPath.DecodedUrl);
		SPListItem itemForUrl = GetItemForUrl(srcPath);
		try
		{
			CopyIntoItem(itemForUrl, targetPath);
		}
		finally
		{
			CleanupSiteAndWeb(itemForUrl);
		}
	}

	internal static void CopyIntoItem(SPListItem src, SPResourcePath targetPath)
	{
		SPListItem sPListItem = null;
		sPListItem = GetItemForUrl(targetPath);
		if (sPListItem == null)
		{
			SPFolder sPFolder = null;
			SplitCopyDestUrl(targetPath.DecodedUrl, out var dirName, out var _);
			sPFolder = GetFolderForUrl(dirName);
			try
			{
				CopyIntoNewItem(src, sPFolder, targetPath);
				return;
			}
			finally
			{
				CleanupSiteAndWeb(sPFolder);
			}
		}
		try
		{
			CopyIntoItem(src, sPListItem);
		}
		finally
		{
			CleanupSiteAndWeb(sPListItem);
		}
	}

	internal static void CopyIntoItem(SPResourcePath srcPath, SPListItem target)
	{
		SPListItem itemForUrl = GetItemForUrl(srcPath);
		try
		{
			CopyIntoItem(itemForUrl, target);
		}
		finally
		{
			CleanupSiteAndWeb(itemForUrl);
		}
	}

	private static void CopyIntoItem(SPListItem src, SPListItem target)
	{
		SPFile sPFile = null;
		if (target != null)
		{
			sPFile = target.File;
		}
		if (src != null && (src.Audit.EffectiveAuditMask & SPAuditMaskType.Copy) != SPAuditMaskType.None)
		{
			src.Audit.WriteAuditEvent(SPAuditEventType.Copy, null, (target.Web.ServerRelativeUrl == "/") ? ("/" + target.Url) : (target.Web.ServerRelativeUrl + "/" + target.Url));
		}
		if (target == null || sPFile == null || !sPFile.Exists)
		{
			throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(target.ParentList.ParentWeb))
		{
			throw new SPException(SPResource.GetString("CopyDestinationMWS"), -2130575198);
		}
		SPFile sPFile2 = null;
		if (src != null)
		{
			sPFile2 = src.File;
		}
		if (src == null || sPFile2 == null || !sPFile2.Exists)
		{
			throw new SPException(SPResource.GetString("CopySourceInvalid"), -2130575220);
		}
		Hashtable propertyHashFromItemFields = GetPropertyHashFromItemFields(src);
		Stream stream = null;
		try
		{
			if (sPFile2 != null && sPFile2.Exists)
			{
				stream = sPFile2.OpenBinaryStream();
			}
			string srcUrl = src.ParentList.ParentWeb.Url + "/" + sPFile2.Url;
			CopyIntoItem(srcUrl, target, propertyHashFromItemFields, stream, saveStream: true, SPFileCollectionAddParameters.Empty);
		}
		finally
		{
			stream?.Dispose();
		}
		if (SPKillSwitch.IsActivated(new Guid("7287a3f0-edfc-49f7-94bb-c8bd9d1b931c"), "9/30/2016", "SNAP_PoundPercent_SPAuditInterop"))
		{
			SPFile.WriteFileActivityLog(sPFile2, SharePointAuditOperation.FileCopied, sPFile.ServerRelativeUrl, null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
		}
		else
		{
			SPFile.WriteFileActivityLog(sPFile2, SharePointAuditOperation.FileCopied, sPFile.ServerRelativePath, null, null, default(Guid), default(Guid), includeVirusDetails: false, 0L);
		}
	}

	internal static void CopyIntoItem(SPResourcePath srcPath, SPResourcePath targetPath, Hashtable props, Stream stream)
	{
		SPListItem itemForUrl = GetItemForUrl(targetPath);
		if (itemForUrl == null)
		{
			SPFolder sPFolder = null;
			SplitCopyDestUrl(targetPath.DecodedUrl, out var dirName, out var _);
			sPFolder = GetFolderForUrl(dirName);
			try
			{
				CopyIntoNewItem(props, stream, sPFolder, targetPath, srcPath);
				return;
			}
			finally
			{
				CleanupSiteAndWeb(sPFolder);
			}
		}
		try
		{
			CopyIntoItem(srcPath.DecodedUrl, itemForUrl, props, stream, saveStream: true, SPFileCollectionAddParameters.Empty);
		}
		finally
		{
			CleanupSiteAndWeb(itemForUrl);
		}
	}

	internal static void CopyIntoItem(string srcUrl, SPListItem target, Hashtable props, Stream stream, bool saveStream, SPFileCollectionAddParameters parameters)
	{
		SPFile.SPCheckOutType sPCheckOutType = SPFile.SPCheckOutType.None;
		bool flag = target.CopyFieldMask.IsMasked(SPCopyFieldMask.StreamFieldName);
		if (saveStream)
		{
			SPFile file = target.File;
			string text = file.ParentFolder.ParentWeb.Url + "/" + file.Url;
			if (srcUrl == text || target == null || file == null || !file.Exists)
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(target.ParentList.ParentWeb))
			{
				throw new SPException(SPResource.GetString("CopyDestinationMWS"), -2130575198);
			}
			SPUser checkedOutByUser = file.CheckedOutByUser;
			if (checkedOutByUser != null && checkedOutByUser.ID != target.ParentList.ParentWeb.CurrentUser.ID)
			{
				throw new SPException(SPResource.GetString("CopyDestinationCheckedOut"), -2130575216);
			}
			if (stream != null && file != null && file.Exists && !flag)
			{
				sPCheckOutType = file.CheckOutType;
				file.SaveBinary(stream, checkRequiredFields: true);
			}
			target = file.Item;
		}
		SPFieldCollection fields = target.Fields;
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		foreach (SPField item in fields)
		{
			if (FieldShouldBeCopiedInto(item, target.CopyFieldMask))
			{
				hashtable[item.Id] = item;
			}
			if (item is SPBusinessDataField)
			{
				AddIdAndSecondaryFieldsToHash(item, fields, hashtable);
			}
		}
		foreach (SPCopyFieldInformation value in props.Values)
		{
			if (FieldShouldBeCopiedFrom(value, target.CopyFieldMask))
			{
				arrayList2.Add(value);
			}
		}
		foreach (SPCopyFieldInformation item2 in arrayList2)
		{
			SPField sPField2 = (SPField)hashtable[item2.Id];
			if (sPField2 != null && FieldsCompatible(sPField2, item2))
			{
				SetTargetItemField(target, item2, sPField2);
				hashtable.Remove(sPField2.Id);
			}
			else
			{
				arrayList.Add(item2);
			}
		}
		foreach (SPField value2 in hashtable.Values)
		{
			FieldHolder fieldHolder = (FieldHolder)hashtable2[value2.Title];
			if (fieldHolder != null)
			{
				if (fieldHolder.List != null)
				{
					fieldHolder.List.Add(value2);
					continue;
				}
				fieldHolder.List = new ArrayList();
				fieldHolder.List.Add(fieldHolder.Field);
				fieldHolder.Field = null;
			}
			else
			{
				fieldHolder = new FieldHolder();
				fieldHolder.List = null;
				fieldHolder.Field = value2;
				hashtable2[value2.Title] = fieldHolder;
			}
		}
		arrayList2 = new ArrayList();
		foreach (SPCopyFieldInformation item3 in arrayList)
		{
			FieldHolder fieldHolder2 = (FieldHolder)hashtable2[item3.DisplayName];
			if (fieldHolder2 == null)
			{
				arrayList2.Add(item3);
				continue;
			}
			SPField field = fieldHolder2.Field;
			if (field != null)
			{
				if (FieldsCompatible(field, item3))
				{
					SetTargetItemField(target, item3, field);
					hashtable2.Remove(item3.DisplayName);
				}
				else
				{
					arrayList2.Add(item3);
				}
				continue;
			}
			SPField sPField4 = null;
			foreach (SPField item4 in fieldHolder2.List)
			{
				if (item4 != null && FieldsCompatible(item4, item3))
				{
					SetTargetItemField(target, item3, item4);
					fieldHolder2.List.Remove(item4);
					sPField4 = item4;
				}
				else
				{
					arrayList2.Add(item3);
				}
			}
			fieldHolder2.List.Remove(sPField4);
			if (sPField4 != null)
			{
				if (fieldHolder2.List.Count == 1)
				{
					fieldHolder2.Field = (SPField)fieldHolder2.List[0];
					fieldHolder2.List = null;
				}
				else if (fieldHolder2.List.Count == 0)
				{
					hashtable2.Remove(item3.DisplayName);
				}
			}
		}
		foreach (FieldHolder value3 in hashtable2.Values)
		{
			if (value3.Field != null)
			{
				AddFieldToFieldHolderHash(value3.Field, value3.Field.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
			}
			else
			{
				if (!((value3.List != null) & (value3.List.Count > 0)))
				{
					continue;
				}
				foreach (SPField item5 in value3.List)
				{
					AddFieldToFieldHolderHash(item5, item5.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
				}
			}
		}
		if (hashtable3.Count > 0)
		{
			foreach (SPCopyFieldInformation item6 in arrayList2)
			{
				FieldHolder fieldHolder4 = (FieldHolder)hashtable3[item6.DisplayName.ToUpper(CultureInfo.InvariantCulture)];
				if (fieldHolder4 == null)
				{
					continue;
				}
				if (fieldHolder4.Field != null)
				{
					if (FieldsCompatible(fieldHolder4.Field, item6))
					{
						SetTargetItemField(target, item6, fieldHolder4.Field);
						RemoveFieldFromFieldHolderHash(fieldHolder4.Field, fieldHolder4.Field.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
					}
					continue;
				}
				foreach (SPField item7 in fieldHolder4.List)
				{
					if (FieldsCompatible(item7, item6))
					{
						SetTargetItemField(target, item6, item7);
						RemoveFieldFromFieldHolderHash(item7, item7.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
					}
				}
			}
		}
		if (srcUrl.Length <= 255)
		{
			target.SetValue("_CopySource", srcUrl, protectFields: false);
		}
		else
		{
			ULS.SendTraceTag(21594138u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - The srcUrl length is {0}. Skipping copy source field creation", srcUrl.Length);
		}
		if (!target.CopyFieldMask.IsMasked(SPBuiltInFieldId.ContentTypeId.ToString()) && !target.CopyFieldMask.IsMasked("ContentTypeId"))
		{
			SetAppropriateContentTypeForItem(target);
		}
		if (SPUtility.IsCheckedOut(target))
		{
			target.Update();
		}
		else
		{
			target.UpdateOverwriteVersion();
		}
		if (flag)
		{
			return;
		}
		SPFile file2 = target.File;
		if (file2.CheckOutType != SPFile.SPCheckOutType.None && sPCheckOutType == SPFile.SPCheckOutType.None && !target.MissingRequiredFields && !parameters.AutoCheckoutOnInvalidData)
		{
			if (saveStream)
			{
				file2.CheckIn(string.Empty, SPCheckinType.OverwriteCheckIn);
			}
			else
			{
				file2.CheckIn(string.Empty);
			}
		}
	}

	private static void SetAppropriateContentTypeForItem(SPListItem target)
	{
		SPContentTypeId contentTypeId = target.ContentTypeId;
		SPContentTypeId sPContentTypeId = target.ParentList.ContentTypes.BestMatch(contentTypeId);
		target[SPBuiltInFieldId.ContentTypeId] = sPContentTypeId;
	}

	private static void RemoveFieldFromFieldHolderHash(SPField field, object key, Hashtable ht)
	{
		FieldHolder fieldHolder = (FieldHolder)ht[key];
		if (fieldHolder.Field != null)
		{
			fieldHolder.Field = null;
			ht.Remove(key);
			return;
		}
		fieldHolder.List.Remove(field);
		if (fieldHolder.List.Count < 2)
		{
			fieldHolder.Field = (SPField)fieldHolder.List[0];
			fieldHolder.List = null;
		}
	}

	private static void AddFieldToFieldHolderHash(SPField field, object key, Hashtable ht)
	{
		FieldHolder fieldHolder = (FieldHolder)ht[key];
		if (fieldHolder == null)
		{
			fieldHolder = new FieldHolder();
			fieldHolder.Field = field;
			fieldHolder.List = null;
			ht[key] = fieldHolder;
		}
		else if (fieldHolder.Field == null)
		{
			fieldHolder.List.Add(field);
		}
		else
		{
			fieldHolder.List = new ArrayList();
			fieldHolder.List.Add(fieldHolder.Field);
			fieldHolder.Field = null;
			fieldHolder.List.Add(field);
		}
	}

	private static void CopyIntoNewItem(SPListItem src, SPFolder targetFolder, SPResourcePath targetPath)
	{
		SPFile file = src.File;
		if (src == null || file == null || !file.Exists)
		{
			throw new SPException(SPResource.GetString("CopySourceInvalid"), -2130575220);
		}
		if (targetFolder == null || !targetFolder.Exists || targetFolder.ContainingDocumentLibrary == Guid.Empty)
		{
			throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
		}
		if (targetFolder.Item == null && (targetFolder.ParentList == null || targetFolder.ParentList.RootFolder.UniqueId != targetFolder.UniqueId))
		{
			throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(targetFolder.ParentWeb))
		{
			throw new SPException(SPResource.GetString("CopyDestinationMWS"), -2130575198);
		}
		if ((src.Audit.EffectiveAuditMask & SPAuditMaskType.Copy) != SPAuditMaskType.None)
		{
			src.Audit.WriteAuditEvent(SPAuditEventType.Copy, null, targetPath.DecodedUrl);
		}
		string path = src.ParentList.ParentWeb.Url + "/" + file.Url;
		using (Stream stream = file.OpenBinaryStream())
		{
			CopyingInSameSite = src.Web != null && targetFolder.ParentWeb != null && src.Web.Site.ID == targetFolder.ParentWeb.Site.ID;
			Hashtable propertyHashFromItemFields = GetPropertyHashFromItemFields(src);
			CopyIntoNewItem(propertyHashFromItemFields, stream, targetFolder, targetPath, SPResourcePath.FromDecodedUrl(path));
		}
		CopyingInSameSite = false;
		SPFile.WriteFileActivityLog(file, SharePointAuditOperation.FileCopied, targetPath.DecodedUrl, null, null, default(Guid), default(Guid), includeVirusDetails: false, null, null, 0L);
	}

	private static void CopyIntoNewItem(Hashtable props, Stream stream, SPFolder targetFolder, SPResourcePath targetPath, SPResourcePath srcPath)
	{
		SplitCopyDestUrl(targetPath.DecodedUrl, out var _, out var leafName);
		if (leafName == null || leafName.Length == 0)
		{
			throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
		}
		if (SPMeeting.IsMeetingWorkspaceWeb(targetFolder.ParentWeb))
		{
			throw new SPException(SPResource.GetString("CopyDestinationMWS"), -2130575198);
		}
		SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
		sPFileCollectionAddParameters.Overwrite = false;
		sPFileCollectionAddParameters.CheckRequiredFields = true;
		sPFileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
		SPFile sPFile = targetFolder.Files.Add(targetPath, stream, sPFileCollectionAddParameters);
		if (sPFile == null)
		{
			throw new SPException(SPResource.GetString("CopyDestinationInvalid"), -2130575221);
		}
		SPListItem itemForUrl = GetItemForUrl(targetPath);
		try
		{
			CopyIntoItem(srcPath.DecodedUrl, itemForUrl, props, stream, saveStream: false, sPFileCollectionAddParameters);
		}
		finally
		{
			CleanupSiteAndWeb(itemForUrl);
		}
	}

	private static Hashtable GetPropertyHashFromItemFields(SPListItem item)
	{
		Hashtable hashtable = new Hashtable();
		foreach (SPField field in item.Fields)
		{
			hashtable[field.Id] = FieldInfoFromField(field, item);
		}
		return hashtable;
	}

	internal static object ConvertUserFieldForCopy(SPCopyFieldInformation fi, SPWeb web)
	{
		if (fi == null || fi.Value == null || string.IsNullOrEmpty(fi.Value.ToString()) || web == null)
		{
			return string.Empty;
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(fi.Value.ToString());
		SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection();
		for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
		{
			SPUser sPUser = null;
			SPFieldLookupValue sPFieldLookupValue = sPFieldLookupValueCollection[i];
			sPUser = web.SiteUsers.GetByIDNoThrow(sPFieldLookupValue.LookupId);
			if (sPUser != null)
			{
				sPFieldLookupValueCollection2.Add(new SPFieldLookupValue(-1, sPUser.LoginName));
			}
		}
		if (sPFieldLookupValueCollection2.Count == 0)
		{
			return string.Empty;
		}
		return sPFieldLookupValueCollection2;
	}

	private static SPCopyFieldInformation FieldInfoFromField(SPField field, SPListItem item)
	{
		SPCopyFieldInformation sPCopyFieldInformation = new SPCopyFieldInformation();
		sPCopyFieldInformation.DisplayName = field.Title;
		sPCopyFieldInformation.InternalName = field.InternalName;
		sPCopyFieldInformation.Id = field.Id;
		sPCopyFieldInformation.Type = field.Type;
		sPCopyFieldInformation.ReadOnlyField = field.ReadOnlyField;
		if (item != null)
		{
			sPCopyFieldInformation.Value = item[field.Id];
		}
		if (sPCopyFieldInformation.Type == SPFieldType.User && item != null && !CopyingInSameSite)
		{
			sPCopyFieldInformation.Value = ConvertUserFieldForCopy(sPCopyFieldInformation, item.Web);
		}
		return sPCopyFieldInformation;
	}

	private static bool FieldsCompatible(SPField field, SPCopyFieldInformation info)
	{
		if (field.Type == info.Type)
		{
			return true;
		}
		if (field.Type == SPFieldType.ContentTypeId && info.Type == SPFieldType.Text)
		{
			info.Type = SPFieldType.ContentTypeId;
			return true;
		}
		if (info.Type == SPFieldType.Text && field.Type == SPFieldType.Note)
		{
			return true;
		}
		return false;
	}

	private static bool FieldShouldBeCopiedCore(SPCopyFieldInformation info, SPCopyFieldMask mask)
	{
		if (mask.IsMasked(info.Id.ToString()) || mask.IsMasked(info.DisplayName))
		{
			return false;
		}
		if (info.Id == SPBuiltInFieldId._HasCopyDestinations || info.Id == SPBuiltInFieldId._CopySource)
		{
			return false;
		}
		return true;
	}

	private static bool FieldShouldBeCopiedInto(SPField field, SPCopyFieldMask mask)
	{
		SPCopyFieldInformation sPCopyFieldInformation = FieldInfoFromField(field, null);
		if (sPCopyFieldInformation.Id == SPBuiltInFieldId.ContentTypeId)
		{
			return true;
		}
		if (sPCopyFieldInformation.ReadOnlyField)
		{
			return false;
		}
		if (sPCopyFieldInformation.Type == SPFieldType.Lookup || sPCopyFieldInformation.Type == SPFieldType.File || sPCopyFieldInformation.Type == SPFieldType.Computed)
		{
			return false;
		}
		return FieldShouldBeCopiedCore(sPCopyFieldInformation, mask);
	}

	private static bool FieldShouldBeCopiedFrom(SPCopyFieldInformation info, SPCopyFieldMask mask)
	{
		if (info.Type == SPFieldType.File)
		{
			return false;
		}
		return FieldShouldBeCopiedCore(info, mask);
	}

	private static void AddIdAndSecondaryFieldsToHash(SPField field, SPFieldCollection fieldCollection, Hashtable idToFieldHash)
	{
		if (!(field is SPBusinessDataField))
		{
			return;
		}
		SPField fieldByInternalName = fieldCollection.GetFieldByInternalName(field.RelatedField);
		idToFieldHash[fieldByInternalName.Id] = fieldByInternalName;
		string[] array = new string[0];
		string property = field.GetProperty("SecondaryFieldWssNames");
		if (!string.IsNullOrEmpty(property))
		{
			array = BdcClientUtil.SplitStrings(property);
		}
		string[] array2 = array;
		foreach (string strName in array2)
		{
			SPField fieldByInternalName2 = fieldCollection.GetFieldByInternalName(strName);
			if (fieldByInternalName2 != null)
			{
				idToFieldHash[fieldByInternalName2.Id] = fieldByInternalName2;
			}
		}
	}

	private static void SetTargetItemField(SPListItem item, SPCopyFieldInformation info, SPField field)
	{
		object obj = info.Value;
		if (info.Id == SPBuiltInFieldId.ContentTypeId && obj is string)
		{
			obj = new SPContentTypeId((string)obj);
		}
		SPFieldType type = field.Type;
		bool flag = true;
		if (type == SPFieldType.Invalid)
		{
			try
			{
				SPFieldTypeDefinition fieldTypeDefinition = field.FieldTypeDefinition;
				type = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldTypeDefinition.BaseRenderingTypeName);
				if ((type == SPFieldType.Lookup && !field.IsTaxField) || type == SPFieldType.File || type == SPFieldType.Computed)
				{
					flag = false;
				}
				else
				{
					obj = ConvertValueToCorrectType(type, info);
				}
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			catch (FormatException)
			{
				flag = false;
			}
			catch (NullReferenceException)
			{
				flag = false;
			}
		}
		if (flag)
		{
			item.SetValue(null, obj, field, protectFields: false);
		}
	}

	private static object ConvertValueToCorrectType(SPFieldType type, SPCopyFieldInformation info)
	{
		switch (type)
		{
		case SPFieldType.Integer:
			if (info.Value != null)
			{
				return Convert.ToInt32(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		case SPFieldType.DateTime:
			if (info.Value != null)
			{
				return Convert.ToDateTime(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		case SPFieldType.Counter:
			if (info.Value != null)
			{
				return Convert.ToInt32(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		case SPFieldType.Boolean:
			if (info.Value != null)
			{
				return Convert.ToBoolean(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		case SPFieldType.Number:
			if (info.Value != null)
			{
				return Convert.ToDouble(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		case SPFieldType.Currency:
			if (info.Value != null)
			{
				return Convert.ToDouble(info.Value, CultureInfo.InvariantCulture);
			}
			return null;
		default:
			return info.Value;
		}
	}

	private static SPListItem GetItemForUrl(SPResourcePath path)
	{
		SPListItem sPListItem = null;
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		EnsureValidUrl(path.DecodedUrl);
		try
		{
			sPSite = new SPSite(path.DecodedUrl);
			if (sPSite == null)
			{
				return null;
			}
			sPWeb = sPSite.OpenWeb();
			if (sPWeb == null)
			{
				CleanupSiteAndWeb(sPSite, sPWeb);
				return null;
			}
			SetAllowUnsafeUpdatesFromContext(sPWeb);
			SPFile file = sPWeb.GetFile(path);
			if (file == null || !file.Exists)
			{
				CleanupSiteAndWeb(sPSite, sPWeb);
				return null;
			}
			sPListItem = file.Item;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18658778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCopy.GetItemForUrl - Couldn't get url for item. {0}", ex);
		}
		if (sPListItem == null)
		{
			CleanupSiteAndWeb(sPSite, sPWeb);
		}
		return sPListItem;
	}

	private static void SetAllowUnsafeUpdatesFromContext(SPWeb web)
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			if (contextWeb != null && contextWeb.AllowUnsafeUpdates)
			{
				web.AllowUnsafeUpdates = true;
			}
		}
	}

	private static SPFolder GetFolderForUrl(string url)
	{
		SPFolder sPFolder = null;
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		EnsureValidUrl(url);
		try
		{
			sPSite = new SPSite(url);
			if (sPSite == null)
			{
				return null;
			}
			sPWeb = sPSite.OpenWeb();
			if (sPWeb == null)
			{
				CleanupSiteAndWeb(sPSite, sPWeb);
				return null;
			}
			SetAllowUnsafeUpdatesFromContext(sPWeb);
			sPFolder = sPWeb.GetFolder(url);
			if (!sPFolder.Exists)
			{
				sPFolder = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18658779u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCopy.GetFolderForUrl - Couldn't get url for folder {0}", ex);
		}
		if (sPFolder == null)
		{
			CleanupSiteAndWeb(sPSite, sPWeb);
		}
		return sPFolder;
	}

	internal static bool EnsureValidUrl(string url, bool bNoThrow = false)
	{
		Uri uri;
		try
		{
			uri = new Uri(url);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22131078u, ULSCat.msoulscat_WSS_General, ex, "An exception was generated while Trying to validate Url {0}.", (url == null) ? string.Empty : url);
			if (bNoThrow)
			{
				return false;
			}
			throw;
		}
		string strPath = SPHttpUtility.UrlPathDecode(uri.AbsolutePath, allowHashParameter: false);
		if ((uri.Scheme != "http" && uri.Scheme != "https") || -1 != SPUtilityInternal.IndexOfIllegalCharInUrlPath(strPath))
		{
			if (bNoThrow)
			{
				return false;
			}
			throw new SPException(SPResource.GetString("InvalidUrl", url), -2130575328);
		}
		return true;
	}

	private static void CleanupSiteAndWeb(SPListItem item)
	{
		if (item != null)
		{
			CleanupSiteAndWeb(item.ParentList.ParentWeb.Site, item.ParentList.ParentWeb);
		}
	}

	private static void CleanupSiteAndWeb(SPFolder folder)
	{
		if (folder != null)
		{
			CleanupSiteAndWeb(folder.ParentWeb.Site, folder.ParentWeb);
		}
	}

	internal static void CleanupSiteAndWeb(SPSite site, SPWeb web)
	{
		site?.Close();
		web?.Close();
	}

	internal static void SplitCopyDestUrl(string url, out string dirName, out string leafName)
	{
		try
		{
			Regex regex = new Regex("^(?<1>.*)/(?<2>[^/]*)$");
			Match match = regex.Match(url);
			dirName = match.Groups[1].ToString();
			leafName = match.Groups[2].ToString();
		}
		catch (Exception)
		{
			throw new SPException(SPResource.GetString("InvalidUrl", url));
		}
	}
}
