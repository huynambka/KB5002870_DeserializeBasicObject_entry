using System;
using Microsoft.Office.Server.Search.Query.Gateway;

namespace Microsoft.Office.Server.Search.WebControls;

public class MetadataInfo
{
	public const int InfoCount = 6;

	private string columnInternalName;

	private string columnDisplayName;

	private Guid termStoreId = Guid.Empty;

	private Guid termSetId = Guid.Empty;

	private Guid termId = Guid.Empty;

	private string currentLabel;

	private long count = 1L;

	private bool persist;

	public string ColumnInternalName
	{
		get
		{
			return columnInternalName;
		}
		set
		{
			columnInternalName = value;
		}
	}

	public string ColumnDisplayName
	{
		get
		{
			return columnDisplayName;
		}
		set
		{
			columnDisplayName = value;
		}
	}

	public Guid TermStoreId
	{
		get
		{
			return termStoreId;
		}
		set
		{
			termStoreId = value;
		}
	}

	public Guid TermSetId
	{
		get
		{
			return termSetId;
		}
		set
		{
			termSetId = value;
		}
	}

	public Guid TermId
	{
		get
		{
			return termId;
		}
		set
		{
			termId = value;
		}
	}

	public string CurrentLabel
	{
		get
		{
			return currentLabel;
		}
		set
		{
			currentLabel = value;
		}
	}

	public long Count
	{
		get
		{
			return count;
		}
		set
		{
			count = value;
		}
	}

	public bool Persist
	{
		get
		{
			return persist;
		}
		set
		{
			persist = value;
		}
	}

	public string TermRefinementValue => "#" + TermId.ToString();

	public string TermRefinerName => "owstaxId" + ColumnInternalName;

	public string AllTagsRefinementValue => "#0" + TermId.ToString();

	internal string GetToken(bool isSocialTag, bool isTagsColumn)
	{
		string property;
		string value;
		if (isSocialTag)
		{
			property = "socialtagid";
			value = string.Concat("^\"", TermId, "\"$");
		}
		else if (isTagsColumn)
		{
			property = "owstaxidmetadataalltagsinfo";
			value = string.Concat("^\"#0", TermId, "\"$");
		}
		else
		{
			property = "owstaxid";
			value = string.Concat("^\"owstaxid", ColumnInternalName, "#", TermId, "\"$");
		}
		return RefinementUtil.GetRefinementToken(currentLabel, property, value);
	}
}
