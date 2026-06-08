using System;

namespace Microsoft.SharePoint.WebPartPages;

internal class STSResult : SearchResult
{
	private string _ID;

	private void STSResultCore(SearchResultType resultType, string ID)
	{
		_resultType = resultType;
		_ID = ID;
	}

	public STSResult(SearchResultType resultType, string ID)
	{
		STSResultCore(resultType, ID);
	}

	public STSResult(SPList list, bool showDescription)
	{
		STSResultCore(SearchResultType.List, list.Title);
		base.Title = list.Title;
		if (showDescription)
		{
			base.Description = list.Description;
		}
		base.PartImageLink = list.ImageUrl;
	}

	public STSResult(string str)
	{
		char[] array = new char[1];
		char[] separator = array;
		string[] array2 = str.Split(separator);
		SearchResultType searchResultType = (SearchResultType)Enum.Parse(typeof(SearchResultType), array2[0]);
		if (searchResultType == SearchResultType.List)
		{
			STSResultCore(searchResultType, array2[1]);
			base.Title = array2[1];
			if (array2.Length > 2)
			{
				base.Description = array2[2];
			}
			if (array2.Length > 3)
			{
				base.PartImageLink = array2[3];
			}
		}
	}

	public override string Serialize()
	{
		string[] array = new string[7];
		int resultType = (int)_resultType;
		array[0] = resultType.ToString();
		array[1] = "\0";
		array[2] = _ID;
		array[3] = "\0";
		array[4] = base.Description;
		array[5] = "\0";
		array[6] = base.PartImageLink;
		return string.Concat(array);
	}
}
