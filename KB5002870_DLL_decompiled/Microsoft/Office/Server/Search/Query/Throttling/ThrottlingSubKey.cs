namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class ThrottlingSubKey<TKey>
{
	internal bool All { get; private set; }

	internal TKey Value { get; private set; }

	internal ThrottlingSubKey()
	{
		All = true;
	}

	internal ThrottlingSubKey(TKey value)
	{
		All = false;
		Value = value;
	}

	internal void SetValue(TKey value)
	{
		All = false;
		Value = value;
	}

	internal void SetAll()
	{
		All = true;
	}

	public override int GetHashCode()
	{
		if (All || Value == null)
		{
			return 0;
		}
		return Value.GetHashCode();
	}
}
