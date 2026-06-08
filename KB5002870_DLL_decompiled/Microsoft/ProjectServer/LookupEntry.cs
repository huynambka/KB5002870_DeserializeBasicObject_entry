using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "3E819EA7-2E1B-45A1-98B2-0179382830C0", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory))]
public abstract class LookupEntry : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')";

	private const string _idPrefix = "Entry_";

	private Lazy<Uri> _urlPath;

	internal LookupEntryCollection EntryCollection { get; set; }

	internal LookupTableDataSet.LookupTableTreesRow EntryRow { get; set; }

	[ClientCallableProperty]
	public string InternalName => FormatId(base.ClientId);

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(EntryCollection.Table.Id, base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public decimal SortIndex
	{
		get
		{
			if (!EntryRow.IsLT_VALUE_SORT_INDEXNull())
			{
				return EntryRow.LT_VALUE_SORT_INDEX;
			}
			return 0m;
		}
		set
		{
			EntryRow.LT_VALUE_SORT_INDEX = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!EntryRow.IsLT_VALUE_DESCNull())
			{
				return EntryRow.LT_VALUE_DESC;
			}
			return null;
		}
		set
		{
			EntryRow.LT_VALUE_DESC = value;
		}
	}

	[ClientCallableProperty]
	public abstract string FullValue { get; }

	[ClientCallableProperty]
	public Guid AppAlternateId
	{
		get
		{
			if (!EntryRow.IsAPP_ENTITY_UIDNull())
			{
				return EntryRow.APP_ENTITY_UID;
			}
			return Id;
		}
	}

	protected LookupEntry()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { EntryCollection.UrlPath, base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	internal abstract void Initialize(LookupEntryValue value);

	internal static string FormatId(Guid id)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1:N}", new object[2] { "Entry_", id });
	}

	internal static bool TryParseName(string name, out Guid id)
	{
		id = Guid.Empty;
		if (!string.IsNullOrEmpty(name) && name.StartsWith("Entry_"))
		{
			return Guid.TryParse(name.Substring("Entry_".Length), out id);
		}
		return false;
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
		if (EntryCollection.Remove(this))
		{
			Update();
		}
	}
}
