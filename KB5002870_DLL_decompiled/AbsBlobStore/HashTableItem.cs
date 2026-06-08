namespace AbsBlobStore;

public class HashTableItem
{
	public string Key;

	public string Value;

	public HashTableItem()
	{
		Key = "";
		Value = "";
	}

	public HashTableItem(string key, string value)
	{
		Key = key;
		Value = value;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is HashTableItem hashTableItem))
		{
			return false;
		}
		if (Key == hashTableItem.Key)
		{
			return Value == hashTableItem.Value;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
