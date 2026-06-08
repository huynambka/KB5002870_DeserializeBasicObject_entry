using System.Collections.Generic;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class StringDictionaryPropertyBagAccessor : PropertyBagAccessor
{
	private IDictionary<string, string> dictionary;

	protected StringDictionaryPropertyBagAccessor(IDictionary<string, string> dictionary)
	{
		this.dictionary = dictionary;
	}

	public static StringDictionaryPropertyBagAccessor Create(IDictionary<string, string> dictionary)
	{
		if (dictionary == null)
		{
			return null;
		}
		return new StringDictionaryPropertyBagAccessor(dictionary);
	}

	protected override string GetStringCore(string propertyNamec)
	{
		string value = null;
		if (!dictionary.TryGetValue(propertyNamec, out value))
		{
			return null;
		}
		return value;
	}

	protected override bool SetStringCore(string propertyNamec, string value)
	{
		if (GetStringCore(propertyNamec) == value)
		{
			return false;
		}
		if (value == null)
		{
			dictionary.Remove(propertyNamec);
		}
		else
		{
			dictionary[propertyNamec] = value;
		}
		return true;
	}
}
