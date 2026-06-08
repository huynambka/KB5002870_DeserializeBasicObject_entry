using System;
using System.Globalization;

namespace Microsoft.ProjectServer;

internal class LocalLookupTable : LookupTable
{
	internal const string _localIdPrefix = "LocalLookup_";

	private Guid _projectUid;

	private bool _projectIsDraft;

	internal override string ObjectId => FormatId(_projectIsDraft, _projectUid, base.ClientId);

	internal LocalLookupTable(Guid projectUid, bool projectIsDraft)
	{
		if (projectUid == Guid.Empty)
		{
			throw new InvalidOperationException("Cannot create a local lookup table definition without a valid project UID");
		}
		_projectUid = projectUid;
		_projectIsDraft = projectIsDraft;
	}

	internal static string FormatId(bool isDraft, Guid projectUid, Guid id)
	{
		string text = (isDraft ? "Draft" : "Published");
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2:N}_{3:N}", "LocalLookup_", text, projectUid, id);
	}

	internal static bool TryParseName(string name, out Guid id)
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
		if (name.StartsWith("LocalLookup_"))
		{
			string text = name.Substring("LocalLookup_".Length);
			string[] array = text.Split('_');
			if (array.Length == 3)
			{
				isDraft = array[0].Equals("Draft", StringComparison.InvariantCultureIgnoreCase);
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
