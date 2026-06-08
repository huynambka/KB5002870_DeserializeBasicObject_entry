using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldMultiChoiceValue
{
	private const string delimiter = ";#";

	private ArrayList m_choiceValues = new ArrayList();

	public static string Delimiter => ";#";

	public int Count => m_choiceValues.Count;

	public string this[int index]
	{
		get
		{
			if (m_choiceValues.Count == 0)
			{
				return string.Empty;
			}
			return (string)m_choiceValues[index];
		}
	}

	public SPFieldMultiChoiceValue()
	{
	}

	public SPFieldMultiChoiceValue(string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		if (!fieldValue.StartsWith(Delimiter))
		{
			fieldValue = ";#" + fieldValue + ";#";
		}
		int num = 2;
		while (num < fieldValue.Length)
		{
			int num2 = fieldValue.IndexOf(";#", num);
			if (num2 < 0)
			{
				break;
			}
			if (num2 > num)
			{
				string value = fieldValue.Substring(num, num2 - num);
				m_choiceValues.Add(value);
			}
			num = num2 + 2;
		}
	}

	public void Add(string choiceValue)
	{
		m_choiceValues.Add(choiceValue);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		for (int i = 0; i < m_choiceValues.Count; i++)
		{
			if (!string.IsNullOrEmpty((string)m_choiceValues[i]))
			{
				stringBuilder.Append(";#");
				stringBuilder.Append(m_choiceValues[i]);
			}
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append(";#");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
