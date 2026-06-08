using System;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings;

internal class MtgResult : SearchResult
{
	private SPListTemplateType m_templateType = SPListTemplateType.InvalidType;

	private bool m_fIsUnique;

	public SPListTemplateType TemplateType
	{
		get
		{
			return m_templateType;
		}
		set
		{
			m_templateType = value;
		}
	}

	public bool IsUnique
	{
		get
		{
			return m_fIsUnique;
		}
		set
		{
			m_fIsUnique = value;
		}
	}

	public MtgResult(SPListTemplate template)
	{
		IsUnique = template.Unique;
		TemplateType = template.Type;
		MtgResultCore(SearchResultType.List, template.Name, template.ImageUrl);
	}

	public MtgResult(SPList list)
	{
		IsUnique = !list.AllowDeletion;
		TemplateType = list.BaseTemplate;
		MtgResultCore(SearchResultType.List, list.Title, list.ImageUrl);
	}

	private void MtgResultCore(SearchResultType type, string name, string imageUrl)
	{
		_resultType = type;
		base.Title = name;
		base.PartImageLink = imageUrl;
	}

	public MtgResult(string str)
	{
		char[] array = new char[1];
		char[] separator = array;
		string[] array2 = str.Split(separator);
		SearchResultType type = (SearchResultType)Enum.Parse(typeof(SearchResultType), array2[0]);
		TemplateType = (SPListTemplateType)Enum.Parse(typeof(SPListTemplateType), array2[4]);
		IsUnique = bool.Parse(array2[3]);
		MtgResultCore(type, array2[1], array2[2]);
	}

	public override string Serialize()
	{
		object[] array = new object[9];
		int resultType = (int)_resultType;
		array[0] = resultType.ToString();
		array[1] = "\0";
		array[2] = base.Title;
		array[3] = "\0";
		array[4] = base.PartImageLink;
		array[5] = "\0";
		array[6] = IsUnique.ToString();
		array[7] = "\0";
		array[8] = TemplateType;
		return string.Concat(array);
	}
}
