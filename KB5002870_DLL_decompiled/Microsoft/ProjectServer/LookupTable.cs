using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1CD4D39F-F5E6-45EF-AF45-434E8D94473A", ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupTableObjectFactory), PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')")]
public class LookupTable : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<LookupEntryCollection> _entries;

	private Lazy<ReadOnlyCollection<LookupMask>> _masks;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(2)
	{
		{ "LT_SORT_ORDER_ENUM", "SortOrder" },
		{ "APP_ENTITY_UID", "AppAlternateId" }
	});

	internal LookupTableDataSet.LookupTablesRow TableRow { get; set; }

	internal LookupTableDataSet TableData { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal virtual string ObjectId => base.ClientId.ToString(null, CultureInfo.InvariantCulture);

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return TableRow.Field<string>("LT_NAME");
		}
		set
		{
			TableRow.LT_NAME = value;
		}
	}

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public LookupEntryCollection Entries => _entries.Value;

	[ClientCallableProperty(SetProperty = false)]
	public ReadOnlyCollection<LookupMask> Masks
	{
		get
		{
			return _masks.Value;
		}
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "There must be at least one level in the lookup mask.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11011)]
		[ClientCallableExceptionConstraint(FixedId = "b", Condition = "Only text lookup fields can have more than one mask level.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11001)]
		internal set
		{
			if (value.Count < 1)
			{
				throw new PJClientCallableException(PSErrorID.LookupTableMaskLevelMustBeOneOrMore);
			}
			if (value.Count > 1)
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (!LookupTables.IsTextMaskSequence(value[i].MaskType))
					{
						throw new PJClientCallableException(PSErrorID.LookupTableMaskHasTooManyValues);
					}
				}
			}
			for (int j = 0; j < value.Count; j++)
			{
				LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = TableData.LookupTableMasks.FindByLT_UIDLT_MASK_STRUCT_LEVEL(base.ClientId, j + 1);
				if (lookupTableMasksRow == null)
				{
					lookupTableMasksRow = TableData.LookupTableMasks.NewLookupTableMasksRow();
					lookupTableMasksRow.LT_UID = base.ClientId;
					lookupTableMasksRow.LT_MASK_STRUCT_LEVEL = j + 1;
					TableData.LookupTableMasks.AddLookupTableMasksRow(lookupTableMasksRow);
				}
				lookupTableMasksRow.LT_MASK_STRUCT_LENGTH = value[j].Length;
				lookupTableMasksRow.LT_MASK_STRUCT_TYPE_ENUM = (byte)value[j].MaskType;
				lookupTableMasksRow.LT_MASK_VALUE_SEPARATOR = value[j].Separator;
			}
			(from r in TableData.LookupTableMasks.OfType<LookupTableDataSet.LookupTableMasksRow>()
				where r.RowState == DataRowState.Unchanged && r.LT_UID == base.ClientId
				select r).Apply(delegate(LookupTableDataSet.LookupTableMasksRow row)
			{
				row.Delete();
			});
			_masks = new Lazy<ReadOnlyCollection<LookupMask>>(() => value);
		}
	}

	[ClientCallableProperty]
	public Microsoft.Office.Project.Server.Library.CustomField.Type FieldType => CustomFieldUtil.GetCFType(TableRow);

	[ClientCallableProperty]
	public LookupTables.SortOrder SortOrder
	{
		get
		{
			return (LookupTables.SortOrder)TableRow.LT_SORT_ORDER_ENUM;
		}
		set
		{
			TableRow.LT_SORT_ORDER_ENUM = (byte)value;
		}
	}

	[ClientCallableProperty]
	public Guid AppAlternateId
	{
		get
		{
			if (!TableRow.IsAPP_ENTITY_UIDNull())
			{
				return TableRow.APP_ENTITY_UID;
			}
			return Id;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal LookupTable()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/LookupTables", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_entries = new Lazy<LookupEntryCollection>(() => new LookupEntryCollection
		{
			ClientId = base.ClientId,
			Table = this
		});
		_masks = new Lazy<ReadOnlyCollection<LookupMask>>(() => new ReadOnlyCollection<LookupMask>((from r in TableData.LookupTableMasks.OfType<LookupTableDataSet.LookupTableMasksRow>()
			where r.LT_UID == base.ClientId
			orderby r.LT_MASK_STRUCT_LEVEL
			select new LookupMask
			{
				Length = r.LT_MASK_STRUCT_LENGTH,
				Separator = r.LT_MASK_VALUE_SEPARATOR,
				MaskType = (LookupTables.MaskSequence)r.LT_MASK_STRUCT_TYPE_ENUM
			}).ToList()));
	}

	[ClientCallableMethod]
	public void AddMask(LookupMask mask)
	{
		if (mask == null)
		{
			return;
		}
		if (!LookupTables.IsTextMaskSequence(mask.MaskType))
		{
			throw new PJClientCallableException(PSErrorID.LookupTableMaskHasTooManyValues);
		}
		if (TableData.LookupTableMasks == null)
		{
			return;
		}
		int num = 1;
		while (true)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = TableData.LookupTableMasks.FindByLT_UIDLT_MASK_STRUCT_LEVEL(base.ClientId, num);
			if (lookupTableMasksRow == null)
			{
				break;
			}
			num++;
		}
		LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow2 = TableData.LookupTableMasks.NewLookupTableMasksRow();
		lookupTableMasksRow2.LT_UID = base.ClientId;
		lookupTableMasksRow2.LT_MASK_STRUCT_LENGTH = mask.Length;
		lookupTableMasksRow2.LT_MASK_VALUE_SEPARATOR = mask.Separator;
		lookupTableMasksRow2.LT_MASK_STRUCT_TYPE_ENUM = (byte)mask.MaskType;
		lookupTableMasksRow2.LT_MASK_STRUCT_LEVEL = num;
		TableData.LookupTableMasks.AddLookupTableMasksRow(lookupTableMasksRow2);
	}

	[ClientCallableMethod]
	public void UpdateMask(LookupMask mask, int level)
	{
		if (mask == null)
		{
			return;
		}
		if (!LookupTables.IsTextMaskSequence(mask.MaskType))
		{
			throw new PJClientCallableException(PSErrorID.LookupTableMaskHasTooManyValues);
		}
		if (TableData.LookupTableMasks != null)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = TableData.LookupTableMasks.FindByLT_UIDLT_MASK_STRUCT_LEVEL(base.ClientId, level);
			if (lookupTableMasksRow == null)
			{
				throw new PJClientCallableException(PSErrorID.LookupTableMaskNotDefined);
			}
			lookupTableMasksRow.LT_MASK_STRUCT_LENGTH = mask.Length;
			lookupTableMasksRow.LT_MASK_VALUE_SEPARATOR = mask.Separator;
			lookupTableMasksRow.LT_MASK_STRUCT_TYPE_ENUM = (byte)mask.MaskType;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify lookup tables.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		LookupTableCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify lookup tables.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (LookupTableCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
