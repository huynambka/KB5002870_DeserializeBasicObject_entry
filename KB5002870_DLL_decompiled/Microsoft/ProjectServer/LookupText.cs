using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DE66D57E-C57B-495C-9DDF-FD383B41D818", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(LookupEntryObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/LookupTables('{tableid}')/Entries('{entryid}')")]
public class LookupText : LookupEntry
{
	[ClientCallableProperty]
	public string Value
	{
		get
		{
			if (!base.EntryRow.IsLT_VALUE_TEXTNull())
			{
				return base.EntryRow.LT_VALUE_TEXT;
			}
			return null;
		}
		set
		{
			base.EntryRow.LT_VALUE_TEXT = value;
		}
	}

	public override string FullValue
	{
		get
		{
			if (!base.EntryRow.IsLT_VALUE_FULLNull())
			{
				return base.EntryRow.LT_VALUE_FULL;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public LookupText Parent
	{
		get
		{
			if (!base.EntryRow.IsLT_PARENT_STRUCT_UIDNull())
			{
				return base.EntryCollection.GetByGuid(base.EntryRow.LT_PARENT_STRUCT_UID) as LookupText;
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				base.EntryRow.SetLT_PARENT_STRUCT_UIDNull();
			}
			else
			{
				base.EntryRow.LT_PARENT_STRUCT_UID = value.Id;
			}
		}
	}

	[ClientCallableProperty]
	public LookupMask Mask
	{
		[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The parent links for this entry created a loop.", ErrorType = typeof(PJClientCallableException), ErrorCode = 11081)]
		get
		{
			int index = EnumerateAncestors().Count();
			return base.EntryCollection.Table.Masks[index];
		}
	}

	[ClientCallableProperty]
	public bool HasChildren => base.EntryCollection.Any((LookupEntry e) => e is LookupText { Parent: not null } lookupText && lookupText.Parent.ClientId == base.ClientId);

	internal LookupText()
	{
	}

	internal override void Initialize(LookupEntryValue value)
	{
		Value = value.TextValue;
	}

	private IEnumerable<LookupText> EnumerateAncestors()
	{
		HashSet<Guid> visited = new HashSet<Guid>();
		for (LookupText next = Parent; next != null; next = next.Parent)
		{
			if (visited.Contains(next.Id))
			{
				throw new PJClientCallableException(PSErrorID.LookupTableInvalidParentStructUid);
			}
			visited.Add(next.Id);
			yield return next;
		}
	}
}
