namespace Bling;

public class LanguageScore
{
	private string _003Cbacking_store_003EName;

	private string _003Cbacking_store_003EShortName;

	private string _003Cbacking_store_003EIso639_1_Name;

	private string _003Cbacking_store_003EIso639_3_Name;

	private string _003Cbacking_store_003ECultureName;

	private ulong _003Cbacking_store_003ECharacterCount;

	private float _003Cbacking_store_003ECharacterPercentage;

	private ulong _003Cbacking_store_003EUnitCount;

	private float _003Cbacking_store_003EUnitPercentage;

	private long _003Cbacking_store_003EScore;

	public long Score
	{
		get
		{
			return _003Cbacking_store_003EScore;
		}
		set
		{
			_003Cbacking_store_003EScore = value;
		}
	}

	public float UnitPercentage
	{
		get
		{
			return _003Cbacking_store_003EUnitPercentage;
		}
		set
		{
			_003Cbacking_store_003EUnitPercentage = value;
		}
	}

	public ulong UnitCount
	{
		get
		{
			return _003Cbacking_store_003EUnitCount;
		}
		set
		{
			_003Cbacking_store_003EUnitCount = value;
		}
	}

	public float CharacterPercentage
	{
		get
		{
			return _003Cbacking_store_003ECharacterPercentage;
		}
		set
		{
			_003Cbacking_store_003ECharacterPercentage = value;
		}
	}

	public ulong CharacterCount
	{
		get
		{
			return _003Cbacking_store_003ECharacterCount;
		}
		set
		{
			_003Cbacking_store_003ECharacterCount = value;
		}
	}

	public string CultureName
	{
		get
		{
			return _003Cbacking_store_003ECultureName;
		}
		set
		{
			_003Cbacking_store_003ECultureName = value;
		}
	}

	public string Iso639_3_Name
	{
		get
		{
			return _003Cbacking_store_003EIso639_3_Name;
		}
		set
		{
			_003Cbacking_store_003EIso639_3_Name = value;
		}
	}

	public string Iso639_1_Name
	{
		get
		{
			return _003Cbacking_store_003EIso639_1_Name;
		}
		set
		{
			_003Cbacking_store_003EIso639_1_Name = value;
		}
	}

	public string ShortName
	{
		get
		{
			return _003Cbacking_store_003EShortName;
		}
		set
		{
			_003Cbacking_store_003EShortName = value;
		}
	}

	public string Name
	{
		get
		{
			return _003Cbacking_store_003EName;
		}
		set
		{
			_003Cbacking_store_003EName = value;
		}
	}
}
