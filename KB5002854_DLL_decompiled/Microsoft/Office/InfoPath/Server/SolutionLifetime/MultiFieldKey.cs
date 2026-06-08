using System.Collections.Generic;
using System.Text;
using System.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class MultiFieldKey
{
	private string[] _fields;

	private readonly int _hashCode;

	internal int Length => _fields.Length;

	internal string this[int index] => _fields[index];

	internal bool IsAnyFieldEmpty
	{
		get
		{
			string[] fields = _fields;
			foreach (string value in fields)
			{
				if (string.IsNullOrEmpty(value))
				{
					return true;
				}
			}
			return false;
		}
	}

	internal MultiFieldKey(List<XPathNavigator> allFields)
		: this(allFields, null, null)
	{
	}

	internal MultiFieldKey(List<XPathNavigator> allFields, XPathNavigator fieldToUseOldValue, string oldValue)
	{
		int num = 0;
		_fields = new string[allFields.Count];
		foreach (XPathNavigator allField in allFields)
		{
			if (allField != null)
			{
				if (fieldToUseOldValue != null && !string.IsNullOrEmpty(oldValue) && fieldToUseOldValue.IsSamePosition(allField))
				{
					_fields[num] = oldValue;
				}
				else
				{
					_fields[num] = allField.Value;
				}
			}
			num++;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] fields = _fields;
		foreach (string value in fields)
		{
			stringBuilder.Append(value);
		}
		_hashCode = stringBuilder.ToString().GetHashCode();
	}

	public override int GetHashCode()
	{
		return _hashCode;
	}
}
