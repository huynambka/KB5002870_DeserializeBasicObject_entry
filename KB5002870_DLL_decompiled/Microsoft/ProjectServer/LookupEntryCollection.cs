using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "55EA707E-5DA5-4A2A-A30A-CBB44541EE69", CollectionChildItemType = typeof(LookupEntry), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries")]
public class LookupEntryCollection : PJClientCallable, IEnumerable<LookupEntry>, IEnumerable
{
	internal const string UrlSegment = "Entries";

	internal const string SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries";

	private Lazy<Uri> _urlPath;

	private HashSet<Guid> _entryFilter;

	private bool _leafRows;

	private Lazy<IEnumerable<LookupTableDataSet.LookupTableTreesRow>> _entryRows;

	private Lazy<Dictionary<Guid, LookupEntry>> _entries;

	internal LookupTable Table { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	private bool IsFiltered
	{
		get
		{
			if (!_leafRows)
			{
				return _entryFilter != null;
			}
			return true;
		}
	}

	internal LookupEntryCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { Table.UrlPath, "Entries" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_entryRows = new Lazy<IEnumerable<LookupTableDataSet.LookupTableTreesRow>>(() => from r in Table.TableData.LookupTableTrees.OfType<LookupTableDataSet.LookupTableTreesRow>()
			where r.LT_UID == base.ClientId
			select r);
		_entries = new Lazy<Dictionary<Guid, LookupEntry>>(() => _entryRows.Value.ToDictionary((LookupTableDataSet.LookupTableTreesRow r) => r.LT_STRUCT_UID, (LookupTableDataSet.LookupTableTreesRow r) => CreateEntry(r)));
	}

	internal LookupEntryCollection CreateFilteredCollection(HashSet<Guid> filter, bool leafRows)
	{
		LookupEntryCollection lookupEntryCollection = new LookupEntryCollection();
		lookupEntryCollection.ClientId = base.ClientId;
		lookupEntryCollection.Table = Table;
		lookupEntryCollection._entryFilter = filter;
		lookupEntryCollection._leafRows = leafRows;
		return lookupEntryCollection;
	}

	private LookupEntry CreateEntry(LookupTableDataSet.LookupTableTreesRow row)
	{
		LookupEntry lookupEntry = null;
		switch (Table.FieldType)
		{
		case Microsoft.Office.Project.Server.Library.CustomField.Type.COST:
			lookupEntry = new LookupCost();
			break;
		case Microsoft.Office.Project.Server.Library.CustomField.Type.NUMBER:
			lookupEntry = new LookupNumber();
			break;
		case Microsoft.Office.Project.Server.Library.CustomField.Type.DATE:
			lookupEntry = new LookupDate();
			break;
		case Microsoft.Office.Project.Server.Library.CustomField.Type.DURATION:
			lookupEntry = new LookupDuration();
			break;
		case Microsoft.Office.Project.Server.Library.CustomField.Type.TEXT:
			lookupEntry = new LookupText();
			break;
		}
		if (lookupEntry != null)
		{
			lookupEntry.ClientId = row.LT_STRUCT_UID;
			lookupEntry.EntryCollection = this;
			lookupEntry.EntryRow = row;
		}
		return lookupEntry;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public LookupEntry GetById(string objectId)
	{
		if (LookupEntry.TryParseName(objectId, out var id) || Guid.TryParse(objectId, out id))
		{
			return GetByGuid(id);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public LookupEntry GetByAppAlternateId(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByAppAlternateGuid(result);
		}
		return null;
	}

	public LookupEntry GetByAppAlternateGuid(Guid uid)
	{
		return _entries.Value.Values.FirstOrDefault((LookupEntry lt) => lt.AppAlternateId == uid);
	}

	private bool IncludeInFilter(LookupEntry entry)
	{
		LookupText lookupText = entry as LookupText;
		if (!_leafRows || lookupText == null || !lookupText.HasChildren)
		{
			if (_entryFilter != null)
			{
				return _entryFilter.Contains(entry.Id);
			}
			return true;
		}
		return false;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public LookupEntry GetByGuid(Guid uid)
	{
		LookupEntry value = null;
		if (!IsFiltered)
		{
			_entries.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = Table.Entries.GetByGuid(uid);
			if (!IncludeInFilter(value))
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<LookupEntry> GetEnumerator()
	{
		IEnumerable<LookupEntry> source = (IsFiltered ? Table.Entries.AsEnumerable() : _entries.Value.Values.AsEnumerable());
		return source.OrderBy((LookupEntry e) => e.SortIndex).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public LookupEntry Add(LookupEntryCreationInformation parameters)
	{
		LookupEntry lookupEntry = null;
		if (!IsFiltered)
		{
			bool flag = parameters.Id == default(Guid) || parameters.AppAlternateId != default(Guid);
			if (flag)
			{
				parameters.Id = PSUtility.NewSequentialUid();
			}
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = (flag ? null : Table.TableData.LookupTableTrees.FindByLT_STRUCT_UID(parameters.Id));
			if (lookupTableTreesRow == null)
			{
				lookupTableTreesRow = Table.TableData.LookupTableTrees.NewLookupTableTreesRow();
				lookupTableTreesRow.LT_UID = base.ClientId;
				lookupTableTreesRow.LT_STRUCT_UID = parameters.Id;
				if (parameters.AppAlternateId != default(Guid))
				{
					lookupTableTreesRow.APP_ENTITY_UID = parameters.AppAlternateId;
				}
				Table.TableData.LookupTableTrees.AddLookupTableTreesRow(lookupTableTreesRow);
			}
			if (parameters.ParentId == Guid.Empty)
			{
				lookupTableTreesRow.SetLT_PARENT_STRUCT_UIDNull();
			}
			else
			{
				LookupEntry byAppAlternateGuid = GetByAppAlternateGuid(parameters.ParentId);
				if (byAppAlternateGuid != null)
				{
					lookupTableTreesRow.LT_PARENT_STRUCT_UID = byAppAlternateGuid.Id;
				}
				else
				{
					lookupTableTreesRow.LT_PARENT_STRUCT_UID = parameters.ParentId;
				}
			}
			lookupTableTreesRow.LT_VALUE_SORT_INDEX = parameters.SortIndex;
			if (parameters.Description != null)
			{
				lookupTableTreesRow.LT_VALUE_DESC = parameters.Description;
			}
			lookupEntry = CreateEntry(lookupTableTreesRow);
			lookupEntry.Initialize(parameters.Value);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(lookupEntry);
			}
			if (RESTfulOperationContext.Current != null)
			{
				lookupEntry.Update();
			}
			if (_entries.IsValueCreated && !_entries.Value.ContainsKey(parameters.Id))
			{
				_entries.Value.Add(parameters.Id, lookupEntry);
			}
		}
		return lookupEntry;
	}

	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(LookupEntry entry)
	{
		bool flag = false;
		if (!IsFiltered)
		{
			Guid clientId = entry.ClientId;
			flag = _entries.Value.Remove(clientId);
			if (flag)
			{
				LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = Table.TableData.LookupTableTrees.FindByLT_STRUCT_UID(clientId);
				if (lookupTableTreesRow != null)
				{
					lookupTableTreesRow.Delete();
					flag = true;
				}
			}
		}
		return flag;
	}
}
