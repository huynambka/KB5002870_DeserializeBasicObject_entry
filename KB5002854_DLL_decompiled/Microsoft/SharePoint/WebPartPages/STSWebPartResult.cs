namespace Microsoft.SharePoint.WebPartPages;

internal class STSWebPartResult : SearchResult
{
	private string _fileRef;

	public string FileRef
	{
		get
		{
			return _fileRef;
		}
		set
		{
			_fileRef = value;
		}
	}

	private void STSWebPartResultCore(string title, string description, string fileRef, string partIcon)
	{
		_resultType = SearchResultType.StsPart;
		base.Title = title;
		base.Description = description;
		FileRef = fileRef;
		if (!string.IsNullOrEmpty(partIcon))
		{
			base.PartImageLink = partIcon;
		}
	}

	public STSWebPartResult(string title, string description, string fileRef, string partIcon)
	{
		STSWebPartResultCore(title, description, fileRef, partIcon);
	}

	public STSWebPartResult(string str)
	{
		char[] array = new char[1];
		char[] separator = array;
		string[] array2 = str.Split(separator);
		string fileRef = array2[1];
		string description = null;
		string title = null;
		string partIcon = null;
		if (array2.Length > 2)
		{
			title = array2[2];
		}
		if (array2.Length > 3)
		{
			description = array2[3];
		}
		if (array2.Length > 4)
		{
			partIcon = array2[4];
		}
		STSWebPartResultCore(title, description, fileRef, partIcon);
	}

	public override string Serialize()
	{
		string[] array = new string[9];
		int resultType = (int)_resultType;
		array[0] = resultType.ToString();
		array[1] = "\0";
		array[2] = FileRef;
		array[3] = "\0";
		array[4] = base.Title;
		array[5] = "\0";
		array[6] = base.Description;
		array[7] = "\0";
		array[8] = base.PartImageLink;
		return string.Concat(array);
	}
}
