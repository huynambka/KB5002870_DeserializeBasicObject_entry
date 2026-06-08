using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003866 RID: 14438
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal abstract class IndividuallySecurableMetadataObjectAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x06021501 RID: 136449 RVA: 0x00B9007C File Offset: 0x00B8E27C
		protected internal override IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
		{
			IAccessControlList accessControlList = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, settingId, fallback, dbSessionWrapper));
			ULS.SendTraceTag(962999657U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "AccessControlledMetadataObject with Id " + metadataObjectStruct.Id + " GetAcl() is returning ACL:");
			foreach (IAccessControlEntry accessControlEntry in accessControlList)
			{
				ULS.SendTraceTag(962999658U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, accessControlEntry.IdentityName + " has " + accessControlEntry.Rights);
			}
			return accessControlList;
		}

		// Token: 0x06021502 RID: 136450 RVA: 0x00B90128 File Offset: 0x00B8E328
		public void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IAccessControlList accessControlList = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, null, true, dbSessionWrapper));
			if (accessControlList.AccessCheck(BdcRights.SetPermissions))
			{
				ULS.SendTraceTag(962999659U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
				this.CopyAclAcrossChildrenInternal(metadataObjectStruct, dbSessionWrapper);
				return;
			}
			ULS.SendTraceTag(1731226422U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}

		// Token: 0x06021503 RID: 136451 RVA: 0x00B901E8 File Offset: 0x00B8E3E8
		public void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IAccessControlList accessControlList = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, null, false, dbSessionWrapper));
			if (accessControlList.AccessCheck(BdcRights.SetPermissions))
			{
				ULS.SendTraceTag(1714972271U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
				this.CopyAclAcrossChildrenForSettingInternal(metadataObjectStruct, settingId, dbSessionWrapper);
				return;
			}
			ULS.SendTraceTag(1731226423U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}

		// Token: 0x06021504 RID: 136452 RVA: 0x00B902A8 File Offset: 0x00B8E4A8
		private void CopyAclAcrossChildrenInternal(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SourceMetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DestinationMetadataObjectId", DbType.Int32, 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			foreach (MetadataObjectStruct metadataObjectStruct2 in this.GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(metadataObjectStruct, dbSessionWrapper))
			{
				((IDbDataParameter)dbCommand.Parameters["@DestinationMetadataObjectId"]).Value = metadataObjectStruct2.Id;
				dbSessionWrapper.ExecuteNonQuery(dbCommand);
				int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
				if (num == -2)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_SourceOrDestinationDoesNotExist"), new object[] { metadataObjectStruct.Id, metadataObjectStruct2.Id }), null, "Id=" + metadataObjectStruct.Id);
				}
				IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct2.Accessor as IndividuallySecurableMetadataObjectAccessor;
				individuallySecurableMetadataObjectAccessor.CopyAclAcrossChildrenInternal(metadataObjectStruct2, dbSessionWrapper);
			}
		}

		// Token: 0x06021505 RID: 136453 RVA: 0x00B90440 File Offset: 0x00B8E640
		private void CopyAclAcrossChildrenForSettingInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectIdAndSetting", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SourceMetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DestinationMetadataObjectId", DbType.Int32, 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId == null) ? DBNull.Value : settingId, dbCommand);
			foreach (MetadataObjectStruct metadataObjectStruct2 in this.GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(metadataObjectStruct, dbSessionWrapper))
			{
				((IDbDataParameter)dbCommand.Parameters["@DestinationMetadataObjectId"]).Value = metadataObjectStruct2.Id;
				dbSessionWrapper.ExecuteNonQuery(dbCommand);
				int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
				if (num == -2)
				{
					throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_SourceOrDestinationDoesNotExist"), new object[] { metadataObjectStruct.Id, metadataObjectStruct2.Id }), null, "Id=" + metadataObjectStruct.Id);
				}
				IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct2.Accessor as IndividuallySecurableMetadataObjectAccessor;
				individuallySecurableMetadataObjectAccessor.CopyAclAcrossChildrenForSettingInternal(metadataObjectStruct2, settingId, dbSessionWrapper);
			}
		}

		// Token: 0x06021506 RID: 136454 RVA: 0x00B905F8 File Offset: 0x00B8E7F8
		public void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IAccessControlList accessControlList = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, null, true, dbSessionWrapper));
			if (accessControlList.AccessCheck(BdcRights.SetPermissions))
			{
				ULS.SendTraceTag(962999660U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
				this.CopyAclToSettingInternal(metadataObjectStruct, settingId, dbSessionWrapper);
				return;
			}
			ULS.SendTraceTag(1731226424U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}

		// Token: 0x06021507 RID: 136455 RVA: 0x00B906B8 File Offset: 0x00B8E8B8
		private void CopyAclToSettingInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForSettings", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[] { metadataObjectStruct.Id }), null, "Id=" + metadataObjectStruct.Id);
			}
		}

		// Token: 0x06021508 RID: 136456 RVA: 0x00B907E4 File Offset: 0x00B8E9E4
		public virtual void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (metadataObjectStruct.Id == 0U)
			{
				throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
			}
			foreach (AccessControlEntryStruct accessControlEntryStruct in aces)
			{
				if (!SPClaimProviderManager.IsEncodedClaim(accessControlEntryStruct.PrincipalName) && !BdcAccessControlList.IsSystemAce(accessControlEntryStruct))
				{
					throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_AceIsNotEncodedClaim"), "aces");
				}
			}
			IAccessControlList accessControlList = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, null, true, dbSessionWrapper));
			if (accessControlList.AccessCheck(BdcRights.SetPermissions))
			{
				ULS.SendTraceTag(962999661U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " SetAcl() is writing ACL:");
				using (IEnumerator<IAccessControlEntry> enumerator = accessControlList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IAccessControlEntry accessControlEntry = enumerator.Current;
						ULS.SendTraceTag(962999662U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, accessControlEntry.IdentityName + " has " + accessControlEntry.Rights);
					}
					goto IL_014B;
				}
				goto IL_0107;
				IL_014B:
				this.SetAccessControlEntriesInternal(metadataObjectStruct, aces, settingId, dbSessionWrapper);
				base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AccessControlledMetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
				return;
			}
			IL_0107:
			ULS.SendTraceTag(1731226425U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList, metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
			throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
		}

		// Token: 0x06021509 RID: 136457 RVA: 0x00B90970 File Offset: 0x00B8EB70
		protected internal void SetAccessControlEntriesInternal(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			if (settingId == null)
			{
				bool flag = false;
				foreach (AccessControlEntryStruct accessControlEntryStruct in aces)
				{
					if (accessControlEntryStruct.PrincipalName.Equals(BdcAccessControlList.EncodedAnonymousUsers) && accessControlEntryStruct.Rights != (accessControlEntryStruct.Rights & IndividuallySecurableMetadataObjectAccessor.ExecuteRight))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_CannotSaveNonExecuteRightsForAnonymous"), new object[]
						{
							metadataObjectStruct.Accessor.MetadataObjectType.Name,
							metadataObjectStruct.Name
						}));
					}
					if ((accessControlEntryStruct.Rights & 4UL) == 4UL)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_CannotSaveWithoutSetPermissionsAce"), new object[]
					{
						metadataObjectStruct.Accessor.MetadataObjectType.Name,
						metadataObjectStruct.Name
					}));
				}
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_ClearAccessControlEntriesForMetadataObject", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(this.MetadataObjectType, "Id=" + metadataObjectStruct.Id);
			}
			if (num != 0)
			{
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
			}
			dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetAccessControlEntryForMetadataObject", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IdentityName", DbType.String, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DisplayName", DbType.String, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@RawSid", DbType.Binary, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Rights", DbType.Int64, 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? settingId : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			foreach (AccessControlEntryStruct accessControlEntryStruct2 in aces)
			{
				((IDbDataParameter)dbCommand.Parameters["@IdentityName"]).Value = accessControlEntryStruct2.PrincipalName;
				((IDbDataParameter)dbCommand.Parameters["@DisplayName"]).Value = ((accessControlEntryStruct2.PrincipalDisplayName != null) ? accessControlEntryStruct2.PrincipalDisplayName : accessControlEntryStruct2.PrincipalName);
				if (accessControlEntryStruct2.PrincipalBinaryForm != null)
				{
					((IDbDataParameter)dbCommand.Parameters["@RawSid"]).Value = accessControlEntryStruct2.PrincipalBinaryForm;
				}
				else
				{
					((IDbDataParameter)dbCommand.Parameters["@RawSid"]).Value = DBNull.Value;
				}
				((IDbDataParameter)dbCommand.Parameters["@Rights"]).Value = (long)accessControlEntryStruct2.Rights;
				dbSessionWrapper.ExecuteNonQuery(dbCommand);
				num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
				if (num == -2)
				{
					throw new MetadataObjectNotFoundException(this.MetadataObjectType, "Id=" + metadataObjectStruct.Id);
				}
				if (num != 0)
				{
					throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
				}
			}
		}

		// Token: 0x0602150A RID: 136458 RVA: 0x00B90DD4 File Offset: 0x00B8EFD4
		protected override void ReadResources(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			base.ReadResources(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				this.ReadXmlSecurity(metadataObjectStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
				return;
			}
			this.MergeXmlSecurity(metadataObjectStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper);
		}

		// Token: 0x0602150B RID: 136459 RVA: 0x00B90E24 File Offset: 0x00B8F024
		protected virtual void ReadXmlSecurity(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, bool merge, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (sliced)
			{
				IList<Pair<IAccessControlList, string>> list = AccessControlListParser.ReadSlicedXml(xmlReader, !merge, parseContext);
				using (IEnumerator<Pair<IAccessControlList, string>> enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Pair<IAccessControlList, string> pair = enumerator.Current;
						IAccessControlList first = pair.First;
						string second = pair.Second;
						if (first != null)
						{
							((BdcAccessControlList)first).SaveAs(metadataObjectStruct, second, dbSessionWrapper);
						}
					}
					return;
				}
			}
			IAccessControlList accessControlList = AccessControlListParser.ReadXml(xmlReader, parseContext, !merge);
			if (accessControlList != null)
			{
				((BdcAccessControlList)accessControlList).SaveAs(metadataObjectStruct, settingId, dbSessionWrapper);
			}
		}

		// Token: 0x0602150C RID: 136460 RVA: 0x00B90EC0 File Offset: 0x00B8F0C0
		protected virtual void MergeXmlSecurity(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, bool merge, string settingId, DbSessionWrapper dbSessionWrapper)
		{
			IAccessControlList accessControlList = AccessControlListParser.ReadXml(xmlReader, parseContext, !merge);
			if (accessControlList != null)
			{
				IAccessControlList accessControlList2 = new BdcAccessControlList(this.GetAccessControlEntries(metadataObjectStruct, null, true, dbSessionWrapper));
				if (!accessControlList2.AccessCheck(BdcRights.SetPermissions))
				{
					ULS.SendTraceTag(1731226465U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlList2, metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
					throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
				}
				((BdcAccessControlList)accessControlList).SaveAs(metadataObjectStruct, settingId, dbSessionWrapper);
			}
		}

		// Token: 0x0602150D RID: 136461 RVA: 0x00B90F4C File Offset: 0x00B8F14C
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions)
			{
				this.WriteXmlSecurity(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
			}
		}

		// Token: 0x0602150E RID: 136462 RVA: 0x00B90FCC File Offset: 0x00B8F1CC
		public virtual void WriteXmlSecurity(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, string settingId, bool merge, DbSessionWrapper dbSessionWrapper, bool sliced, PackageContents packageContents)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			bool flag = false;
			if (sliced)
			{
				foreach (string text in MetadataObjectAccessor.GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
				{
					foreach (AccessControlEntryStruct accessControlEntryStruct in this.GetAccessControlEntries(metadataObjectStruct, text, false, dbSessionWrapper))
					{
						if (!BdcAccessControlList.IsSystemAce(accessControlEntryStruct))
						{
							if (!flag)
							{
								xmlWriter.WriteStartElement("AccessControlList", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
								flag = true;
							}
							xmlWriter.WriteStartElement("AccessControlEntry");
							xmlWriter.WriteAttributeString("Principal", BdcAccessControlList.TranslateAceToFriendlyString(accessControlEntryStruct));
							if (text != null)
							{
								xmlWriter.WriteAttributeString("Slice", text);
							}
							this.WriteCommonElements(accessControlEntryStruct, xmlWriter);
							xmlWriter.WriteEndElement();
						}
					}
				}
				if (flag)
				{
					xmlWriter.WriteEndElement();
					return;
				}
			}
			else
			{
				foreach (AccessControlEntryStruct accessControlEntryStruct2 in this.GetAccessControlEntries(metadataObjectStruct, settingId, merge, dbSessionWrapper))
				{
					if (!BdcAccessControlList.IsSystemAce(accessControlEntryStruct2))
					{
						if (!flag)
						{
							xmlWriter.WriteStartElement("AccessControlList", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
							flag = true;
						}
						xmlWriter.WriteStartElement("AccessControlEntry");
						xmlWriter.WriteAttributeString("Principal", BdcAccessControlList.TranslateAceToFriendlyString(accessControlEntryStruct2));
						this.WriteCommonElements(accessControlEntryStruct2, xmlWriter);
						xmlWriter.WriteEndElement();
					}
				}
				if (flag)
				{
					xmlWriter.WriteEndElement();
				}
			}
		}

		// Token: 0x0602150F RID: 136463 RVA: 0x00B91150 File Offset: 0x00B8F350
		private void WriteCommonElements(AccessControlEntryStruct ace, XmlWriter xmlWriter)
		{
			bool flag = false;
			if ((2UL & ace.Rights) == 2UL)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.Edit.ToString());
				xmlWriter.WriteEndElement();
				flag = true;
			}
			if ((1UL & ace.Rights) == 1UL)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.Execute.ToString());
				xmlWriter.WriteEndElement();
				flag = true;
			}
			if ((4UL & ace.Rights) == 4UL)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.SetPermissions.ToString());
				xmlWriter.WriteEndElement();
				flag = true;
			}
			if ((16UL & ace.Rights) == 16UL)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", "SelectableInClients");
				xmlWriter.WriteEndElement();
				flag = true;
			}
			if (!flag)
			{
				xmlWriter.WriteStartElement("Right");
				xmlWriter.WriteAttributeString("BdcRight", BdcRights.None.ToString());
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x06021510 RID: 136464 RVA: 0x00B91261 File Offset: 0x00B8F461
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021511 RID: 136465
		protected abstract MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper);

		// Token: 0x0401AFBC RID: 110524
		private static readonly ulong ExecuteRight = Convert.ToUInt64(BdcRights.Execute, CultureInfo.InvariantCulture);
	}
}
