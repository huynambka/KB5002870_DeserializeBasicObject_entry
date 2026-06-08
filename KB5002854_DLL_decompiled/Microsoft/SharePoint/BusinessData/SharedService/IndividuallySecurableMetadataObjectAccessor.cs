using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Reflection;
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

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class IndividuallySecurableMetadataObjectAccessor : AccessControlledMetadataObjectAccessor
{
	private static readonly ulong ExecuteRight = Convert.ToUInt64((object)(BdcRights)1, CultureInfo.InvariantCulture);

	protected internal override IAccessControlList GetAccessControlList(MetadataObjectStruct metadataObjectStruct, string settingId, bool fallback, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		IAccessControlList val = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, settingId, fallback, dbSessionWrapper));
		ULS.SendTraceTag(962999657u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "AccessControlledMetadataObject with Id " + metadataObjectStruct.Id + " GetAcl() is returning ACL:");
		foreach (IAccessControlEntry item in (IEnumerable<IAccessControlEntry>)val)
		{
			ULS.SendTraceTag(962999658u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, item.IdentityName + " has " + item.Rights);
		}
		return val;
	}

	public void CopyAclAcrossChildren(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IAccessControlList val = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, null, fallback: true, dbSessionWrapper));
		if (val.AccessCheck((BdcRights)4))
		{
			ULS.SendTraceTag(962999659u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
			CopyAclAcrossChildrenInternal(metadataObjectStruct, dbSessionWrapper);
			return;
		}
		ULS.SendTraceTag(1731226422u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val, (MemberInfo)metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
		throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
	}

	public void CopyAclAcrossChildrenForSetting(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IAccessControlList val = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, null, fallback: false, dbSessionWrapper));
		if (val.AccessCheck((BdcRights)4))
		{
			ULS.SendTraceTag(1714972271u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
			CopyAclAcrossChildrenForSettingInternal(metadataObjectStruct, settingId, dbSessionWrapper);
			return;
		}
		ULS.SendTraceTag(1731226423u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val, (MemberInfo)metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
		throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
	}

	private void CopyAclAcrossChildrenInternal(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SourceMetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@DestinationMetadataObjectId", DbType.Int32, 0, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		MetadataObjectStruct[] individuallySecurableMetadataObjectChildrenForMetadataObject = GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(metadataObjectStruct, dbSessionWrapper);
		foreach (MetadataObjectStruct metadataObjectStruct2 in individuallySecurableMetadataObjectChildrenForMetadataObject)
		{
			((IDbDataParameter)dbCommand.Parameters["@DestinationMetadataObjectId"]).Value = metadataObjectStruct2.Id;
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_SourceOrDestinationDoesNotExist"), new object[2] { metadataObjectStruct.Id, metadataObjectStruct2.Id }), null, "Id=" + metadataObjectStruct.Id);
			}
			IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct2.Accessor as IndividuallySecurableMetadataObjectAccessor;
			individuallySecurableMetadataObjectAccessor.CopyAclAcrossChildrenInternal(metadataObjectStruct2, dbSessionWrapper);
		}
	}

	private void CopyAclAcrossChildrenForSettingInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectIdAndSetting", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@SourceMetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@DestinationMetadataObjectId", DbType.Int32, 0, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)settingId), dbCommand);
		MetadataObjectStruct[] individuallySecurableMetadataObjectChildrenForMetadataObject = GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(metadataObjectStruct, dbSessionWrapper);
		foreach (MetadataObjectStruct metadataObjectStruct2 in individuallySecurableMetadataObjectChildrenForMetadataObject)
		{
			((IDbDataParameter)dbCommand.Parameters["@DestinationMetadataObjectId"]).Value = metadataObjectStruct2.Id;
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_SourceOrDestinationDoesNotExist"), new object[2] { metadataObjectStruct.Id, metadataObjectStruct2.Id }), null, "Id=" + metadataObjectStruct.Id);
			}
			IndividuallySecurableMetadataObjectAccessor individuallySecurableMetadataObjectAccessor = metadataObjectStruct2.Accessor as IndividuallySecurableMetadataObjectAccessor;
			individuallySecurableMetadataObjectAccessor.CopyAclAcrossChildrenForSettingInternal(metadataObjectStruct2, settingId, dbSessionWrapper);
		}
	}

	public void CopyAclToSetting(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IAccessControlList val = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, null, fallback: true, dbSessionWrapper));
		if (val.AccessCheck((BdcRights)4))
		{
			ULS.SendTraceTag(962999660u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " copying ACL across all children");
			CopyAclToSettingInternal(metadataObjectStruct, settingId, dbSessionWrapper);
			return;
		}
		ULS.SendTraceTag(1731226424u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val, (MemberInfo)metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
		throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
	}

	private void CopyAclToSettingInternal(MetadataObjectStruct metadataObjectStruct, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectStruct.Id");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CopyAccessControlEntriesForSettings", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		if (num == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_BdcAccessControlList_cs0"), new object[1] { metadataObjectStruct.Id }), null, "Id=" + metadataObjectStruct.Id);
		}
	}

	public virtual void SetAccessControlEntries(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		if (metadataObjectStruct.Id == 0)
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
		IAccessControlList val = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, null, fallback: true, dbSessionWrapper));
		if (val.AccessCheck((BdcRights)4))
		{
			ULS.SendTraceTag(962999661u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "IndividuallySecurableMetadataObject with Id " + metadataObjectStruct.Id + " SetAcl() is writing ACL:");
			foreach (IAccessControlEntry item in (IEnumerable<IAccessControlEntry>)val)
			{
				ULS.SendTraceTag(962999662u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, item.IdentityName + " has " + item.Rights);
			}
			SetAccessControlEntriesInternal(metadataObjectStruct, aces, settingId, dbSessionWrapper);
			InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AccessControlledMetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return;
		}
		ULS.SendTraceTag(1731226425u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val, (MemberInfo)metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
		throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
	}

	protected internal void SetAccessControlEntriesInternal(MetadataObjectStruct metadataObjectStruct, AccessControlEntryStruct[] aces, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		if (settingId == null)
		{
			bool flag = false;
			foreach (AccessControlEntryStruct accessControlEntryStruct in aces)
			{
				if (accessControlEntryStruct.PrincipalName.Equals(BdcAccessControlList.EncodedAnonymousUsers) && accessControlEntryStruct.Rights != (accessControlEntryStruct.Rights & ExecuteRight))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_CannotSaveNonExecuteRightsForAnonymous"), new object[2]
					{
						metadataObjectStruct.Accessor.MetadataObjectType.Name,
						metadataObjectStruct.Name
					}));
				}
				if ((accessControlEntryStruct.Rights & 4) == 4)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcAccessControlList_CannotSaveWithoutSetPermissionsAce"), new object[2]
				{
					metadataObjectStruct.Accessor.MetadataObjectType.Name,
					metadataObjectStruct.Name
				}));
			}
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_ClearAccessControlEntriesForMetadataObject", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, metadataObjectStruct.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(MetadataObjectType, "Id=" + metadataObjectStruct.Id);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		case 0:
			dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_SetAccessControlEntryForMetadataObject", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, metadataObjectStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IdentityName", DbType.String, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@DisplayName", DbType.String, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@RawSid", DbType.Binary, DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Rights", DbType.Int64, 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@SettingId", DbType.String, (settingId != null) ? ((IConvertible)settingId) : ((IConvertible)DBNull.Value), dbCommand);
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
				switch (num)
				{
				case -2:
					throw new MetadataObjectNotFoundException(MetadataObjectType, "Id=" + metadataObjectStruct.Id);
				case 0:
					continue;
				}
				throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
			}
			break;
		}
	}

	protected override void ReadResources(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		base.ReadResources(metadataObjectStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			ReadXmlSecurity(metadataObjectStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper, sliced);
		}
		else
		{
			MergeXmlSecurity(metadataObjectStruct, xmlReader, parseContext, (packageContents & PackageContents.Permissions) == PackageContents.Permissions, settingId, dbSessionWrapper);
		}
	}

	protected virtual void ReadXmlSecurity(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, bool merge, string settingId, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (sliced)
		{
			IList<Pair<IAccessControlList, string>> list = AccessControlListParser.ReadSlicedXml(xmlReader, !merge, parseContext);
			{
				foreach (Pair<IAccessControlList, string> item in list)
				{
					IAccessControlList first = item.First;
					string second = item.Second;
					if (first != null)
					{
						((BdcAccessControlList)(object)first).SaveAs(metadataObjectStruct, second, dbSessionWrapper);
					}
				}
				return;
			}
		}
		IAccessControlList val = AccessControlListParser.ReadXml(xmlReader, parseContext, !merge);
		if (val != null)
		{
			((BdcAccessControlList)(object)val).SaveAs(metadataObjectStruct, settingId, dbSessionWrapper);
		}
	}

	protected virtual void MergeXmlSecurity(MetadataObjectStruct metadataObjectStruct, XmlReader xmlReader, ParseContext parseContext, bool merge, string settingId, DbSessionWrapper dbSessionWrapper)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		IAccessControlList val = AccessControlListParser.ReadXml(xmlReader, parseContext, !merge);
		if (val != null)
		{
			IAccessControlList val2 = (IAccessControlList)(object)new BdcAccessControlList(GetAccessControlEntries(metadataObjectStruct, null, fallback: true, dbSessionWrapper));
			if (!val2.AccessCheck((BdcRights)4))
			{
				ULS.SendTraceTag(1731226465u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(val2, (MemberInfo)metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name));
				throw new AccessDeniedException(metadataObjectStruct.Accessor.MetadataObjectType, metadataObjectStruct.Name, ExceptionHelper.Instance);
			}
			((BdcAccessControlList)(object)val).SaveAs(metadataObjectStruct, settingId, dbSessionWrapper);
		}
	}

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
			WriteXmlSecurity(metadataObjectStruct, xmlWriter, settingId, (packageContents & PackageContents.Model) == PackageContents.Model, dbSessionWrapper, sliced, packageContents);
		}
	}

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
			foreach (string allSlice in MetadataObjectAccessor.GetAllSlices(metadataObjectStruct.Id, dbSessionWrapper))
			{
				AccessControlEntryStruct[] accessControlEntries = GetAccessControlEntries(metadataObjectStruct, allSlice, fallback: false, dbSessionWrapper);
				foreach (AccessControlEntryStruct ace in accessControlEntries)
				{
					if (!BdcAccessControlList.IsSystemAce(ace))
					{
						if (!flag)
						{
							xmlWriter.WriteStartElement("AccessControlList", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
							flag = true;
						}
						xmlWriter.WriteStartElement("AccessControlEntry");
						xmlWriter.WriteAttributeString("Principal", BdcAccessControlList.TranslateAceToFriendlyString(ace));
						if (allSlice != null)
						{
							xmlWriter.WriteAttributeString("Slice", allSlice);
						}
						WriteCommonElements(ace, xmlWriter);
						xmlWriter.WriteEndElement();
					}
				}
			}
			if (flag)
			{
				xmlWriter.WriteEndElement();
			}
			return;
		}
		AccessControlEntryStruct[] accessControlEntries2 = GetAccessControlEntries(metadataObjectStruct, settingId, merge, dbSessionWrapper);
		foreach (AccessControlEntryStruct ace2 in accessControlEntries2)
		{
			if (!BdcAccessControlList.IsSystemAce(ace2))
			{
				if (!flag)
				{
					xmlWriter.WriteStartElement("AccessControlList", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
					flag = true;
				}
				xmlWriter.WriteStartElement("AccessControlEntry");
				xmlWriter.WriteAttributeString("Principal", BdcAccessControlList.TranslateAceToFriendlyString(ace2));
				WriteCommonElements(ace2, xmlWriter);
				xmlWriter.WriteEndElement();
			}
		}
		if (flag)
		{
			xmlWriter.WriteEndElement();
		}
	}

	private void WriteCommonElements(AccessControlEntryStruct ace, XmlWriter xmlWriter)
	{
		bool flag = false;
		if ((2 & ace.Rights) == 2)
		{
			xmlWriter.WriteStartElement("Right");
			xmlWriter.WriteAttributeString("BdcRight", ((object)(BdcRights)2).ToString());
			xmlWriter.WriteEndElement();
			flag = true;
		}
		if ((1 & ace.Rights) == 1)
		{
			xmlWriter.WriteStartElement("Right");
			xmlWriter.WriteAttributeString("BdcRight", ((object)(BdcRights)1).ToString());
			xmlWriter.WriteEndElement();
			flag = true;
		}
		if ((4 & ace.Rights) == 4)
		{
			xmlWriter.WriteStartElement("Right");
			xmlWriter.WriteAttributeString("BdcRight", ((object)(BdcRights)4).ToString());
			xmlWriter.WriteEndElement();
			flag = true;
		}
		if ((0x10 & ace.Rights) == 16)
		{
			xmlWriter.WriteStartElement("Right");
			xmlWriter.WriteAttributeString("BdcRight", "SelectableInClients");
			xmlWriter.WriteEndElement();
			flag = true;
		}
		if (!flag)
		{
			xmlWriter.WriteStartElement("Right");
			xmlWriter.WriteAttributeString("BdcRight", ((object)(BdcRights)0).ToString());
			xmlWriter.WriteEndElement();
		}
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
	}

	protected abstract MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper);
}
