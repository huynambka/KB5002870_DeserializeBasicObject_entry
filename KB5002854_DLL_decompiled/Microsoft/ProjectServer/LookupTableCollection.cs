using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "95CC6D14-55C8-4357-9F21-8CC8F0C33C71", CollectionChildItemType = typeof(LookupTable), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/LookupTables")]
public class LookupTableCollection : PJClientCallable, IEnumerable<LookupTable>, IEnumerable
{
	internal const string UrlSegment = "LookupTables";

	internal const string UrlPath = "ProjectServer/LookupTables";

	internal const string SampleUrl = "{apiroot}/ProjectServer/LookupTables";

	private Lazy<int> _lcid;

	private Lazy<LookupTableDataSet> _enterpriseTableData;

	private Lazy<LookupTableDataSet> _localTableData;

	private Lazy<Dictionary<Guid, LookupTable>> _tables;

	private bool _projectIsDraft;

	private Guid _projectUid = Guid.Empty;

	private bool _usingTestDataSet;

	internal static LookupTableCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new LookupTableCollection(Guid.Empty, isDraft: false)).Value;

	internal LookupTableDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _enterpriseTableData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_lcid = new Lazy<int>(() => CultureInfo.InvariantCulture.LCID);
			_enterpriseTableData = new Lazy<LookupTableDataSet>(() => value);
		}
	}

	internal LookupTableCollection(Guid projectUid, bool isDraft)
	{
		Func<int> valueFactory = () => base.Context.LanguageCulture.LCID;
		_lcid = new Lazy<int>(valueFactory);
		_projectIsDraft = isDraft;
		_projectUid = projectUid;
		_ = PJClientCallable<UpdateTracker>.CurrentMethod;
		_localTableData = new Lazy<LookupTableDataSet>(() => (_projectUid != Guid.Empty) ? DataSetProvider.ReadLocalLookupTableDefinitionsForProject(PJClientCallableContext.PJContext.PSI, _projectUid, _projectIsDraft) : new LookupTableDataSet());
		_enterpriseTableData = new Lazy<LookupTableDataSet>(() => DataSetProvider.GetEnterpriseLookupTableDefinitions(PJClientCallableContext.PJContext.PSI, _lcid.Value));
		Lazy<Dictionary<Guid, LookupTable>> enterpriseLookupTables = new Lazy<Dictionary<Guid, LookupTable>>(() => (from r in _enterpriseTableData.Value.LookupTables.OfType<LookupTableDataSet.LookupTablesRow>()
			select CreateTable(r, isLocalLT: false)).ToDictionary((LookupTable r) => r.ClientId, (LookupTable r) => r));
		Lazy<Dictionary<Guid, LookupTable>> localLookupTables = new Lazy<Dictionary<Guid, LookupTable>>(() => (from r in _localTableData.Value.LookupTables.OfType<LookupTableDataSet.LookupTablesRow>()
			where !enterpriseLookupTables.Value.ContainsKey(r.LT_UID)
			select CreateTable(r, isLocalLT: true)).ToDictionary((LookupTable r) => r.ClientId, (LookupTable r) => r));
		_tables = new Lazy<Dictionary<Guid, LookupTable>>(() => localLookupTables.Value.Union(enterpriseLookupTables.Value).ToDictionary((KeyValuePair<Guid, LookupTable> lt) => lt.Key, (KeyValuePair<Guid, LookupTable> lt) => lt.Value));
	}

	private LookupTable CreateTable(LookupTableDataSet.LookupTablesRow row, bool isLocalLT)
	{
		if (isLocalLT)
		{
			LocalLookupTable localLookupTable = new LocalLookupTable(_projectUid, _projectIsDraft);
			localLookupTable.ClientId = row.LT_UID;
			localLookupTable.TableRow = row;
			localLookupTable.TableData = _localTableData.Value;
			return localLookupTable;
		}
		LookupTable lookupTable = new LookupTable();
		lookupTable.ClientId = row.LT_UID;
		lookupTable.TableRow = row;
		lookupTable.TableData = _enterpriseTableData.Value;
		return lookupTable;
	}

	internal static void CheckLookupTableAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public LookupTable GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		Guid projectId = Guid.Empty;
		bool isDraft = false;
		if (LocalLookupTable.TryParseName(objectId, out isDraft, out projectId, out result))
		{
			ProjectCollection.Instance.GetByGuid(projectId);
			return new LookupTableCollection(projectId, isDraft).GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public LookupTable GetByGuid(Guid uid)
	{
		_tables.Value.TryGetValue(uid, out var value);
		return value;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public LookupTable GetByAppAlternateId(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByAppAlternateGuid(result);
		}
		return null;
	}

	public LookupTable GetByAppAlternateGuid(Guid uid)
	{
		return _tables.Value.Values.FirstOrDefault((LookupTable lt) => lt.AppAlternateId == uid);
	}

	public IEnumerator<LookupTable> GetEnumerator()
	{
		return _tables.Value.Values.OrderBy((LookupTable t) => t.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify lookup tables.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public LookupTable Add(LookupTableCreationInformation parameters)
	{
		CheckLookupTableAppPermission();
		LookupTable lookupTable = null;
		bool flag = parameters.Id == default(Guid) || parameters.AppAlternateId != default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		LookupTableDataSet.LookupTablesRow lookupTablesRow = (flag ? null : _enterpriseTableData.Value.LookupTables.FindByLT_UID(parameters.Id));
		if (lookupTablesRow == null)
		{
			lookupTablesRow = _enterpriseTableData.Value.LookupTables.NewLookupTablesRow();
			lookupTablesRow.LT_PRIMARY_LCID = _lcid.Value;
			lookupTablesRow.LT_SORT_ORDER_ENUM = (byte)parameters.SortOrder;
			lookupTablesRow.LT_UID = parameters.Id;
			lookupTablesRow.LT_NAME = parameters.Name;
			if (parameters.AppAlternateId != default(Guid))
			{
				lookupTablesRow.APP_ENTITY_UID = parameters.AppAlternateId;
			}
			_enterpriseTableData.Value.LookupTables.AddLookupTablesRow(lookupTablesRow);
			lookupTable = CreateTable(lookupTablesRow, isLocalLT: false);
			lookupTable.Masks = parameters.Masks;
			for (int i = 0; i < parameters.Entries.Count; i++)
			{
				if (parameters.Entries[i].Value != null)
				{
					lookupTable.Entries.Add(parameters.Entries[i]);
				}
			}
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(lookupTable);
			}
			if (RESTfulOperationContext.Current != null)
			{
				Update();
			}
			if (_tables.IsValueCreated)
			{
				_tables.Value.Add(parameters.Id, lookupTable);
			}
		}
		return lookupTable;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify lookup tables.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(LookupTable table)
	{
		CheckLookupTableAppPermission();
		bool flag = false;
		Guid clientId = table.ClientId;
		flag = _tables.Value.Remove(clientId);
		if (flag)
		{
			LookupTableDataSet.LookupTablesRow lookupTablesRow = _enterpriseTableData.Value.LookupTables.FindByLT_UID(clientId);
			if (lookupTablesRow != null)
			{
				LookupTableDataSet.LookupTableMasksRow[] lookupTableMasksRows = lookupTablesRow.GetLookupTableMasksRows();
				foreach (LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow in lookupTableMasksRows)
				{
					lookupTableMasksRow.Delete();
				}
				LookupTableDataSet.LookupTableTreesRow[] lookupTableTreesRows = lookupTablesRow.GetLookupTableTreesRows();
				foreach (LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow in lookupTableTreesRows)
				{
					lookupTableTreesRow.Delete();
				}
				lookupTablesRow.Delete();
			}
		}
		return flag;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify lookup tables.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckLookupTableAppPermission();
		if (!_enterpriseTableData.IsValueCreated || !_enterpriseTableData.Value.HasChanges())
		{
			return;
		}
		LookupTableDataSet updated = _enterpriseTableData.Value.GetChanges() as LookupTableDataSet;
		Guid[] changedTables = (from r in updated.LookupTables.OfType<LookupTableDataSet.LookupTablesRow>()
			where r.RowState != DataRowState.Added
			select (r.RowState != DataRowState.Deleted) ? r.LT_UID : ((Guid)r[updated.LookupTables.LT_UIDColumn, DataRowVersion.Original])).Union(from r in updated.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>()
			where r.RowState == DataRowState.Deleted
			select (Guid)r[updated.LookupTableTrees.LT_UIDColumn, DataRowVersion.Original]).ToArray();
		if (!_usingTestDataSet)
		{
			bool checkedOut = false;
			CallPSITag(1667233u, delegate(PSI psi)
			{
				psi.CSOMWebService.CheckOutLookupTables(changedTables);
				checkedOut = true;
				psi.CSOMWebService.UpdateLookupTables(updated, validateOnly: false, autoCheckIn: true, _lcid.Value);
				checkedOut = false;
			}, delegate(PSI psi, PSClientError err)
			{
				if (checkedOut)
				{
					psi.CSOMWebService.CheckInLookupTables(changedTables, force: false);
				}
			});
		}
		_enterpriseTableData.Value.AcceptChanges();
	}
}
