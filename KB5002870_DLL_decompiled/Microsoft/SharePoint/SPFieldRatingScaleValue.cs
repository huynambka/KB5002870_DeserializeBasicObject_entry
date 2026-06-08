using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldRatingScaleValue
{
	private const string delimiter = ";#";

	private const string numberDelimiter = "#";

	private ArrayList m_alQuestionsWithAnswers = new ArrayList();

	public int Count => m_alQuestionsWithAnswers.Count;

	public string this[int index]
	{
		get
		{
			if (m_alQuestionsWithAnswers.Count == 0)
			{
				return string.Empty;
			}
			return (string)m_alQuestionsWithAnswers[index];
		}
	}

	public SPFieldRatingScaleValue()
	{
	}

	public SPFieldRatingScaleValue(string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		int num = 0;
		while (num < fieldValue.Length)
		{
			int num2 = fieldValue.IndexOf(";#", num);
			if (num2 < 0)
			{
				break;
			}
			string text = fieldValue.Substring(num, num2 - num);
			num = num2 + 2;
			num2 = fieldValue.IndexOf("#", num);
			if (num2 < 0)
			{
				break;
			}
			string text2 = fieldValue.Substring(num, num2 - num);
			m_alQuestionsWithAnswers.Add(text + ";#" + text2);
			num = num2 + 1;
		}
	}

	public void Add(string choiceValue, int choiceNumber)
	{
		m_alQuestionsWithAnswers.Add(choiceValue + ";#" + Convert.ToInt32(choiceNumber, CultureInfo.InvariantCulture));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		for (int i = 0; i < m_alQuestionsWithAnswers.Count; i++)
		{
			stringBuilder.Append(m_alQuestionsWithAnswers[i]);
			stringBuilder.Append("#");
		}
		if (stringBuilder.Length <= 0)
		{
			return string.Empty;
		}
		return stringBuilder.ToString();
	}
}
