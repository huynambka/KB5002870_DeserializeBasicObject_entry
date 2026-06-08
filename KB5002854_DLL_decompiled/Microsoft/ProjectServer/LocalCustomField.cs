using System;
using System.Globalization;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

internal class LocalCustomField : CustomField
{
	internal const string _localIdPrefix = "LocalCustom_";

	private Guid _projectUid;

	private bool _projectIsDraft;

	[ClientCallableProperty]
	public override string InternalName => FormatId(_projectIsDraft, _projectUid, base.ClientId);

	[ClientCallableProperty]
	public override LookupTable LookupTable
	{
		get
		{
			if (!base.FieldRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				LookupTableCollection lookupTableCollection = new LookupTableCollection(_projectUid, _projectIsDraft);
				return lookupTableCollection.GetByGuid(base.FieldRow.MD_LOOKUP_TABLE_UID);
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				base.FieldRow.SetMD_LOOKUP_TABLE_UIDNull();
			}
			else
			{
				base.FieldRow.MD_LOOKUP_TABLE_UID = value.Id;
			}
		}
	}

	internal override string ObjectId => InternalName;

	internal LocalCustomField(Guid projectUid, bool projectIsDraft)
	{
		if (projectUid == Guid.Empty)
		{
			throw new InvalidOperationException("Cannot create a local custom field definition without a valid project UID");
		}
		_projectUid = projectUid;
		_projectIsDraft = projectIsDraft;
	}

	internal static string FormatId(bool isDraft, Guid projectUid, Guid id)
	{
		string text = (isDraft ? "Draft" : "Published");
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2:N}_{3:N}", "LocalCustom_", text, projectUid, id);
	}

	internal new static bool TryParseName(string name, out Guid id)
	{
		id = Guid.Empty;
		bool isDraft;
		Guid projectId;
		return TryParseName(name, out isDraft, out projectId, out id);
	}

	internal static bool TryParseName(string name, out bool isDraft, out Guid projectId, out Guid id)
	{
		projectId = Guid.Empty;
		id = Guid.Empty;
		isDraft = false;
		if (name.StartsWith("LocalCustom_"))
		{
			string text = name.Substring("LocalCustom_".Length);
			string[] array = text.Split('_');
			if (array.Length == 3)
			{
				isDraft = array[0].Equals("Draft", StringComparison.OrdinalIgnoreCase);
				if (Guid.TryParse(array[1], out projectId))
				{
					return Guid.TryParse(array[2], out id);
				}
				return false;
			}
		}
		return false;
	}
}
