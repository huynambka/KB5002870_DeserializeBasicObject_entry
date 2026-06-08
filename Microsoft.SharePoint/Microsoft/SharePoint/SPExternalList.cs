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

namespace Microsoft.SharePoint
{
	// Token: 0x020013AF RID: 5039
	internal class SPExternalList
	{
		// Token: 0x17003CF8 RID: 15608
		// (get) Token: 0x0600C969 RID: 51561 RVA: 0x00507E78 File Offset: 0x00506078
		private static Dictionary<Type, string> ViableAsSPFieldDict
		{
			get
			{
				if (SPExternalList.s_dictViableAsSPField == null)
				{
					Interlocked.CompareExchange<Dictionary<Type, string>>(ref SPExternalList.s_dictViableAsSPField, new Dictionary<Type, string>
					{
						{
							typeof(bool),
							"SPFieldBoolean"
						},
						{
							typeof(bool?),
							"SPFieldBoolean"
						},
						{
							typeof(byte),
							"SPFieldInteger"
						},
						{
							typeof(byte?),
							"SPFieldInteger"
						},
						{
							typeof(char),
							"SPFieldText"
						},
						{
							typeof(char?),
							"SPFieldText"
						},
						{
							typeof(DateTime),
							"SPFieldDateTime"
						},
						{
							typeof(DateTime?),
							"SPFieldDateTime"
						},
						{
							typeof(decimal),
							"SPFieldDecimal"
						},
						{
							typeof(decimal?),
							"SPFieldDecimal"
						},
						{
							typeof(double),
							"SPFieldNumber"
						},
						{
							typeof(double?),
							"SPFieldNumber"
						},
						{
							typeof(Guid),
							"SPFieldGuid"
						},
						{
							typeof(Guid?),
							"SPFieldGuid"
						},
						{
							typeof(short),
							"SPFieldInteger"
						},
						{
							typeof(short?),
							"SPFieldInteger"
						},
						{
							typeof(int),
							"SPFieldInteger"
						},
						{
							typeof(int?),
							"SPFieldInteger"
						},
						{
							typeof(sbyte),
							"SPFieldInteger"
						},
						{
							typeof(sbyte?),
							"SPFieldInteger"
						},
						{
							typeof(float),
							"SPFieldNumber"
						},
						{
							typeof(float?),
							"SPFieldNumber"
						},
						{
							typeof(string),
							"SPFieldText"
						},
						{
							typeof(ushort),
							"SPFieldInteger"
						},
						{
							typeof(ushort?),
							"SPFieldInteger"
						},
						{
							typeof(uint),
							"SPFieldInteger"
						},
						{
							typeof(uint?),
							"SPFieldInteger"
						}
					}, null);
				}
				return SPExternalList.s_dictViableAsSPField;
			}
		}

		// Token: 0x17003CF9 RID: 15609
		// (get) Token: 0x0600C96A RID: 51562 RVA: 0x005080DE File Offset: 0x005062DE
		internal static Guid TemplateFeatureId
		{
			get
			{
				return SPExternalList.s_guidTemplateFeatureId;
			}
		}

		// Token: 0x0600C96B RID: 51563 RVA: 0x005080E8 File Offset: 0x005062E8
		internal static void SetListFlagsAndDataSource(SPList list, SPListDataSource datasrc)
		{
			string text = "DisableOffliningInBCS";
			bool flag = datasrc.UsesLegacyWebServiceShim() || datasrc.SpecifiesExcludeFromOfflineClient() || datasrc.UsesFileBackedMetadataCatalog;
			if (!flag && SPFarm.Local.Properties[text] as bool? == true)
			{
				flag = true;
			}
			if (flag)
			{
				ULS.SendTraceTag(1681160569U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Entity specifies ExcludeFromOfflineClient, or LobSystem uses  the WebService shim.  Setting the ExcludeFromOfflineClient flag.");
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

		// Token: 0x0600C96C RID: 51564 RVA: 0x005081C0 File Offset: 0x005063C0
		private static string SanitizeListUrl(string urlList)
		{
			if (string.IsNullOrEmpty(urlList))
			{
				return urlList;
			}
			string text = SPUtilityInternal.ReduceToSafeChars(urlList, true);
			if (text != null && text.Length > 56)
			{
				text = text.Remove(56);
				ULS.SendTraceTag(1681160570U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Truncating the URL at which the list will be created to 50 characters: '{0}'.", new object[] { text });
			}
			return text;
		}

		// Token: 0x0600C96D RID: 51565 RVA: 0x00508218 File Offset: 0x00506418
		internal static Guid CreateExternalDataList(SPWeb web, string sTitle, string sDescription, string urlList, SPListDataSource datasrc, string sxmlCustomSchema, SPListTemplate.QuickLaunchOptions qlopts, out string srurlDefaultView)
		{
			datasrc.Validate(web);
			urlList = SPExternalList.SanitizeListUrl(urlList);
			Guid guid2;
			using (new SPMonitoredScope("External List Creation: " + urlList, 3000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter(2)
			}))
			{
				Guid guid = SPExternalList.CreateExternalListNoViewsOrForms(web, sTitle, sDescription, urlList, qlopts);
				SPExternalList.SetListDataSource(web, guid, urlList, datasrc, false);
				web.Lists.SetListsStateAsDirty();
				SPList listById = web.Lists.GetListById(guid, true);
				string rootFolderUrl = listById.RootFolderUrl;
				SPExternalList.SetListFlagsAndDataSource(listById, datasrc);
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				if ((web.Site.DenyPermissionsMask & SPBasePermissions.AddAndCustomizePages) == SPBasePermissions.AddAndCustomizePages)
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
					{
						spbasePermissions = (web.UserIsWebAdmin ? SPBasePermissions.AddAndCustomizePages : SPBasePermissions.EmptyMask);
						ULS.SendTraceTag(2433601U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Add Additional Permission {0} to create External List", new object[] { spbasePermissions.ToString() });
					}
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
				{
					SPExternalList.ProvisionViewsAndForms(web, listById, rootFolderUrl, datasrc, sxmlCustomSchema, out srurlDefaultView);
					if (qlopts == SPListTemplate.QuickLaunchOptions.On && !string.IsNullOrEmpty(srurlDefaultView))
					{
						SPExternalList.AddToQuickLaunch(web, sTitle, srurlDefaultView);
					}
				}
				SPExternalList.ProvisionCustomActions(listById, urlList);
				SQM.DpIncrementOne(SQMDP.DATAID_BDCVLISTCREATION);
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x0600C96E RID: 51566 RVA: 0x005083D0 File Offset: 0x005065D0
		private static void AddToQuickLaunch(SPWeb web, string sTitle, string srurlNewList)
		{
			SPNavigationNode spnavigationNode = new SPNavigationNode(sTitle, srurlNewList, false);
			web.Navigation.AddToQuickLaunchInternal(spnavigationNode, 1003);
		}

		// Token: 0x0600C96F RID: 51567 RVA: 0x005083F8 File Offset: 0x005065F8
		private static string GetSPCustomFieldType(IField fldEntity)
		{
			INamedPropertyDictionary properties = fldEntity.TypeDescriptor.GetProperties();
			object obj = null;
			properties.TryGetValue("SPCustomFieldType", out obj);
			return obj as string;
		}

		// Token: 0x0600C970 RID: 51568 RVA: 0x00508428 File Offset: 0x00506628
		internal static string ComputeSPFieldNameFromBdcFieldName(SPWeb web, string sBdcFieldName)
		{
			return web.Request.ComputeSPFieldNameFromBdcFieldName(sBdcFieldName);
		}

		// Token: 0x0600C971 RID: 51569 RVA: 0x00508444 File Offset: 0x00506644
		internal static string ComputeBdcFieldNameFromSPFieldName(SPWeb web, string sSPFieldName)
		{
			return web.Request.ComputeBdcFieldNameFromSPFieldName(sSPFieldName);
		}

		// Token: 0x0600C972 RID: 51570 RVA: 0x00508460 File Offset: 0x00506660
		internal static Hashtable BuildFieldsNameDict(SPFieldCollection fldcoll, bool fBuildDisplayNameDict)
		{
			Hashtable hashtable = new Hashtable();
			IEnumerator<IField> enumerator = fldcoll.EntityFieldCollection.GetEnumerator();
			int i;
			for (i = 0; i < fldcoll.Count; i++)
			{
				string text;
				if (i == 0)
				{
					if (fBuildDisplayNameDict)
					{
						text = SPResource.GetString("BDCIdentity_DisplayName", new object[0]);
					}
					else
					{
						text = "BdcIdentity";
					}
				}
				else if (fBuildDisplayNameDict)
				{
					text = BdcClientUtil.GetLocalizedName(enumerator.Current);
				}
				else
				{
					text = SPExternalList.ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, enumerator.Current.Name);
				}
				hashtable[text] = i;
				SPExternalList.MoveNextViableAsSPField(ref enumerator);
				if (enumerator.Current == null)
				{
					break;
				}
			}
			foreach (AssociationFieldInfo associationFieldInfo in fldcoll.AssociationManager.AssociationFieldInfoList)
			{
				string text2 = SPExternalList.ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, associationFieldInfo.Association.Name + "_" + associationFieldInfo.ForeignKeyEntity.Name);
				string text3;
				if (fBuildDisplayNameDict)
				{
					text3 = SPExternalList.ConstructBusinessDataLookupDisplayName(associationFieldInfo);
				}
				else
				{
					text3 = "bdil_" + text2;
				}
				hashtable[text3] = ++i;
				string text4 = "bdilid_" + text2;
				hashtable[text4] = ++i;
			}
			return hashtable;
		}

		// Token: 0x0600C973 RID: 51571 RVA: 0x005085C4 File Offset: 0x005067C4
		private static string ConstructBusinessDataLookupDisplayName(AssociationFieldInfo fldinfo)
		{
			string text = BdcClientUtil.GetLocalizedName(fldinfo.ForeignKeyEntity);
			if (fldinfo.EntityCounter > 1)
			{
				text = text + " " + fldinfo.EntityCounter.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x0600C974 RID: 51572 RVA: 0x00508608 File Offset: 0x00506808
		internal static void GetForeignKeyAssociationAndEntityForField(IField fldForeignKey, out IAssociation assoc, out IEntity entForeign, out bool fFieldRequired, out int iidForeignKey)
		{
			assoc = null;
			entForeign = null;
			fFieldRequired = false;
			iidForeignKey = 0;
			ITypeDescriptor typeDescriptor = fldForeignKey.TypeDescriptor;
			if (typeDescriptor.IsAssociationSet && typeDescriptor.IsIdentifierSet)
			{
				IIdentifier identifier = typeDescriptor.GetIdentifier();
				assoc = typeDescriptor.GetAssociation();
				entForeign = identifier.GetEntity();
				fFieldRequired = SPExternalList.IsIFieldRequired(fldForeignKey);
				IIdentifierCollection identifiers = entForeign.GetIdentifiers();
				for (int i = 0; i < identifiers.Count; i++)
				{
					IIdentifier identifier2 = identifiers[i];
					if (identifier2 == identifier)
					{
						iidForeignKey = i;
						return;
					}
				}
			}
		}

		// Token: 0x0600C975 RID: 51573 RVA: 0x00508684 File Offset: 0x00506884
		internal static bool IsFieldViableAsSPField(IField fldEntity, out Type typeField, out string sSPFieldType)
		{
			typeField = null;
			sSPFieldType = null;
			string spcustomFieldType = SPExternalList.GetSPCustomFieldType(fldEntity);
			return !string.IsNullOrEmpty(spcustomFieldType) || SPExternalList.IsTypeDescriptorViableAsSPField(fldEntity.TypeDescriptor, out typeField, out sSPFieldType);
		}

		// Token: 0x0600C976 RID: 51574 RVA: 0x005086BC File Offset: 0x005068BC
		internal static bool IsFieldReadOnly(SPField fld)
		{
			bool flag = false;
			if (fld.InternalName == "BdcIdentity" || !fld.ParentList.DataSource.SupportsUpdate)
			{
				flag = true;
			}
			else
			{
				IField correspondingEntityField = fld.CorrespondingEntityField;
				if (correspondingEntityField == null)
				{
					flag = !(fld is SPBusinessDataField);
				}
				else
				{
					ITypeDescriptor typeDescriptor = correspondingEntityField.TypeDescriptor;
					if (typeDescriptor.ContainsIdentifier || typeDescriptor.ContainsReadOnly)
					{
						flag = true;
					}
					else if (typeDescriptor.IsAssociationSet && typeDescriptor.IsIdentifierSet)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600C977 RID: 51575 RVA: 0x0050873C File Offset: 0x0050693C
		internal static bool IsFieldHidden(SPField fld)
		{
			bool flag = false;
			if (fld.Type == SPFieldType.Guid)
			{
				flag = true;
			}
			else
			{
				IField correspondingEntityField = fld.CorrespondingEntityField;
				if (correspondingEntityField == null)
				{
					if (fld.InternalName.StartsWith("bdilid_", StringComparison.Ordinal))
					{
						flag = true;
					}
				}
				else
				{
					ITypeDescriptor typeDescriptor = correspondingEntityField.TypeDescriptor;
					if (typeDescriptor.IsAssociationSet && typeDescriptor.IsIdentifierSet)
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600C978 RID: 51576 RVA: 0x00508794 File Offset: 0x00506994
		internal static bool IsFieldRequired(SPField fld)
		{
			bool flag;
			if (fld.InternalName == "BdcIdentity" || fld.InternalName.StartsWith("bdil", StringComparison.Ordinal))
			{
				SPBusinessDataField spbusinessDataField = fld as SPBusinessDataField;
				flag = spbusinessDataField != null && spbusinessDataField.AssociationInfo.FieldRequired;
			}
			else
			{
				IField correspondingEntityField = fld.CorrespondingEntityField;
				flag = SPExternalList.IsIFieldRequired(correspondingEntityField);
			}
			return flag;
		}

		// Token: 0x0600C979 RID: 51577 RVA: 0x005087F4 File Offset: 0x005069F4
		internal static bool IsIFieldRequired(IField ifld)
		{
			bool flag = false;
			ITypeDescriptor typeDescriptor = ifld.TypeDescriptor;
			object obj;
			bool flag2 = typeDescriptor.GetProperties().TryGetValue("RequiredInForms", out obj);
			if (flag2 && obj is bool)
			{
				flag = (bool)obj;
			}
			else
			{
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (dotNetType != null && dotNetType != typeof(string) && dotNetType != typeof(Uri) && !dotNetType.IsArray && (!dotNetType.IsGenericType || dotNetType.GetGenericTypeDefinition() != typeof(Nullable<>)))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600C97A RID: 51578 RVA: 0x005088A4 File Offset: 0x00506AA4
		internal static bool IsFieldFilterable(SPField fld)
		{
			bool flag = true;
			if (fld is SPBusinessDataField)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C97B RID: 51579 RVA: 0x005088C0 File Offset: 0x00506AC0
		internal static bool FieldAllowedForSPView(SPField fldCandidate, SPView view)
		{
			SPList parentList = view.ParentList;
			IView finderView = view.FinderView;
			return SPExternalList.FieldAllowedForIView(fldCandidate, finderView);
		}

		// Token: 0x0600C97C RID: 51580 RVA: 0x005088E4 File Offset: 0x00506AE4
		internal static bool FieldAllowedForSPQuery(SPField fldCandidate, SPQuery qry)
		{
			SPList list = qry.List;
			IView finderView = qry.FinderView;
			return SPExternalList.FieldAllowedForIView(fldCandidate, finderView);
		}

		// Token: 0x0600C97D RID: 51581 RVA: 0x00508908 File Offset: 0x00506B08
		internal static bool FieldAllowedForIView(SPField fldCandidate, IView iview)
		{
			bool flag = true;
			IFieldCollection fields = iview.Fields;
			IField correspondingEntityField = fldCandidate.CorrespondingEntityField;
			if (correspondingEntityField != null)
			{
				flag = SPExternalList.FieldInFieldCollection(correspondingEntityField.Name, fields);
			}
			return flag;
		}

		// Token: 0x0600C97E RID: 51582 RVA: 0x00508938 File Offset: 0x00506B38
		private static bool FieldInFieldCollection(string fldnm, IFieldCollection ifldcoll)
		{
			bool flag = false;
			foreach (IField field in ifldcoll)
			{
				if (field.Name == fldnm)
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600C97F RID: 51583 RVA: 0x00508990 File Offset: 0x00506B90
		internal static object GetFieldValueForListItem(SPListItem item, SPField fld, bool fUTCToLocal)
		{
			object obj = null;
			if (fld.InternalName == "BdcIdentity")
			{
				obj = item.m_bdcid;
			}
			else
			{
				bool flag = fld.InternalName.StartsWith("bdil", StringComparison.Ordinal);
				if (flag)
				{
					IEntity foreignKeyEntity = fld.AssociationInfo.ForeignKeyEntity;
					SPBusinessDataField spbusinessDataField = fld as SPBusinessDataField;
					if (spbusinessDataField != null)
					{
						obj = null;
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
							foreach (AssociationFieldInfo.ForeignKeyFieldInfo foreignKeyFieldInfo in foreignKeyFields)
							{
								IField localEntityField = foreignKeyFieldInfo.LocalEntityField;
								int foreignEntityIdentifierIndex = foreignKeyFieldInfo.ForeignEntityIdentifierIndex;
								string text2 = SPExternalList.ComputeSPFieldNameFromBdcFieldName(parentWeb, localEntityField.Name);
								int num = item.ColumnMap[text2];
								object obj2 = item.EntityRow[num];
								if (obj2 == null || obj2 == DBNull.Value)
								{
									array = null;
									break;
								}
								array[foreignEntityIdentifierIndex] = obj2;
							}
							if (array != null)
							{
								text = EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
							}
						}
						obj = text;
					}
				}
				else if (item.EntityRow == null)
				{
					obj = DBNull.Value;
				}
				else
				{
					IField correspondingEntityField = fld.CorrespondingEntityField;
					if (correspondingEntityField != null)
					{
						int num2 = item.ColumnMap[fld.InternalName];
						object obj3 = item.EntityRow[num2];
						obj = SPListDataSource.ConvertBdcValueToSafeArrayValue(fld.Type, item.Web, false, fUTCToLocal, false, true, obj3);
					}
				}
			}
			return obj;
		}

		// Token: 0x0600C980 RID: 51584 RVA: 0x00508B20 File Offset: 0x00506D20
		internal static IEntityInstance GetEntityInstanceUsingBdcIdentity(SPListDataSource datasrc, string bdcid)
		{
			datasrc.CheckUserIsAuthorized(SPBasePermissions.ViewListItems);
			IEntity entity = datasrc.Entity;
			object[] array = EntityInstanceIdEncoder.DecodeEntityInstanceId(bdcid);
			Identity identity = new Identity(array);
			return entity.FindSpecific(identity, datasrc.SpecificFinderName, datasrc.LobSystemInstance);
		}

		// Token: 0x0600C981 RID: 51585 RVA: 0x00508B60 File Offset: 0x00506D60
		internal static string GetBdcIdentityFromEntityInstance(IEntityInstance entinst)
		{
			object[] identifierValues = entinst.GetIdentity().GetIdentifierValues();
			return EntityInstanceIdEncoder.EncodeEntityInstanceId(identifierValues);
		}

		// Token: 0x0600C982 RID: 51586 RVA: 0x00508B80 File Offset: 0x00506D80
		internal static IEntityInstance GetAssociatedEntityInstance(IEntityInstance entinst, IAssociation assoc)
		{
			IEntityInstance entityInstance = null;
			if (entinst != null)
			{
				IEntityInstanceEnumerator associatedInstances = entinst.GetAssociatedInstances(assoc);
				if (associatedInstances.MoveNext())
				{
					entityInstance = associatedInstances.Current;
				}
			}
			return entityInstance;
		}

		// Token: 0x0600C983 RID: 51587 RVA: 0x00508BAC File Offset: 0x00506DAC
		private static bool IsTypeDescriptorViableAsSPField(ITypeDescriptor tdCandidate, out Type typeCandidate, out string sSPFieldType)
		{
			typeCandidate = tdCandidate.GetParameter().TypeReflector.GetDotNetType(tdCandidate);
			return SPExternalList.ViableAsSPFieldDict.TryGetValue(typeCandidate, out sSPFieldType);
		}

		// Token: 0x0600C984 RID: 51588 RVA: 0x00508BE0 File Offset: 0x00506DE0
		internal static void MoveNextViableAsSPField(ref IEnumerator<IField> enumFields)
		{
			for (;;)
			{
				enumFields.MoveNext();
				IField field = enumFields.Current;
				if (field == null)
				{
					break;
				}
				Type type = null;
				string text = null;
				if (SPExternalList.IsFieldViableAsSPField(field, out type, out text))
				{
					return;
				}
				ULS.SendTraceTag(1681160758U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "VLPROV: Skipping unsupported field '{0}' of type '{1}' (typename '{2}').", new object[]
				{
					field.Name,
					(type == null) ? "(unknown)" : type.FullName,
					field.TypeDescriptor.TypeName
				});
			}
		}

		// Token: 0x0600C985 RID: 51589 RVA: 0x00508C64 File Offset: 0x00506E64
		internal static SPField CreateSPFieldFromEntityField(SPFieldCollection fldcoll, int ifldSPList)
		{
			SPField spfield = null;
			if (ifldSPList == 0)
			{
				spfield = new SPFieldText(fldcoll, ifldSPList, SPFieldType.Text.ToString());
			}
			else if (ifldSPList < fldcoll.m_cfldViableSPFields)
			{
				int num = fldcoll.ViableSPFieldsIndex[ifldSPList];
				IField field = fldcoll.EntityFieldCollection[num];
				string spcustomFieldType = SPExternalList.GetSPCustomFieldType(field);
				if (!string.IsNullOrEmpty(spcustomFieldType))
				{
					string text = SPExternalList.ComputeSPFieldNameFromBdcFieldName(fldcoll.Web, field.Name);
					spfield = fldcoll.CreateNewFieldWithInternalName(spcustomFieldType, text);
				}
				else
				{
					Type type = null;
					string text2;
					SPExternalList.IsTypeDescriptorViableAsSPField(field.TypeDescriptor, out type, out text2);
					if (text2 == "SPFieldBoolean")
					{
						spfield = new SPFieldBoolean(fldcoll, ifldSPList, SPFieldType.Boolean.ToString());
					}
					else if (text2 == "SPFieldDateTime")
					{
						spfield = new SPFieldDateTime(fldcoll, ifldSPList, SPFieldType.DateTime.ToString());
					}
					else if (text2 == "SPFieldGuid")
					{
						spfield = new SPField(fldcoll, ifldSPList, SPFieldType.Guid.ToString());
					}
					else if (text2 == "SPFieldInteger")
					{
						spfield = new SPFieldNumber(fldcoll, ifldSPList, SPFieldType.Integer.ToString());
					}
					else if (text2 == "SPFieldDecimal")
					{
						spfield = new SPFieldDecimal(fldcoll, ifldSPList, "Decimal");
					}
					else if (text2 == "SPFieldNumber")
					{
						spfield = new SPFieldNumber(fldcoll, ifldSPList, SPFieldType.Number.ToString());
					}
					else if (text2 == "SPFieldText")
					{
						spfield = new SPFieldText(fldcoll, ifldSPList, SPFieldType.Text.ToString());
					}
					else if (text2 == "SPFieldUrl")
					{
						spfield = new SPFieldUrl(fldcoll, ifldSPList, SPFieldType.URL.ToString());
					}
					else
					{
						ULS.SendTraceTag(1681160760U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Entity fields of type '{0}' (typename '{1}') are not supported for external lists.", new object[]
						{
							(type == null) ? "(unknown)" : type.FullName,
							field.TypeDescriptor.TypeName
						});
						string @string = SPResource.GetString("BdcFieldNotViableAsSPFieldForList", new object[]
						{
							field.Name,
							field.TypeDescriptor.GetParameter().GetMethod().Name,
							field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
								.Name,
							(type == null) ? "(unknown)" : type.FullName,
							field.TypeDescriptor.TypeName
						});
						BdcClientUtil.LogBcsErrorToUsageProvider(field.TypeDescriptor.GetParameter().GetMethod().GetDataClass()
							.Catalog, @string);
					}
				}
			}
			else if (ifldSPList < fldcoll.Count)
			{
				spfield = fldcoll.AssociationManager.CreateAssociationSPField(ifldSPList);
			}
			return spfield;
		}

		// Token: 0x0600C986 RID: 51590 RVA: 0x00508F28 File Offset: 0x00507128
		internal static bool ViewSupportsCreateOrUpdate(IView view, string sMethodInstanceName, string sSpecificFinderName)
		{
			bool flag = true;
			foreach (IField field in view.Fields)
			{
				Type type = null;
				string text = null;
				if (!SPExternalList.IsFieldViableAsSPField(field, out type, out text) && SPExternalList.IsIFieldRequired(field))
				{
					ULS.SendTraceTag(1715036981U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The field '{0}' for method '{1}' in the viewgroup induced by the SpecificFinder '{2}' is not representable as an SPField for an external list, but is a required field. The method is not suitable for create/update in an external list, and will be skipped.", new object[] { field.Name, sMethodInstanceName, sSpecificFinderName });
					string @string = SPResource.GetString("BdcFieldNotViableAsSPFieldForCreateUpdate", new object[]
					{
						field.Name,
						sMethodInstanceName,
						sSpecificFinderName,
						view.Entity.Name
					});
					BdcClientUtil.LogBcsErrorToUsageProvider(view.Entity.Catalog, @string);
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600C987 RID: 51591 RVA: 0x00509020 File Offset: 0x00507220
		internal static bool ViewHasViableFields(IView view, string sMethodInstanceName, string sSpecificFinderName)
		{
			bool flag = false;
			foreach (IField field in view.Fields)
			{
				Type type = null;
				string text = null;
				if (SPExternalList.IsFieldViableAsSPField(field, out type, out text))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1715036982U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The Finder '{0}' in the ViewGroup induced by the SpecificFinder '{1}' has no fields representable as SPFields. The Finder will be skipped.", new object[] { sMethodInstanceName, sSpecificFinderName });
			}
			return flag;
		}

		// Token: 0x0600C988 RID: 51592 RVA: 0x005090B0 File Offset: 0x005072B0
		private static bool FieldInView(SPField fld, IView view)
		{
			bool flag = false;
			string text = SPExternalList.ComputeBdcFieldNameFromSPFieldName(fld.Fields.Web, fld.InternalName);
			if (view != null)
			{
				IFieldCollection fields = view.Fields;
				if (fields != null)
				{
					flag = SPExternalList.FieldInFieldCollection(text, fields);
				}
			}
			return flag;
		}

		// Token: 0x0600C989 RID: 51593 RVA: 0x005090EC File Offset: 0x005072EC
		internal static bool ShowFieldInDisplayForm(SPField fld)
		{
			bool flag = true;
			if (fld.InternalName == "BdcIdentity" || fld.Hidden)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C98A RID: 51594 RVA: 0x00509118 File Offset: 0x00507318
		internal static bool ShowFieldInEditForm(SPField fld)
		{
			bool flag = true;
			if (fld.ReadOnlyField || fld.Hidden)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C98B RID: 51595 RVA: 0x0050913C File Offset: 0x0050733C
		internal static bool ShowFieldInNewForm(SPField fld)
		{
			bool flag = true;
			if (fld.Hidden || fld.InternalName == "BdcIdentity")
			{
				flag = false;
			}
			else if (!(fld is SPBusinessDataField))
			{
				IView creatorView = fld.ParentList.DataSource.CreatorView;
				flag = SPExternalList.FieldInView(fld, creatorView);
			}
			return flag;
		}

		// Token: 0x0600C98C RID: 51596 RVA: 0x0050918B File Offset: 0x0050738B
		internal static bool ShowFieldInListSettings(SPField fld)
		{
			return !(fld.InternalName == "BdcIdentity");
		}

		// Token: 0x0600C98D RID: 51597 RVA: 0x005091A4 File Offset: 0x005073A4
		internal static void GenerateFieldsSchemaXml(SPFieldCollection fldcoll, XmlTextWriter xtw)
		{
			xtw.WriteStartElement("Fields");
			foreach (object obj in fldcoll)
			{
				SPField spfield = (SPField)obj;
				SPExternalList.GenerateFieldSchemaXml(spfield, xtw);
			}
			xtw.WriteEndElement();
		}

		// Token: 0x0600C98E RID: 51598 RVA: 0x0050920C File Offset: 0x0050740C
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

		// Token: 0x0600C98F RID: 51599 RVA: 0x005092CC File Offset: 0x005074CC
		internal static string GetSPFieldDisplayName(SPField fld)
		{
			SPBusinessDataField spbusinessDataField = fld as SPBusinessDataField;
			string text;
			if (fld.InternalName == "BdcIdentity")
			{
				text = SPResource.GetString("BDCIdentity_DisplayName", new object[0]);
			}
			else if (spbusinessDataField != null)
			{
				text = SPExternalList.ConstructBusinessDataLookupDisplayName(spbusinessDataField.AssociationInfo);
			}
			else
			{
				IField correspondingEntityField = fld.CorrespondingEntityField;
				if (correspondingEntityField != null)
				{
					text = BdcClientUtil.GetLocalizedName(correspondingEntityField);
				}
				else
				{
					text = fld.InternalName;
				}
			}
			return text;
		}

		// Token: 0x0600C990 RID: 51600 RVA: 0x00509334 File Offset: 0x00507534
		internal static SPListDataSource GetListDataSource(SPList list)
		{
			SPListDataSource splistDataSource = null;
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetListDataSource(new Guid?(list.ParentWeb.Site.ID), new Guid?(list.ID)))
				{
					SqlSession sqlSession = list.ParentWeb.Site.SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							string text = (string)sqlDataReader[0];
							uint num = Convert.ToUInt32(sqlDataReader[1], CultureInfo.InvariantCulture);
							splistDataSource = new SPListDataSource(list, text);
							splistDataSource.EntityId = num;
						}
					}
				}
			}
			return splistDataSource;
		}

		// Token: 0x0600C991 RID: 51601 RVA: 0x00509420 File Offset: 0x00507620
		internal static void UpdateEntityIdForList(SPList list, uint entid)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateEntityIdForList(new Guid?(list.ParentWeb.Site.ID), new Guid?(list.ID), new int?((int)entid)))
			{
				SqlSession sqlSession = list.ParentWeb.Site.SqlSession;
				sqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600C992 RID: 51602 RVA: 0x00509498 File Offset: 0x00507698
		internal static void ThrowNotSupportedExceptionForProperty(string sPropertyName, bool fInPropertyGetter, Type typeThrowing)
		{
			string text = (fInPropertyGetter ? "ExternalDataLists_UnsupportedProperty_Get" : "ExternalDataLists_UnsupportedProperty_Set");
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, text, new object[]
			{
				sPropertyName,
				typeThrowing.ToString()
			});
			ULS.SendTraceTag(1681160803U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
			throw new NotSupportedException(@string);
		}

		// Token: 0x0600C993 RID: 51603 RVA: 0x005094F0 File Offset: 0x005076F0
		internal static void ThrowNotSupportedValueForSetter(string sPropertyName, object propValue, Type typeThrowing)
		{
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedProperty_SetWithValue", new object[]
			{
				sPropertyName,
				propValue,
				typeThrowing.ToString()
			});
			ULS.SendTraceTag(1681160804U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
			throw new NotSupportedException(@string);
		}

		// Token: 0x0600C994 RID: 51604 RVA: 0x00509540 File Offset: 0x00507740
		internal static void ThrowNotSupportedExceptionForMethod(string sMethodName, Type typeThrowing)
		{
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalDataLists_UnsupportedMethod", new object[]
			{
				sMethodName,
				typeThrowing.ToString()
			});
			ULS.SendTraceTag(1681160805U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, @string);
			throw new NotSupportedException(@string);
		}

		// Token: 0x0600C995 RID: 51605 RVA: 0x0050958A File Offset: 0x0050778A
		internal static string GetSchemaXml(SPListItemCollection items)
		{
			return "<xml xmlns:s='uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882'\r\n     xmlns:dt='uuid:C2F41010-65B3-11d1-A29F-00AA00C14882'\r\n     xmlns:rs='urn:schemas-microsoft-com:rowset'\r\n     xmlns:z='#RowsetSchema'>\r\n<s:Schema id='RowsetSchema'>\r\n    <s:ElementType name='row' content='eltOnly' rs:CommandTimeout='30'>\r\n    </s:ElementType>\r\n</s:Schema>\r\n</xml>";
		}

		// Token: 0x0600C996 RID: 51606 RVA: 0x00509594 File Offset: 0x00507794
		internal static Dictionary<string, object> GetSPFieldIdentifierValueMap(SPList externalList, Identity identity)
		{
			if (externalList == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856146U, ULSCat.msoulscat_WSS_General, "externalList", typeof(ArgumentNullException));
			}
			if (!externalList.HasExternalDataSource)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856147U, ULSCat.msoulscat_WSS_General, "externalList", typeof(ArgumentException));
			}
			if (identity == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1856148U, ULSCat.msoulscat_WSS_General, "identity", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(1856149U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Entering GetSPFieldIdentifierValueMap");
			Dictionary<string, string> identifierToSPFieldMap = SPExternalList.GetIdentifierToSPFieldMap(externalList);
			IIdentifierCollection identifiers = externalList.DataSource.Entity.GetIdentifiers();
			object[] identifierValues = identity.GetIdentifierValues();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			for (int i = 0; i < identifiers.Count; i++)
			{
				IIdentifier identifier = identifiers[i];
				if (identifierToSPFieldMap.ContainsKey(identifier.Name))
				{
					string text = identifierToSPFieldMap[identifier.Name];
					dictionary[text] = identifierValues[i];
				}
			}
			ULS.SendTraceTag(1856150U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Leaving GetSPFieldIdentifierValueMap. MapItemCount=" + dictionary.Count);
			return dictionary;
		}

		// Token: 0x0600C997 RID: 51607 RVA: 0x005096BC File Offset: 0x005078BC
		internal static bool IsSimpleSolutionFeatureActive(SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2410054U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			return web.Features[SPExternalList.SimpleSolutionFeatureGuid] != null;
		}

		// Token: 0x0600C998 RID: 51608 RVA: 0x00509704 File Offset: 0x00507904
		private static Guid CreateExternalListNoViewsOrForms(SPWeb web, string sTitle, string sDescription, string urlList, SPListTemplate.QuickLaunchOptions qlopts)
		{
			SPListTemplateType splistTemplateType = SPListTemplateType.ExternalList;
			string text = SPExternalList.TemplateFeatureId.ToString("B");
			ULS.SendTraceTag(1681160806U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning an external list at url '{0}'.", new object[] { urlList });
			string text2 = web.Request.CreateList(web.Url, sTitle, sDescription, urlList, text, (int)splistTemplateType, null, (ListQuickLaunchOptions)qlopts, false, null, null, null, null, null, null, null);
			Guid guid = new Guid(text2);
			return guid;
		}

		// Token: 0x0600C999 RID: 51609 RVA: 0x0050977C File Offset: 0x0050797C
		internal static string GetEntityName(SPList list)
		{
			IEntity entity = list.DataSource.Entity;
			return BdcClientUtil.GetLocalizedName(entity);
		}

		// Token: 0x0600C99A RID: 51610 RVA: 0x0050979C File Offset: 0x0050799C
		internal static void SetListDataSource(SPWeb web, Guid listid, string urlList, SPListDataSource datasrc, bool fIgnoreEntityNotFoundException)
		{
			string text = datasrc.ToXml();
			int num = 0;
			if (!datasrc.UsesFileBackedMetadataCatalog)
			{
				try
				{
					num = (int)datasrc.GetEntity(web).Id;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(1698195298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Failed to determine the data source Entity '{0}' with EntityNamespace '{1}' for  list with ID '{2}', URL '{3}'.  Details: {4}.", new object[]
					{
						datasrc.EntityName,
						datasrc.EntityNamespace,
						listid.ToString(),
						urlList,
						ex.ToString()
					});
					if (!fIgnoreEntityNotFoundException)
					{
						throw;
					}
					ULS.SendTraceTag(1698195299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Continuing to set the list data source.");
					num = 0;
				}
			}
			ULS.SendTraceTag(1681160807U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Setting the data source and entity ID '{0}' for  list with ID '{1}', URL '{2}' based on specific finder '{3}': '{4}'.", new object[]
			{
				num,
				listid.ToString(),
				urlList,
				datasrc.SpecificFinderName,
				text
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetListDataSource(new Guid?(web.Site.ID), new Guid?(listid), text, new int?(num)))
			{
				SqlSession sqlSession = web.Site.SqlSession;
				sqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600C99B RID: 51611 RVA: 0x005098FC File Offset: 0x00507AFC
		internal static bool MethodInViewGroup(IEntity entity, IMethodInstance mthdinstMethod, IView viewMethod, IView viewSpecificFinder)
		{
			bool flag = true;
			foreach (IField field in viewMethod.Fields)
			{
				bool flag2 = false;
				foreach (IField field2 in viewSpecificFinder.Fields)
				{
					if (field2.Name == field.Name)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					ULS.SendTraceTag(1717645873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "SPExternalList.MethodInViewGroup: The Field '{0}', in the View for MethodInstance '{1}' in Entity '{2}', was not found in the View for the SpecificFinder '{3}'. The MethodInstance is not in its ViewGroup.", new object[] { field.Name, mthdinstMethod.Name, entity.Name, viewSpecificFinder.Name });
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600C99C RID: 51612 RVA: 0x005099F8 File Offset: 0x00507BF8
		internal static bool DoesViewContainReserverColumns(XmlNode viewXml)
		{
			if (viewXml != null)
			{
				foreach (KeyValuePair<string, bool> keyValuePair in SPExternalList.AdditionalExternalListField)
				{
					if (keyValuePair.Value)
					{
						XmlNode xmlNode = viewXml.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/View/ViewFields/FieldRef[@Name='{0}']", new object[] { keyValuePair.Key }));
						if (xmlNode != null)
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600C99D RID: 51613 RVA: 0x00509A84 File Offset: 0x00507C84
		internal static bool IsClientRenderingSupported(SPView view, XmlNode viewXml)
		{
			if (view != null && SPExternalList.DoesViewContainReserverColumns(viewXml))
			{
				ULS.SendTraceTag(2098201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Switching to SharePoint 2010 style rendering on the selected view('{0}') for the external list('{1}') as it has columns reserved for internal use by SharePoint lists. The reserverd columns are:{2}", new object[]
				{
					view.Title,
					view.ParentList.Title,
					string.Join(",", SPExternalList.AdditionalExternalListField.Keys.ToArray<string>())
				});
				return false;
			}
			return true;
		}

		// Token: 0x0600C99E RID: 51614 RVA: 0x00509AF0 File Offset: 0x00507CF0
		private static void ProvisionViewsAndForms(SPWeb web, SPList list, string srurlList, SPListDataSource datasrc, string sxmlCustomSchema, out string srurlDefaultView)
		{
			srurlDefaultView = null;
			if (string.IsNullOrEmpty(sxmlCustomSchema))
			{
				SPExternalList.ProvisionViewsAndFormsFromViewGroup(web, list, srurlList, datasrc, out srurlDefaultView);
				return;
			}
			SPExternalList.ProvisionViewsAndFormsFromCustomSchemaXml(web, list, srurlList, sxmlCustomSchema, out srurlDefaultView);
		}

		// Token: 0x0600C99F RID: 51615 RVA: 0x00509B18 File Offset: 0x00507D18
		private static void ProvisionViewsAndFormsFromViewGroup(SPWeb web, SPList list, string srurlList, SPListDataSource datasrc, out string srurlDefaultView)
		{
			srurlDefaultView = null;
			IEntity entity = datasrc.Entity;
			IView specificFinderView = entity.GetSpecificFinderView(datasrc.SpecificFinderName);
			ULS.SendTraceTag(1681160808U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning views and forms for list with ID '{0}', URL '{1}' based on specific finder '{2}'.", new object[]
			{
				list.ID.ToString(),
				srurlList,
				datasrc.SpecificFinderName
			});
			string text = null;
			string text2 = null;
			List<IMethodInstance> list2 = new List<IMethodInstance>();
			foreach (IMethodInstance methodInstance in entity.GetMethodInstances(MethodInstanceType.Finder).Values)
			{
				IView finderView = entity.GetFinderView(methodInstance.Name);
				if (SPExternalList.FinderHasSimpleFilters(methodInstance))
				{
					bool flag = SPExternalList.MethodInViewGroup(entity, methodInstance, finderView, specificFinderView);
					if (flag)
					{
						list2.Add(methodInstance);
						if (text == null)
						{
							text = methodInstance.Name;
						}
						if (text2 == null && methodInstance.IsDefault)
						{
							text2 = methodInstance.Name;
						}
					}
					else
					{
						ULS.SendTraceTag(1681160809U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Skipping finder '{0}' because its related specific finder is '{1}'.", new object[] { methodInstance.Name, datasrc.SpecificFinderName });
						string @string = SPResource.GetString("FinderNotInViewGroup", new object[] { methodInstance.Name, entity.Name, datasrc.SpecificFinderName });
						BdcClientUtil.LogBcsErrorToUsageProvider(entity.Catalog, @string);
					}
				}
			}
			if (text2 == null)
			{
				text2 = text;
			}
			foreach (IMethodInstance methodInstance2 in list2)
			{
				bool flag2 = methodInstance2.Name == text2;
				string text3;
				SPExternalList.ProvisionView(web, list, srurlList, entity, methodInstance2, flag2, out text3);
				if (flag2)
				{
					srurlDefaultView = text3;
				}
			}
			if (datasrc.SupportsRead)
			{
				ULS.SendTraceTag(1681160810U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning a display form (DispForm.aspx) for list with ID '{0}', URL '{1}'.", new object[]
				{
					list.ID.ToString(),
					srurlList
				});
				SPExternalList.ProvisionForm(list, srurlList, PAGETYPE.PAGE_DISPLAYFORM, "DispForm.aspx");
			}
			if (datasrc.SupportsCreate)
			{
				ULS.SendTraceTag(1681160811U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning a new form (NewForm.aspx) for list with ID '{0}', URL '{1}'.", new object[]
				{
					list.ID.ToString(),
					srurlList
				});
				SPExternalList.ProvisionForm(list, srurlList, PAGETYPE.PAGE_NEWFORM, "NewForm.aspx");
			}
			else
			{
				ULS.SendTraceTag(1719037746U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Data source does not support Create, no NewForm.aspx page is being provisioned for list with ID '{0}', URL '{1}'.", new object[]
				{
					list.ID.ToString(),
					srurlList
				});
				string string2 = SPResource.GetString("CreateFormNotProvisionedForList", new object[]
				{
					datasrc.Entity.Name,
					srurlList
				});
				BdcClientUtil.LogBcsErrorToUsageProvider(datasrc.Entity.Catalog, string2);
			}
			if (datasrc.SupportsUpdate)
			{
				ULS.SendTraceTag(1681160812U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning an edit form (EditForm.aspx) for list with ID '{0}', URL '{1}'.", new object[]
				{
					list.ID.ToString(),
					srurlList
				});
				SPExternalList.ProvisionForm(list, srurlList, PAGETYPE.PAGE_EDITFORM, "EditForm.aspx");
				return;
			}
			ULS.SendTraceTag(1719037747U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Data source does not support Update, no EditForm.aspx page is being provisioned for list with ID '{0}', URL '{1}'.", new object[]
			{
				list.ID.ToString(),
				srurlList
			});
			string string3 = SPResource.GetString("UpdateFormNotProvisionedForList", new object[]
			{
				datasrc.Entity.Name,
				srurlList
			});
			BdcClientUtil.LogBcsErrorToUsageProvider(datasrc.Entity.Catalog, string3);
		}

		// Token: 0x0600C9A0 RID: 51616 RVA: 0x00509F04 File Offset: 0x00508104
		internal static bool FinderHasSimpleFilters(IMethodInstance mthdinst)
		{
			bool flag = true;
			foreach (IFilter filter in mthdinst.GetFilters())
			{
				FilterType type = filter.FilterDescriptor.Type;
				if (type == FilterType.LastId || type == FilterType.PageNumber || type == FilterType.Batching || type == FilterType.BatchingTermination)
				{
					ULS.SendTraceTag(1701916785U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Finder '{0}' has a filter of type '{1}'. These filters are not supported for external lists.Creating no view for this finder.", new object[]
					{
						mthdinst.Name,
						type.ToString()
					});
					string @string = SPResource.GetString("FinderHasComplexFilters", new object[]
					{
						mthdinst.Name,
						mthdinst.GetMethod().GetDataClass().Name,
						type.ToString()
					});
					BdcClientUtil.LogBcsErrorToUsageProvider(mthdinst.GetMethod().GetDataClass().Catalog, @string);
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600C9A1 RID: 51617 RVA: 0x0050A010 File Offset: 0x00508210
		private static void ProvisionViewsAndFormsFromCustomSchemaXml(SPWeb web, SPList list, string urlList, string sxmlCustomSchema, out string srurlDefaultView)
		{
			ULS.SendTraceTag(1681160813U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning views and forms for list '{0}' in web '{1}' using custom schema.", new object[] { urlList, web.Url });
			srurlDefaultView = web.Request.CreateListViewsAndForms(web.Url, list.Title, list.ID.ToString(), list.RootFolderUrl, sxmlCustomSchema, ListQuickLaunchOptions.ListQuickLaunchOptions_Default);
		}

		// Token: 0x0600C9A2 RID: 51618 RVA: 0x0050A080 File Offset: 0x00508280
		private static void ProvisionView(SPWeb web, SPList list, string srurlList, IEntity entity, IMethodInstance mthdinstFinder, bool fDefaultView, out string srurlViewPage)
		{
			string text = SPUtility.SanitizeFilenameAndTruncate(mthdinstFinder.Name + ".aspx", string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, SPUtilityInternal.DisallowPoundPercentUnsafe());
			srurlViewPage = srurlList + "/" + text;
			SPFolder rootFolder = list.RootFolder;
			ULS.SendTraceTag(1681160814U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Provisioning view page '{0}'{1}", new object[]
			{
				srurlViewPage,
				fDefaultView ? " (default)" : ""
			});
			SPFile spfile = rootFolder.Files.Add(srurlViewPage, SPTemplateFileType.StandardPage);
			ULS.SendTraceTag(1681160815U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning new XsltListViewWebPart onto the view page '{0}'", new object[] { srurlViewPage });
			SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			string text2 = list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			xsltListViewWebPart.ListName = text2;
			xsltListViewWebPart.Title = list.Title;
			string localizedName = BdcClientUtil.GetLocalizedName(mthdinstFinder);
			xsltListViewWebPart.Description = list.Description;
			xsltListViewWebPart.CatalogIconImageUrl = list.ImageUrl;
			if (!string.IsNullOrEmpty(list.DefaultViewUrl))
			{
				xsltListViewWebPart.TitleUrl = list.DefaultViewUrl;
			}
			string text3 = SPExternalList.BuildXmlViewDefinitionFromView(web, entity, mthdinstFinder.Name);
			limitedWebPartManager.AddWebPart(xsltListViewWebPart, "Main", 0);
			SPExternalList.SetTpView(web, xsltListViewWebPart, localizedName, text3, fDefaultView);
			ULS.SendTraceTag(1681160816U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: New XsltListViewWebPart added, ID '{0}', for list '{1}' (ID: {2})", new object[] { xsltListViewWebPart.ID, list.Title, text2 });
		}

		// Token: 0x0600C9A3 RID: 51619 RVA: 0x0050A224 File Offset: 0x00508424
		internal static string RenderFilterOptions(SPQuery query, SPWeb web, SPList list, string fieldName, DataFormDdwRuntime runtime, string filterGuid, bool clientRender)
		{
			string text = string.Empty;
			if (runtime == null || !(runtime.wp is DataFormWebPart))
			{
				return text;
			}
			bool flag = ((DataFormWebPart)runtime.wp).FilterOperations.ContainsKey(fieldName);
			if (list != null && list.HasExternalDataSource)
			{
				string text2 = string.Empty;
				string text3 = string.Empty;
				StringBuilder stringBuilder = new StringBuilder();
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName);
				SPFieldType type = fieldByInternalName.Type;
				query.RenderForDataView = false;
				SPListItemCollection items = list.GetItems(query);
				if (items.Count != 0)
				{
					string text4 = null;
					using (IEnumerator enumerator = items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPListItem splistItem = (SPListItem)obj;
							object obj2 = splistItem[fieldName];
							if (obj2 == null)
							{
								text3 = string.Empty;
								text2 = string.Empty;
							}
							else if (type == SPFieldType.DateTime)
							{
								DateTime dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateOnly, obj2, false);
								text3 = SPUtility.FormatDate(web, dateTime, SPDateFormat.DateOnly, false);
								text2 = dateTime.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
							}
							else if (type == SPFieldType.Number || type == SPFieldType.Integer)
							{
								text3 = fieldByInternalName.GetFieldValueAsText(obj2);
								text2 = Convert.ToString(obj2, CultureInfo.InvariantCulture);
							}
							else
							{
								text3 = fieldByInternalName.GetFieldValueAsText(obj2);
								text2 = obj2.ToString();
							}
							if (!string.Equals(text4, text3, StringComparison.OrdinalIgnoreCase))
							{
								DataFormWebPart.AddOptionTag(stringBuilder, runtime, filterGuid, fieldName, flag, SPHttpUtility.XmlValueEncode(text3), SPHttpUtility.XmlValueEncode(text2), clientRender);
								text4 = text3;
							}
						}
						goto IL_0192;
					}
				}
				stringBuilder.AppendFormat("<OPTION value=\"\">{0}</OPTION>", WebPartPageResource.GetString("fld_empty"));
				IL_0192:
				text = stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x0600C9A4 RID: 51620 RVA: 0x0050A3DC File Offset: 0x005085DC
		private static void SetTpView(SPWeb web, XsltListViewWebPart xlvwp, string sDisplayName, string xmlViewDefinition, bool fDefaultView)
		{
			int num = 8388613;
			if (fDefaultView)
			{
				num |= 16777216;
			}
			int num2 = (fDefaultView ? 0 : 1);
			object compressedViewBodyForExport = web.Request.GetCompressedViewBodyForExport(web.Url, xmlViewDefinition);
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetTpView(new Guid?(web.Site.ID), (byte[])compressedViewBodyForExport, new int?(num), new Guid?(xlvwp.StorageKey), new int?(num2), sDisplayName))
			{
				SqlSession sqlSession = web.Site.SqlSession;
				sqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x0600C9A5 RID: 51621 RVA: 0x0050A484 File Offset: 0x00508684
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
			foreach (IField field in finderView.Fields)
			{
				Type type = null;
				string text2 = null;
				if (SPExternalList.IsFieldViableAsSPField(field, out type, out text2) && !(text2 == typeof(SPFieldGuid).Name))
				{
					string text3 = SPExternalList.ComputeSPFieldNameFromBdcFieldName(web, field.Name);
					stringBuilder.Append("<FieldRef Name=\"" + SPHttpUtility.XmlValueEncode(text3) + "\"");
					if (!flag)
					{
						stringBuilder.Append(" ListItemMenu=\"TRUE\" LinkToItem=\"TRUE\" ");
						flag = true;
					}
					stringBuilder.Append("/>");
					if (text == null)
					{
						text = SPExternalList.ComputeSPFieldNameFromBdcFieldName(web, field.Name);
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
			stringBuilder.Append(30U);
			stringBuilder.Append("</RowLimit>");
			return stringBuilder.ToString();
		}

		// Token: 0x0600C9A6 RID: 51622 RVA: 0x0050A638 File Offset: 0x00508838
		private static void ProvisionForm(SPList list, string srurlList, PAGETYPE pagetype, string sFormName)
		{
			string text = srurlList + "/" + sFormName;
			SPFolder rootFolder = list.RootFolder;
			ULS.SendTraceTag(1681160817U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning form page '{0}'", new object[] { text });
			SPFile spfile = rootFolder.Files.Add(text, SPTemplateFileType.FormPage);
			ULS.SendTraceTag(1681160818U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "VLPROV: Provisioning new FormWebPart onto the form page '{0}'", new object[] { text });
			SPLimitedWebPartManager limitedWebPartManager = spfile.GetLimitedWebPartManager(PersonalizationScope.Shared);
			Microsoft.SharePoint.WebPartPages.WebPart webPart;
			if (list.ParentWeb.Site.CompatibilityLevel < 15)
			{
				webPart = new XsltListFormWebPart();
			}
			else
			{
				webPart = new ListFormWebPart();
			}
			IListWebPart listWebPart = (IListWebPart)webPart;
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
			ULS.SendTraceTag(1681160819U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: New XsltListFormWebPart added, ID '{0}', for list '{1}' (ID: {2}, URL '{3}')", new object[] { webPart.ID, list.Title, text2, srurlList });
		}

		// Token: 0x0600C9A7 RID: 51623 RVA: 0x0050A7B0 File Offset: 0x005089B0
		private static bool IsTaskpaneAction(IAction bdcact)
		{
			bool flag = false;
			object obj;
			bool flag2 = bdcact.GetProperties().TryGetValue("IsTaskpaneAction", out obj);
			if (flag2 && obj is bool)
			{
				flag = (bool)obj;
			}
			return flag;
		}

		// Token: 0x0600C9A8 RID: 51624 RVA: 0x0050A7E8 File Offset: 0x005089E8
		private static void ProvisionCustomActions(SPList list, string urlList)
		{
			ULS.SendTraceTag(1681160820U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Provisioning custom actions for list with ID '{0}', URL '{1}'", new object[]
			{
				list.ID.ToString(),
				urlList
			});
			SPListDataSource dataSource = list.DataSource;
			SPUserCustomActionCollection userCustomActions = list.UserCustomActions;
			IEntity entity = dataSource.Entity;
			INamedActionDictionary actions = entity.GetActions();
			foreach (IAction action in actions.Values)
			{
				string text = string.Format(CultureInfo.InvariantCulture, SPUtility.ContextLayoutsFolder + "/ActionRedirect.aspx?ItemID={{ItemId}}&EntityNamespace={0}&EntityName={1}&LOBSystemInstanceName={2}&ActionName={3}&UseFileBackedMetadataCatalog={4}", new object[]
				{
					SPEncode.UrlEncode(dataSource.EntityNamespace),
					SPEncode.UrlEncode(dataSource.EntityName),
					SPEncode.UrlEncode(dataSource.LobSystemInstanceName),
					SPEncode.UrlEncode(action.Name),
					SPEncode.UrlEncode(dataSource.UsesFileBackedMetadataCatalog ? bool.TrueString : bool.FalseString)
				});
				string text2;
				if (SPExternalList.IsTaskpaneAction(action))
				{
					text2 = "BDC.TaskpaneAction." + action.Name;
				}
				else
				{
					text2 = "BDC.URL." + action.Name;
				}
				SPUserCustomAction spuserCustomAction = userCustomActions.Add();
				spuserCustomAction.Name = text2;
				spuserCustomAction.Location = "EditControlBlock";
				spuserCustomAction.Sequence = (int)action.Position;
				spuserCustomAction.Title = BdcClientUtil.GetLocalizedName(action);
				spuserCustomAction.ImageUrl = action.ImageUrl;
				if (action.IsOpenedInNewWindow)
				{
					spuserCustomAction.Url = "javascript:window.open('{SiteUrl}/" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "');";
				}
				else
				{
					spuserCustomAction.Url = "~site/" + text;
				}
				ULS.SendTraceTag(1681160821U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "VLPROV: Adding new custom action '{0}' to EditControlBlock for list with ID '{1}', URL '{2}'.(Sequence: {3}, Title: '{4}', ImageUrl: '{5}', Url: '{6}')", new object[]
				{
					spuserCustomAction.Name,
					list.ID.ToString(),
					urlList,
					spuserCustomAction.Sequence,
					spuserCustomAction.Title,
					spuserCustomAction.ImageUrl,
					text
				});
				spuserCustomAction.Update();
			}
		}

		// Token: 0x0600C9A9 RID: 51625 RVA: 0x0050AA70 File Offset: 0x00508C70
		private static Dictionary<string, string> GetIdentifierToSPFieldMap(SPList externalList)
		{
			ULS.SendTraceTag(1856153U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Entering GetIdentifierToSPFieldMap");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SPFieldCollection fields = externalList.Fields;
			fields.Undirty();
			IFieldCollection entityFieldCollection = externalList.Fields.EntityFieldCollection;
			foreach (object obj in externalList.Fields)
			{
				SPField spfield = (SPField)obj;
				if (!(spfield.InternalName == "BdcIdentity"))
				{
					string bdcName = SPExternalList.ComputeBdcFieldNameFromSPFieldName(externalList.ParentWeb, spfield.StaticName);
					IField field2 = entityFieldCollection.Where<IField>((IField field) => field.Name == bdcName).FirstOrDefault<IField>();
					if (field2 != null)
					{
						ITypeDescriptor typeDescriptor = field2.TypeDescriptor;
						if (typeDescriptor.ContainsIdentifier && typeDescriptor.IsIdentifierSet)
						{
							IIdentifier identifier = typeDescriptor.GetIdentifier();
							dictionary.Add(identifier.Name, spfield.InternalName);
						}
					}
				}
			}
			ULS.SendTraceTag(1856154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Leaving GetIdentifierToSPFieldMap. MapItemCount=" + dictionary.Count);
			return dictionary;
		}

		// Token: 0x04008221 RID: 33313
		internal const string c_fldnmBdcIdentity = "BdcIdentity";

		// Token: 0x04008222 RID: 33314
		internal static Guid SimpleSolutionFeatureGuid = new Guid("D250636F-0A26-4019-8425-A5232D592C01");

		// Token: 0x04008223 RID: 33315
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

		// Token: 0x04008224 RID: 33316
		private static Dictionary<Type, string> s_dictViableAsSPField;

		// Token: 0x04008225 RID: 33317
		internal static Guid s_guidTemplateFeatureId = new Guid("00BFEA71-9549-43f8-B978-E47E54A10600");
	}
}
