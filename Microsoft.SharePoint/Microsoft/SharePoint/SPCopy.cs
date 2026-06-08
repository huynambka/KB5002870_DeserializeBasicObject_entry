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

namespace Microsoft.SharePoint
{
	// Token: 0x02001328 RID: 4904
	internal class SPCopy
	{
		// Token: 0x0600C427 RID: 50215 RVA: 0x004F2798 File Offset: 0x004F0998
		internal static void CopyIntoItem(string srcUrl, string targetUrl)
		{
			SPResourcePath spresourcePath = SPResourcePath.FromNonCanonicalUrl(srcUrl);
			SPResourcePath spresourcePath2 = SPResourcePath.FromNonCanonicalUrl(targetUrl);
			SPCopy.CopyIntoItem(spresourcePath, spresourcePath2);
		}

		// Token: 0x0600C428 RID: 50216 RVA: 0x004F27BC File Offset: 0x004F09BC
		internal static void CopyIntoItem(SPResourcePath srcPath, SPResourcePath targetPath)
		{
			ULS.SendTraceTag(18395976U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - Copying item from {0}", new object[] { srcPath.DecodedUrl });
			ULS.SendTraceTag(18658777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - Copying item to {0}", new object[] { targetPath.DecodedUrl });
			SPListItem itemForUrl = SPCopy.GetItemForUrl(srcPath);
			try
			{
				SPCopy.CopyIntoItem(itemForUrl, targetPath);
			}
			finally
			{
				SPCopy.CleanupSiteAndWeb(itemForUrl);
			}
		}

		// Token: 0x0600C429 RID: 50217 RVA: 0x004F2840 File Offset: 0x004F0A40
		internal static void CopyIntoItem(SPListItem src, SPResourcePath targetPath)
		{
			SPListItem splistItem = null;
			splistItem = SPCopy.GetItemForUrl(targetPath);
			if (splistItem == null)
			{
				SPFolder spfolder = null;
				string text;
				string text2;
				SPCopy.SplitCopyDestUrl(targetPath.DecodedUrl, out text, out text2);
				spfolder = SPCopy.GetFolderForUrl(text);
				try
				{
					SPCopy.CopyIntoNewItem(src, spfolder, targetPath);
				}
				finally
				{
					SPCopy.CleanupSiteAndWeb(spfolder);
				}
				return;
			}
			try
			{
				SPCopy.CopyIntoItem(src, splistItem);
			}
			finally
			{
				SPCopy.CleanupSiteAndWeb(splistItem);
			}
		}

		// Token: 0x0600C42A RID: 50218 RVA: 0x004F28B0 File Offset: 0x004F0AB0
		internal static void CopyIntoItem(SPResourcePath srcPath, SPListItem target)
		{
			SPListItem itemForUrl = SPCopy.GetItemForUrl(srcPath);
			try
			{
				SPCopy.CopyIntoItem(itemForUrl, target);
			}
			finally
			{
				SPCopy.CleanupSiteAndWeb(itemForUrl);
			}
		}

		// Token: 0x0600C42B RID: 50219 RVA: 0x004F28E4 File Offset: 0x004F0AE4
		private static void CopyIntoItem(SPListItem src, SPListItem target)
		{
			SPFile spfile = null;
			if (target != null)
			{
				spfile = target.File;
			}
			if (src != null && (src.Audit.EffectiveAuditMask & SPAuditMaskType.Copy) != SPAuditMaskType.None)
			{
				src.Audit.WriteAuditEvent(SPAuditEventType.Copy, null, (target.Web.ServerRelativeUrl == "/") ? ("/" + target.Url) : (target.Web.ServerRelativeUrl + "/" + target.Url));
			}
			if (target == null || spfile == null || !spfile.Exists)
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(target.ParentList.ParentWeb))
			{
				throw new SPException(SPResource.GetString("CopyDestinationMWS", new object[0]), -2130575198);
			}
			SPFile spfile2 = null;
			if (src != null)
			{
				spfile2 = src.File;
			}
			if (src == null || spfile2 == null || !spfile2.Exists)
			{
				throw new SPException(SPResource.GetString("CopySourceInvalid", new object[0]), -2130575220);
			}
			Hashtable propertyHashFromItemFields = SPCopy.GetPropertyHashFromItemFields(src);
			Stream stream = null;
			try
			{
				if (spfile2 != null && spfile2.Exists)
				{
					stream = spfile2.OpenBinaryStream();
				}
				string text = src.ParentList.ParentWeb.Url + "/" + spfile2.Url;
				SPCopy.CopyIntoItem(text, target, propertyHashFromItemFields, stream, true, SPFileCollectionAddParameters.Empty);
			}
			finally
			{
				if (stream != null)
				{
					stream.Dispose();
				}
			}
			if (SPKillSwitch.IsActivated(new Guid("7287a3f0-edfc-49f7-94bb-c8bd9d1b931c"), "9/30/2016", "SNAP_PoundPercent_SPAuditInterop"))
			{
				SPFile.WriteFileActivityLog(spfile2, SharePointAuditOperation.FileCopied, spfile.ServerRelativeUrl, null, null, default(Guid), default(Guid), false, null, null, 0L);
				return;
			}
			SPFile.WriteFileActivityLog(spfile2, SharePointAuditOperation.FileCopied, spfile.ServerRelativePath, null, null, default(Guid), default(Guid), false, 0L);
		}

		// Token: 0x0600C42C RID: 50220 RVA: 0x004F2AC8 File Offset: 0x004F0CC8
		internal static void CopyIntoItem(SPResourcePath srcPath, SPResourcePath targetPath, Hashtable props, Stream stream)
		{
			SPListItem itemForUrl = SPCopy.GetItemForUrl(targetPath);
			if (itemForUrl == null)
			{
				SPFolder spfolder = null;
				string text;
				string text2;
				SPCopy.SplitCopyDestUrl(targetPath.DecodedUrl, out text, out text2);
				spfolder = SPCopy.GetFolderForUrl(text);
				try
				{
					SPCopy.CopyIntoNewItem(props, stream, spfolder, targetPath, srcPath);
				}
				finally
				{
					SPCopy.CleanupSiteAndWeb(spfolder);
				}
				return;
			}
			try
			{
				SPCopy.CopyIntoItem(srcPath.DecodedUrl, itemForUrl, props, stream, true, SPFileCollectionAddParameters.Empty);
			}
			finally
			{
				SPCopy.CleanupSiteAndWeb(itemForUrl);
			}
		}

		// Token: 0x0600C42D RID: 50221 RVA: 0x004F2B44 File Offset: 0x004F0D44
		internal static void CopyIntoItem(string srcUrl, SPListItem target, Hashtable props, Stream stream, bool saveStream, SPFileCollectionAddParameters parameters)
		{
			SPFile.SPCheckOutType spcheckOutType = SPFile.SPCheckOutType.None;
			bool flag = target.CopyFieldMask.IsMasked(SPCopyFieldMask.StreamFieldName);
			if (saveStream)
			{
				SPFile file = target.File;
				string text = file.ParentFolder.ParentWeb.Url + "/" + file.Url;
				if (srcUrl == text || target == null || file == null || !file.Exists)
				{
					throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
				}
				if (SPMeeting.IsMeetingWorkspaceWeb(target.ParentList.ParentWeb))
				{
					throw new SPException(SPResource.GetString("CopyDestinationMWS", new object[0]), -2130575198);
				}
				SPUser checkedOutByUser = file.CheckedOutByUser;
				if (checkedOutByUser != null && checkedOutByUser.ID != target.ParentList.ParentWeb.CurrentUser.ID)
				{
					throw new SPException(SPResource.GetString("CopyDestinationCheckedOut", new object[0]), -2130575216);
				}
				if (stream != null && file != null && file.Exists && !flag)
				{
					spcheckOutType = file.CheckOutType;
					file.SaveBinary(stream, true);
				}
				target = file.Item;
			}
			SPFieldCollection fields = target.Fields;
			Hashtable hashtable = new Hashtable();
			Hashtable hashtable2 = new Hashtable();
			Hashtable hashtable3 = new Hashtable();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				if (SPCopy.FieldShouldBeCopiedInto(spfield, target.CopyFieldMask))
				{
					hashtable[spfield.Id] = spfield;
				}
				if (spfield is SPBusinessDataField)
				{
					SPCopy.AddIdAndSecondaryFieldsToHash(spfield, fields, hashtable);
				}
			}
			foreach (object obj2 in props.Values)
			{
				SPCopyFieldInformation spcopyFieldInformation = (SPCopyFieldInformation)obj2;
				if (SPCopy.FieldShouldBeCopiedFrom(spcopyFieldInformation, target.CopyFieldMask))
				{
					arrayList2.Add(spcopyFieldInformation);
				}
			}
			foreach (object obj3 in arrayList2)
			{
				SPCopyFieldInformation spcopyFieldInformation2 = (SPCopyFieldInformation)obj3;
				SPField spfield2 = (SPField)hashtable[spcopyFieldInformation2.Id];
				if (spfield2 != null && SPCopy.FieldsCompatible(spfield2, spcopyFieldInformation2))
				{
					SPCopy.SetTargetItemField(target, spcopyFieldInformation2, spfield2);
					hashtable.Remove(spfield2.Id);
				}
				else
				{
					arrayList.Add(spcopyFieldInformation2);
				}
			}
			foreach (object obj4 in hashtable.Values)
			{
				SPField spfield3 = (SPField)obj4;
				SPCopy.FieldHolder fieldHolder = (SPCopy.FieldHolder)hashtable2[spfield3.Title];
				if (fieldHolder != null)
				{
					if (fieldHolder.List != null)
					{
						fieldHolder.List.Add(spfield3);
					}
					else
					{
						fieldHolder.List = new ArrayList();
						fieldHolder.List.Add(fieldHolder.Field);
						fieldHolder.Field = null;
					}
				}
				else
				{
					fieldHolder = new SPCopy.FieldHolder();
					fieldHolder.List = null;
					fieldHolder.Field = spfield3;
					hashtable2[spfield3.Title] = fieldHolder;
				}
			}
			arrayList2 = new ArrayList();
			foreach (object obj5 in arrayList)
			{
				SPCopyFieldInformation spcopyFieldInformation3 = (SPCopyFieldInformation)obj5;
				SPCopy.FieldHolder fieldHolder2 = (SPCopy.FieldHolder)hashtable2[spcopyFieldInformation3.DisplayName];
				if (fieldHolder2 == null)
				{
					arrayList2.Add(spcopyFieldInformation3);
				}
				else
				{
					SPField field = fieldHolder2.Field;
					if (field != null)
					{
						if (SPCopy.FieldsCompatible(field, spcopyFieldInformation3))
						{
							SPCopy.SetTargetItemField(target, spcopyFieldInformation3, field);
							hashtable2.Remove(spcopyFieldInformation3.DisplayName);
						}
						else
						{
							arrayList2.Add(spcopyFieldInformation3);
						}
					}
					else
					{
						SPField spfield4 = null;
						foreach (object obj6 in fieldHolder2.List)
						{
							SPField spfield5 = (SPField)obj6;
							if (spfield5 != null && SPCopy.FieldsCompatible(spfield5, spcopyFieldInformation3))
							{
								SPCopy.SetTargetItemField(target, spcopyFieldInformation3, spfield5);
								fieldHolder2.List.Remove(spfield5);
								spfield4 = spfield5;
							}
							else
							{
								arrayList2.Add(spcopyFieldInformation3);
							}
						}
						fieldHolder2.List.Remove(spfield4);
						if (spfield4 != null)
						{
							if (fieldHolder2.List.Count == 1)
							{
								fieldHolder2.Field = (SPField)fieldHolder2.List[0];
								fieldHolder2.List = null;
							}
							else if (fieldHolder2.List.Count == 0)
							{
								hashtable2.Remove(spcopyFieldInformation3.DisplayName);
							}
						}
					}
				}
			}
			foreach (object obj7 in hashtable2.Values)
			{
				SPCopy.FieldHolder fieldHolder3 = (SPCopy.FieldHolder)obj7;
				if (fieldHolder3.Field != null)
				{
					SPCopy.AddFieldToFieldHolderHash(fieldHolder3.Field, fieldHolder3.Field.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
				}
				else if ((fieldHolder3.List != null) & (fieldHolder3.List.Count > 0))
				{
					foreach (object obj8 in fieldHolder3.List)
					{
						SPField spfield6 = (SPField)obj8;
						SPCopy.AddFieldToFieldHolderHash(spfield6, spfield6.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
					}
				}
			}
			if (hashtable3.Count > 0)
			{
				foreach (object obj9 in arrayList2)
				{
					SPCopyFieldInformation spcopyFieldInformation4 = (SPCopyFieldInformation)obj9;
					SPCopy.FieldHolder fieldHolder4 = (SPCopy.FieldHolder)hashtable3[spcopyFieldInformation4.DisplayName.ToUpper(CultureInfo.InvariantCulture)];
					if (fieldHolder4 != null)
					{
						if (fieldHolder4.Field != null)
						{
							if (SPCopy.FieldsCompatible(fieldHolder4.Field, spcopyFieldInformation4))
							{
								SPCopy.SetTargetItemField(target, spcopyFieldInformation4, fieldHolder4.Field);
								SPCopy.RemoveFieldFromFieldHolderHash(fieldHolder4.Field, fieldHolder4.Field.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
							}
						}
						else
						{
							foreach (object obj10 in fieldHolder4.List)
							{
								SPField spfield7 = (SPField)obj10;
								if (SPCopy.FieldsCompatible(spfield7, spcopyFieldInformation4))
								{
									SPCopy.SetTargetItemField(target, spcopyFieldInformation4, spfield7);
									SPCopy.RemoveFieldFromFieldHolderHash(spfield7, spfield7.Title.ToUpper(CultureInfo.InvariantCulture), hashtable3);
								}
							}
						}
					}
				}
			}
			if (srcUrl.Length <= 255)
			{
				target.SetValue("_CopySource", srcUrl, false);
			}
			else
			{
				ULS.SendTraceTag(21594138U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCopy.CopyIntoItem - The srcUrl length is {0}. Skipping copy source field creation", new object[] { srcUrl.Length });
			}
			if (!target.CopyFieldMask.IsMasked(SPBuiltInFieldId.ContentTypeId.ToString()) && !target.CopyFieldMask.IsMasked("ContentTypeId"))
			{
				SPCopy.SetAppropriateContentTypeForItem(target);
			}
			if (SPUtility.IsCheckedOut(target))
			{
				target.Update();
			}
			else
			{
				target.UpdateOverwriteVersion();
			}
			if (!flag)
			{
				SPFile file2 = target.File;
				if (file2.CheckOutType != SPFile.SPCheckOutType.None && spcheckOutType == SPFile.SPCheckOutType.None && !target.MissingRequiredFields && !parameters.AutoCheckoutOnInvalidData)
				{
					if (saveStream)
					{
						file2.CheckIn(string.Empty, SPCheckinType.OverwriteCheckIn);
						return;
					}
					file2.CheckIn(string.Empty);
				}
			}
		}

		// Token: 0x0600C42E RID: 50222 RVA: 0x004F3420 File Offset: 0x004F1620
		private static void SetAppropriateContentTypeForItem(SPListItem target)
		{
			SPContentTypeId contentTypeId = target.ContentTypeId;
			SPContentTypeId spcontentTypeId = target.ParentList.ContentTypes.BestMatch(contentTypeId);
			target[SPBuiltInFieldId.ContentTypeId] = spcontentTypeId;
		}

		// Token: 0x0600C42F RID: 50223 RVA: 0x004F3458 File Offset: 0x004F1658
		private static void RemoveFieldFromFieldHolderHash(SPField field, object key, Hashtable ht)
		{
			SPCopy.FieldHolder fieldHolder = (SPCopy.FieldHolder)ht[key];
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

		// Token: 0x0600C430 RID: 50224 RVA: 0x004F34C4 File Offset: 0x004F16C4
		private static void AddFieldToFieldHolderHash(SPField field, object key, Hashtable ht)
		{
			SPCopy.FieldHolder fieldHolder = (SPCopy.FieldHolder)ht[key];
			if (fieldHolder == null)
			{
				ht[key] = new SPCopy.FieldHolder
				{
					Field = field,
					List = null
				};
				return;
			}
			if (fieldHolder.Field == null)
			{
				fieldHolder.List.Add(field);
				return;
			}
			fieldHolder.List = new ArrayList();
			fieldHolder.List.Add(fieldHolder.Field);
			fieldHolder.Field = null;
			fieldHolder.List.Add(field);
		}

		// Token: 0x0600C431 RID: 50225 RVA: 0x004F3548 File Offset: 0x004F1748
		private static void CopyIntoNewItem(SPListItem src, SPFolder targetFolder, SPResourcePath targetPath)
		{
			SPFile file = src.File;
			if (src == null || file == null || !file.Exists)
			{
				throw new SPException(SPResource.GetString("CopySourceInvalid", new object[0]), -2130575220);
			}
			if (targetFolder == null || !targetFolder.Exists || targetFolder.ContainingDocumentLibrary == Guid.Empty)
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
			}
			if (targetFolder.Item == null && (targetFolder.ParentList == null || targetFolder.ParentList.RootFolder.UniqueId != targetFolder.UniqueId))
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(targetFolder.ParentWeb))
			{
				throw new SPException(SPResource.GetString("CopyDestinationMWS", new object[0]), -2130575198);
			}
			if ((src.Audit.EffectiveAuditMask & SPAuditMaskType.Copy) != SPAuditMaskType.None)
			{
				src.Audit.WriteAuditEvent(SPAuditEventType.Copy, null, targetPath.DecodedUrl);
			}
			string text = src.ParentList.ParentWeb.Url + "/" + file.Url;
			using (Stream stream = file.OpenBinaryStream())
			{
				SPCopy.CopyingInSameSite = src.Web != null && targetFolder.ParentWeb != null && src.Web.Site.ID == targetFolder.ParentWeb.Site.ID;
				Hashtable propertyHashFromItemFields = SPCopy.GetPropertyHashFromItemFields(src);
				SPCopy.CopyIntoNewItem(propertyHashFromItemFields, stream, targetFolder, targetPath, SPResourcePath.FromDecodedUrl(text));
			}
			SPCopy.CopyingInSameSite = false;
			SPFile.WriteFileActivityLog(file, SharePointAuditOperation.FileCopied, targetPath.DecodedUrl, null, null, default(Guid), default(Guid), false, null, null, 0L);
		}

		// Token: 0x0600C432 RID: 50226 RVA: 0x004F371C File Offset: 0x004F191C
		private static void CopyIntoNewItem(Hashtable props, Stream stream, SPFolder targetFolder, SPResourcePath targetPath, SPResourcePath srcPath)
		{
			string text;
			string text2;
			SPCopy.SplitCopyDestUrl(targetPath.DecodedUrl, out text, out text2);
			if (text2 == null || text2.Length == 0)
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
			}
			if (SPMeeting.IsMeetingWorkspaceWeb(targetFolder.ParentWeb))
			{
				throw new SPException(SPResource.GetString("CopyDestinationMWS", new object[0]), -2130575198);
			}
			SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters();
			spfileCollectionAddParameters.Overwrite = false;
			spfileCollectionAddParameters.CheckRequiredFields = true;
			spfileCollectionAddParameters.AutoCheckoutOnInvalidData = true;
			if (targetFolder.Files.Add(targetPath, stream, spfileCollectionAddParameters) == null)
			{
				throw new SPException(SPResource.GetString("CopyDestinationInvalid", new object[0]), -2130575221);
			}
			SPListItem itemForUrl = SPCopy.GetItemForUrl(targetPath);
			try
			{
				SPCopy.CopyIntoItem(srcPath.DecodedUrl, itemForUrl, props, stream, false, spfileCollectionAddParameters);
			}
			finally
			{
				SPCopy.CleanupSiteAndWeb(itemForUrl);
			}
		}

		// Token: 0x0600C433 RID: 50227 RVA: 0x004F3804 File Offset: 0x004F1A04
		private static Hashtable GetPropertyHashFromItemFields(SPListItem item)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in item.Fields)
			{
				SPField spfield = (SPField)obj;
				hashtable[spfield.Id] = SPCopy.FieldInfoFromField(spfield, item);
			}
			return hashtable;
		}

		// Token: 0x0600C434 RID: 50228 RVA: 0x004F3878 File Offset: 0x004F1A78
		internal static object ConvertUserFieldForCopy(SPCopyFieldInformation fi, SPWeb web)
		{
			if (fi == null || fi.Value == null || string.IsNullOrEmpty(fi.Value.ToString()) || web == null)
			{
				return string.Empty;
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(fi.Value.ToString());
			SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection();
			for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
			{
				SPFieldLookupValue spfieldLookupValue = spfieldLookupValueCollection[i];
				SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(spfieldLookupValue.LookupId);
				if (byIDNoThrow != null)
				{
					spfieldLookupValueCollection2.Add(new SPFieldLookupValue(-1, byIDNoThrow.LoginName));
				}
			}
			if (spfieldLookupValueCollection2.Count == 0)
			{
				return string.Empty;
			}
			return spfieldLookupValueCollection2;
		}

		// Token: 0x0600C435 RID: 50229 RVA: 0x004F3918 File Offset: 0x004F1B18
		private static SPCopyFieldInformation FieldInfoFromField(SPField field, SPListItem item)
		{
			SPCopyFieldInformation spcopyFieldInformation = new SPCopyFieldInformation();
			spcopyFieldInformation.DisplayName = field.Title;
			spcopyFieldInformation.InternalName = field.InternalName;
			spcopyFieldInformation.Id = field.Id;
			spcopyFieldInformation.Type = field.Type;
			spcopyFieldInformation.ReadOnlyField = field.ReadOnlyField;
			if (item != null)
			{
				spcopyFieldInformation.Value = item[field.Id];
			}
			if (spcopyFieldInformation.Type == SPFieldType.User && item != null && !SPCopy.CopyingInSameSite)
			{
				spcopyFieldInformation.Value = SPCopy.ConvertUserFieldForCopy(spcopyFieldInformation, item.Web);
			}
			return spcopyFieldInformation;
		}

		// Token: 0x0600C436 RID: 50230 RVA: 0x004F39A4 File Offset: 0x004F1BA4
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
			return info.Type == SPFieldType.Text && field.Type == SPFieldType.Note;
		}

		// Token: 0x0600C437 RID: 50231 RVA: 0x004F39F4 File Offset: 0x004F1BF4
		private static bool FieldShouldBeCopiedCore(SPCopyFieldInformation info, SPCopyFieldMask mask)
		{
			return !mask.IsMasked(info.Id.ToString()) && !mask.IsMasked(info.DisplayName) && !(info.Id == SPBuiltInFieldId._HasCopyDestinations) && !(info.Id == SPBuiltInFieldId._CopySource);
		}

		// Token: 0x0600C438 RID: 50232 RVA: 0x004F3A54 File Offset: 0x004F1C54
		private static bool FieldShouldBeCopiedInto(SPField field, SPCopyFieldMask mask)
		{
			SPCopyFieldInformation spcopyFieldInformation = SPCopy.FieldInfoFromField(field, null);
			return spcopyFieldInformation.Id == SPBuiltInFieldId.ContentTypeId || (!spcopyFieldInformation.ReadOnlyField && spcopyFieldInformation.Type != SPFieldType.Lookup && spcopyFieldInformation.Type != SPFieldType.File && spcopyFieldInformation.Type != SPFieldType.Computed && SPCopy.FieldShouldBeCopiedCore(spcopyFieldInformation, mask));
		}

		// Token: 0x0600C439 RID: 50233 RVA: 0x004F3AAD File Offset: 0x004F1CAD
		private static bool FieldShouldBeCopiedFrom(SPCopyFieldInformation info, SPCopyFieldMask mask)
		{
			return info.Type != SPFieldType.File && SPCopy.FieldShouldBeCopiedCore(info, mask);
		}

		// Token: 0x0600C43A RID: 50234 RVA: 0x004F3AC4 File Offset: 0x004F1CC4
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
			foreach (string text in array)
			{
				SPField fieldByInternalName2 = fieldCollection.GetFieldByInternalName(text);
				if (fieldByInternalName2 != null)
				{
					idToFieldHash[fieldByInternalName2.Id] = fieldByInternalName2;
				}
			}
		}

		// Token: 0x0600C43B RID: 50235 RVA: 0x004F3B58 File Offset: 0x004F1D58
		private static void SetTargetItemField(SPListItem item, SPCopyFieldInformation info, SPField field)
		{
			object obj = info.Value;
			if (info.Id == SPBuiltInFieldId.ContentTypeId && obj is string)
			{
				obj = new SPContentTypeId((string)obj);
			}
			SPFieldType spfieldType = field.Type;
			bool flag = true;
			if (spfieldType == SPFieldType.Invalid)
			{
				try
				{
					SPFieldTypeDefinition fieldTypeDefinition = field.FieldTypeDefinition;
					spfieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldTypeDefinition.BaseRenderingTypeName);
					if ((spfieldType == SPFieldType.Lookup && !field.IsTaxField) || spfieldType == SPFieldType.File || spfieldType == SPFieldType.Computed)
					{
						flag = false;
					}
					else
					{
						obj = SPCopy.ConvertValueToCorrectType(spfieldType, info);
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
				item.SetValue(null, obj, field, false);
			}
		}

		// Token: 0x0600C43C RID: 50236 RVA: 0x004F3C30 File Offset: 0x004F1E30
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
			}
			return info.Value;
		}

		// Token: 0x0600C43D RID: 50237 RVA: 0x004F3D88 File Offset: 0x004F1F88
		private static SPListItem GetItemForUrl(SPResourcePath path)
		{
			SPListItem splistItem = null;
			SPSite spsite = null;
			SPWeb spweb = null;
			SPCopy.EnsureValidUrl(path.DecodedUrl, false);
			try
			{
				spsite = new SPSite(path.DecodedUrl);
				if (spsite == null)
				{
					return null;
				}
				spweb = spsite.OpenWeb();
				if (spweb == null)
				{
					SPCopy.CleanupSiteAndWeb(spsite, spweb);
					return null;
				}
				SPCopy.SetAllowUnsafeUpdatesFromContext(spweb);
				SPFile file = spweb.GetFile(path);
				if (file == null || !file.Exists)
				{
					SPCopy.CleanupSiteAndWeb(spsite, spweb);
					return null;
				}
				splistItem = file.Item;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18658778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCopy.GetItemForUrl - Couldn't get url for item. {0}", new object[] { ex });
			}
			if (splistItem == null)
			{
				SPCopy.CleanupSiteAndWeb(spsite, spweb);
			}
			return splistItem;
		}

		// Token: 0x0600C43E RID: 50238 RVA: 0x004F3E48 File Offset: 0x004F2048
		private static void SetAllowUnsafeUpdatesFromContext(SPWeb web)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			if (contextWeb == null)
			{
				return;
			}
			if (contextWeb.AllowUnsafeUpdates)
			{
				web.AllowUnsafeUpdates = true;
			}
		}

		// Token: 0x0600C43F RID: 50239 RVA: 0x004F3E7C File Offset: 0x004F207C
		private static SPFolder GetFolderForUrl(string url)
		{
			SPFolder spfolder = null;
			SPSite spsite = null;
			SPWeb spweb = null;
			SPCopy.EnsureValidUrl(url, false);
			try
			{
				spsite = new SPSite(url);
				if (spsite == null)
				{
					return null;
				}
				spweb = spsite.OpenWeb();
				if (spweb == null)
				{
					SPCopy.CleanupSiteAndWeb(spsite, spweb);
					return null;
				}
				SPCopy.SetAllowUnsafeUpdatesFromContext(spweb);
				spfolder = spweb.GetFolder(url);
				if (!spfolder.Exists)
				{
					spfolder = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18658779U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCopy.GetFolderForUrl - Couldn't get url for folder {0}", new object[] { ex });
			}
			if (spfolder == null)
			{
				SPCopy.CleanupSiteAndWeb(spsite, spweb);
			}
			return spfolder;
		}

		// Token: 0x0600C440 RID: 50240 RVA: 0x004F3F1C File Offset: 0x004F211C
		internal static bool EnsureValidUrl(string url, bool bNoThrow = false)
		{
			Uri uri;
			try
			{
				uri = new Uri(url);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(22131078U, ULSCat.msoulscat_WSS_General, ex, "An exception was generated while Trying to validate Url {0}.", new object[] { (url == null) ? string.Empty : url });
				if (bNoThrow)
				{
					return false;
				}
				throw;
			}
			string text = SPHttpUtility.UrlPathDecode(uri.AbsolutePath, false);
			if ((!(uri.Scheme != "http") || !(uri.Scheme != "https")) && -1 == SPUtilityInternal.IndexOfIllegalCharInUrlPath(text))
			{
				return true;
			}
			if (bNoThrow)
			{
				return false;
			}
			throw new SPException(SPResource.GetString("InvalidUrl", new object[] { url }), -2130575328);
		}

		// Token: 0x0600C441 RID: 50241 RVA: 0x004F3FE0 File Offset: 0x004F21E0
		private static void CleanupSiteAndWeb(SPListItem item)
		{
			if (item != null)
			{
				SPCopy.CleanupSiteAndWeb(item.ParentList.ParentWeb.Site, item.ParentList.ParentWeb);
			}
		}

		// Token: 0x0600C442 RID: 50242 RVA: 0x004F4005 File Offset: 0x004F2205
		private static void CleanupSiteAndWeb(SPFolder folder)
		{
			if (folder != null)
			{
				SPCopy.CleanupSiteAndWeb(folder.ParentWeb.Site, folder.ParentWeb);
			}
		}

		// Token: 0x0600C443 RID: 50243 RVA: 0x004F4020 File Offset: 0x004F2220
		internal static void CleanupSiteAndWeb(SPSite site, SPWeb web)
		{
			if (site != null)
			{
				site.Close();
			}
			if (web != null)
			{
				web.Close();
			}
		}

		// Token: 0x0600C444 RID: 50244 RVA: 0x004F4034 File Offset: 0x004F2234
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
				throw new SPException(SPResource.GetString("InvalidUrl", new object[] { url }));
			}
		}

		// Token: 0x04007309 RID: 29449
		[ThreadStatic]
		private static bool CopyingInSameSite = false;

		// Token: 0x0400730A RID: 29450
		private static Guid useSPCopyDecodedUrlKillSwitch = new Guid("1F5525D6-DEE7-4330-B84C-3F4B398DBFAB");

		// Token: 0x02001329 RID: 4905
		private class FieldHolder
		{
			// Token: 0x0400730B RID: 29451
			public SPField Field;

			// Token: 0x0400730C RID: 29452
			public ArrayList List;
		}
	}
}
