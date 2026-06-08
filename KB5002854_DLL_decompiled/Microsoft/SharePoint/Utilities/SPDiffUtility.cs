using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPDiffUtility
{
	private static string m_InsertOpenTag = "<span class=\"ms-diffinsert\" tabindex=\"0\" title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAdded")) + "\"><label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAddedStart")) + "</label>";

	private static string m_InsertCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAddedEnd")) + "</label></span>";

	private static string m_DeleteOpenTag = "<span class=\"ms-diffdelete\" tabindex=\"0\" title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeleted")) + "\"><label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeletedStart")) + "</label>";

	private static string m_DeleteCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeletedEnd")) + "</label></span>";

	private static string m_ChangeOpenTag = "<span class=\"ms-diffinsert\" tabindex=\"0\" title=\"" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChanged")) + "\"><label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChangedStart")) + "</label>";

	private static string m_ChangeCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChangedEnd")) + "</label></span>";

	private static Regex s_reDelim;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string InsertOpenTag
	{
		get
		{
			return m_InsertOpenTag;
		}
		set
		{
			m_InsertOpenTag = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string InsertCloseTag
	{
		get
		{
			return m_InsertCloseTag;
		}
		set
		{
			m_InsertCloseTag = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string DeleteOpenTag
	{
		get
		{
			return m_DeleteOpenTag;
		}
		set
		{
			m_DeleteOpenTag = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string DeleteCloseTag
	{
		get
		{
			return m_DeleteCloseTag;
		}
		set
		{
			m_DeleteCloseTag = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string ChangeOpenTag
	{
		get
		{
			return m_ChangeOpenTag;
		}
		set
		{
			m_ChangeOpenTag = value;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
	public static string ChangeCloseTag
	{
		get
		{
			return m_ChangeCloseTag;
		}
		set
		{
			m_ChangeCloseTag = value;
		}
	}

	internal static Regex Delimiter
	{
		get
		{
			if (s_reDelim == null)
			{
				s_reDelim = new Regex("(?<delim>[^\\<\\s]+\\s*|(\\<[^>]*\\>\\s*)+|\\<+)", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);
			}
			return s_reDelim;
		}
	}

	private SPDiffUtility()
	{
	}

	private static string[] BreakString(string input)
	{
		MatchCollection matchCollection = Delimiter.Matches(input);
		int count = matchCollection.Count;
		string[] array = new string[count];
		int num = 0;
		foreach (Match item in matchCollection)
		{
			if (num < count)
			{
				array[num] = item.Value;
				num++;
			}
		}
		return array;
	}

	public static string Diff(string str1, string str2, int maxDifferences)
	{
		if (str1 == null)
		{
			throw new ArgumentNullException("str1");
		}
		if (str2 == null)
		{
			throw new ArgumentNullException("str2");
		}
		if (str1.Length == str2.Length && str1 == str2)
		{
			return str1;
		}
		string[] arr = BreakString(str1);
		string[] arr2 = BreakString(str2);
		DiffElement[] editScript = GetEditScript(arr, arr2, maxDifferences);
		if (editScript == null)
		{
			return QuickDiff(arr, arr2);
		}
		return GenerateMarkedUpString(editScript, arr);
	}

	private static DiffElement[] GetEditScript(string[] arr1, string[] arr2, int maxDifferences)
	{
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i <= maxDifferences; i++)
		{
			NegativeArray negativeArray;
			if (i == 0)
			{
				negativeArray = new NegativeArray(1);
				arrayList.Add(negativeArray);
				negativeArray[1] = 0;
			}
			else
			{
				negativeArray = new NegativeArray(i, (NegativeArray)arrayList[i - 1]);
				arrayList.Add(negativeArray);
			}
			for (int j = -i; j <= i; j += 2)
			{
				int num = ((j != -i && (j == i || negativeArray[j - 1] >= negativeArray[j + 1])) ? (negativeArray[j - 1] + 1) : negativeArray[j + 1]);
				int num2 = num - j;
				while (num < arr1.Length && num2 < arr2.Length && arr1[num].Equals(arr2[num2]))
				{
					num++;
					num2++;
				}
				negativeArray[j] = num;
				if (num < arr1.Length || num2 < arr2.Length)
				{
					continue;
				}
				int num3 = i;
				int num4 = j;
				DiffElement[] array = new DiffElement[num3];
				Regex regex = new Regex("^\\<.*>", RegexOptions.None);
				while (num3 > 0)
				{
					NegativeArray negativeArray2 = (NegativeArray)arrayList[num3];
					NegativeArray negativeArray3 = (NegativeArray)arrayList[num3 - 1];
					int num5 = negativeArray2[num4];
					int num6 = num5 - num4;
					while (true)
					{
						array[num3 - 1].location = num5;
						if (num4 != num3 && num5 == negativeArray3[num4 + 1])
						{
							num4++;
							if (regex.IsMatch(array[num3 - 1].inserted = arr2[num6 - 1]))
							{
								array[num3 - 1].action = DiffAction.INSERTHTML;
							}
							else
							{
								array[num3 - 1].action = DiffAction.INSERT;
							}
							break;
						}
						if (num4 != -num3 && num5 == negativeArray3[num4 - 1] + 1)
						{
							num4--;
							string input = arr1[num5 - 1];
							if (regex.IsMatch(input))
							{
								array[num3 - 1].action = DiffAction.DELETEHTML;
							}
							else
							{
								array[num3 - 1].action = DiffAction.DELETE;
							}
							break;
						}
						if (num5 > 0 && num6 > 0 && arr1[num5 - 1].Equals(arr2[num6 - 1]))
						{
							num5--;
							num6--;
						}
					}
					num3--;
				}
				return array;
			}
		}
		return null;
	}

	private static string GenerateMarkedUpString(DiffElement[] editScript, string[] arr1)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = 0;
		while (num2 < arr1.Length)
		{
			if (num < editScript.Length && editScript[num].action == DiffAction.INSERT && editScript[num].location <= num2)
			{
				stringBuilder.Append(InsertOpenTag);
				do
				{
					stringBuilder.Append(editScript[num].inserted);
					num++;
				}
				while (num < editScript.Length && editScript[num].action == DiffAction.INSERT && editScript[num].location <= num2);
				stringBuilder.Append(InsertCloseTag);
			}
			else if (num < editScript.Length && editScript[num].action == DiffAction.INSERTHTML && editScript[num].location <= num2)
			{
				stringBuilder.Append(editScript[num].inserted);
				num++;
			}
			else if (num < editScript.Length && editScript[num].action == DiffAction.DELETE && editScript[num].location == num2 + 1)
			{
				stringBuilder.Append(DeleteOpenTag);
				do
				{
					stringBuilder.Append(arr1[num2]);
					num++;
					num2++;
				}
				while (num < editScript.Length && editScript[num].action == DiffAction.DELETE && editScript[num].location == num2 + 1 && num2 < arr1.Length);
				stringBuilder.Append(DeleteCloseTag);
			}
			else if (num < editScript.Length && editScript[num].action == DiffAction.DELETEHTML && editScript[num].location == num2 + 1)
			{
				num++;
				num2++;
			}
			else
			{
				stringBuilder.Append(arr1[num2]);
				num2++;
			}
		}
		while (num < editScript.Length)
		{
			if (editScript[num].action == DiffAction.INSERT)
			{
				stringBuilder.Append(InsertOpenTag);
				do
				{
					stringBuilder.Append(editScript[num].inserted);
					num++;
				}
				while (num < editScript.Length && editScript[num].action == DiffAction.INSERT);
				stringBuilder.Append(InsertCloseTag);
			}
			else if (num < editScript.Length && editScript[num].action == DiffAction.INSERTHTML)
			{
				stringBuilder.Append(editScript[num].inserted);
				num++;
			}
			else
			{
				num++;
			}
		}
		return stringBuilder.ToString();
	}

	private static string QuickDiff(string[] arr1, string[] arr2)
	{
		int num = Math.Min(arr1.Length, arr2.Length);
		string[] array = new string[num];
		int i = 0;
		int j = 0;
		StringBuilder stringBuilder = new StringBuilder();
		for (; j < num && arr1[arr1.Length - j - 1].Equals(arr2[arr2.Length - j - 1]); j++)
		{
			array[j] = arr1[arr1.Length - j - 1];
		}
		for (; i < num && i < num - j && arr1[i].Equals(arr2[i]); i++)
		{
			stringBuilder.Append(arr1[i]);
		}
		bool flag = false;
		int num2 = arr2.Length - j;
		if (i >= num2)
		{
			flag = true;
		}
		else if (i == num2 - 1)
		{
			Regex regex = new Regex("^\\<.*>", RegexOptions.None);
			flag = string.IsNullOrEmpty(arr2[i]) || regex.IsMatch(arr2[i]);
		}
		if (flag)
		{
			stringBuilder.Append(DeleteOpenTag);
			for (; i < arr1.Length - j; i++)
			{
				stringBuilder.Append(arr1[i]);
			}
			stringBuilder.Append(DeleteCloseTag);
		}
		else
		{
			stringBuilder.Append(ChangeOpenTag);
			for (; i < num2; i++)
			{
				stringBuilder.Append(arr2[i]);
			}
			stringBuilder.Append(ChangeCloseTag);
		}
		for (j--; j >= 0; j--)
		{
			stringBuilder.Append(array[j]);
		}
		return stringBuilder.ToString();
	}

	internal static Control FindChildControlByIdRecursive(Control rootControl, string idOfControlToFind)
	{
		if (string.IsNullOrEmpty(idOfControlToFind) || rootControl == null)
		{
			return null;
		}
		if (rootControl.ID == idOfControlToFind)
		{
			return rootControl;
		}
		foreach (Control control2 in rootControl.Controls)
		{
			Control control = FindChildControlByIdRecursive(control2, idOfControlToFind);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}
}
