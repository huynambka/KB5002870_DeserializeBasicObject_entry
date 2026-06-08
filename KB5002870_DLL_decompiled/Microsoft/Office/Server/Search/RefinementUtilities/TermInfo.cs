using System;
using System.Text;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal sealed class TermInfo
{
	private string name;

	private string path;

	private Guid termId;

	private Guid termSetId;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			path = value;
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

	private static string GetPath(Term term)
	{
		StringBuilder stringBuilder = new StringBuilder();
		TaxonomyItem taxonomyItem = term;
		TaxonomyItem taxonomyItem2 = null;
		while (taxonomyItem != taxonomyItem2)
		{
			taxonomyItem2 = taxonomyItem;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Insert(0, "|");
			}
			stringBuilder.Insert(0, taxonomyItem.Id.ToString("D"));
			if (taxonomyItem is Term)
			{
				Term parent = ((Term)taxonomyItem).Parent;
				taxonomyItem = ((parent == null) ? ((TermSetItem)((Term)taxonomyItem).TermSet) : ((TermSetItem)parent));
			}
			else
			{
				taxonomyItem = taxonomyItem.ParentGroup;
			}
		}
		return stringBuilder.ToString();
	}

	internal TermInfo(Term term)
		: this(term.Name, GetPath(term), term.Id, term.TermSet.Id)
	{
	}

	private TermInfo(string name, string path, Guid termId, Guid termSetId)
	{
		this.name = name;
		this.path = path;
		this.termId = termId;
		this.termSetId = termSetId;
	}
}
