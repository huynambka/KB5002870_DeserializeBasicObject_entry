using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Generated;
using Microsoft.Office.Project.Server.BusinessLayer.LookupTableUtility;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LookupTable : LookupTableBase
{
	internal class CompareRows : IComparer
	{
		private LookupTables.SortOrder _sortOrder;

		private StringComparer _stringComparer;

		public CompareRows(LookupTables.SortOrder sortOrder, ITextConvCultureProvider context)
		{
			_sortOrder = sortOrder;
			_stringComparer = StringComparer.Create(context.LocaleCulture, ignoreCase: false);
		}

		public int Compare(object x_row, object y_row)
		{
			LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = (LookupTableMultiLangDataSet.LookupTableValuesRow)x_row;
			LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow2 = (LookupTableMultiLangDataSet.LookupTableValuesRow)y_row;
			int num = 0;
			bool flag = _sortOrder != LookupTables.SortOrder.UserDefined;
			if (!flag)
			{
				num = Math.Sign(lookupTableValuesRow.LT_VALUE_SORT_INDEX - lookupTableValuesRow2.LT_VALUE_SORT_INDEX);
				if (num == 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				if (!lookupTableValuesRow.IsLT_VALUE_PHONETICNull() || !lookupTableValuesRow2.IsLT_VALUE_PHONETICNull())
				{
					string x = (lookupTableValuesRow.IsLT_VALUE_PHONETICNull() ? null : lookupTableValuesRow.LT_VALUE_PHONETIC);
					string y = (lookupTableValuesRow2.IsLT_VALUE_PHONETICNull() ? null : lookupTableValuesRow2.LT_VALUE_PHONETIC);
					num = _stringComparer.Compare(x, y);
				}
				else
				{
					num = _stringComparer.Compare(GetValue(lookupTableValuesRow), GetValue(lookupTableValuesRow2));
				}
			}
			return ((_sortOrder != LookupTables.SortOrder.Descending) ? 1 : (-1)) * num;
		}
	}

	public LookupTable(IPlatformContext context)
		: base(context)
	{
	}

	public override void CheckOutLookupTables(Guid[] array)
	{
		_context.Error.SendTraceTag(959787637u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"Start checkout of lookup tables '{PSDBUtility.GuidArrayToCommaDelimitedString(array)}' by resource '{_context.ResId}'.");
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787638u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckOutLookupTables(array);
		_context.Error.SendTraceTag(959787639u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, $"End checkout of lookup tables '{PSDBUtility.GuidArrayToCommaDelimitedString(array)}' by resource '{_context.ResId}'.");
	}

	public override void CheckInLookupTables(Guid[] array, bool force)
	{
		_context.Error.SendTraceTag(913733232u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format("Start {1} checkin of lookup tables '{0}' by resource '{2}'.", PSDBUtility.GuidArrayToCommaDelimitedString(array), force ? "force" : "", _context.ResId));
		if (array == null)
		{
			_context.Error.AddGeneralErrorTag(959787640u, ULSCat.msoulscat_PS_ProjectServerGeneral, "array", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		base.CheckInLookupTables(array, force);
		if (force && !_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)206, (ProjectEntity)10);
		}
		_context.Error.SendTraceTag(913733233u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, string.Format("End {1} checkin of lookup tables '{0}' by resource '{2}'.", PSDBUtility.GuidArrayToCommaDelimitedString(array), force ? "force" : "", _context.ResId));
	}

	public LookupTableMultiLangDataSet ReadLookupTablesMultiLang(string xmlFilter, bool autoCheckOut)
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = null;
		if (!string.IsNullOrEmpty(xmlFilter))
		{
			Filter filter = new Filter();
			try
			{
				filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
			}
			catch (Exception ex)
			{
				_context.Error.AddGeneralErrorTag(913733234u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex.Message, PSErrorID.LookupTableFilterInvalid);
				return null;
			}
			lookupTableMultiLangDataSet = new LookupTableMultiLangDataSet();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(lookupTableMultiLangDataSet.LookupTables.TableName, "MSP_LOOKUP_TABLES");
			dictionary.Add(lookupTableMultiLangDataSet.LookupTableLanguages.TableName, "MSP_LOOKUP_TABLE_LANGUAGES");
			dictionary.Add(lookupTableMultiLangDataSet.LookupTableMaskStructures.TableName, "MSP_LOOKUP_TABLE_MASK_STRUCTURES");
			dictionary.Add(lookupTableMultiLangDataSet.LookupTableMaskValues.TableName, "MSP_LOOKUP_TABLE_MASK_VALUES");
			dictionary.Add(lookupTableMultiLangDataSet.LookupTableStructures.TableName, "MSP_LOOKUP_TABLE_STRUCTURES");
			dictionary.Add(lookupTableMultiLangDataSet.LookupTableValues.TableName, "MSP_LOOKUP_TABLE_VALUES");
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTables.TableName, _context.Dal);
			FilterDal.SqlObjectReference instance2 = FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTableMaskStructures.TableName, _context.Dal);
			FilterDal.SqlObjectReference instance3 = FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTableStructures.TableName, _context.Dal);
			FilterDal.JoinClause joinClause = new FilterDal.JoinClause(FilterDal.JoinType.Inner, instance2, "LT_UID", instance);
			FilterDal.JoinClause joinClause2 = new FilterDal.JoinClause(FilterDal.JoinType.Inner, instance3, "LT_UID", instance);
			FilterDal.JoinClause joinClause3 = new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTableLanguages.TableName, _context.Dal), "LT_UID", instance);
			FilterDal.JoinClause joinClause4 = new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTableMaskValues.TableName, _context.Dal), instance2, new string[2] { "LT_UID", "LT_MASK_STRUCT_LEVEL" });
			FilterDal.JoinClause joinClause5 = new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(store, lookupTableMultiLangDataSet.LookupTableValues.TableName, _context.Dal), instance3, new string[2] { "LT_UID", "LT_STRUCT_UID" });
			try
			{
				_context.Error.SendTraceTag(947350644u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadLookupTablesMultiLang");
				using FilterDal.QueryState queryState = new FilterDal.QueryState(store, lookupTableMultiLangDataSet, filter, null, dictionary, new FilterDal.JoinClause[5] { joinClause, joinClause2, joinClause3, joinClause4, joinClause5 }, _context.EncodedClaims, _context.ResId, _context.Dal);
				FilterDal filterDal = new FilterDal(_context.Dal, store);
				filterDal.FillDataSet(queryState);
			}
			catch (ArgumentException ex2)
			{
				_context.Error.AddGeneralErrorTag(959787641u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2.Message, PSErrorID.LookupTableFilterInvalid);
				return null;
			}
		}
		else
		{
			lookupTableMultiLangDataSet = _context.Dal.LookupTable.ReadLookupTables();
		}
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutLookupTables(PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(lookupTableMultiLangDataSet.LookupTables, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true));
		}
		return lookupTableMultiLangDataSet;
	}

	public void CreateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		if (ltds == null)
		{
			_context.Error.AddGeneralErrorTag(896825657u, ULSCat.msoulscat_PS_ProjectServerGeneral, "ltds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation.CheckDataRowStatesForCreate(ltds, _context);
		if (!_context.Error.HasErrors)
		{
			UpdateLookupTablesMultiLang(ltds, validateOnly, autoCheckIn);
		}
	}

	public void DeleteLookupTables(Guid[] ltGuids)
	{
		VerifyCheckedOutLookupTables(ltGuids);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ReadCustomFieldsDependingOnLookupTables(ltGuids);
		if (_context.Error.HasErrors)
		{
			return;
		}
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = _context.Dal.LookupTable.ReadLookupTablesByUID(PSDBUtility.GuidArrayToCommaDelimitedString(ltGuids), "");
		if (!_context.Error.HasErrors)
		{
			lookupTableMultiLangDataSet.AcceptChanges();
			DeleteValuesFromLookupTableDataSet(lookupTableMultiLangDataSet);
			if (!_context.Error.HasErrors)
			{
				AuditLogger.LogAudit(_context, (SharePointAuditOperation)196, (ProjectEntity)10, (ProjectAction)9);
				ModifyLookupTables(lookupTableMultiLangDataSet, validateOnly: false, autoCheckIn: true);
			}
		}
	}

	public void UpdateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		if (ltds == null)
		{
			_context.Error.AddGeneralErrorTag(896825697u, ULSCat.msoulscat_PS_ProjectServerGeneral, "ltds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = ReadAppropriateLookupTableData(ltds);
		bool flag = lookupTableMultiLangDataSet.LookupTables.Rows.Count == 0;
		lookupTableMultiLangDataSet.AcceptChanges();
		lookupTableMultiLangDataSet.Merge(ltds);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)(flag ? 195 : 197), (ProjectEntity)10);
		ModifyLookupTables(lookupTableMultiLangDataSet, validateOnly, autoCheckIn);
	}

	public LookupTableDataSet ReadLookupTables(string xmlFilter, bool autoCheckOut, int language)
	{
		LookupTableDataSet lookupTableDataSet = null;
		if (!string.IsNullOrEmpty(xmlFilter))
		{
			if (language > 0)
			{
				_context.Error.AddGeneralErrorTag(926317112u, ULSCat.msoulscat_PS_ProjectServerGeneral, "language parameter cannot be used in conjunction with xmlFilter", PSErrorID.LookupTableLanguageParameterInvalidWithXmlFilter);
				return null;
			}
			Filter filter = new Filter();
			try
			{
				filter.ReadXml(XmlReader.Create(new StringReader(xmlFilter)));
			}
			catch (Exception ex)
			{
				_context.Error.AddGeneralErrorTag(913733235u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex.Message, PSErrorID.LookupTableFilterInvalid);
				return null;
			}
			lookupTableDataSet = new LookupTableDataSet();
			DataStoreEnum store = DataStoreEnum.PublishedStore;
			FilterDal.SqlObjectReference instance = FilterDal.SqlObjectReference.GetInstance(store, lookupTableDataSet.LookupTables.TableName, _context.Dal);
			FilterDal.SqlObjectReference instance2 = FilterDal.SqlObjectReference.GetInstance(store, lookupTableDataSet.LookupTableMasks.TableName, _context.Dal);
			FilterDal.SqlObjectReference instance3 = FilterDal.SqlObjectReference.GetInstance(store, lookupTableDataSet.LookupTableTrees.TableName, _context.Dal);
			FilterDal.JoinClause joinClause = new FilterDal.JoinClause(FilterDal.JoinType.Inner, instance2, true, new FilterDal.JoinFilter(instance2, "LT_UID", instance), new FilterDal.JoinFilter(instance2, "LCID", instance, "LT_PRIMARY_LCID"));
			FilterDal.JoinClause joinClause2 = new FilterDal.JoinClause(FilterDal.JoinType.Inner, instance3, true, new FilterDal.JoinFilter(instance3, "LT_UID", instance), new FilterDal.JoinFilter(instance3, "LCID", instance, "LT_PRIMARY_LCID"));
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(lookupTableDataSet.LookupTables.TableName, "MSP_LOOKUP_TABLES");
			dictionary.Add(lookupTableDataSet.LookupTableMasks.TableName, "MSP_LOOKUP_TABLE_MASKS_VIEW");
			dictionary.Add(lookupTableDataSet.LookupTableTrees.TableName, "MSP_LOOKUP_TABLE_TREES_VIEW");
			try
			{
				_context.Error.SendTraceTag(947350645u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ReadLookupTables");
				using FilterDal.QueryState queryState = new FilterDal.QueryState(store, lookupTableDataSet, filter, null, dictionary, new FilterDal.JoinClause[2] { joinClause, joinClause2 }, _context.EncodedClaims, _context.ResId, _context.Dal);
				FilterDal filterDal = new FilterDal(_context.Dal, store);
				filterDal.FillDataSet(queryState);
			}
			catch (ArgumentException ex2)
			{
				_context.Error.AddGeneralErrorTag(959787642u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2.Message, PSErrorID.LookupTableFilterInvalid);
				return null;
			}
		}
		else
		{
			if (language <= 0)
			{
				language = _context.DefaultLCID;
			}
			lookupTableDataSet = _context.Dal.LookupTable.ReadLookupTablesSimple(language);
		}
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutLookupTables(PSDBUtility.ExtractArrayOfPrimaryKeysFromDataTable(lookupTableDataSet.LookupTables, includeFromAddedRows: true, includeFromModifiedRows: true, includeFromDeletedRows: true, includeFromUnchangedRows: true));
		}
		return lookupTableDataSet;
	}

	public LookupTableDataSet ReadLookupTablesByProjectUidList(Guid[] projectUids, int language)
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[3]
		{
			PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional,
			PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
			PSSecurityGlobalPermission.ManagePortfolioAnalyses
		}))
		{
			_context.Error.SendTraceTag(16853008u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadLookupTablesByProjectUidList: High-privileged user");
			return ReadLookupTables(null, autoCheckOut: false, language);
		}
		_context.Error.SendTraceTag(16853009u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadLookupTablesByProjectUidList: Low-privileged user");
		HashSet<Guid> securityTrimmedProjectUIDs = GetSecurityWorkerObject().GetSecurityTrimmedProjectUIDs(projectUids, PSSecurityCategoryPermission.OpenProject);
		return _context.Dal.LookupTable.ReadLookupTablesByProjectUIDList(securityTrimmedProjectUIDs, language);
	}

	public LookupTableDataSet ReadLookupTablesByResourcesResCanView(int language)
	{
		if (_context.Security.AccessCheckGlobalAnyOf(new Guid[3]
		{
			PSSecurityGlobalPermission.ManageUsersAndGroups,
			PSSecurityGlobalPermission.ManageEnterpriseCustomFields,
			PSSecurityGlobalPermission.NewResource
		}))
		{
			_context.Error.SendTraceTag(18416483u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadLookupTablesByResourcesResCanView: High-privileged user");
			return ReadLookupTables(null, autoCheckOut: false, language);
		}
		_context.Error.SendTraceTag(18416512u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ReadLookupTablesByResourcesResCanView: Low-privileged user");
		HashSet<Guid> resourceResCanViewWithAllResourceCategoryPermission = GetSecurityWorkerObject().GetResourceResCanViewWithAllResourceCategoryPermission();
		return _context.Dal.LookupTable.ReadLookupTablesByResourceUIDList(resourceResCanViewWithAllResourceCategoryPermission, language);
	}

	public LookupTableDataSet ReadLookupTablesByUids(Guid[] ltUidList, bool autoCheckOut, int language)
	{
		_context.Error.SendTraceTag(1681209139u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Entering ReadLookupTablesByUids");
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutLookupTables(ltUidList);
		}
		if (language <= 0)
		{
			language = _context.DefaultLCID;
		}
		LookupTableDataSet lookupTableDataSet = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(language, ltUidList);
		if (ltUidList.Length > lookupTableDataSet.LookupTables.Count)
		{
			foreach (Guid guid in ltUidList)
			{
				LookupTableDataSet.LookupTablesRow lookupTablesRow = lookupTableDataSet.LookupTables.FindByLT_UID(guid);
				if (lookupTablesRow == null)
				{
					_context.Error.AddArrayItemErrorTag(929524534u, ULSCat.msoulscat_PS_ProjectServerGeneral, guid, "Array", PSErrorID.GeneralItemDoesNotExist);
				}
			}
		}
		_context.Error.SendTraceTag(1681209140u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Leaving ReadLookupTablesByUids");
		return lookupTableDataSet;
	}

	public LookupTableDataSet SearchLookupTablesByUidsQuery(Guid[] ltUidList, bool autoCheckOut, int language, string query)
	{
		_context.Error.SendTraceTag(1446228u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Entering SearchLookupTablesByUidsQuery");
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutLookupTables(ltUidList);
		}
		if (language <= 0)
		{
			language = _context.DefaultLCID;
		}
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = ((!ReadLookupDataByQueryDatabaseUpgrade.IsInstalled(_context.Dal)) ? _context.Dal.LookupTable.ReadLookupTablesSimpleByUids_Obsolete(language, ltUidList.ToSet(), query) : _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(language, ltUidList.ToSet(), query));
		_context.Error.SendTraceTag(1446229u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Leaving SearchLookupTablesByUidsQuery");
		return lookupTableDataSet;
	}

	public string ReadLookupTableByUidJSON(Guid ltUid, int language, string currency, DateFormatType? format, Guid? projUid, int? requestId, string query)
	{
		if (!string.IsNullOrEmpty(query))
		{
			query = PSDBUtility.EscapeWildcardChars(HttpUtility.HtmlDecode(query));
		}
		string query2 = ((!string.IsNullOrEmpty(query)) ? ("%" + query + "%") : null);
		int num = requestId ?? (-1);
		DateFormatType dateFormat = ((!format.HasValue) ? DateFormatType.ShortDate : format.Value);
		LookupTableDataSet ltds = ((!(projUid == Guid.Empty) && projUid.HasValue) ? ReadLocalLookupTablesByUidsQuery(projUid.Value, new Guid[1] { ltUid }, query2) : SearchLookupTablesByUidsQuery(new Guid[1] { ltUid }, autoCheckOut: false, language, query2));
		TextConverter textConv = new TextConverter(_context);
		TPModelProducer tPModelProducer = CustomFieldUtility.BuildTreePickerModelProducerFromLookupTable(ltds, ltUid, textConv, currency, dateFormat);
		if (tPModelProducer == null)
		{
			return string.Empty;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["request"] = num;
		dictionary["data"] = tPModelProducer.Dict;
		JavaScriptSerializer serializerInstanceWithMaxJsonLength = JsApiTransportUtils.GetSerializerInstanceWithMaxJsonLength(16000000);
		return serializerInstanceWithMaxJsonLength.Serialize(dictionary);
	}

	public LocalLookupTableDataSet ReadLocalLookupTables(Guid[] projectUids, DataStoreEnum dataStore)
	{
		HashSet<Guid> projectUids2 = projectUids.ToSet();
		if (RemoveGlobalConstraintsFromTempTablesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			return dataStore switch
			{
				DataStoreEnum.WorkingStore => _context.Dal.Working.Project.ReadProjectLookupTables2(projectUids2), 
				DataStoreEnum.PublishedStore => _context.Dal.Operational.Project.ReadProjectLookupTables2(projectUids2), 
				_ => null, 
			};
		}
		return dataStore switch
		{
			DataStoreEnum.WorkingStore => _context.Dal.Working.Project.ReadProjectLookupTables_Obsolete(projectUids2), 
			DataStoreEnum.PublishedStore => _context.Dal.Operational.Project.ReadProjectLookupTables_Obsolete(projectUids2), 
			_ => null, 
		};
	}

	public LookupTableDataSet ReadLocalLookupTablesByUids(Guid projUid, Guid[] ltUidList)
	{
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.OpenProject) && !GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			_context.Error.AddGeneralErrorTag(1446230u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.GeneralSecurityAccessDenied);
		}
		return _context.Dal.Working.Project.ReadProjectLookupTablesSimpleByUidsTyped(PSDBUtility.EnumerableToString(ltUidList), projUid.ToString(string.Empty, CultureInfo.InvariantCulture));
	}

	public LookupTableDataSet ReadLocalLookupTablesByUidsQuery(Guid projUid, Guid[] ltUidList, string query)
	{
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.OpenProject) && !GetSecurityWorkerObject().CheckUserProjectPermission(projUid, PSSecurityCategoryPermission.ViewProjectDetailsInProjectCenter))
		{
			_context.Error.AddGeneralErrorTag(1630829162u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.GeneralSecurityAccessDenied);
		}
		return _context.Dal.Working.Project.ReadOrSearchProjectLookupTablesSimpleByUidsTyped(PSDBUtility.EnumerableToString(ltUidList), projUid.ToString(string.Empty, CultureInfo.InvariantCulture), query);
	}

	public LookupTableMultiLangDataSet ReadLookupTablesMultiLangByUids(Guid[] ltUidList, bool autoCheckOut)
	{
		if (autoCheckOut && GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.ManageEnterpriseCustomFields))
		{
			base.CheckOutLookupTables(ltUidList);
		}
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = _context.Dal.LookupTable.ReadLookupTablesByUID(PSDBUtility.GuidArrayToCommaDelimitedString(ltUidList), "");
		if (ltUidList.Length > lookupTableMultiLangDataSet.LookupTables.Count)
		{
			foreach (Guid guid in ltUidList)
			{
				LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow = lookupTableMultiLangDataSet.LookupTables.FindByLT_UID(guid);
				if (lookupTablesRow == null)
				{
					_context.Error.AddArrayItemErrorTag(929524535u, ULSCat.msoulscat_PS_ProjectServerGeneral, guid, "Array", PSErrorID.GeneralItemDoesNotExist);
				}
			}
		}
		return lookupTableMultiLangDataSet;
	}

	public void CreateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		if (ltds == null)
		{
			_context.Error.AddGeneralErrorTag(896825698u, ULSCat.msoulscat_PS_ProjectServerGeneral, "ltds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		Validation.CheckDataRowStatesForCreate(ltds, _context);
		if (!_context.Error.HasErrors)
		{
			UpdateLookupTables(ltds, validateOnly, autoCheckIn, -1);
		}
	}

	public void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language)
	{
		if (ltds == null)
		{
			_context.Error.AddGeneralErrorTag(896825699u, ULSCat.msoulscat_PS_ProjectServerGeneral, "ltds", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (language <= 0)
		{
			language = _context.DefaultLCID;
		}
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = ReadAppropriateLookupTableData(ltds);
		lookupTableMultiLangDataSet.AcceptChanges();
		bool flag = lookupTableMultiLangDataSet.LookupTables.Rows.Count == 0;
		List<LookupTableMultiLangDataSet.LookupTablesRow> list = new List<LookupTableMultiLangDataSet.LookupTablesRow>();
		foreach (LookupTableDataSet.LookupTablesRow lookupTable in ltds.LookupTables)
		{
			LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow2 = lookupTableMultiLangDataSet.LookupTables.FindByLT_UID((Guid)((lookupTable.RowState == DataRowState.Deleted) ? lookupTable["LT_UID", DataRowVersion.Original] : ((object)lookupTable.LT_UID)));
			switch (lookupTable.RowState)
			{
			case DataRowState.Added:
			{
				if (lookupTablesRow2 != null)
				{
					_context.Error.AddRowErrorTag(880376428u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTable, PSErrorID.LookupTableAlreadyExists);
					break;
				}
				LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow3 = lookupTableMultiLangDataSet.LookupTables.NewLookupTablesRow();
				lookupTablesRow3.LT_UID = lookupTable.LT_UID;
				lookupTablesRow3.LT_NAME = lookupTable.LT_NAME;
				if (ltds.LookupTables.Columns.Contains("APP_ENTITY_UID") && !lookupTable.IsAPP_ENTITY_UIDNull())
				{
					lookupTablesRow3.APP_ENTITY_UID = lookupTable.APP_ENTITY_UID;
				}
				else
				{
					lookupTablesRow3.APP_ENTITY_UID = Guid.Empty;
				}
				if (!lookupTable.IsLT_SORT_ORDER_ENUMNull())
				{
					lookupTablesRow3.LT_SORT_ORDER_ENUM = lookupTable.LT_SORT_ORDER_ENUM;
				}
				TryToFixUpLCIDCol(lookupTable, "LT_PRIMARY_LCID");
				lookupTablesRow3.LT_PRIMARY_LCID = (lookupTable.IsLT_PRIMARY_LCIDNull() ? language : lookupTable.LT_PRIMARY_LCID);
				lookupTablesRow3.LT_FILL_ALL_LEVELS = lookupTable.LT_FILL_ALL_LEVELS;
				lookupTableMultiLangDataSet.LookupTables.Rows.Add(lookupTablesRow3);
				break;
			}
			case DataRowState.Deleted:
				if (lookupTablesRow2 == null)
				{
					_context.Error.AddRowErrorTag(880376429u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTable, PSErrorID.GeneralItemDoesNotExist);
				}
				else
				{
					list.Add(lookupTablesRow2);
				}
				break;
			case DataRowState.Modified:
				if (lookupTablesRow2 == null)
				{
					_context.Error.AddRowErrorTag(880376430u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTable, PSErrorID.GeneralItemDoesNotExist);
					break;
				}
				if (lookupTablesRow2.LT_NAME != lookupTable.LT_NAME)
				{
					lookupTablesRow2.LT_NAME = lookupTable.LT_NAME;
				}
				if ((lookupTablesRow2.IsLT_FILL_ALL_LEVELSNull() || lookupTablesRow2.LT_FILL_ALL_LEVELS != lookupTable.LT_FILL_ALL_LEVELS) && !lookupTable.IsLT_FILL_ALL_LEVELSNull())
				{
					lookupTablesRow2.LT_FILL_ALL_LEVELS = lookupTable.LT_FILL_ALL_LEVELS;
				}
				if ((lookupTablesRow2.IsLT_SORT_ORDER_ENUMNull() || lookupTablesRow2.LT_SORT_ORDER_ENUM != lookupTable.LT_SORT_ORDER_ENUM) && !lookupTable.IsLT_SORT_ORDER_ENUMNull())
				{
					lookupTablesRow2.LT_SORT_ORDER_ENUM = lookupTable.LT_SORT_ORDER_ENUM;
				}
				if (lookupTablesRow2.LT_PRIMARY_LCID != lookupTable.LT_PRIMARY_LCID && !lookupTable.IsLT_PRIMARY_LCIDNull())
				{
					lookupTablesRow2.LT_PRIMARY_LCID = lookupTable.LT_PRIMARY_LCID;
				}
				break;
			}
		}
		lookupTableMultiLangDataSet.EnforceConstraints = false;
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree in ltds.LookupTableTrees)
		{
			if (lookupTableTree.RowState == DataRowState.Added || lookupTableTree.RowState == DataRowState.Modified)
			{
				ConvertLookupTreeRowIntoMultiLangDataSet(language, lookupTableMultiLangDataSet, lookupTableTree);
			}
		}
		foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTree2 in ltds.LookupTableTrees)
		{
			if (lookupTableTree2.RowState == DataRowState.Deleted)
			{
				ConvertLookupTreeRowIntoMultiLangDataSet(language, lookupTableMultiLangDataSet, lookupTableTree2);
			}
		}
		try
		{
			lookupTableMultiLangDataSet.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(959787873u, ULSCat.msoulscat_PS_ProjectServerGeneral, "ltds", PSErrorID.LookupTableInvalidParentStructUid);
		}
		List<LookupTableMultiLangDataSet.LookupTableMaskStructuresRow> list2 = new List<LookupTableMultiLangDataSet.LookupTableMaskStructuresRow>();
		foreach (LookupTableDataSet.LookupTableMasksRow lookupTableMask in ltds.LookupTableMasks)
		{
			int lCID = LanguageToUse(lookupTableMultiLangDataSet, lookupTableMask, language);
			Guid lT_UID;
			int lT_MASK_STRUCT_LEVEL;
			if (lookupTableMask.RowState == DataRowState.Deleted)
			{
				lT_UID = (Guid)lookupTableMask["LT_UID", DataRowVersion.Original];
				lT_MASK_STRUCT_LEVEL = (int)lookupTableMask["LT_MASK_STRUCT_LEVEL", DataRowVersion.Original];
			}
			else
			{
				lT_UID = lookupTableMask.LT_UID;
				lT_MASK_STRUCT_LEVEL = lookupTableMask.LT_MASK_STRUCT_LEVEL;
			}
			LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructuresRow = lookupTableMultiLangDataSet.LookupTableMaskStructures.FindByLT_UIDLT_MASK_STRUCT_LEVEL(lT_UID, lT_MASK_STRUCT_LEVEL);
			LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow = lookupTableMultiLangDataSet.LookupTableMaskValues.FindByLT_UIDLT_MASK_STRUCT_LEVELLCID(lT_UID, lT_MASK_STRUCT_LEVEL, lCID);
			switch (lookupTableMask.RowState)
			{
			case DataRowState.Added:
			{
				if (lookupTableMaskStructuresRow != null)
				{
					_context.Error.AddRowErrorTag(880376436u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMask, PSErrorID.LookupTableAlreadyExists);
					break;
				}
				_context.Error.FailIfFalseTag(880376437u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow == null, "The following assumption was breached: Every VALUES row has exactly one STRUCTURES parent row.");
				LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructuresRow2 = lookupTableMultiLangDataSet.LookupTableMaskStructures.NewLookupTableMaskStructuresRow();
				lookupTableMaskStructuresRow2.LT_UID = lookupTableMask.LT_UID;
				lookupTableMaskStructuresRow2.LT_MASK_STRUCT_LEVEL = lookupTableMask.LT_MASK_STRUCT_LEVEL;
				if (!lookupTableMask.IsLT_MASK_STRUCT_TYPE_ENUMNull())
				{
					lookupTableMaskStructuresRow2.LT_MASK_STRUCT_TYPE_ENUM = lookupTableMask.LT_MASK_STRUCT_TYPE_ENUM;
				}
				if (!lookupTableMask.IsLT_MASK_STRUCT_LENGTHNull())
				{
					lookupTableMaskStructuresRow2.LT_MASK_STRUCT_LENGTH = lookupTableMask.LT_MASK_STRUCT_LENGTH;
				}
				lookupTableMultiLangDataSet.LookupTableMaskStructures.Rows.Add(lookupTableMaskStructuresRow2);
				LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow2 = lookupTableMultiLangDataSet.LookupTableMaskValues.NewLookupTableMaskValuesRow();
				lookupTableMaskValuesRow2.LT_UID = lookupTableMask.LT_UID;
				lookupTableMaskValuesRow2.LT_MASK_STRUCT_LEVEL = lookupTableMask.LT_MASK_STRUCT_LEVEL;
				if (!lookupTableMask.IsLT_MASK_VALUE_SEPARATORNull())
				{
					lookupTableMaskValuesRow2.LT_MASK_VALUE_SEPARATOR = lookupTableMask.LT_MASK_VALUE_SEPARATOR;
				}
				lookupTableMaskValuesRow2.LCID = lCID;
				lookupTableMultiLangDataSet.LookupTableMaskValues.Rows.Add(lookupTableMaskValuesRow2);
				break;
			}
			case DataRowState.Deleted:
				if (lookupTableMaskStructuresRow == null)
				{
					_context.Error.AddRowErrorTag(880376438u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMask, PSErrorID.GeneralItemDoesNotExist);
				}
				else
				{
					list2.Add(lookupTableMaskStructuresRow);
				}
				break;
			case DataRowState.Modified:
				if (lookupTableMaskStructuresRow == null)
				{
					_context.Error.AddRowErrorTag(880376439u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMask, PSErrorID.GeneralItemDoesNotExist);
					break;
				}
				_context.Error.FailIfFalseTag(880376440u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow != null, "If this fails, the following assumption has been broken: For every combination of STRUCTURES row and LANGUAGES row there must be a corresponding VALUES row.  Perhaps customer has been messing with Lookup Tables in DB.  ");
				if ((lookupTableMaskStructuresRow.IsLT_MASK_STRUCT_TYPE_ENUMNull() || lookupTableMaskStructuresRow.LT_MASK_STRUCT_TYPE_ENUM != lookupTableMask.LT_MASK_STRUCT_TYPE_ENUM) && !lookupTableMask.IsLT_MASK_STRUCT_TYPE_ENUMNull())
				{
					lookupTableMaskStructuresRow.LT_MASK_STRUCT_TYPE_ENUM = lookupTableMask.LT_MASK_STRUCT_TYPE_ENUM;
				}
				if ((lookupTableMaskStructuresRow.IsLT_MASK_STRUCT_LENGTHNull() || lookupTableMaskStructuresRow.LT_MASK_STRUCT_LENGTH != lookupTableMask.LT_MASK_STRUCT_LENGTH) && !lookupTableMask.IsLT_MASK_STRUCT_LENGTHNull())
				{
					lookupTableMaskStructuresRow.LT_MASK_STRUCT_LENGTH = lookupTableMask.LT_MASK_STRUCT_LENGTH;
				}
				if (lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR != lookupTableMask.LT_MASK_VALUE_SEPARATOR && !lookupTableMask.IsLT_MASK_VALUE_SEPARATORNull())
				{
					lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR = lookupTableMask.LT_MASK_VALUE_SEPARATOR;
				}
				break;
			}
		}
		foreach (LookupTableMultiLangDataSet.LookupTableMaskStructuresRow item in list2)
		{
			item.Delete();
		}
		foreach (LookupTableMultiLangDataSet.LookupTablesRow item2 in list)
		{
			item2.Delete();
		}
		if (!_context.Error.HasErrors)
		{
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)(flag ? 195 : 197), (ProjectEntity)10);
			ModifyLookupTables(lookupTableMultiLangDataSet, validateOnly, autoCheckIn);
		}
		if (_context.Error.HasErrors)
		{
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTables, ltds.LookupTables);
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTableLanguages, ltds.LookupTables);
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTableStructures, ltds.LookupTableTrees);
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTableValues, ltds.LookupTableTrees);
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTableMaskStructures, ltds.LookupTableMasks);
			MapErrorsBetweenTables(lookupTableMultiLangDataSet.LookupTableMaskValues, ltds.LookupTableMasks);
		}
	}

	private void ConvertLookupTreeRowIntoMultiLangDataSet(int language, LookupTableMultiLangDataSet mlDS, LookupTableDataSet.LookupTableTreesRow row)
	{
		int lCID = LanguageToUse(mlDS, row, language);
		Guid lT_STRUCT_UID = (Guid)((row.RowState == DataRowState.Deleted) ? row["LT_STRUCT_UID", DataRowVersion.Original] : ((object)row.LT_STRUCT_UID));
		string filterExpression = "LT_STRUCT_UID = '" + lT_STRUCT_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'";
		LookupTableMultiLangDataSet.LookupTableStructuresRow[] array = (LookupTableMultiLangDataSet.LookupTableStructuresRow[])mlDS.LookupTableStructures.Select(filterExpression, "", DataViewRowState.OriginalRows);
		LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = null;
		if (array.Length > 0)
		{
			lookupTableStructuresRow = array[0];
		}
		LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = mlDS.LookupTableValues.FindByLT_STRUCT_UIDLCID(lT_STRUCT_UID, lCID);
		switch (row.RowState)
		{
		case DataRowState.Added:
		{
			if (lookupTableStructuresRow != null)
			{
				_context.Error.AddRowErrorTag(880376431u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableAlreadyExists);
				break;
			}
			_context.Error.FailIfFalseTag(880376432u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow == null, "The following assumption was breached: Every VALUES row has exactly one STRUCTURES parent row.");
			LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow2 = mlDS.LookupTableStructures.NewLookupTableStructuresRow();
			lookupTableStructuresRow2.LT_STRUCT_UID = row.LT_STRUCT_UID;
			lookupTableStructuresRow2.LT_UID = row.LT_UID;
			if (!row.IsLT_PARENT_STRUCT_UIDNull())
			{
				lookupTableStructuresRow2.LT_PARENT_STRUCT_UID = row.LT_PARENT_STRUCT_UID;
			}
			if (!row.IsLT_STRUCT_COOKIENull())
			{
				lookupTableStructuresRow2.LT_STRUCT_COOKIE = row.LT_STRUCT_COOKIE;
			}
			if (mlDS.LookupTableStructures.Columns.Contains("APP_ENTITY_UID") && row.Table.Columns.Contains("APP_ENTITY_UID") && !row.IsAPP_ENTITY_UIDNull())
			{
				lookupTableStructuresRow2.APP_ENTITY_UID = row.APP_ENTITY_UID;
			}
			else
			{
				lookupTableStructuresRow2.APP_ENTITY_UID = Guid.Empty;
			}
			mlDS.LookupTableStructures.Rows.Add(lookupTableStructuresRow2);
			LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow2 = mlDS.LookupTableValues.NewLookupTableValuesRow();
			lookupTableValuesRow2.LT_STRUCT_UID = row.LT_STRUCT_UID;
			lookupTableValuesRow2.LCID = lCID;
			lookupTableValuesRow2.LT_UID = row.LT_UID;
			TransferValues(row, lookupTableValuesRow2);
			if (!row.IsLT_VALUE_DESCNull())
			{
				lookupTableValuesRow2.LT_VALUE_DESC = row.LT_VALUE_DESC;
			}
			if (!row.IsLT_VALUE_SORT_INDEXNull())
			{
				lookupTableValuesRow2.LT_VALUE_SORT_INDEX = row.LT_VALUE_SORT_INDEX;
			}
			if (!row.IsLT_VALUE_LOCALIZED_COOKIENull())
			{
				lookupTableValuesRow2.LT_VALUE_LOCALIZED_COOKIE = row.LT_VALUE_LOCALIZED_COOKIE;
			}
			mlDS.LookupTableValues.Rows.Add(lookupTableValuesRow2);
			break;
		}
		case DataRowState.Deleted:
			if (lookupTableStructuresRow == null)
			{
				_context.Error.AddRowErrorTag(880376433u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralItemDoesNotExist);
			}
			else
			{
				lookupTableStructuresRow.Delete();
			}
			break;
		case DataRowState.Modified:
			if (lookupTableStructuresRow == null)
			{
				_context.Error.AddRowErrorTag(880376434u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.GeneralItemDoesNotExist);
				break;
			}
			_context.Error.FailIfFalseTag(880376435u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow != null, "If this fails, the following assumption has been broken: For every combination of STRUCTURES row and LANGUAGES row there must be a corresponding VALUES row.  Perhaps customer has been messing with Lookup Tables in DB.  ");
			if (!row.IsLT_PARENT_STRUCT_UIDNull())
			{
				if (lookupTableStructuresRow.IsLT_PARENT_STRUCT_UIDNull() || lookupTableStructuresRow.LT_PARENT_STRUCT_UID != row.LT_PARENT_STRUCT_UID)
				{
					lookupTableStructuresRow.LT_PARENT_STRUCT_UID = row.LT_PARENT_STRUCT_UID;
				}
			}
			else
			{
				lookupTableStructuresRow.SetLT_PARENT_STRUCT_UIDNull();
			}
			if ((lookupTableStructuresRow.IsLT_STRUCT_COOKIENull() || lookupTableStructuresRow.LT_STRUCT_COOKIE != row.LT_STRUCT_COOKIE) && !row.IsLT_STRUCT_COOKIENull())
			{
				lookupTableStructuresRow.LT_STRUCT_COOKIE = row.LT_STRUCT_COOKIE;
			}
			TransferValues(row, lookupTableValuesRow);
			if ((lookupTableValuesRow.IsLT_VALUE_DESCNull() || lookupTableValuesRow.LT_VALUE_DESC != row.LT_VALUE_DESC) && !row.IsLT_VALUE_DESCNull())
			{
				lookupTableValuesRow.LT_VALUE_DESC = row.LT_VALUE_DESC;
			}
			if ((lookupTableValuesRow.IsLT_VALUE_SORT_INDEXNull() || lookupTableValuesRow.LT_VALUE_SORT_INDEX != row.LT_VALUE_SORT_INDEX) && !row.IsLT_VALUE_SORT_INDEXNull())
			{
				lookupTableValuesRow.LT_VALUE_SORT_INDEX = row.LT_VALUE_SORT_INDEX;
			}
			if ((lookupTableValuesRow.IsLT_VALUE_LOCALIZED_COOKIENull() || lookupTableValuesRow.LT_VALUE_LOCALIZED_COOKIE != row.LT_VALUE_LOCALIZED_COOKIE) && !row.IsLT_VALUE_LOCALIZED_COOKIENull())
			{
				lookupTableValuesRow.LT_VALUE_LOCALIZED_COOKIE = row.LT_VALUE_LOCALIZED_COOKIE;
			}
			break;
		}
	}

	private static void TransferValues(DataRow from, DataRow to)
	{
		if (!from.IsNull("LT_VALUE_DUR"))
		{
			to["LT_VALUE_DUR"] = from["LT_VALUE_DUR"];
		}
		if (!from.IsNull("LT_VALUE_DUR_FMT"))
		{
			to["LT_VALUE_DUR_FMT"] = from["LT_VALUE_DUR_FMT"];
		}
		if (!from.IsNull("LT_VALUE_NUM"))
		{
			to["LT_VALUE_NUM"] = from["LT_VALUE_NUM"];
		}
		if (!from.IsNull("LT_VALUE_DATE"))
		{
			to["LT_VALUE_DATE"] = from["LT_VALUE_DATE"];
		}
		if (!from.IsNull("LT_VALUE_TEXT"))
		{
			to["LT_VALUE_TEXT"] = from["LT_VALUE_TEXT"].ToString().Trim();
		}
		if (!from.IsNull("LT_VALUE_PHONETIC"))
		{
			to["LT_VALUE_PHONETIC"] = from["LT_VALUE_PHONETIC"];
		}
		if (from.Table.Columns.Contains("LT_VALUE_DEFAULT_WEIGHT") && to.Table.Columns.Contains("LT_VALUE_DEFAULT_WEIGHT") && !from.IsNull("LT_VALUE_DEFAULT_WEIGHT"))
		{
			to["LT_VALUE_DEFAULT_WEIGHT"] = from["LT_VALUE_DEFAULT_WEIGHT"];
		}
		if (from.Table.Columns.Contains("LT_VALUE_DEFAULT_BACK_COLOR") && to.Table.Columns.Contains("LT_VALUE_DEFAULT_BACK_COLOR") && !from.IsNull("LT_VALUE_DEFAULT_BACK_COLOR"))
		{
			to["LT_VALUE_DEFAULT_BACK_COLOR"] = from["LT_VALUE_DEFAULT_BACK_COLOR"];
		}
		if (from.Table.Columns.Contains("LT_VALUE_DEFAULT_FORE_COLOR") && to.Table.Columns.Contains("LT_VALUE_DEFAULT_FORE_COLOR") && !from.IsNull("LT_VALUE_DEFAULT_FORE_COLOR"))
		{
			to["LT_VALUE_DEFAULT_FORE_COLOR"] = from["LT_VALUE_DEFAULT_FORE_COLOR"];
		}
	}

	public DataSet AcquireNextRevisionCounter(string lookupTables)
	{
		return _context.Dal.LookupTable.AcquireNextRevisionCounter(lookupTables);
	}

	public void SetCurrentResourceRevisionCounter(DataTable currentRevisionCounterTable)
	{
		_context.Dal.LookupTable.WriteCurrentRevisionCounter(currentRevisionCounterTable);
	}

	private DataSet AddRevisionCounterInfoToLTTables(LookupTableMultiLangDataSet ltds)
	{
		int ordinal = ltds.LookupTables.Columns["LT_UID"].Ordinal;
		int ordinal2 = ltds.LookupTableMaskStructures.Columns["LT_UID"].Ordinal;
		int ordinal3 = ltds.LookupTableMaskValues.Columns["LT_UID"].Ordinal;
		int ordinal4 = ltds.LookupTableStructures.Columns["LT_UID"].Ordinal;
		int ordinal5 = ltds.LookupTableValues.Columns["LT_UID"].Ordinal;
		int ordinal6 = ltds.LookupTableLanguages.Columns["LT_UID"].Ordinal;
		Hashtable hashtable = new Hashtable();
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTables, ordinal);
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTableMaskStructures, ordinal2);
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTableMaskValues, ordinal3);
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTableStructures, ordinal4);
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTableValues, ordinal5);
		RevisionCounters.AddGuidsToHashTable(hashtable, ltds.LookupTableLanguages, ordinal6);
		DataSet dataSet = AcquireNextRevisionCounter(PSDBUtility.GuidArrayToCommaDelimitedString(hashtable));
		DataTable dataTable = null;
		if (dataSet.Tables.Count > 0)
		{
			dataTable = dataSet.Tables[0];
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		}
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTables, dataTable, ordinal);
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTableMaskStructures, dataTable, ordinal2);
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTableMaskValues, dataTable, ordinal3);
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTableStructures, dataTable, ordinal4);
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTableValues, dataTable, ordinal5);
		RevisionCounters.MergeRevisionCounterDataSet(ltds.LookupTableLanguages, dataTable, ordinal6);
		RevisionCounters.RemoveDeletedElementsFromRevsionCounterDataset(dataTable, ltds.LookupTables, ordinal);
		return dataSet;
	}

	private static int LanguageToUse(LookupTableMultiLangDataSet mlDS, DataRow row, int language)
	{
		Guid lT_UID = (Guid)((row.RowState == DataRowState.Deleted) ? row["LT_UID", DataRowVersion.Original] : row["LT_UID"]);
		LookupTableMultiLangDataSet.LookupTableLanguagesRow lookupTableLanguagesRow = null;
		if (language > 0)
		{
			lookupTableLanguagesRow = mlDS.LookupTableLanguages.FindByLT_UIDLCID(lT_UID, language);
		}
		if (lookupTableLanguagesRow != null)
		{
			return language;
		}
		return mlDS.LookupTables.FindByLT_UID(lT_UID).LT_PRIMARY_LCID;
	}

	private void MapErrorsBetweenTables(DataTable fromTable, DataTable toTable)
	{
		XmlNode rowErrorsXml = _context.Error.GetRowErrorsXml(fromTable);
		if (rowErrorsXml == null)
		{
			return;
		}
		foreach (XmlNode childNode in rowErrorsXml.ChildNodes)
		{
			DataRow dataRow = FindRowByAttributes(toTable, childNode);
			DataRow dataRow2 = FindRowByAttributes(fromTable, childNode);
			_context.Error.FailIfFalseTag(880376441u, ULSCat.msoulscat_PS_ProjectServerGeneral, dataRow == null == (dataRow2 == null));
			if (dataRow == null)
			{
				continue;
			}
			foreach (XmlElement childNode2 in childNode.ChildNodes)
			{
				_context.Error.AddRowErrorTag(880376442u, ULSCat.msoulscat_PS_ProjectServerGeneral, dataRow, (PSErrorID)int.Parse(childNode2.Attributes["id"].Value), _context.Error.ExtractAttributeValues(childNode2));
			}
			_context.Error.ClearRowErrors(dataRow2);
		}
	}

	private DataRow FindRowByAttributes(DataTable t, XmlNode rowNode)
	{
		StringBuilder stringBuilder = new StringBuilder("");
		DataColumn[] primaryKey = t.PrimaryKey;
		foreach (DataColumn dataColumn in primaryKey)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.Append(dataColumn.ColumnName);
			stringBuilder.Append(" = ");
			if (dataColumn.DataType != typeof(int))
			{
				stringBuilder.Append("'");
			}
			stringBuilder.Append(rowNode.Attributes[dataColumn.ColumnName].Value);
			if (dataColumn.DataType != typeof(int))
			{
				stringBuilder.Append("'");
			}
		}
		DataRow[] array = t.Select(stringBuilder.ToString());
		if (array == null || array.Length == 0)
		{
			return null;
		}
		_context.Error.FailIfFalseTag(880422960u, ULSCat.msoulscat_PS_ProjectServerGeneral, array.Length == 1);
		return array[0];
	}

	private void WriteLookupTableInfoToDB(LookupTableMultiLangDataSet ltds, DataSet dsRevisionCounter)
	{
		_context.Dal.LookupTable.WriteLookupTablesViaADONET((LookupTableMultiLangDataSet)ltds.GetChanges());
		RevisionCounters.PrepareToSetCurrentRevCounter(dsRevisionCounter.Tables[0], "LT_CURRENT_REV_COUNTER", "LT_CURRENT_REV_RANK");
		SetCurrentResourceRevisionCounter(dsRevisionCounter.Tables[0]);
		Dictionary<Guid, ReportingChangeType> reportingMessages = GetReportingMessages(ltds);
		SendReportingMessages(reportingMessages);
	}

	private static Dictionary<Guid, ReportingChangeType> GetReportingMessages(LookupTableMultiLangDataSet ltds)
	{
		Dictionary<Guid, ReportingChangeType> dictionary = new Dictionary<Guid, ReportingChangeType>();
		foreach (LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructure in ltds.LookupTableMaskStructures)
		{
			Guid ltUid = ((lookupTableMaskStructure.RowState != DataRowState.Deleted) ? lookupTableMaskStructure.LT_UID : ((Guid)lookupTableMaskStructure["LT_UID", DataRowVersion.Original]));
			AddReportingMessage(dictionary, ltUid, ReportingChangeType.Alter);
		}
		foreach (LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValue in ltds.LookupTableMaskValues)
		{
			Guid ltUid2 = ((lookupTableMaskValue.RowState != DataRowState.Deleted) ? lookupTableMaskValue.LT_UID : ((Guid)lookupTableMaskValue["LT_UID", DataRowVersion.Original]));
			AddReportingMessage(dictionary, ltUid2, ReportingChangeType.Alter);
		}
		foreach (LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructure in ltds.LookupTableStructures)
		{
			Guid ltUid3 = ((lookupTableStructure.RowState != DataRowState.Deleted) ? lookupTableStructure.LT_UID : ((Guid)lookupTableStructure["LT_UID", DataRowVersion.Original]));
			AddReportingMessage(dictionary, ltUid3, ReportingChangeType.Alter);
		}
		foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValue in ltds.LookupTableValues)
		{
			Guid ltUid4 = ((lookupTableValue.RowState != DataRowState.Deleted) ? lookupTableValue.LT_UID : ((Guid)lookupTableValue["LT_UID", DataRowVersion.Original]));
			AddReportingMessage(dictionary, ltUid4, ReportingChangeType.Alter);
		}
		foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in ltds.LookupTables)
		{
			if (lookupTable.RowState == DataRowState.Modified || lookupTable.RowState == DataRowState.Added)
			{
				AddReportingMessage(dictionary, lookupTable.LT_UID, ReportingChangeType.Alter);
			}
			else if (lookupTable.RowState == DataRowState.Deleted)
			{
				AddReportingMessage(dictionary, (Guid)lookupTable["LT_UID", DataRowVersion.Original], ReportingChangeType.Delete);
			}
		}
		return dictionary;
	}

	private static void AddReportingMessage(Dictionary<Guid, ReportingChangeType> reportingMessages, Guid ltUid, ReportingChangeType changeType)
	{
		if (!reportingMessages.ContainsKey(ltUid))
		{
			reportingMessages.Add(ltUid, changeType);
		}
		else if (changeType == ReportingChangeType.Delete && reportingMessages[ltUid] != ReportingChangeType.Delete)
		{
			reportingMessages[ltUid] = ReportingChangeType.Delete;
		}
	}

	private void SendReportingMessages(Dictionary<Guid, ReportingChangeType> reportingMessages)
	{
		Dictionary<Guid, ReportingChangeType>.Enumerator enumerator = reportingMessages.GetEnumerator();
		while (enumerator.MoveNext())
		{
			QueueSystem.SendReportingLookupTableChange(_context, enumerator.Current.Key, enumerator.Current.Value, ReportingLookupTableChange.All);
		}
	}

	private static void DeleteValuesFromLookupTableDataSet(LookupTableMultiLangDataSet ltds)
	{
		int num = ltds.LookupTableMaskValues.Count - 1;
		for (int num2 = num; num2 >= 0; num2--)
		{
			LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow = ltds.LookupTableMaskValues[num2];
			lookupTableMaskValuesRow.Delete();
		}
		int num3 = ltds.LookupTableMaskStructures.Count - 1;
		for (int num4 = num3; num4 >= 0; num4--)
		{
			LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructuresRow = ltds.LookupTableMaskStructures[num4];
			lookupTableMaskStructuresRow.Delete();
		}
		int num5 = ltds.LookupTableValues.Count - 1;
		for (int num6 = num5; num6 >= 0; num6--)
		{
			LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = ltds.LookupTableValues[num6];
			lookupTableValuesRow.Delete();
		}
		int num7 = ltds.LookupTableStructures.Count - 1;
		for (int num8 = num7; num8 >= 0; num8--)
		{
			LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow = ltds.LookupTableStructures[num8];
			lookupTableStructuresRow.Delete();
		}
		int num9 = ltds.LookupTableLanguages.Count - 1;
		for (int num10 = num9; num10 >= 0; num10--)
		{
			LookupTableMultiLangDataSet.LookupTableLanguagesRow lookupTableLanguagesRow = ltds.LookupTableLanguages[num10];
			lookupTableLanguagesRow.Delete();
		}
		int num11 = ltds.LookupTables.Count - 1;
		for (int num12 = num11; num12 >= 0; num12--)
		{
			LookupTableMultiLangDataSet.LookupTablesRow lookupTablesRow = ltds.LookupTables[num12];
			lookupTablesRow.Delete();
		}
	}

	private void ModifyLookupTables(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn)
	{
		ValidateLookupTables_Optimizer(ltds);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ServerEventManager serverEventManager = null;
		LookupTableEventManager.StorePostMethodsToFire storePostMethodsToFire = null;
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		Hashtable hashtable4 = new Hashtable();
		PSDBUtility.ExtractColumnFromDataTablesIntoArrayLists(new Hashtable[1] { hashtable3 }, new Hashtable[2] { hashtable2, hashtable }, new Hashtable[2] { hashtable, hashtable4 }, new Hashtable[2] { hashtable2, hashtable }, "LT_UID", ltds.LookupTables);
		Guid[] array = null;
		if (hashtable.Count > 0)
		{
			array = new Guid[hashtable.Count];
			hashtable.Keys.CopyTo(array, 0);
		}
		Guid[] array2 = null;
		Guid[] array3 = null;
		if (autoCheckIn && hashtable2.Count > 0)
		{
			array2 = new Guid[hashtable2.Count];
			hashtable2.Keys.CopyTo(array2, 0);
		}
		else if (!autoCheckIn && hashtable3.Count > 0)
		{
			array3 = new Guid[hashtable3.Count];
			hashtable3.Keys.CopyTo(array3, 0);
		}
		VerifyCheckedOutLookupTables(array);
		if (_context.Error.HasErrors)
		{
			return;
		}
		Guid[] array4 = new Guid[0];
		if (hashtable4.Count > 0)
		{
			array4 = new Guid[hashtable4.Count];
			hashtable4.Keys.CopyTo(array4, 0);
			ReadCustomFieldsDependingOnLookupTables(array4);
			if (_context.Error.HasErrors)
			{
				return;
			}
		}
		CheckLookupTables(ltds);
		if (!_context.Error.HasErrors && !validateOnly)
		{
			serverEventManager = ServerEventManager.GetServerEventManager(_context);
			bool fireCreateEvent = hashtable3.Count > 0;
			bool fireUpdateEvent = hashtable2.Count > 0;
			storePostMethodsToFire = HandlePreEventThrowing(serverEventManager, ltds, fireCreateEvent, fireUpdateEvent, array4, out var retPreEventArgs);
			if (_context.Error.HasErrors || retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel))
			{
				_context.Error.SendTraceTag(2154654u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Pre Event throwing has errors. Context has Errors: {0} PreEvent args Cancel:{1}", _context.Error.HasErrors, retPreEventArgs.Exists((IPreEventArgs parg) => parg.Cancel));
				return;
			}
		}
		LookupTableMultiLangDataSet ltds2 = (LookupTableMultiLangDataSet)ltds.Copy();
		DataSet dsRevisionCounter = AddRevisionCounterInfoToLTTables(ltds2);
		if (!_context.Error.HasErrors && !validateOnly)
		{
			try
			{
				WriteLookupTableInfoToDB(ltds2, dsRevisionCounter);
			}
			catch (SqlException exception)
			{
				if (!exception.IsPrimaryKeyException())
				{
					throw;
				}
				VerifyCheckedOutLookupTables(array);
				if (!_context.Error.HasErrors)
				{
					CheckLookupTables(ltds);
				}
				_context.Error.FailIfFalseTag(946105955u, ULSCat.msoulscat_PS_ProjectServerGeneral, _context.Error.HasErrors);
			}
		}
		if (!_context.Error.HasErrors && serverEventManager != null)
		{
			storePostMethodsToFire?.FireAllStoredPostMethods();
		}
		if (!_context.Error.HasErrors && !validateOnly)
		{
			if (autoCheckIn)
			{
				base.CheckInLookupTables(array2, force: false);
			}
			else
			{
				base.CheckOutLookupTables(array3);
			}
		}
	}

	private LookupTableEventManager.StorePostMethodsToFire HandlePreEventThrowing(ServerEventManager sem, LookupTableMultiLangDataSet ltds, bool fireCreateEvent, bool fireUpdateEvent, Guid[] ltToDelete, out List<IPreEventArgs> retPreEventArgs)
	{
		LookupTableEventManager.StorePostMethodsToFire storePostMethodsToFire = new LookupTableEventManager.StorePostMethodsToFire(_context, sem.LookupTable);
		retPreEventArgs = new List<IPreEventArgs>();
		if (fireCreateEvent)
		{
			LookupTablePreEventArgs e = new LookupTablePreEventArgs(ltds);
			storePostMethodsToFire.AddPostMethod(LookupTableEventManager.LookupTablePostEventMethods.FireCreated, e);
			retPreEventArgs.Add(sem.LookupTable.FireCreating(_context, e));
		}
		if (fireUpdateEvent)
		{
			LookupTablePreEventArgs e2 = new LookupTablePreEventArgs(ltds);
			storePostMethodsToFire.AddPostMethod(LookupTableEventManager.LookupTablePostEventMethods.FireUpdated, e2);
			retPreEventArgs.Add(sem.LookupTable.FireUpdating(_context, e2));
		}
		if (ltToDelete != null && ltToDelete.Length > 0)
		{
			LookupTableDeletePreEventArgs e3 = new LookupTableDeletePreEventArgs(ltToDelete);
			storePostMethodsToFire.AddPostMethod(LookupTableEventManager.LookupTablePostEventMethods.FireDeleted, e3);
			retPreEventArgs.Add(sem.LookupTable.FireDeleting(_context, e3));
		}
		return storePostMethodsToFire;
	}

	public static object GetValue(LookupTableMultiLangDataSet.LookupTableValuesRow row)
	{
		if (!row.IsLT_VALUE_DURNull())
		{
			return row.LT_VALUE_DUR;
		}
		if (!row.IsLT_VALUE_NUMNull())
		{
			return row.LT_VALUE_NUM;
		}
		if (!row.IsLT_VALUE_DATENull())
		{
			return row.LT_VALUE_DATE;
		}
		if (!row.IsLT_VALUE_TEXTNull())
		{
			return row.LT_VALUE_TEXT;
		}
		return null;
	}

	private void ReadCustomFieldsDependingOnLookupTables(Guid[] ltUidList)
	{
		CustomFieldDataSet customFieldDataSet = _context.Dal.LookupTable.ReadCustomFieldsDependingOnLookupTables(ltUidList.ToSet());
		if (customFieldDataSet == null || customFieldDataSet.CustomFields.Rows.Count <= 0)
		{
			return;
		}
		foreach (CustomFieldDataSet.CustomFieldsRow customField in customFieldDataSet.CustomFields)
		{
			_context.Error.AddArrayItemErrorTag(880422961u, ULSCat.msoulscat_PS_ProjectServerGeneral, customField.MD_LOOKUP_TABLE_UID, string.Empty, PSErrorID.LookupTableCannotDeleteLTWithDependantCustomField);
		}
	}

	private void CheckLookupTables(LookupTableMultiLangDataSet ltds)
	{
		Const.AddLookupTableMultiLangDataSetWorkingColumns(ltds);
		ValidateMainRow(ltds);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ValidateLanguages(ltds);
		if (_context.Error.HasErrors)
		{
			return;
		}
		FillInValuesForAllLCIDs(ltds);
		if (!_context.Error.HasErrors)
		{
			ValidateCodeMasks(ltds);
			if (!_context.Error.HasErrors)
			{
				CheckValidAndSort(ltds);
			}
		}
	}

	private void ValidateMainRow(LookupTableMultiLangDataSet ltds)
	{
		Hashtable hashtable = new Hashtable();
		foreach (LookupTableMultiLangDataSet.LookupTablesRow row in ltds.LookupTables.Rows)
		{
			if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			TryToFixUpLCIDCol(row, "LT_PRIMARY_LCID");
			if (row.LT_UID.Equals(Guid.Empty))
			{
				_context.Error.AddRowErrorTag(896825700u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableInvalidUID);
			}
			if (row.RowState == DataRowState.Added && _context.Dal.LookupTable.LtUidIsInShadowTable(row.LT_UID))
			{
				_context.Error.AddRowErrorTag(930112115u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, "LT_UID", PSErrorID.LookupTableInvalidUID, null);
			}
			if (row.LT_SORT_ORDER_ENUM != 1 && row.LT_SORT_ORDER_ENUM != 2 && row.LT_SORT_ORDER_ENUM != 0)
			{
				_context.Error.AddRowErrorTag(880422962u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableSortOrderTypeInvalid);
			}
			row.LT_NAME = row.LT_NAME.Trim();
			if (!Validate.CheckLookupTableName(row.LT_NAME))
			{
				_context.Error.AddRowErrorTag(880422963u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableInvalidName);
			}
			else if (hashtable.ContainsKey(row.LT_NAME.ToLowerInvariant()))
			{
				_context.Error.AddRowErrorTag(880422964u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableDuplicateName);
			}
			else
			{
				hashtable.Add(row.LT_NAME.ToLowerInvariant(), row);
			}
			LookupTableMultiLangDataSet lookupTableMultiLangDataSet = _context.Dal.LookupTable.ReadLookupTableUidFromName(row.LT_NAME);
			foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in lookupTableMultiLangDataSet.LookupTables)
			{
				if (lookupTable.LT_UID != row.LT_UID)
				{
					_context.Error.AddRowErrorTag(880422965u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableDuplicateName);
				}
			}
		}
	}

	private void ValidateCodeMaskLevel(LookupTableMultiLangDataSet ltds, LookupTableMultiLangDataSet.LookupTablesRow ltRow, LookupTableMultiLangDataSet.LookupTableMaskStructuresRow maskLevel, int intendedLevel)
	{
		if (maskLevel.LT_MASK_STRUCT_LEVEL > 255)
		{
			_context.Error.AddRowErrorTag(880422966u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskHasTooManyValues);
		}
		else if (maskLevel.LT_MASK_STRUCT_LEVEL < 1)
		{
			_context.Error.AddRowErrorTag(880422967u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskLevelMustBeOneOrMore);
		}
		else if (maskLevel.LT_MASK_STRUCT_LEVEL > intendedLevel)
		{
			_context.Error.AddRowErrorTag(880422968u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskHasGaps);
		}
		if (maskLevel.IsLT_MASK_STRUCT_TYPE_ENUMNull() || !Enum.IsDefined(typeof(LookupTables.MaskSequence), (int)maskLevel.LT_MASK_STRUCT_TYPE_ENUM))
		{
			_context.Error.AddRowErrorTag(880422969u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskSequenceTypeInvalid);
			return;
		}
		bool flag;
		if (LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)maskLevel.LT_MASK_STRUCT_TYPE_ENUM))
		{
			flag = false;
			if (maskLevel.HasVersion(DataRowVersion.Original) && !LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)(byte)maskLevel["LT_MASK_STRUCT_TYPE_ENUM", DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(880423009u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableCannotChangeTypeOnceCreated);
			}
		}
		else
		{
			flag = true;
			if (1 < intendedLevel)
			{
				_context.Error.AddRowErrorTag(880423010u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskSequenceTypeLimitedToOneLevelDeep);
			}
			if (maskLevel.HasVersion(DataRowVersion.Original) && !maskLevel["LT_MASK_STRUCT_TYPE_ENUM", DataRowVersion.Current].Equals(maskLevel["LT_MASK_STRUCT_TYPE_ENUM", DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(880423011u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableCannotChangeTypeOnceCreated);
			}
		}
		if (flag && maskLevel.LT_MASK_STRUCT_LENGTH != 0)
		{
			_context.Error.AddRowErrorTag(880423012u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskSequenceRequiresAnyLength);
			return;
		}
		bool flag2 = false;
		bool flag3 = true;
		bool flag4 = false;
		char obj = new Project(_context).ReadServerListSeparator();
		LookupTableMultiLangDataSet.LookupTableMaskValuesRow[] lookupTableMaskValuesRows = maskLevel.GetLookupTableMaskValuesRows();
		foreach (LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow in lookupTableMaskValuesRows)
		{
			if (lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR.Length > 3)
			{
				_context.Error.AddRowErrorTag(880423013u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow, PSErrorID.LookupTableMaskSeparatorTooLong);
				continue;
			}
			if (flag3)
			{
				flag2 = 0 == lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR.Length;
				flag3 = false;
			}
			if (!flag3 && flag2 != (lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR.Length == 0))
			{
				_context.Error.AddRowErrorTag(880423014u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow, PSErrorID.LookupTableMaskLevelMustBeBlankAcrossLCIDs);
			}
			else
			{
				for (int j = 0; j < lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR.Length; j++)
				{
					if (char.IsLetterOrDigit(lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR, j) || lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR[j].Equals(' '))
					{
						_context.Error.AddRowErrorTag(880423015u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow, PSErrorID.LookupTableMaskSeparatorInvalid);
						break;
					}
					if (lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR[j].Equals(obj))
					{
						_context.Error.AddRowErrorTag(926317113u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskValuesRow, PSErrorID.LookupTableMaskSeparatorInvalid);
						break;
					}
				}
			}
			if (!_context.Error.HasErrors)
			{
				int num = lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR.Length + maskLevel.LT_MASK_STRUCT_LENGTH;
				if (intendedLevel == 1)
				{
					lookupTableMaskValuesRow["CumulativeLength"] = num;
				}
				else
				{
					LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow2 = ltds.LookupTableMaskValues.FindByLT_UIDLT_MASK_STRUCT_LEVELLCID(lookupTableMaskValuesRow.LT_UID, intendedLevel - 1, lookupTableMaskValuesRow.LCID);
					lookupTableMaskValuesRow["CumulativeLength"] = (int)lookupTableMaskValuesRow2["CumulativeLength"] + num;
				}
				if ((int)lookupTableMaskValuesRow["CumulativeLength"] > 255)
				{
					_context.Error.AddRowErrorTag(880423016u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskSequenceLengthInvalid);
					flag4 = true;
				}
			}
		}
		if (maskLevel.LT_MASK_STRUCT_LENGTH == 0)
		{
			if (flag2 && intendedLevel != ltRow.GetLookupTableMaskStructuresRows().Length)
			{
				_context.Error.AddRowErrorTag(880423017u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskBlankSeparatorInvalidAfterAnyLengthSequence);
			}
		}
		else if (!flag4 && (maskLevel.LT_MASK_STRUCT_LENGTH < 1 || 255 < maskLevel.LT_MASK_STRUCT_LENGTH))
		{
			_context.Error.AddRowErrorTag(880423018u, ULSCat.msoulscat_PS_ProjectServerGeneral, maskLevel, PSErrorID.LookupTableMaskSequenceLengthInvalid);
		}
	}

	private void ValidateCodeMasks(LookupTableMultiLangDataSet ltds)
	{
		foreach (LookupTableMultiLangDataSet.LookupTablesRow row in ltds.LookupTables.Rows)
		{
			if (row.RowState != DataRowState.Deleted)
			{
				LookupTableMultiLangDataSet.LookupTableMaskStructuresRow[] array = (LookupTableMultiLangDataSet.LookupTableMaskStructuresRow[])ltds.LookupTableMaskStructures.Select(string.Concat("LT_UID = '", row.LT_UID, "'"), "LT_MASK_STRUCT_LEVEL ASC");
				if (array.Length <= 0)
				{
					_context.Error.AddRowErrorTag(880423019u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableMaskNotDefined);
				}
				for (int i = 0; i < array.Length; i++)
				{
					ValidateCodeMaskLevel(ltds, row, array[i], i + 1);
				}
			}
		}
	}

	private void ValidateLanguages(LookupTableMultiLangDataSet ltds)
	{
		foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in ltds.LookupTables)
		{
			if (lookupTable.RowState == DataRowState.Deleted)
			{
				continue;
			}
			bool flag = false;
			LookupTableMultiLangDataSet.LookupTableLanguagesRow[] lookupTableLanguagesRows = lookupTable.GetLookupTableLanguagesRows();
			foreach (LookupTableMultiLangDataSet.LookupTableLanguagesRow lookupTableLanguagesRow in lookupTableLanguagesRows)
			{
				if (TryToFixUpLCIDCol(lookupTableLanguagesRow, "LCID") && lookupTableLanguagesRow.LCID == lookupTable.LT_PRIMARY_LCID)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ltds.LookupTableLanguages.AddLookupTableLanguagesRow(lookupTable, lookupTable.LT_PRIMARY_LCID);
			}
		}
	}

	private void FillInValuesForAllLCIDs(LookupTableMultiLangDataSet ltds)
	{
		foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in ltds.LookupTables)
		{
			if (lookupTable.RowState == DataRowState.Deleted)
			{
				continue;
			}
			int lT_PRIMARY_LCID = lookupTable.LT_PRIMARY_LCID;
			LookupTableMultiLangDataSet.LookupTableLanguagesRow[] lookupTableLanguagesRows = lookupTable.GetLookupTableLanguagesRows();
			Hashtable hashtable = new Hashtable(lookupTableLanguagesRows.Length);
			LookupTableMultiLangDataSet.LookupTableLanguagesRow[] array = lookupTableLanguagesRows;
			foreach (LookupTableMultiLangDataSet.LookupTableLanguagesRow lookupTableLanguagesRow in array)
			{
				hashtable.Add(lookupTableLanguagesRow.LCID, null);
			}
			LookupTableMultiLangDataSet.LookupTableStructuresRow[] lookupTableStructuresRows = lookupTable.GetLookupTableStructuresRows();
			foreach (LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow in lookupTableStructuresRows)
			{
				if (lookupTableStructuresRow.RowState == DataRowState.Added && !lookupTableStructuresRow.LT_STRUCT_UID.Equals(Guid.Empty) && _context.Dal.LookupTable.LtStructUidIsInShadowTable(lookupTableStructuresRow.LT_STRUCT_UID))
				{
					_context.Error.AddRowErrorTag(930112116u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, "LT_STRUCT_UID", PSErrorID.LookupTableInvalidUID, null);
				}
				LookupTableMultiLangDataSet.LookupTableValuesRow[] lookupTableValuesRows = lookupTableStructuresRow.GetLookupTableValuesRows();
				Hashtable hashtable2 = (Hashtable)hashtable.Clone();
				LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = null;
				LookupTableMultiLangDataSet.LookupTableValuesRow[] array2 = lookupTableValuesRows;
				foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow2 in array2)
				{
					TryToFixUpLCIDCol(lookupTableValuesRow2, "LCID");
					if (lookupTableValuesRow2.LCID == lT_PRIMARY_LCID)
					{
						lookupTableValuesRow = lookupTableValuesRow2;
					}
					if (!hashtable2.ContainsKey(lookupTableValuesRow2.LCID))
					{
						_context.Error.AddRowErrorTag(880423020u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, PSErrorID.LookupTableLCIDNotSupportedInLookupTableLanguages);
					}
					else
					{
						hashtable2.Remove(lookupTableValuesRow2.LCID);
					}
				}
				if (lookupTableValuesRow == null && lookupTableValuesRows.Length != 1)
				{
					_context.Error.AddRowErrorTag(880423021u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, PSErrorID.LookupTableMustHaveValuesForPrimaryLCIDorJustOneValue);
					continue;
				}
				lookupTableValuesRow = ((lookupTableValuesRow == null) ? lookupTableValuesRows[0] : lookupTableValuesRow);
				foreach (int key in hashtable2.Keys)
				{
					LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow3 = ltds.LookupTableValues.NewLookupTableValuesRow();
					lookupTableValuesRow3.LT_STRUCT_UID = lookupTableStructuresRow.LT_STRUCT_UID;
					lookupTableValuesRow3.LCID = key;
					lookupTableValuesRow3.LT_UID = lookupTableStructuresRow.LT_UID;
					lookupTableValuesRow3.LT_VALUE_SORT_INDEX = ((lookupTable.LT_SORT_ORDER_ENUM == 0) ? lookupTableValuesRow.LT_VALUE_SORT_INDEX : 0m);
					TransferValues(lookupTableValuesRow, lookupTableValuesRow3);
					if (!lookupTableValuesRow.IsLT_VALUE_DESCNull())
					{
						lookupTableValuesRow3.LT_VALUE_DESC = lookupTableValuesRow.LT_VALUE_DESC;
					}
					if (!lookupTableValuesRow.IsLT_VALUE_LOCALIZED_COOKIENull())
					{
						lookupTableValuesRow3.LT_VALUE_LOCALIZED_COOKIE = lookupTableValuesRow.LT_VALUE_LOCALIZED_COOKIE;
					}
					ltds.LookupTableValues.AddLookupTableValuesRow(lookupTableValuesRow3);
				}
			}
			LookupTableMultiLangDataSet.LookupTableMaskStructuresRow[] lookupTableMaskStructuresRows = lookupTable.GetLookupTableMaskStructuresRows();
			foreach (LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructuresRow in lookupTableMaskStructuresRows)
			{
				LookupTableMultiLangDataSet.LookupTableMaskValuesRow[] lookupTableMaskValuesRows = lookupTableMaskStructuresRow.GetLookupTableMaskValuesRows();
				Hashtable hashtable3 = (Hashtable)hashtable.Clone();
				LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow = null;
				LookupTableMultiLangDataSet.LookupTableMaskValuesRow[] array3 = lookupTableMaskValuesRows;
				foreach (LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow2 in array3)
				{
					TryToFixUpLCIDCol(lookupTableMaskValuesRow2, "LCID");
					if (lookupTableMaskValuesRow2.LCID == lT_PRIMARY_LCID)
					{
						lookupTableMaskValuesRow = lookupTableMaskValuesRow2;
					}
					if (!hashtable3.ContainsKey(lookupTableMaskValuesRow2.LCID))
					{
						_context.Error.AddRowErrorTag(880423022u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskStructuresRow, PSErrorID.LookupTableLCIDNotSupportedInLookupTableLanguages);
					}
					else
					{
						hashtable3.Remove(lookupTableMaskValuesRow2.LCID);
					}
				}
				if (lookupTableMaskValuesRow == null && lookupTableMaskValuesRows.Length != 1)
				{
					if (lookupTableMaskStructuresRow.LT_MASK_STRUCT_LEVEL != lookupTable.GetLookupTableMaskStructuresRows().Length)
					{
						_context.Error.AddRowErrorTag(880423023u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableMaskStructuresRow, PSErrorID.LookupTableMustHaveValuesForPrimaryLCIDorJustOneValue);
					}
					continue;
				}
				lookupTableMaskValuesRow = ((lookupTableMaskValuesRow == null) ? lookupTableMaskValuesRows[0] : lookupTableMaskValuesRow);
				foreach (int key2 in hashtable3.Keys)
				{
					LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow3 = ltds.LookupTableMaskValues.NewLookupTableMaskValuesRow();
					lookupTableMaskValuesRow3.LCID = key2;
					lookupTableMaskValuesRow3.LT_MASK_STRUCT_LEVEL = lookupTableMaskValuesRow.LT_MASK_STRUCT_LEVEL;
					lookupTableMaskValuesRow3.LT_MASK_VALUE_SEPARATOR = lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR;
					lookupTableMaskValuesRow3.LT_UID = lookupTableMaskValuesRow.LT_UID;
					ltds.LookupTableMaskValues.Rows.Add(lookupTableMaskValuesRow3);
				}
			}
		}
	}

	private void ValidateLookupTables_Optimizer(LookupTableMultiLangDataSet ltds)
	{
		if (!(ltds.GetChanges() is LookupTableMultiLangDataSet lookupTableMultiLangDataSet))
		{
			return;
		}
		foreach (LookupTableMultiLangDataSet.LookupTablesRow row in lookupTableMultiLangDataSet.LookupTables.Rows)
		{
			if (row.RowState != DataRowState.Added)
			{
				Guid guid = (Guid)row["LT_UID", DataRowVersion.Original];
				if (guid.Equals(LookupTables.PROJECT_IMPACT_LT_UID))
				{
					_context.Error.AddRowErrorTag(1634888291u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableCannotChangeBuiltInTables);
				}
				if (guid.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
				{
					_context.Error.AddRowErrorTag(1634888292u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableCannotChangeBuiltInTables);
				}
			}
		}
	}

	private LookupTableMultiLangDataSet ReadAppropriateLookupTableData(LookupTableMultiLangDataSet ltds)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		AddColumnGuidsToHashtable(ltds.LookupTables, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableStructures, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableMaskValues, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableMaskStructures, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableLanguages, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableValues, "LT_STRUCT_UID", hashtable2);
		Guid[] array = new Guid[hashtable.Count];
		hashtable.Keys.CopyTo(array, 0);
		Guid[] array2 = new Guid[hashtable2.Count];
		hashtable2.Keys.CopyTo(array2, 0);
		return _context.Dal.LookupTable.ReadLookupTablesByUID(PSDBUtility.GuidArrayToCommaDelimitedString(array), PSDBUtility.GuidArrayToCommaDelimitedString(array2));
	}

	private LookupTableMultiLangDataSet ReadAppropriateLookupTableData(LookupTableDataSet ltds)
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		AddColumnGuidsToHashtable(ltds.LookupTables, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableTrees, "LT_UID", hashtable);
		AddColumnGuidsToHashtable(ltds.LookupTableMasks, "LT_UID", hashtable);
		Guid[] array = new Guid[hashtable.Count];
		hashtable.Keys.CopyTo(array, 0);
		Guid[] array2 = new Guid[hashtable2.Count];
		hashtable2.Keys.CopyTo(array2, 0);
		return _context.Dal.LookupTable.ReadLookupTablesByUID(PSDBUtility.GuidArrayToCommaDelimitedString(array), PSDBUtility.GuidArrayToCommaDelimitedString(array2));
	}

	private static void AddColumnGuidsToHashtable(DataTable table, string columnName, Hashtable hashtable)
	{
		DataColumn column = table.Columns[columnName];
		foreach (DataRow row in table.Rows)
		{
			Guid guid = (Guid)((row.RowState == DataRowState.Deleted) ? row[column, DataRowVersion.Original] : row[column]);
			if (!hashtable.ContainsKey(guid))
			{
				hashtable.Add(guid, null);
			}
		}
	}

	private void CheckValidAndSort(LookupTableMultiLangDataSet ltds)
	{
		foreach (LookupTableMultiLangDataSet.LookupTablesRow row in ltds.LookupTables.Rows)
		{
			if (row.RowState == DataRowState.Deleted)
			{
				continue;
			}
			LookupTableMultiLangDataSet.LookupTableStructuresRow[] array = (LookupTableMultiLangDataSet.LookupTableStructuresRow[])ltds.LookupTableStructures.Select(string.Concat("LT_UID = '", row.LT_UID, "' AND LT_PARENT_STRUCT_UID IS NULL"));
			if (array.Length > 0)
			{
				CheckValidAndSort(null, array, 1, (LookupTables.SortOrder)row.LT_SORT_ORDER_ENUM, ltds, canSort: true, row.GetLookupTableMaskStructuresRows().Length, row.LT_FILL_ALL_LEVELS);
			}
			string sort = ltds.LookupTableValues.DefaultView.Sort;
			ltds.LookupTableValues.DefaultView.Sort = "LT_VALUE_SORT_INDEX";
			List<Guid> list = new List<Guid>(ltds.LookupTableValues.Count);
			List<int> list2 = new List<int>(ltds.LookupTableValues.Count);
			for (int i = 0; i < ltds.LookupTableValues.DefaultView.Count; i++)
			{
				LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = ltds.LookupTableValues.DefaultView[i].Row as LookupTableMultiLangDataSet.LookupTableValuesRow;
				if (lookupTableValuesRow.RowState != DataRowState.Deleted)
				{
					list.Add(lookupTableValuesRow.LT_STRUCT_UID);
					list2.Add(lookupTableValuesRow.LCID);
				}
			}
			ltds.LookupTableValues.DefaultView.Sort = sort;
			for (int j = 0; j < list.Count; j++)
			{
				LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow2 = ltds.LookupTableValues.FindByLT_STRUCT_UIDLCID(list[j], list2[j]);
				if (lookupTableValuesRow2.RowState != DataRowState.Unchanged)
				{
					lookupTableValuesRow2.LT_VALUE_SORT_INDEX = j + 1;
				}
			}
		}
	}

	private void CheckValidAndSort(LookupTableMultiLangDataSet.LookupTableStructuresRow parent, LookupTableMultiLangDataSet.LookupTableStructuresRow[] siblings, int level, LookupTables.SortOrder sortOrder, LookupTableMultiLangDataSet ltds, bool canSort, int numMaskLevels, bool fillAllLevels)
	{
		CheckValid(parent, siblings, level, ltds);
		if (_context.Error.HasErrors)
		{
			return;
		}
		bool canSort2 = false;
		if (canSort)
		{
			canSort2 = Sort(parent, siblings, level, sortOrder, ltds);
		}
		foreach (LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow in siblings)
		{
			LookupTableMultiLangDataSet.LookupTableStructuresRow[] lookupTableStructuresRows = lookupTableStructuresRow.GetLookupTableStructuresRows();
			if (lookupTableStructuresRows.Length > 0)
			{
				CheckValidAndSort(lookupTableStructuresRow, lookupTableStructuresRows, level + 1, sortOrder, ltds, canSort2, numMaskLevels, fillAllLevels);
			}
			else if (fillAllLevels && level < numMaskLevels)
			{
				_context.Error.AddRowErrorTag(880423024u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, PSErrorID.LookupTableAllLevelsNotFilled);
			}
		}
	}

	private void CheckValid(LookupTableMultiLangDataSet.LookupTableStructuresRow parent, LookupTableMultiLangDataSet.LookupTableStructuresRow[] siblings, int level, LookupTableMultiLangDataSet ltds)
	{
		string value = "";
		bool flag = false;
		foreach (LookupTableMultiLangDataSet.LookupTableStructuresRow lookupTableStructuresRow in siblings)
		{
			if (!lookupTableStructuresRow.IsLT_STRUCT_COOKIENull() && lookupTableStructuresRow.LT_STRUCT_COOKIE.Length > 32766)
			{
				_context.Error.AddRowErrorTag(880423025u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, PSErrorID.LookupTableInvalidCookieLength);
			}
			LookupTableMultiLangDataSet.LookupTableMaskStructuresRow lookupTableMaskStructuresRow = ltds.LookupTableMaskStructures.FindByLT_UIDLT_MASK_STRUCT_LEVEL(lookupTableStructuresRow.LT_UID, level);
			if (lookupTableMaskStructuresRow == null)
			{
				_context.Error.AddRowErrorTag(880423026u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableStructuresRow, PSErrorID.LookupTableItemDoesNotFitMask);
				continue;
			}
			LookupTableMultiLangDataSet.LookupTableValuesRow[] lookupTableValuesRows = lookupTableStructuresRow.GetLookupTableValuesRows();
			foreach (LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow in lookupTableValuesRows)
			{
				if (lookupTableValuesRow.IsLT_UIDNull())
				{
					lookupTableValuesRow.LT_UID = lookupTableStructuresRow.LT_UID;
				}
				if (!lookupTableValuesRow.IsLT_VALUE_DESCNull() && lookupTableValuesRow.LT_VALUE_DESC.Length > 255)
				{
					_context.Error.AddRowErrorTag(880423027u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableInvalidDescriptionLength);
				}
				if (!lookupTableValuesRow.IsLT_VALUE_PHONETICNull() && lookupTableValuesRow.LT_VALUE_PHONETIC.Length > 255)
				{
					_context.Error.AddRowErrorTag(896825701u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableInvalidPhoneticsLength);
				}
				if (!lookupTableValuesRow.IsLT_VALUE_LOCALIZED_COOKIENull() && lookupTableValuesRow.LT_VALUE_LOCALIZED_COOKIE.Length > 32766)
				{
					_context.Error.AddRowErrorTag(880423028u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableInvalidCookieLength);
				}
				LookupTables.MaskSequence lT_MASK_STRUCT_TYPE_ENUM = (LookupTables.MaskSequence)lookupTableMaskStructuresRow.LT_MASK_STRUCT_TYPE_ENUM;
				string text = null;
				switch (lT_MASK_STRUCT_TYPE_ENUM)
				{
				default:
					_context.Error.FailNowTag(880423029u, ULSCat.msoulscat_PS_ProjectServerGeneral);
					break;
				case LookupTables.MaskSequence.DATE:
					if (VerifyOnlySpecifiedColumnsNonNull(lookupTableValuesRow, new DataColumn[1] { ltds.LookupTableValues.Columns["LT_VALUE_DATE"] }))
					{
						text = lookupTableValuesRow.LT_VALUE_DATE.ToString();
					}
					if (text != null && (lookupTableValuesRow.LT_VALUE_DATE < ValidationConst.MinProjectDate || lookupTableValuesRow.LT_VALUE_DATE > ValidationConst.MaxProjectDate))
					{
						_context.Error.AddRowErrorTag(909337970u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.GeneralDateNotValid, "LT_VALUE_DATE");
					}
					break;
				case LookupTables.MaskSequence.DURATION:
					if (VerifyOnlySpecifiedColumnsNonNull(lookupTableValuesRow, new DataColumn[1] { ltds.LookupTableValues.Columns["LT_VALUE_DUR"] }))
					{
						text = lookupTableValuesRow.LT_VALUE_DUR.ToString();
					}
					if (text != null)
					{
						if (lookupTableValuesRow.IsLT_VALUE_DUR_FMTNull())
						{
							lookupTableValuesRow.LT_VALUE_DUR_FMT = 7;
						}
						if ((double)lookupTableValuesRow.LT_VALUE_DUR < -1.0 * ValidationConst.MaxProjectDuration || (double)lookupTableValuesRow.LT_VALUE_DUR > ValidationConst.MaxProjectDuration)
						{
							_context.Error.AddRowErrorTag(930112117u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.GeneralDurationInvalid, "LT_VALUE_DUR");
						}
					}
					break;
				case LookupTables.MaskSequence.COST:
				case LookupTables.MaskSequence.NUMBER_DECIMAL:
					if (VerifyOnlySpecifiedColumnsNonNull(lookupTableValuesRow, new DataColumn[1] { ltds.LookupTableValues.Columns["LT_VALUE_NUM"] }))
					{
						text = lookupTableValuesRow.LT_VALUE_NUM.ToString();
					}
					if (text != null && (lookupTableValuesRow.LT_VALUE_NUM < ValidationConst.MinProjectCost || lookupTableValuesRow.LT_VALUE_NUM > ValidationConst.MaxProjectCost))
					{
						PSErrorID errorNum = ((lT_MASK_STRUCT_TYPE_ENUM == LookupTables.MaskSequence.COST) ? PSErrorID.GeneralCostInvalid : PSErrorID.GeneralNumberInvalid);
						_context.Error.AddRowErrorTag(930112118u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, errorNum, "LT_VALUE_NUM");
					}
					break;
				case LookupTables.MaskSequence.NUMBER_TEXT:
				case LookupTables.MaskSequence.UPPERCASE:
				case LookupTables.MaskSequence.LOWERCASE:
				case LookupTables.MaskSequence.CHARACTERS:
				{
					if (VerifyOnlySpecifiedColumnsNonNull(lookupTableValuesRow, new DataColumn[1] { ltds.LookupTableValues.Columns["LT_VALUE_TEXT"] }))
					{
						text = lookupTableValuesRow.LT_VALUE_TEXT;
					}
					if (!flag)
					{
						value = new Project(_context).ReadServerListSeparator().ToString();
						flag = true;
					}
					if (text == null)
					{
						break;
					}
					string text2 = text;
					if (lookupTableMaskStructuresRow.LT_MASK_STRUCT_LENGTH != 0 && text2.Length != lookupTableMaskStructuresRow.LT_MASK_STRUCT_LENGTH)
					{
						_context.Error.AddRowErrorTag(880423030u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemDoesNotFitMask);
					}
					else if (text2.Length == 0)
					{
						_context.Error.AddRowErrorTag(880423031u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemDoesNotFitMask);
					}
					else if (char.IsWhiteSpace(text2[text2.Length - 1]) || (level == 1 && char.IsWhiteSpace(text2[0])))
					{
						text2 = text2.Trim();
					}
					else if (text2.Contains(value))
					{
						_context.Error.AddRowErrorTag(959805287u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemContainsListSeparator);
					}
					else
					{
						switch (lT_MASK_STRUCT_TYPE_ENUM)
						{
						case LookupTables.MaskSequence.NUMBER_TEXT:
						{
							int length = text2.Length;
							if (length > 255)
							{
								_context.Error.AddRowErrorTag(1718970675u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemDoesNotFitMask);
								break;
							}
							for (int l = 0; l < length; l++)
							{
								if (!char.IsDigit(text2, l))
								{
									_context.Error.AddRowErrorTag(896557431u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemDoesNotFitMask);
									break;
								}
							}
							break;
						}
						default:
						{
							for (int k = 0; k < text2.Length; k++)
							{
								if ((LookupTables.MaskSequence.UPPERCASE == lT_MASK_STRUCT_TYPE_ENUM && !char.IsUpper(text2, k)) || (LookupTables.MaskSequence.LOWERCASE == lT_MASK_STRUCT_TYPE_ENUM && !char.IsLower(text2, k)))
								{
									_context.Error.AddRowErrorTag(880423033u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemDoesNotFitMask);
									break;
								}
							}
							break;
						}
						case LookupTables.MaskSequence.CHARACTERS:
							break;
						}
					}
					LookupTableMultiLangDataSet.LookupTableMaskValuesRow lookupTableMaskValuesRow = ltds.LookupTableMaskValues.FindByLT_UIDLT_MASK_STRUCT_LEVELLCID(lookupTableStructuresRow.LT_UID, level, lookupTableValuesRow.LCID);
					if (lookupTableMaskValuesRow != null)
					{
						string lT_MASK_VALUE_SEPARATOR = lookupTableMaskValuesRow.LT_MASK_VALUE_SEPARATOR;
						if (lT_MASK_VALUE_SEPARATOR.Length > 0 && text2.LastIndexOf(lT_MASK_VALUE_SEPARATOR, StringComparison.CurrentCulture) != -1)
						{
							_context.Error.AddRowErrorTag(880423034u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemContainsSeparator);
						}
					}
					if (!lookupTableValuesRow.IsLT_VALUE_PHONETICNull())
					{
						lookupTableValuesRow.LT_VALUE_PHONETIC = new Admin(_context).NormalizePhonetic(lookupTableValuesRow.LT_VALUE_PHONETIC);
						if (lookupTableValuesRow.LT_VALUE_PHONETIC.Length > 255)
						{
							_context.Error.AddRowErrorTag(946105956u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableInvalidPhoneticsLength);
						}
					}
					break;
				}
				}
				if (text != null)
				{
					ltds.LookupTableValues.Columns["LT_VALUE_FULL"].ReadOnly = false;
					string text3 = ((parent != null) ? ltds.LookupTableValues.FindByLT_STRUCT_UIDLCID(parent.LT_STRUCT_UID, lookupTableValuesRow.LCID).LT_VALUE_FULL : string.Empty) + ((parent != null) ? ltds.LookupTableMaskValues.FindByLT_UIDLT_MASK_STRUCT_LEVELLCID(lookupTableStructuresRow.LT_UID, level - 1, lookupTableValuesRow.LCID).LT_MASK_VALUE_SEPARATOR : string.Empty) + text;
					if (lookupTableValuesRow.IsLT_VALUE_FULLNull() || lookupTableValuesRow.LT_VALUE_FULL != text3)
					{
						lookupTableValuesRow.LT_VALUE_FULL = text3;
					}
					if (lookupTableValuesRow.LT_VALUE_FULL.Length > 255)
					{
						_context.Error.AddRowErrorTag(880423216u, ULSCat.msoulscat_PS_ProjectServerGeneral, lookupTableValuesRow, PSErrorID.LookupTableItemFullValueTooLong);
					}
					ltds.LookupTableValues.Columns["LT_VALUE_FULL"].ReadOnly = true;
				}
			}
		}
	}

	private bool VerifyOnlySpecifiedColumnsNonNull(LookupTableMultiLangDataSet.LookupTableValuesRow row, DataColumn[] cols)
	{
		bool result = true;
		int num = 0;
		if (!row.IsLT_VALUE_DURNull())
		{
			num++;
		}
		if (!row.IsLT_VALUE_NUMNull())
		{
			num++;
		}
		if (!row.IsLT_VALUE_DATENull())
		{
			num++;
		}
		if (!row.IsLT_VALUE_TEXTNull())
		{
			num++;
		}
		if (num != cols.Length)
		{
			_context.Error.AddRowErrorTag(880423217u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableItemDoesNotFitMask);
			result = false;
		}
		else
		{
			for (int i = 0; i < cols.Length; i++)
			{
				if (row.IsNull(cols[i]))
				{
					_context.Error.AddRowErrorTag(880423218u, ULSCat.msoulscat_PS_ProjectServerGeneral, row, PSErrorID.LookupTableItemDoesNotFitMask);
					result = false;
				}
			}
		}
		return result;
	}

	private bool Sort(LookupTableMultiLangDataSet.LookupTableStructuresRow parent, LookupTableMultiLangDataSet.LookupTableStructuresRow[] siblings, int level, LookupTables.SortOrder sortOrder, LookupTableMultiLangDataSet ltds)
	{
		bool flag = true;
		CompareRows comparer = ((siblings.Length > 1) ? new CompareRows(sortOrder, _context) : null);
		Hashtable hashtable = new Hashtable(siblings.Length);
		LookupTableMultiLangDataSet.LookupTableValuesRow[] array = new LookupTableMultiLangDataSet.LookupTableValuesRow[siblings.Length];
		LookupTableMultiLangDataSet.LookupTableLanguagesRow[] lookupTableLanguagesRows = ltds.LookupTables.FindByLT_UID(siblings[0].LT_UID).GetLookupTableLanguagesRows();
		foreach (LookupTableMultiLangDataSet.LookupTableLanguagesRow lookupTableLanguagesRow in lookupTableLanguagesRows)
		{
			decimal num = 0.0m;
			decimal num2 = 1000000.0m;
			if (parent != null)
			{
				LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = ltds.LookupTableValues.FindByLT_STRUCT_UIDLCID(parent.LT_STRUCT_UID, lookupTableLanguagesRow.LCID);
				num = lookupTableValuesRow.LT_VALUE_SORT_INDEX;
				num2 = (decimal)lookupTableValuesRow["MaxSortOrder"];
			}
			hashtable.Clear();
			for (int j = 0; j < siblings.Length; j++)
			{
				array[j] = ltds.LookupTableValues.FindByLT_STRUCT_UIDLCID(siblings[j].LT_STRUCT_UID, lookupTableLanguagesRow.LCID);
				object obj = GetValue(array[j]);
				if (!array[j].IsLT_VALUE_DUR_FMTNull() && obj != null)
				{
					obj = obj.ToString() + array[j].LT_VALUE_DUR_FMT;
				}
				if (obj == null)
				{
					flag = false;
				}
				else if (hashtable.ContainsKey(obj))
				{
					_context.Error.AddRowErrorTag(880423219u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[j], PSErrorID.LookupTableDuplicateSiblingsDisallowed);
					flag = false;
				}
				else
				{
					hashtable.Add(obj, null);
				}
				if (!array[j].IsLT_VALUE_PHONETICNull() && array[j].LT_VALUE_PHONETIC != obj.ToString())
				{
					if (hashtable.ContainsKey(array[j].LT_VALUE_PHONETIC))
					{
						_context.Error.AddRowErrorTag(880423220u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[j], PSErrorID.LookupTableDuplicateSiblingPhoneticsDisallowed);
						flag = false;
					}
					else
					{
						hashtable.Add(array[j].LT_VALUE_PHONETIC, null);
					}
				}
				if (sortOrder == LookupTables.SortOrder.UserDefined && (array[j].IsLT_VALUE_SORT_INDEXNull() || array[j].LT_VALUE_SORT_INDEX < 0.0m))
				{
					_context.Error.AddRowErrorTag(880423221u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[j], PSErrorID.LookupTableSortOrderIndexInvalid);
					flag = false;
				}
			}
			if (!flag)
			{
				continue;
			}
			if (siblings.Length > 1)
			{
				Array.Sort(array, comparer);
			}
			if (sortOrder == LookupTables.SortOrder.Ascending || sortOrder == LookupTables.SortOrder.Descending)
			{
				for (int k = 0; k < array.Length; k++)
				{
					decimal num3 = num + (num2 - num) * ((decimal)k + 1.0m) / ((decimal)array.Length + 2.0m);
					if (array[k].IsLT_VALUE_SORT_INDEXNull() || array[k].LT_VALUE_SORT_INDEX != num3)
					{
						array[k].LT_VALUE_SORT_INDEX = num3;
					}
					bool flag2 = array[k].RowState == DataRowState.Unchanged;
					array[k]["MaxSortOrder"] = num + (num2 - num) * ((decimal)k + 2.0m) / ((decimal)array.Length + 2.0m);
					if (flag2)
					{
						array[k].AcceptChanges();
					}
				}
				continue;
			}
			for (int l = 0; l < array.Length; l++)
			{
				if (array[l].LT_VALUE_SORT_INDEX >= num2)
				{
					_context.Error.AddRowErrorTag(880423222u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[l], PSErrorID.LookupTableSortOrderMustComeBeforeParentNextSiblingSortOrder);
				}
				if (array[l].LT_VALUE_SORT_INDEX <= num)
				{
					_context.Error.AddRowErrorTag(880423223u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[l], PSErrorID.LookupTableSortOrderMustComeAfterParentSortOrder);
				}
				if (l < array.Length - 1)
				{
					if (array[l].LT_VALUE_SORT_INDEX == array[l + 1].LT_VALUE_SORT_INDEX)
					{
						_context.Error.AddRowErrorTag(880423224u, ULSCat.msoulscat_PS_ProjectServerGeneral, array[l], PSErrorID.LookupTableSortOrderIndexDuplicate);
					}
					bool flag3 = array[l].RowState == DataRowState.Unchanged;
					array[l]["MaxSortOrder"] = array[l + 1].LT_VALUE_SORT_INDEX;
					if (flag3)
					{
						array[l].AcceptChanges();
					}
				}
				else
				{
					bool flag4 = array[l].RowState == DataRowState.Unchanged;
					array[l]["MaxSortOrder"] = num2;
					if (flag4)
					{
						array[l].AcceptChanges();
					}
				}
			}
		}
		return flag;
	}

	private bool TryToFixUpLCIDCol(DataRow dr, string colName)
	{
		if (dr.IsNull(colName))
		{
			return false;
		}
		int num = (int)dr[colName];
		if (-1 == num)
		{
			_context.Error.AddRowErrorTag(880423225u, ULSCat.msoulscat_PS_ProjectServerGeneral, dr, PSErrorID.GeneralLCIDInvalid);
			return false;
		}
		if ((int)dr[colName] != num)
		{
			dr[colName] = num;
		}
		return true;
	}
}
