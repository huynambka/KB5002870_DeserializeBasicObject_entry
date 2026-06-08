namespace Microsoft.BusinessData.Infrastructure.SecureStore;

public sealed class CustomSettingItem
{
	public string Key { get; set; }

	public string Value { get; set; }

	public CustomSettingItem()
	{
	}

	public CustomSettingItem(string key, string value)
	{
		Key = key;
		Value = value;
	}
}
