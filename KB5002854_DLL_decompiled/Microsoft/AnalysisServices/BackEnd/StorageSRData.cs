using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public class StorageSRData
{
	private const int DEFAULT_ID = 0;

	private readonly List<object> formatParams = new List<object>();

	private string englishString;

	public int Id { get; private set; }

	public ReadOnlyCollection<object> Params => new ReadOnlyCollection<object>(formatParams);

	public string EnglishText => englishString;

	public string Text
	{
		get
		{
			IsTranslatableString(Id);
			string text = englishString;
			if (formatParams.Count != 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, text, formatParams.ToArray());
			}
			return text;
		}
		set
		{
			Text = value;
		}
	}

	public static implicit operator string(StorageSRData srData)
	{
		return srData.Text;
	}

	public override string ToString()
	{
		return Text;
	}

	public StorageSRData(int id, string englishString, int nParams, object param1, object param2, object param3, object param4, object param5, object param6)
	{
		Id = id;
		this.englishString = englishString;
		if (nParams >= 1)
		{
			formatParams.Add(param1);
		}
		if (nParams >= 2)
		{
			formatParams.Add(param2);
		}
		if (nParams >= 3)
		{
			formatParams.Add(param3);
		}
		if (nParams >= 4)
		{
			formatParams.Add(param4);
		}
		if (nParams >= 5)
		{
			formatParams.Add(param5);
		}
		if (nParams >= 6)
		{
			formatParams.Add(param6);
		}
	}

	public StorageSRData(string englishString)
		: this(0, englishString, 0, null, null, null, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString)
		: this(id, englishString, 0, null, null, null, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams)
		: this(id, englishString, nParams, null, null, null, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams, object param1)
		: this(id, englishString, nParams, param1, null, null, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams, object param1, object param2)
		: this(id, englishString, nParams, param1, param2, null, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams, object param1, object param2, object param3)
		: this(id, englishString, nParams, param1, param2, param3, null, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams, object param1, object param2, object param3, object param4)
		: this(id, englishString, nParams, param1, param2, param3, param4, null, null)
	{
	}

	public StorageSRData(int id, string englishString, int nParams, object param1, object param2, object param3, object param4, object param5)
		: this(id, englishString, nParams, param1, param2, param3, param4, param5, null)
	{
	}

	private static bool IsTranslatableString(int id)
	{
		return true;
	}
}
