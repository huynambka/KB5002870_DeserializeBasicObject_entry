using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class SPExternalList
{
	internal const string c_fldnmBdcIdentity = "BdcIdentity";

	internal static Guid SimpleSolutionFeatureGuid = new Guid("D250636F-0A26-4019-8425-A5232D592C01");

	internal static Dictionary<string, bool> AdditionalExternalListField = new Dictionary<string, bool>
	{
		{ "ID", true },
		{ "Title", false },
		{ "PermMask", true },
		{ "FSObjType", true },
		{ "Attachments", true },
		{ "ContentTypeId", true },
		{ "ContentType", true }
	};

	private static Dictionary<Type, string> s_dictViableAsSPField;

	internal static Guid s_guidTemplateFeatureId = new Guid("00BFEA71-9549-43f8-B978-E47E54A10600");

	private static Dictionary<Type, string> ViableAsSPFieldDict
	{
		get
		{
			if (s_dictViableAsSPField == null)
			{
				Dictionary<Type, string> dictionary = new Dictionary<Type, string>();
				dictionary.Add(typeof(bool), "SPFieldBoolean");
				dictionary.Add(typeof(bool?), "SPFieldBoolean");
				dictionary.Add(typeof(byte), "SPFieldInteger");
				dictionary.Add(typeof(byte?), "SPFieldInteger");
				dictionary.Add(typeof(char), "SPFieldText");
				dictionary.Add(typeof(char?), "SPFieldText");
				dictionary.Add(typeof(DateTime), "SPFieldDateTime");
				dictionary.Add(typeof(DateTime?), "SPFieldDateTime");
				dictionary.Add(typeof(decimal), "SPFieldDecimal");
				dictionary.Add(typeof(decimal?), "SPFieldDecimal");
				dictionary.Add(typeof(double), "SPFieldNumber");
				dictionary.Add(typeof(double?), "SPFieldNumber");
				dictionary.Add(typeof(Guid), "SPFieldGuid");
				dictionary.Add(typeof(Guid?), "SPFieldGuid");
				dictionary.Add(typeof(short), "SPFieldInteger");
				dictionary.Add(typeof(short?), "SPFieldInteger");
				dictionary.Add(typeof(int), "SPFieldInteger");
				dictionary.Add(typeof(int?), "SPFieldInteger");
				dictionary.Add(typeof(sbyte), "SPFieldInteger");
				dictionary.Add(typeof(sbyte?), "SPFieldInteger");
				dictionary.Add(typeof(float), "SPFieldNumber");
				dictionary.Add(typeof(float?), "SPFieldNumber");
				dictionary.Add(typeof(string), "SPFieldText");
				dictionary.Add(typeof(ushort), "SPFieldInteger");
				dictionary.Add(typeof(ushort?), "SPFieldInteger");
				dictionary.Add(typeof(uint), "SPFieldInteger");
				dictionary.Add(typeof(uint?), "SPFieldInteger");
				Interlocked.CompareExchange(ref s_dictViableAsSPField, dictionary, null);
			}
			return s_dictViableAsSPField;
		}
	}

	internal static Guid TemplateFeatureId => s_guidTemplateFeatureId;

	internal static void SetListFlagsAndDataSource(SPList list, SPListDataSource datasrc)
	{
		string key = "DisableOffliningInBCS";
		bool flag = datasrc.UsesLegacyWebServiceShim() || datasrc.SpecifiesExcludeFromOfflineClient() || datasrc.UsesFileBackedMetadataCatalog;
		if (!flag && SPFarm.Local.Properties[key] as bool? == true)
		{
			flag = true;
		}
		if (flag)
		{
			ULS.SendTraceTag(1681160569u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Entity specifies ExcludeFromOfflineClient, or LobSystem uses  the WebService shim.  Setting the ExcludeFromOfflineClient flag.");
		}
		list.ExcludeFromOfflineClient = flag;
		list.HasExternalDataSource = true;
		list.EnableSyndication = false;
		list.EnableAttachments = false;
		list.EnableFolderCreation = false;
		list.NoCrawl = true;
		list.IrmEnabled = false;
		list.IrmExpire = false;
		list.IrmReject = false;
		list.DisableGridEditing = true;
		list.EnforceDataValidation = false;
		list.DataSource = datasrc;
		list.Update();
	}

	private static string SanitizeListUrl(string urlList)
	{
		if (string.IsNullOrEmpty(urlList))
		{
			return urlList;
		}
		string text = SPUtilityInternal.ReduceToSafeChars(urlList, fAllowSlash: true);
		if (text != null && text.Length > 56)
		{
			text = text.Remove(56);
			ULS.SendTraceTag(1681160570u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Truncating the URL at which the list will be created to 50 characters: '{0}'.", text);
		}
		return text;
	}

	internal static Guid CreateExternalDataList(SPWeb web, string sTitle, string sDescription, string urlList, SPListDataSource datasrc, string sxmlCustomSchema, SPListTemplate.QuickLaunchOptions qlopts, out string srurlDefaultView)
	{
		datasrc.Validate(web);
		urlList = SanitizeListUrl(urlList);
		using (new SPMonitoredScope("External List Creation: " + urlList, 3000u, new SPSqlQueryCounter(), new SPRequestUsageCounter(2)))
		{
			Guid guid = CreateExternalListNoViewsOrForms(web, sTitle, sDescription, urlList, qlopts);
			SetListDataSource(web, guid, urlList, datasrc, fIgnoreEntityNotFoundException: false);
			web.Lists.SetListsStateAsDirty();
			SPList listById = web.Lists.GetListById(guid, bThrowException: true);
			string rootFolderUrl = listById.RootFolderUrl;
			SetListFlagsAndDataSource(listById, datasrc);
			SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
			if ((web.Site.DenyPermissionsMask & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.AddAndCustomizePages)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					sPBasePermissions = (SPBasePermissions)(web.UserIsWebAdmin ? 262144 : 0);
					ULS.SendTraceTag(2433601u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Add Additional Permission {0} to create External List", sPBasePermissions.ToString());
				}
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(sPBasePermissions))
			{
				ProvisionViewsAndForms(web, listById, rootFolderUrl, datasrc, sxmlCustomSchema, out srurlDefaultView);
				if (qlopts == SPListTemplate.QuickLaunchOptions.On && !string.IsNullOrEmpty(srurlDefaultView))
				{
					AddToQuickLaunch(web, sTitle, srurlDefaultView);
				}
			}
			ProvisionCustomActions(listById, urlList);
			SQM.DpIncrementOne(SQMDP.DATAID_BDCVLISTCREATION);
			return guid;
		}
	}

	private static void AddToQuickLaunch(SPWeb web, string sTitle, string srurlNewList)
	{
		SPNavigationNode node = new SPNavigationNode(sTitle, srurlNewList, isExternal: false);
		web.Navigation.AddToQuickLaunchInternal(node, 1003);
	}

	private static string GetSPCustomFieldType(IField fldEntity)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)fldEntity.TypeDescriptor).GetProperties();
		object obj = null;
		((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("SPCustomFieldType", ref obj);
		return obj as string;
	}

	internal static string ComputeSPFieldNameFromBdcFieldName(SPWeb web, string sBdcFieldName)
	{
		return web.Request.ComputeSPFieldNameFromBdcFieldName(sBdcFieldName);
	}

	internal static string ComputeBdcFieldNameFromSPFieldName(SPWeb web, string sSPFieldName)
	{
		return web.Request.ComputeBdcFieldNameFromSPFieldName(sSPFieldName);
	}

	internal static Hashtable BuildFieldsNameDict(SPFieldCollection fldcoll, bool fBuildDisplayNameDict)
	{
		Hashtable hashtable = new Hashtable();
		IEnumerator<IField> enumFields = ((IEnumerable<IField>)fldcoll.EntityFieldCollection).GetEnumerator();
		int i;
		for (i = 0; i < fldcoll.Count; i++)
		{
			string text = null;
			text = ((i == 0) ? ((!fBuildDisplayNameDict) ? "BdcIdentity" : SPResource.GetString("BDCIdentity_DisplayName")) : ((!fBuildDisplayNameDict) ? ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, enumFields.Current.Name) : BdcClientUtil.GetLocalizedName(enumFields.Current)));
			hashtable[text] = i;
			MoveNextViableAsSPField(ref enumFields);
			if (enumFields.Current == null)
			{
				break;
			}
		}
		foreach (AssociationFieldInfo associationFieldInfo in fldcoll.AssociationManager.AssociationFieldInfoList)
		{
			string text2 = null;
			string text3 = ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, ((IMetadataStruct)associationFieldInfo.Association).Name + "_" + ((IMetadataStruct)associationFieldInfo.ForeignKeyEntity).Name);
			text2 = ((!fBuildDisplayNameDict) ? ("bdil_" + text3) : ConstructBusinessDataLookupDisplayName(associationFieldInfo));
			hashtable[text2] = ++i;
			string key = "bdilid_" + text3;
			hashtable[key] = ++i;
		}
		return hashtable;
	}

	private static string ConstructBusinessDataLookupDisplayName(AssociationFieldInfo fldinfo)
	{
		string text = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)fldinfo.ForeignKeyEntity);
		if (fldinfo.EntityCounter > 1)
		{
			text = text + " " + fldinfo.EntityCounter.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	internal static void GetForeignKeyAssociationAndEntityForField(IField fldForeignKey, out IAssociation assoc, out IEntity entForeign, out bool fFieldRequired, out int iidForeignKey)
	{
		assoc = null;
		entForeign = null;
		fFieldRequired = false;
		iidForeignKey = 0;
		ITypeDescriptor typeDescriptor = fldForeignKey.TypeDescriptor;
		if (!typeDescriptor.IsAssociationSet || !typeDescriptor.IsIdentifierSet)
		{
			return;
		}
		IIdentifier identifier = typeDescriptor.GetIdentifier();
		assoc = typeDescriptor.GetAssociation();
		entForeign = identifier.GetEntity();
		fFieldRequired = IsIFieldRequired(fldForeignKey);
		IIdentifierCollection identifiers = entForeign.GetIdentifiers();
		for (int i = 0; i < ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count; i++)
		{
			IIdentifier val = ((IReadOnlyCollection<IIdentifier>)(object)identifiers)[i];
			if (val == identifier)
			{
				iidForeignKey = i;
				break;
			}
		}
	}

	internal static bool IsFieldViableAsSPField(IField fldEntity, out Type typeField, out string sSPFieldType)
	{
		bool flag = false;
		typeField = null;
		sSPFieldType = null;
		string sPCustomFieldType = GetSPCustomFieldType(fldEntity);
		if (!string.IsNullOrEmpty(sPCustomFieldType))
		{
			return true;
		}
		return IsTypeDescriptorViableAsSPField(fldEntity.TypeDescriptor, out typeField, out sSPFieldType);
	}

	internal static bool IsFieldReadOnly(SPField fld)
	{
		bool result = false;
		if (fld.InternalName == "BdcIdentity" || !fld.ParentList.DataSource.SupportsUpdate)
		{
			result = true;
		}
		else
		{
			IField correspondingEntityField = fld.CorrespondingEntityField;
			if (correspondingEntityField == null)
			{
				result = !(fld is SPBusinessDataField);
			}
			else
			{
				ITypeDescriptor typeDescriptor = correspondingEntityField.TypeDescriptor;
				if (typeDescriptor.ContainsIdentifier || typeDescriptor.ContainsReadOnly)
				{
					result = true;
				}
				else if (typeDescriptor.IsAssociationSet && typeDescriptor.IsIdentifierSet)
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal static bool IsFieldHidden(SPField fld)
	{
		bool result = false;
		if (fld.Type == SPFieldType.Guid)
		{
			result = true;
		}
		else
		{
			IField correspondingEntityField = fld.CorrespondingEntityField;
			if (correspondingEntityField == null)
			{
				if (fld.InternalName.StartsWith("bdilid_", StringComparison.Ordinal))
				{
					result = true;
				}
			}
			else
			{
				ITypeDescriptor typeDescriptor = correspondingEntityField.TypeDescriptor;
				if (typeDescriptor.IsAssociationSet && typeDescriptor.IsIdentifierSet)
				{
					result = true;
				}
			}
		}
		return result;
	}

	internal static bool IsFieldRequired(SPField fld)
	{
		bool flag = false;
		if (fld.InternalName == "BdcIdentity" || fld.InternalName.StartsWith("bdil", StringComparison.Ordinal))
		{
			if (fld is SPBusinessDataField sPBusinessDataField)
			{
				return sPBusinessDataField.AssociationInfo.FieldRequired;
			}
			return false;
		}
		IField correspondingEntityField = fld.CorrespondingEntityField;
		return IsIFieldRequired(correspondingEntityField);
	}

	internal static bool IsIFieldRequired(IField ifld)
	{
		bool result = false;
		ITypeDescriptor typeDescriptor = ifld.TypeDescriptor;
		object obj = default(object);
		if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)typeDescriptor).GetProperties()).TryGetValue("RequiredInForms", ref obj) && obj is bool)
		{
			result = (bool)obj;
		}
		else
		{
			Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
			if (dotNetType != null && dotNetType != typeof(string) && dotNetType != typeof(Uri) && !dotNetType.IsArray && (!dotNetType.IsGenericType || dotNetType.GetGenericTypeDefinition() != typeof(Nullable<>)))
			{
				result = true;
			}
		}
		return result;
	}

	internal static bool IsFieldFilterable(SPField fld)
	{
		bool result = true;
		if (fld is SPBusinessDataField)
		{
			result = false;
		}
		return result;
	}

	internal static bool FieldAllowedForSPView(SPField fldCandidate, SPView view)
	{
		_ = view.ParentList;
		IView finderView = view.FinderView;
		return FieldAllowedForIView(fldCandidate, finderView);
	}

	internal static bool FieldAllowedForSPQuery(SPField fldCandidate, SPQuery qry)
	{
		_ = qry.List;
		IView finderView = qry.FinderView;
		return FieldAllowedForIView(fldCandidate, finderView);
	}

	internal static bool FieldAllowedForIView(SPField fldCandidate, IView iview)
	{
		bool result = true;
		IFieldCollection fields = iview.Fields;
		IField correspondingEntityField = fldCandidate.CorrespondingEntityField;
		if (correspondingEntityField != null)
		{
			result = FieldInFieldCollection(correspondingEntityField.Name, fields);
		}
		return result;
	}

	private static bool FieldInFieldCollection(string fldnm, IFieldCollection ifldcoll)
	{
		bool result = false;
		foreach (IField item in (IEnumerable<IField>)ifldcoll)
		{
			if (item.Name == fldnm)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static object GetFieldValueForListItem(SPListItem item, SPField fld, bool fUTCToLocal)
	{
		object result = null;
		if (fld.InternalName == "BdcIdentity")
		{
			result = item.m_bdcid;
		}
		else if (fld.InternalName.StartsWith("bdil", StringComparison.Ordinal))
		{
			_ = fld.AssociationInfo.ForeignKeyEntity;
			if (fld is SPBusinessDataField)
			{
				result = null;
			}
			else
			{
				string text = null;
				if (item.EntityRow != null)
				{
					object[] array = null;
					List<AssociationFieldInfo.ForeignKeyFieldInfo> foreignKeyFields = fld.AssociationInfo.ForeignKeyFields;
					SPWeb parentWeb = fld.ParentList.ParentWeb;
					array = new object[foreignKeyFields.Count];
					foreach (AssociationFieldInfo.ForeignKeyFieldInfo item2 in foreignKeyFields)
					{
						IField localEntityField = item2.LocalEntityField;
						int foreignEntityIdentifierIndex = item2.ForeignEntityIdentifierIndex;
						string key = ComputeSPFieldNameFromBdcFieldName(parentWeb, localEntityField.Name);
						int num = item.ColumnMap[key];
						object obj = item.EntityRow[num];
						if (obj == null || obj == DBNull.Value)
						{
							array = null;
							break;
						}
						array[foreignEntityIdentifierIndex] = obj;
					}
					if (array != null)
					{
						text = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
					}
				}
				result = text;
			}
		}
		else if (item.EntityRow == null)
		{
			result = DBNull.Value;
		}
		else
		{
			IField correspondingEntityField = fld.CorrespondingEntityField;
			if (correspondingEntityField != null)
			{
				int num2 = item.ColumnMap[fld.InternalName];
				object inputVal = item.EntityRow[num2];
				result = SPListDataSource.ConvertBdcValueToSafeArrayValue(fld.Type, item.Web, bFormatDates: false, fUTCToLocal, bConvertDateTimeToString: false, bThrowException: true, inputVal);
			}
		}
		return result;
	}

	internal static IEntityInstance GetEntityInstanceUsingBdcIdentity(SPListDataSource datasrc, string bdcid)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		datasrc.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
		IEntity entity = datasrc.Entity;
		object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcid);
		Identity val = new Identity(array);
		return entity.FindSpecific(val, datasrc.SpecificFinderName, datasrc.LobSystemInstance);
	}

	internal static string GetBdcIdentityFromEntityInstance(IEntityInstance entinst)
	{
		object[] identifierValues = entinst.GetIdentity().GetIdentifierValues();
		return EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
	}

	internal static IEntityInstance GetAssociatedEntityInstance(IEntityInstance entinst, IAssociation assoc)
	{
		IEntityInstance result = null;
		if (entinst != null)
		{
			IEntityInstanceEnumerator associatedInstances = entinst.GetAssociatedInstances(assoc);
			if (((IEnumerator)associatedInstances).MoveNext())
			{
				result = ((IEnumerator<IEntityInstance>)associatedInstances).Current;
			}
		}
		return result;
	}

	private static bool IsTypeDescriptorViableAsSPField(ITypeDescriptor tdCandidate, out Type typeCandidate, out string sSPFieldType)
	{
		bool flag = false;
		typeCandidate = tdCandidate.GetParameter().TypeReflector.GetDotNetType(tdCandidate);
		return ViableAsSPFieldDict.TryGetValue(typeCandidate, out sSPFieldType);
	}

	internal static void MoveNextViableAsSPField(ref IEnumerator<IField> enumFields)
	{
		while (true)
		{
			enumFields.MoveNext();
			IField current = enumFields.Current;
			if (current == null)
			{
				break;
			}
			Type typeField = null;
			string sSPFieldType = null;
			if (IsFieldViableAsSPField(current, out typeField, out sSPFieldType))
			{
				break;
			}
			ULS.SendTraceTag(1681160758u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "VLPROV: Skipping unsupported field '{0}' of type '{1}' (typename '{2}').", current.Name, (typeField == null) ? "(unknown)" : typeField.FullName, current.TypeDescriptor.TypeName);
		}
	}

	internal static SPField CreateSPFieldFromEntityField(SPFieldCollection fldcoll, int ifldSPList)
	{
		SPField result = null;
		if (ifldSPList == 0)
		{
			result = new SPFieldText(fldcoll, ifldSPList, SPFieldType.Text.ToString());
		}
		else if (ifldSPList < fldcoll.m_cfldViableSPFields)
		{
			int num = fldcoll.ViableSPFieldsIndex[ifldSPList];
			IField val = ((IReadOnlyCollection<IField>)(object)fldcoll.EntityFieldCollection)[num];
			string sPCustomFieldType = GetSPCustomFieldType(val);
			if (!string.IsNullOrEmpty(sPCustomFieldType))
			{
				string internalName = ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, val.Name);
				result = fldcoll.CreateNewFieldWithInternalName(sPCustomFieldType, internalName);
			}
			else
			{
				Type typeCandidate = null;
				IsTypeDescriptorViableAsSPField(val.TypeDescriptor, out typeCandidate, out var sSPFieldType);
				switch (sSPFieldType)
				{
				case "SPFieldBoolean":
					result = new SPFieldBoolean(fldcoll, ifldSPList, SPFieldType.Boolean.ToString());
					break;
				case "SPFieldDateTime":
					result = new SPFieldDateTime(fldcoll, ifldSPList, SPFieldType.DateTime.ToString());
					break;
				case "SPFieldGuid":
					result = new SPField(fldcoll, ifldSPList, SPFieldType.Guid.ToString());
					break;
				case "SPFieldInteger":
					result = new SPFieldNumber(fldcoll, ifldSPList, SPFieldType.Integer.ToString());
					break;
				case "SPFieldDecimal":
					result = new SPFieldDecimal(fldcoll, ifldSPList, "Decimal");
					break;
				case "SPFieldNumber":
					result = new SPFieldNumber(fldcoll, ifldSPList, SPFieldType.Number.ToString());
					break;
				case "SPFieldText":
					result = new SPFieldText(fldcoll, ifldSPList, SPFieldType.Text.ToString());
					break;
				case "SPFieldUrl":
					result = new SPFieldUrl(fldcoll, ifldSPList, SPFieldType.URL.ToString());
					break;
				default:
				{
					ULS.SendTraceTag(1681160760u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Entity fields of type '{0}' (typename '{1}') are not supported for external lists.", (typeCandidate == null) ? "(unknown)" : typeCandidate.FullName, val.TypeDescriptor.TypeName);
					string error = SPResource.GetString("BdcFieldNotViableAsSPFieldForList", val.Name, ((IMetadataStruct)val.TypeDescriptor.GetParameter().GetMethod()).Name, ((IMetadataStruct)val.TypeDescriptor.GetParameter().GetMethod().GetDataClass()).Name, (typeCandidate == null) ? "(unknown)" : typeCandidate.FullName, val.TypeDescriptor.TypeName);
					BdcClientUtil.LogBcsErrorToUsageProvider(val.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
						.Catalog, error);
						break;
					}
					}
				}
			}
			else if (ifldSPList < fldcoll.Count)
			{
				result = fldcoll.AssociationManager.CreateAssociationSPField(ifldSPList);
			}
			return result;
		}

		internal static bool ViewSupportsCreateOrUpdate(IView view, string sMethodInstanceName, string sSpecificFinderName)
		{
			bool result = true;
			foreach (IField item in (IEnumerable<IField>)view.Fields)
			{
				Type typeField = null;
				string sSPFieldType = null;
				if (!IsFieldViableAsSPField(item, out typeField, out sSPFieldType) && IsIFieldRequired(item))
				{
					ULS.SendTraceTag(1715036981u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The field '{0}' for method '{1}' in the viewgroup induced by the SpecificFinder '{2}' is not representable as an SPField for an external list, but is a required field. The method is not suitable for create/update in an external list, and will be skipped.", item.Name, sMethodInstanceName, sSpecificFinderName);
					string error = SPResource.GetString("BdcFieldNotViableAsSPFieldForCreateUpdate", item.Name, sMethodInstanceName, sSpecificFinderName, ((IMetadataStruct)view.Entity).Name);
					BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)view.Entity).Catalog, error);
					result = false;
					break;
				}
			}
			return result;
		}

		internal static bool ViewHasViableFields(IView view, string sMethodInstanceName, string sSpecificFinderName)
		{
			bool flag = false;
			foreach (IField item in (IEnumerable<IField>)view.Fields)
			{
				Type typeField = null;
				string sSPFieldType = null;
				if (IsFieldViableAsSPField(item, out typeField, out sSPFieldType))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1715036982u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The Finder '{0}' in the ViewGroup induced by the SpecificFinder '{1}' has no fields representable as SPFields. The Finder will be skipped.", sMethodInstanceName, sSpecificFinderName);
			}
			return flag;
		}

		private static bool FieldInView(SPField fld, IView view)
		{
			bool result = false;
			string fldnm = ComputeBdcFieldNameFromSPFieldName(fld.Fields.Web, fld.InternalName);
			if (view != null)
			{
				IFieldCollection fields = view.Fields;
				if (fields != null)
				{
					result = FieldInFieldCollection(fldnm, fields);
				}
			}
			return result;
		}

		internal static bool ShowFieldInDisplayForm(SPField fld)
		{
			bool result = true;
			if (fld.InternalName == "BdcIdentity" || fld.Hidden)
			{
				result = false;
			}
			return result;
		}

		internal static bool ShowFieldInEditForm(SPField fld)
		{
			bool result = true;
			if (fld.ReadOnlyField || fld.Hidden)
			{
				result = false;
			}
			return result;
		}

		internal static bool ShowFieldInNewForm(SPField fld)
		{
			bool result = true;
			if (fld.Hidden || fld.InternalName == "BdcIdentity")
			{
				result = false;
			}
			else if (!(fld is SPBusinessDataField))
			{
				IView creatorView = fld.ParentList.DataSource.CreatorView;
				result = FieldInView(fld, creatorView);
			}
			return result;
		}

		internal static bool ShowFieldInListSettings(SPField fld)
		{
			if (fld.InternalName == "BdcIdentity")
			{
				return false;
			}
			return true;
		}

		internal static void GenerateFieldsSchemaXml(SPFieldCollection fldcoll, XmlTextWriter xtw)
		{
			xtw.WriteStartElement("Fields");
			foreach (SPField item in fldcoll)
			{
				GenerateFieldSchemaXml(item, xtw);
			}
			xtw.WriteEndElement();
		}

		internal static void GenerateFieldSchemaXml(SPField fld, XmlTextWriter xtw)
		{
			xtw.WriteStartElement("Field");
			xtw.WriteAttributeString("DisplayName", fld.Title);
			xtw.WriteAttributeString("Hidden", fld.Hidden.ToString().ToUpperInvariant());
			xtw.WriteAttributeString("Name", fld.InternalName);
			xtw.WriteAttributeString("SourceID", "http://schemas.microsoft.com/sharepoint/v3");
			xtw.WriteAttributeString("StaticName", fld.StaticName);
			xtw.WriteAttributeString("Type", fld.TypeAsString);
			if (fld.ReadOnlyField)
			{
				xtw.WriteAttributeString("ReadOnly", "TRUE");
			}
			if (fld.Required)
			{
				xtw.WriteAttributeString("Required", "TRUE");
			}
			xtw.WriteEndElement();
		}

		internal static string GetSPFieldDisplayName(SPField fld)
		{
			string text = null;
			SPBusinessDataField sPBusinessDataField = fld as SPBusinessDataField;
			if (fld.InternalName == "BdcIdentity")
			{
				return SPResource.GetString("BDCIdentity_DisplayName");
			}
			if (sPBusinessDataField != null)
			{
				return ConstructBusinessDataLookupDisplayName(sPBusinessDataField.AssociationInfo);
			}
			IField correspondingEntityField = fld.CorrespondingEntityField;
			if (correspondingEntityField != null)
			{
				return BdcClientUtil.GetLocalizedName(correspondingEntityField);
			}
			return fld.InternalName;
		}

		internal static SPListDataSource GetListDataSource(SPList list)
		{
			SPListDataSource sPListDataSource = null;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetListDataSource(list.ParentWeb.Site.ID, list.ID);
				SqlSession sqlSession = list.ParentWeb.Site.SqlSession;
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				if (sqlDataReader.Read())
				{
					string xml = (string)sqlDataReader[0];
					uint entityId = Convert.ToUInt32(sqlDataReader[1], CultureInfo.InvariantCulture);
					sPListDataSource = new SPListDataSource(list, xml);
					sPListDataSource.EntityId = entityId;
				}
			}
			return sPListDataSource;
		}

		internal static void UpdateEntityIdForList(SPList list, uint entid)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateEntityIdForList(list.ParentWeb.Site.ID, list.ID, (int)entid);
			SqlSession sqlSession = list.ParentWeb.Site.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}

		internal static void ThrowNotSupportedExceptionForProperty(string sPropertyName, bool fInPropertyGetter, Type typeThrowing)
		{
			string name = (fInPropertyGetter ? "ExternalDataLists_UnsupportedProperty_Get" : "ExternalDataLists_UnsupportedProperty_Set");
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, name, sPropertyName, typeThrowing.ToString());
			ULS.SendTraceTag(1681160803u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text);
			throw new NotSupportedException(text);
		}

		internal static void ThrowNotSupportedValueForSetter(string sPropertyName, object propValue, Type typeThrowing)
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedProperty_SetWithValue", sPropertyName, propValue, typeThrowing.ToString());
			ULS.SendTraceTag(1681160804u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text);
			throw new NotSupportedException(text);
		}

		internal static void ThrowNotSupportedExceptionForMethod(string sMethodName, Type typeThrowing)
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedMethod", sMethodName, typeThrowing.ToString());
			ULS.SendTraceTag(1681160805u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, text);
			throw new NotSupportedException(text);
		}

		internal static string GetSchemaXml(SPListItemCollection items)
		{
			return "<xml xmlns:s='uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882'\r\n     xmlns:dt='uuid:C2F41010-65B3-11d1-A29F-00AA00C14882'\r\n     xmlns:rs='urn:schemas-microsoft-com:rowset'\r\n     xmlns:z='#RowsetSchema'>\r\n<s:Schema id='RowsetSchema'>\r\n    <s:ElementType name='row' content='eltOnly' rs:CommandTimeout='30'>\r\n    </s:ElementType>\r\n</s:Schema>\r\n</xml>";
		}

		internal static Dictionary<string, object> GetSPFieldIdentifierValueMap(SPList externalList, Identity identity)
		{
			if (externalList == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856146u, ULSCat.msoulscat_WSS_General, "externalList", typeof(ArgumentNullException));
			}
			if (!externalList.HasExternalDataSource)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856147u, ULSCat.msoulscat_WSS_General, "externalList", typeof(ArgumentException));
			}
			if (identity == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856148u, ULSCat.msoulscat_WSS_General, "identity", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(1856149u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Entering GetSPFieldIdentifierValueMap");
			Dictionary<string, string> identifierToSPFieldMap = GetIdentifierToSPFieldMap(externalList);
			IIdentifierCollection identifiers = externalList.DataSource.Entity.GetIdentifiers();
			object[] identifierValues = identity.GetIdentifierValues();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < ((IReadOnlyCollection<IIdentifier>)(object)identifiers).Count; i++)
			{
				IIdentifier val = ((IReadOnlyCollection<IIdentifier>)(object)identifiers)[i];
				if (identifierToSPFieldMap.ContainsKey(((IMetadataStruct)val).Name))
				{
					string key = identifierToSPFieldMap[((IMetadataStruct)val).Name];
					dictionary[key] = identifierValues[i];
				}
			}
			ULS.SendTraceTag(1856150u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Leaving GetSPFieldIdentifierValueMap. MapItemCount=" + dictionary.Count);
			return dictionary;
		}

		internal static bool IsSimpleSolutionFeatureActive(SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2410054u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			SPFeature sPFeature = web.Features[SimpleSolutionFeatureGuid];
			if (sPFeature == null)
			{
				return false;
			}
			return true;
		}

		private static Guid CreateExternalListNoViewsOrForms(SPWeb web, string sTitle, string sDescription, string urlList, SPListTemplate.QuickLaunchOptions qlopts)
		{
			SPListTemplateType lTemplateID = SPListTemplateType.ExternalList;
			string bstrFeatureId = TemplateFeatureId.ToString("B");
			ULS.SendTraceTag(1681160806u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning an external list at url '{0}'.", urlList);
			string g = web.Request.CreateList(web.Url, sTitle, sDescription, urlList, bstrFeatureId, (int)lTemplateID, null, (ListQuickLaunchOptions)qlopts, bProvisionViewsAndForms: false, null, null, null, null, null, null, null);
			return new Guid(g);
		}

		internal static string GetEntityName(SPList list)
		{
			IEntity entity = list.DataSource.Entity;
			return BdcClientUtil.GetLocalizedName((IMetadataObject)(object)entity);
		}

		internal static void SetListDataSource(SPWeb web, Guid listid, string urlList, SPListDataSource datasrc, bool fIgnoreEntityNotFoundException)
		{
			string text = datasrc.ToXml();
			int num = 0;
			if (!datasrc.UsesFileBackedMetadataCatalog)
			{
				try
				{
					num = (int)((IMetadataStruct)datasrc.GetEntity(web)).Id;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1698195298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Failed to determine the data source Entity '{0}' with EntityNamespace '{1}' for  list with ID '{2}', URL '{3}'.  Details: {4}.", datasrc.EntityName, datasrc.EntityNamespace, listid.ToString(), urlList, ex.ToString());
					if (!fIgnoreEntityNotFoundException)
					{
						throw;
					}
					ULS.SendTraceTag(1698195299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Continuing to set the list data source.");
					num = 0;
				}
			}
			ULS.SendTraceTag(1681160807u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Setting the data source and entity ID '{0}' for  list with ID '{1}', URL '{2}' based on specific finder '{3}': '{4}'.", num, listid.ToString(), urlList, datasrc.SpecificFinderName, text);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetListDataSource(web.Site.ID, listid, text, num);
			SqlSession sqlSession = web.Site.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}

		internal static bool MethodInViewGroup(IEntity entity, IMethodInstance mthdinstMethod, IView viewMethod, IView viewSpecificFinder)
		{
			bool result = true;
			foreach (IField item in (IEnumerable<IField>)viewMethod.Fields)
			{
				bool flag = false;
				foreach (IField item2 in (IEnumerable<IField>)viewSpecificFinder.Fields)
				{
					if (item2.Name == item.Name)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(1717645873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPExternalList.MethodInViewGroup: The Field '{0}', in the View for MethodInstance '{1}' in Entity '{2}', was not found in the View for the SpecificFinder '{3}'. The MethodInstance is not in its ViewGroup.", item.Name, ((IMetadataStruct)mthdinstMethod).Name, ((IMetadataStruct)entity).Name, viewSpecificFinder.Name);
					result = false;
					break;
				}
			}
			return result;
		}

		internal static bool DoesViewContainReserverColumns(XmlNode viewXml)
		{
			if (viewXml != null)
			{
				foreach (KeyValuePair<string, bool> item in AdditionalExternalListField)
				{
					if (item.Value)
					{
						XmlNode xmlNode = viewXml.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/View/ViewFields/FieldRef[@Name='{0}']", new object[1] { item.Key }));
						if (xmlNode != null)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		internal static bool IsClientRenderingSupported(SPView view, XmlNode viewXml)
		{
			if (view != null && DoesViewContainReserverColumns(viewXml))
			{
				ULS.SendTraceTag(2098201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching to SharePoint 2010 style rendering on the selected view('{0}') for the external list('{1}') as it has columns reserved for internal use by SharePoint lists. The reserverd columns are:{2}", view.Title, view.ParentList.Title, string.Join(",", AdditionalExternalListField.Keys.ToArray()));
				return false;
			}
			return true;
		}

		private static void ProvisionViewsAndForms(SPWeb web, SPList list, string srurlList, SPListDataSource datasrc, string sxmlCustomSchema, out string srurlDefaultView)
		{
			srurlDefaultView = null;
			if (string.IsNullOrEmpty(sxmlCustomSchema))
			{
				ProvisionViewsAndFormsFromViewGroup(web, list, srurlList, datasrc, out srurlDefaultView);
			}
			else
			{
				ProvisionViewsAndFormsFromCustomSchemaXml(web, list, srurlList, sxmlCustomSchema, out srurlDefaultView);
			}
		}

		private static void ProvisionViewsAndFormsFromViewGroup(SPWeb web, SPList list, string srurlList, SPListDataSource datasrc, out string srurlDefaultView)
		{
			srurlDefaultView = null;
			IEntity entity = datasrc.Entity;
			IView specificFinderView = entity.GetSpecificFinderView(datasrc.SpecificFinderName);
			ULS.SendTraceTag(1681160808u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning views and forms for list with ID '{0}', URL '{1}' based on specific finder '{2}'.", list.ID.ToString(), srurlList, datasrc.SpecificFinderName);
			string text = null;
			string text2 = null;
			List<IMethodInstance> list2 = new List<IMethodInstance>();
			foreach (IMethodInstance value in ((IReadOnlyDictionary<string, IMethodInstance>)(object)((IDataClass)entity).GetMethodInstances((MethodInstanceType)1)).Values)
			{
				IView finderView = entity.GetFinderView(((IMetadataStruct)value).Name);
				if (!FinderHasSimpleFilters(value))
				{
					continue;
				}
				if (MethodInViewGroup(entity, value, finderView, specificFinderView))
				{
					list2.Add(value);
					if (text == null)
					{
						text = ((IMetadataStruct)value).Name;
					}
					if (text2 == null && value.IsDefault)
					{
						text2 = ((IMetadataStruct)value).Name;
					}
				}
				else
				{
					ULS.SendTraceTag(1681160809u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Skipping finder '{0}' because its related specific finder is '{1}'.", ((IMetadataStruct)value).Name, datasrc.SpecificFinderName);
					string error = SPResource.GetString("FinderNotInViewGroup", ((IMetadataStruct)value).Name, ((IMetadataStruct)entity).Name, datasrc.SpecificFinderName);
					BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)entity).Catalog, error);
				}
			}
			if (text2 == null)
			{
				text2 = text;
			}
			foreach (IMethodInstance item in list2)
			{
				bool flag = ((IMetadataStruct)item).Name == text2;
				ProvisionView(web, list, srurlList, entity, item, flag, out var srurlViewPage);
				if (flag)
				{
					srurlDefaultView = srurlViewPage;
				}
			}
			if (datasrc.SupportsRead)
			{
				ULS.SendTraceTag(1681160810u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning a display form (DispForm.aspx) for list with ID '{0}', URL '{1}'.", list.ID.ToString(), srurlList);
				ProvisionForm(list, srurlList, PAGETYPE.PAGE_DISPLAYFORM, "DispForm.aspx");
			}
			if (datasrc.SupportsCreate)
			{
				ULS.SendTraceTag(1681160811u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning a new form (NewForm.aspx) for list with ID '{0}', URL '{1}'.", list.ID.ToString(), srurlList);
				ProvisionForm(list, srurlList, PAGETYPE.PAGE_NEWFORM, "NewForm.aspx");
			}
			else
			{
				ULS.SendTraceTag(1719037746u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Data source does not support Create, no NewForm.aspx page is being provisioned for list with ID '{0}', URL '{1}'.", list.ID.ToString(), srurlList);
				string error2 = SPResource.GetString("CreateFormNotProvisionedForList", ((IMetadataStruct)datasrc.Entity).Name, srurlList);
				BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)datasrc.Entity).Catalog, error2);
			}
			if (datasrc.SupportsUpdate)
			{
				ULS.SendTraceTag(1681160812u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning an edit form (EditForm.aspx) for list with ID '{0}', URL '{1}'.", list.ID.ToString(), srurlList);
				ProvisionForm(list, srurlList, PAGETYPE.PAGE_EDITFORM, "EditForm.aspx");
			}
			else
			{
				ULS.SendTraceTag(1719037747u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Data source does not support Update, no EditForm.aspx page is being provisioned for list with ID '{0}', URL '{1}'.", list.ID.ToString(), srurlList);
				string error3 = SPResource.GetString("UpdateFormNotProvisionedForList", ((IMetadataStruct)datasrc.Entity).Name, srurlList);
				BdcClientUtil.LogBcsErrorToUsageProvider(((IDataClass)datasrc.Entity).Catalog, error3);
			}
		}

		internal static bool FinderHasSimpleFilters(IMethodInstance mthdinst)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Invalid comparison between Unknown and I4
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Invalid comparison between Unknown and I4
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Invalid comparison between Unknown and I4
			bool result = true;
			foreach (IFilter item in (IEnumerable<IFilter>)mthdinst.GetFilters())
			{
				FilterType type = item.FilterDescriptor.Type;
				if ((int)type == 3 || (int)type == 5 || (int)type == 17 || (int)type == 18)
				{
					ULS.SendTraceTag(1701916785u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Finder '{0}' has a filter of type '{1}'. These filters are not supported for external lists.Creating no view for this finder.", ((IMetadataStruct)mthdinst).Name, ((object)type).ToString());
					string error = SPResource.GetString("FinderHasComplexFilters", ((IMetadataStruct)mthdinst).Name, ((IMetadataStruct)mthdinst.GetMethod().GetDataClass()).Name, ((object)type).ToString());
					BdcClientUtil.LogBcsErrorToUsageProvider(mthdinst.GetMethod().GetDataClass().Catalog, error);
					result = false;
					break;
				}
			}
			return result;
		}

		private static void ProvisionViewsAndFormsFromCustomSchemaXml(SPWeb web, SPList list, string urlList, string sxmlCustomSchema, out string srurlDefaultView)
		{
			ULS.SendTraceTag(1681160813u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning views and forms for list '{0}' in web '{1}' using custom schema.", urlList, web.Url);
			srurlDefaultView = web.Request.CreateListViewsAndForms(web.Url, list.Title, list.ID.ToString(), list.RootFolderUrl, sxmlCustomSchema, (ListQuickLaunchOptions)2);
		}

		private static void ProvisionView(SPWeb web, SPList list, string srurlList, IEntity entity, IMethodInstance mthdinstFinder, bool fDefaultView, out string srurlViewPage)
		{
			string text = SPUtility.SanitizeFilenameAndTruncate(((IMetadataStruct)mthdinstFinder).Name + ".aspx", string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, SPUtilityInternal.DisallowPoundPercentUnsafe());
			srurlViewPage = srurlList + "/" + text;
			SPFolder rootFolder = list.RootFolder;
			ULS.SendTraceTag(1681160814u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning view page '{0}'{1}", srurlViewPage, fDefaultView ? " (default)" : "");
			SPFile sPFile = rootFolder.Files.Add(srurlViewPage, SPTemplateFileType.StandardPage);
			ULS.SendTraceTag(1681160815u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning new XsltListViewWebPart onto the view page '{0}'", srurlViewPage);
			SPLimitedWebPartManager limitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			string text2 = (xsltListViewWebPart.ListName = list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			xsltListViewWebPart.Title = list.Title;
			string localizedName = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)mthdinstFinder);
			xsltListViewWebPart.Description = list.Description;
			xsltListViewWebPart.CatalogIconImageUrl = list.ImageUrl;
			if (!string.IsNullOrEmpty(list.DefaultViewUrl))
			{
				xsltListViewWebPart.TitleUrl = list.DefaultViewUrl;
			}
			string xmlViewDefinition = BuildXmlViewDefinitionFromView(web, entity, ((IMetadataStruct)mthdinstFinder).Name);
			limitedWebPartManager.AddWebPart(xsltListViewWebPart, "Main", 0);
			SetTpView(web, xsltListViewWebPart, localizedName, xmlViewDefinition, fDefaultView);
			ULS.SendTraceTag(1681160816u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: New XsltListViewWebPart added, ID '{0}', for list '{1}' (ID: {2})", xsltListViewWebPart.ID, list.Title, text2);
		}

		internal static string RenderFilterOptions(SPQuery query, SPWeb web, SPList list, string fieldName, DataFormDdwRuntime runtime, string filterGuid, bool clientRender)
		{
			string result = string.Empty;
			if (runtime == null || !(runtime.wp is DataFormWebPart))
			{
				return result;
			}
			bool filterInUse = ((DataFormWebPart)runtime.wp).FilterOperations.ContainsKey(fieldName);
			if (list != null && list.HasExternalDataSource)
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName);
				SPFieldType type = fieldByInternalName.Type;
				query.RenderForDataView = false;
				SPListItemCollection items = list.GetItems(query);
				if (items.Count != 0)
				{
					string a = null;
					foreach (SPListItem item in items)
					{
						object obj = item[fieldName];
						if (obj == null)
						{
							empty2 = string.Empty;
							empty = string.Empty;
						}
						else
						{
							switch (type)
							{
							case SPFieldType.DateTime:
							{
								DateTime date = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateOnly, obj, bToUtc: false);
								empty2 = SPUtility.FormatDate(web, date, SPDateFormat.DateOnly, toWebLocalTime: false);
								empty = date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
								break;
							}
							case SPFieldType.Integer:
							case SPFieldType.Number:
								empty2 = fieldByInternalName.GetFieldValueAsText(obj);
								empty = Convert.ToString(obj, CultureInfo.InvariantCulture);
								break;
							default:
								empty2 = fieldByInternalName.GetFieldValueAsText(obj);
								empty = obj.ToString();
								break;
							}
						}
						if (!string.Equals(a, empty2, StringComparison.OrdinalIgnoreCase))
						{
							DataFormWebPart.AddOptionTag(stringBuilder, runtime, filterGuid, fieldName, filterInUse, SPHttpUtility.XmlValueEncode(empty2), SPHttpUtility.XmlValueEncode(empty), clientRender);
							a = empty2;
						}
					}
				}
				else
				{
					stringBuilder.AppendFormat("<OPTION value=\"\">{0}</OPTION>", WebPartPageResource.GetString("fld_empty"));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		private static void SetTpView(SPWeb web, XsltListViewWebPart xlvwp, string sDisplayName, string xmlViewDefinition, bool fDefaultView)
		{
			int num = 8388613;
			if (fDefaultView)
			{
				num |= 0x1000000;
			}
			int value = ((!fDefaultView) ? 1 : 0);
			object compressedViewBodyForExport = web.Request.GetCompressedViewBodyForExport(web.Url, xmlViewDefinition);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SetTpView(web.Site.ID, (byte[])compressedViewBodyForExport, num, xlvwp.StorageKey, value, sDisplayName);
			SqlSession sqlSession = web.Site.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
		}

		private static string BuildXmlViewDefinitionFromView(SPWeb web, IEntity entity, string sFinderName)
		{
			StringBuilder stringBuilder = new StringBuilder(512);
			IView finderView = entity.GetFinderView(sFinderName);
			stringBuilder.Append("<Method Name=\"");
			stringBuilder.Append(SPHttpUtility.XmlValueEncode(finderView.Name));
			stringBuilder.Append("\"/>");
			string text = null;
			stringBuilder.Append("<ViewFields>");
			bool flag = false;
			foreach (IField item in (IEnumerable<IField>)finderView.Fields)
			{
				Type typeField = null;
				string sSPFieldType = null;
				if (IsFieldViableAsSPField(item, out typeField, out sSPFieldType) && !(sSPFieldType == typeof(SPFieldGuid).Name))
				{
					string valueToEncode = ComputeSPFieldNameFromBdcFieldName(web, item.Name);
					stringBuilder.Append("<FieldRef Name=\"" + SPHttpUtility.XmlValueEncode(valueToEncode) + "\"");
					if (!flag)
					{
						stringBuilder.Append(" ListItemMenu=\"TRUE\" LinkToItem=\"TRUE\" ");
						flag = true;
					}
					stringBuilder.Append("/>");
					if (text == null)
					{
						text = ComputeSPFieldNameFromBdcFieldName(web, item.Name);
					}
				}
			}
			stringBuilder.Append("</ViewFields>");
			stringBuilder.Append("<Toolbar Type=\"Standard\"/>");
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append("<Query><OrderBy>");
				stringBuilder.Append("<FieldRef Name=\"");
				stringBuilder.Append(SPHttpUtility.XmlValueEncode(text));
				stringBuilder.Append("\"/>");
				stringBuilder.Append("</OrderBy></Query>");
			}
			stringBuilder.Append("<Aggregations Value=\"Off\"/>");
			stringBuilder.Append("<RowLimit Paged=\"TRUE\">");
			stringBuilder.Append(30u);
			stringBuilder.Append("</RowLimit>");
			return stringBuilder.ToString();
		}

		private static void ProvisionForm(SPList list, string srurlList, PAGETYPE pagetype, string sFormName)
		{
			string text = srurlList + "/" + sFormName;
			SPFolder rootFolder = list.RootFolder;
			IListWebPart listWebPart = null;
			ULS.SendTraceTag(1681160817u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning form page '{0}'", text);
			SPFile sPFile = rootFolder.Files.Add(text, SPTemplateFileType.FormPage);
			ULS.SendTraceTag(1681160818u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning new FormWebPart onto the form page '{0}'", text);
			SPLimitedWebPartManager limitedWebPartManager = sPFile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			Microsoft.SharePoint.WebPartPages.WebPart webPart = null;
			webPart = ((list.ParentWeb.Site.CompatibilityLevel >= 15) ? ((Microsoft.SharePoint.WebPartPages.WebPart)new ListFormWebPart()) : ((Microsoft.SharePoint.WebPartPages.WebPart)new XsltListFormWebPart()));
			listWebPart = (IListWebPart)webPart;
			string text2 = list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			listWebPart.ListId = list.ID;
			webPart.Title = list.Title;
			webPart.Description = list.Description;
			webPart.CatalogIconImageUrl = list.ImageUrl;
			if (!string.IsNullOrEmpty(list.DefaultViewUrl))
			{
				webPart.TitleUrl = list.DefaultViewUrl;
			}
			listWebPart.PageType = pagetype;
			limitedWebPartManager.AddWebPart(webPart, "Main", 0);
			ULS.SendTraceTag(1681160819u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: New XsltListFormWebPart added, ID '{0}', for list '{1}' (ID: {2}, URL '{3}')", webPart.ID, list.Title, text2, srurlList);
		}

		private static bool IsTaskpaneAction(IAction bdcact)
		{
			bool result = false;
			object obj = default(object);
			if (((IReadOnlyDictionary<string, object>)(object)((IMetadataObject)bdcact).GetProperties()).TryGetValue("IsTaskpaneAction", ref obj) && obj is bool)
			{
				result = (bool)obj;
			}
			return result;
		}

		private static void ProvisionCustomActions(SPList list, string urlList)
		{
			ULS.SendTraceTag(1681160820u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Provisioning custom actions for list with ID '{0}', URL '{1}'", list.ID.ToString(), urlList);
			SPListDataSource dataSource = list.DataSource;
			SPUserCustomActionCollection userCustomActions = list.UserCustomActions;
			IEntity entity = dataSource.Entity;
			INamedActionDictionary actions = ((IDataClass)entity).GetActions();
			foreach (IAction value in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
			{
				string text = string.Format(CultureInfo.InvariantCulture, SPUtility.ContextLayoutsFolder + "/ActionRedirect.aspx?ItemID={{ItemId}}&EntityNamespace={0}&EntityName={1}&LOBSystemInstanceName={2}&ActionName={3}&UseFileBackedMetadataCatalog={4}", SPEncode.UrlEncode(dataSource.EntityNamespace), SPEncode.UrlEncode(dataSource.EntityName), SPEncode.UrlEncode(dataSource.LobSystemInstanceName), SPEncode.UrlEncode(((IMetadataStruct)value).Name), SPEncode.UrlEncode(dataSource.UsesFileBackedMetadataCatalog ? bool.TrueString : bool.FalseString));
				string text2 = null;
				text2 = ((!IsTaskpaneAction(value)) ? ("BDC.URL." + ((IMetadataStruct)value).Name) : ("BDC.TaskpaneAction." + ((IMetadataStruct)value).Name));
				SPUserCustomAction sPUserCustomAction = userCustomActions.Add();
				sPUserCustomAction.Name = text2;
				sPUserCustomAction.Location = "EditControlBlock";
				sPUserCustomAction.Sequence = value.Position;
				sPUserCustomAction.Title = BdcClientUtil.GetLocalizedName((IMetadataObject)(object)value);
				sPUserCustomAction.ImageUrl = value.ImageUrl;
				if (value.IsOpenedInNewWindow)
				{
					sPUserCustomAction.Url = "javascript:window.open('{SiteUrl}/" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');";
				}
				else
				{
					sPUserCustomAction.Url = "~site/" + text;
				}
				ULS.SendTraceTag(1681160821u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Adding new custom action '{0}' to EditControlBlock for list with ID '{1}', URL '{2}'.(Sequence: {3}, Title: '{4}', ImageUrl: '{5}', Url: '{6}')", sPUserCustomAction.Name, list.ID.ToString(), urlList, sPUserCustomAction.Sequence, sPUserCustomAction.Title, sPUserCustomAction.ImageUrl, text);
				sPUserCustomAction.Update();
			}
		}

		private static Dictionary<string, string> GetIdentifierToSPFieldMap(SPList externalList)
		{
			ULS.SendTraceTag(1856153u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Entering GetIdentifierToSPFieldMap");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SPFieldCollection fields = externalList.Fields;
			fields.Undirty();
			IFieldCollection entityFieldCollection = externalList.Fields.EntityFieldCollection;
			foreach (SPField field in externalList.Fields)
			{
				if (field.InternalName == "BdcIdentity")
				{
					continue;
				}
				string bdcName = ComputeBdcFieldNameFromSPFieldName(externalList.ParentWeb, field.StaticName);
				IField val = ((IEnumerable<IField>)entityFieldCollection).Where((IField field) => field.Name == bdcName).FirstOrDefault();
				if (val != null)
				{
					ITypeDescriptor typeDescriptor = val.TypeDescriptor;
					if (typeDescriptor.ContainsIdentifier && typeDescriptor.IsIdentifierSet)
					{
						IIdentifier identifier = typeDescriptor.GetIdentifier();
						dictionary.Add(((IMetadataStruct)identifier).Name, field.InternalName);
					}
				}
			}
			ULS.SendTraceTag(1856154u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Leaving GetIdentifierToSPFieldMap. MapItemCount=" + dictionary.Count);
			return dictionary;
		}
	}
