using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FEC RID: 8172
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiffUtility
	{
		// Token: 0x06014268 RID: 82536 RVA: 0x007CDBDC File Offset: 0x007CBDDC
		private SPDiffUtility()
		{
		}

		// Token: 0x170060DC RID: 24796
		// (get) Token: 0x06014269 RID: 82537 RVA: 0x007CDBE4 File Offset: 0x007CBDE4
		// (set) Token: 0x0601426A RID: 82538 RVA: 0x007CDBEB File Offset: 0x007CBDEB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string InsertOpenTag
		{
			get
			{
				return SPDiffUtility.m_InsertOpenTag;
			}
			set
			{
				SPDiffUtility.m_InsertOpenTag = value;
			}
		}

		// Token: 0x170060DD RID: 24797
		// (get) Token: 0x0601426B RID: 82539 RVA: 0x007CDBF3 File Offset: 0x007CBDF3
		// (set) Token: 0x0601426C RID: 82540 RVA: 0x007CDBFA File Offset: 0x007CBDFA
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string InsertCloseTag
		{
			get
			{
				return SPDiffUtility.m_InsertCloseTag;
			}
			set
			{
				SPDiffUtility.m_InsertCloseTag = value;
			}
		}

		// Token: 0x170060DE RID: 24798
		// (get) Token: 0x0601426D RID: 82541 RVA: 0x007CDC02 File Offset: 0x007CBE02
		// (set) Token: 0x0601426E RID: 82542 RVA: 0x007CDC09 File Offset: 0x007CBE09
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string DeleteOpenTag
		{
			get
			{
				return SPDiffUtility.m_DeleteOpenTag;
			}
			set
			{
				SPDiffUtility.m_DeleteOpenTag = value;
			}
		}

		// Token: 0x170060DF RID: 24799
		// (get) Token: 0x0601426F RID: 82543 RVA: 0x007CDC11 File Offset: 0x007CBE11
		// (set) Token: 0x06014270 RID: 82544 RVA: 0x007CDC18 File Offset: 0x007CBE18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string DeleteCloseTag
		{
			get
			{
				return SPDiffUtility.m_DeleteCloseTag;
			}
			set
			{
				SPDiffUtility.m_DeleteCloseTag = value;
			}
		}

		// Token: 0x170060E0 RID: 24800
		// (get) Token: 0x06014271 RID: 82545 RVA: 0x007CDC20 File Offset: 0x007CBE20
		// (set) Token: 0x06014272 RID: 82546 RVA: 0x007CDC27 File Offset: 0x007CBE27
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string ChangeOpenTag
		{
			get
			{
				return SPDiffUtility.m_ChangeOpenTag;
			}
			set
			{
				SPDiffUtility.m_ChangeOpenTag = value;
			}
		}

		// Token: 0x170060E1 RID: 24801
		// (get) Token: 0x06014273 RID: 82547 RVA: 0x007CDC2F File Offset: 0x007CBE2F
		// (set) Token: 0x06014274 RID: 82548 RVA: 0x007CDC36 File Offset: 0x007CBE36
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.StaticSetter)]
		public static string ChangeCloseTag
		{
			get
			{
				return SPDiffUtility.m_ChangeCloseTag;
			}
			set
			{
				SPDiffUtility.m_ChangeCloseTag = value;
			}
		}

		// Token: 0x170060E2 RID: 24802
		// (get) Token: 0x06014275 RID: 82549 RVA: 0x007CDC3E File Offset: 0x007CBE3E
		internal static Regex Delimiter
		{
			get
			{
				if (SPDiffUtility.s_reDelim == null)
				{
					SPDiffUtility.s_reDelim = new Regex("(?<delim>[^\\<\\s]+\\s*|(\\<[^>]*\\>\\s*)+|\\<+)", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant);
				}
				return SPDiffUtility.s_reDelim;
			}
		}

		// Token: 0x06014276 RID: 82550 RVA: 0x007CDC60 File Offset: 0x007CBE60
		private static string[] BreakString(string input)
		{
			MatchCollection matchCollection = SPDiffUtility.Delimiter.Matches(input);
			int count = matchCollection.Count;
			string[] array = new string[count];
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				if (num < count)
				{
					array[num] = match.Value;
					num++;
				}
			}
			return array;
		}

		// Token: 0x06014277 RID: 82551 RVA: 0x007CDCE4 File Offset: 0x007CBEE4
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
			string[] array = SPDiffUtility.BreakString(str1);
			string[] array2 = SPDiffUtility.BreakString(str2);
			DiffElement[] editScript = SPDiffUtility.GetEditScript(array, array2, maxDifferences);
			if (editScript == null)
			{
				return SPDiffUtility.QuickDiff(array, array2);
			}
			return SPDiffUtility.GenerateMarkedUpString(editScript, array);
		}

		// Token: 0x06014278 RID: 82552 RVA: 0x007CDD50 File Offset: 0x007CBF50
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
					int num;
					if (j == -i || (j != i && negativeArray[j - 1] < negativeArray[j + 1]))
					{
						num = negativeArray[j + 1];
					}
					else
					{
						num = negativeArray[j - 1] + 1;
					}
					int num2 = num - j;
					while (num < arr1.Length && num2 < arr2.Length && arr1[num].Equals(arr2[num2]))
					{
						num++;
						num2++;
					}
					negativeArray[j] = num;
					if (num >= arr1.Length && num2 >= arr2.Length)
					{
						int k = i;
						int num3 = j;
						DiffElement[] array = new DiffElement[k];
						Regex regex = new Regex("^\\<.*>", RegexOptions.None);
						while (k > 0)
						{
							NegativeArray negativeArray2 = (NegativeArray)arrayList[k];
							NegativeArray negativeArray3 = (NegativeArray)arrayList[k - 1];
							int num4 = negativeArray2[num3];
							int num5 = num4 - num3;
							for (;;)
							{
								array[k - 1].location = num4;
								if (num3 != k && num4 == negativeArray3[num3 + 1])
								{
									goto Block_9;
								}
								if (num3 != -k && num4 == negativeArray3[num3 - 1] + 1)
								{
									goto Block_12;
								}
								if (num4 > 0 && num5 > 0 && arr1[num4 - 1].Equals(arr2[num5 - 1]))
								{
									num4--;
									num5--;
								}
							}
							IL_0235:
							k--;
							continue;
							Block_9:
							num3++;
							string text = (array[k - 1].inserted = arr2[num5 - 1]);
							if (regex.IsMatch(text))
							{
								array[k - 1].action = DiffAction.INSERTHTML;
								goto IL_0235;
							}
							array[k - 1].action = DiffAction.INSERT;
							goto IL_0235;
							Block_12:
							num3--;
							text = arr1[num4 - 1];
							if (regex.IsMatch(text))
							{
								array[k - 1].action = DiffAction.DELETEHTML;
								goto IL_0235;
							}
							array[k - 1].action = DiffAction.DELETE;
							goto IL_0235;
						}
						return array;
					}
				}
			}
			return null;
		}

		// Token: 0x06014279 RID: 82553 RVA: 0x007CDFBC File Offset: 0x007CC1BC
		private static string GenerateMarkedUpString(DiffElement[] editScript, string[] arr1)
		{
			int i = 0;
			StringBuilder stringBuilder = new StringBuilder();
			int j = 0;
			while (j < arr1.Length)
			{
				if (i < editScript.Length && editScript[i].action == DiffAction.INSERT && editScript[i].location <= j)
				{
					stringBuilder.Append(SPDiffUtility.InsertOpenTag);
					do
					{
						stringBuilder.Append(editScript[i].inserted);
						i++;
					}
					while (i < editScript.Length && editScript[i].action == DiffAction.INSERT && editScript[i].location <= j);
					stringBuilder.Append(SPDiffUtility.InsertCloseTag);
				}
				else if (i < editScript.Length && editScript[i].action == DiffAction.INSERTHTML && editScript[i].location <= j)
				{
					stringBuilder.Append(editScript[i].inserted);
					i++;
				}
				else if (i < editScript.Length && editScript[i].action == DiffAction.DELETE && editScript[i].location == j + 1)
				{
					stringBuilder.Append(SPDiffUtility.DeleteOpenTag);
					do
					{
						stringBuilder.Append(arr1[j]);
						i++;
						j++;
					}
					while (i < editScript.Length && editScript[i].action == DiffAction.DELETE && editScript[i].location == j + 1 && j < arr1.Length);
					stringBuilder.Append(SPDiffUtility.DeleteCloseTag);
				}
				else if (i < editScript.Length && editScript[i].action == DiffAction.DELETEHTML && editScript[i].location == j + 1)
				{
					i++;
					j++;
				}
				else
				{
					stringBuilder.Append(arr1[j]);
					j++;
				}
			}
			while (i < editScript.Length)
			{
				if (editScript[i].action == DiffAction.INSERT)
				{
					stringBuilder.Append(SPDiffUtility.InsertOpenTag);
					do
					{
						stringBuilder.Append(editScript[i].inserted);
						i++;
					}
					while (i < editScript.Length && editScript[i].action == DiffAction.INSERT);
					stringBuilder.Append(SPDiffUtility.InsertCloseTag);
				}
				else if (i < editScript.Length && editScript[i].action == DiffAction.INSERTHTML)
				{
					stringBuilder.Append(editScript[i].inserted);
					i++;
				}
				else
				{
					i++;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601427A RID: 82554 RVA: 0x007CE1F0 File Offset: 0x007CC3F0
		private static string QuickDiff(string[] arr1, string[] arr2)
		{
			int num = Math.Min(arr1.Length, arr2.Length);
			string[] array = new string[num];
			int i = 0;
			int j = 0;
			StringBuilder stringBuilder = new StringBuilder();
			while (j < num)
			{
				if (!arr1[arr1.Length - j - 1].Equals(arr2[arr2.Length - j - 1]))
				{
					break;
				}
				array[j] = arr1[arr1.Length - j - 1];
				j++;
			}
			while (i < num && i < num - j && arr1[i].Equals(arr2[i]))
			{
				stringBuilder.Append(arr1[i]);
				i++;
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
				stringBuilder.Append(SPDiffUtility.DeleteOpenTag);
				while (i < arr1.Length - j)
				{
					stringBuilder.Append(arr1[i]);
					i++;
				}
				stringBuilder.Append(SPDiffUtility.DeleteCloseTag);
			}
			else
			{
				stringBuilder.Append(SPDiffUtility.ChangeOpenTag);
				while (i < num2)
				{
					stringBuilder.Append(arr2[i]);
					i++;
				}
				stringBuilder.Append(SPDiffUtility.ChangeCloseTag);
			}
			for (j--; j >= 0; j--)
			{
				stringBuilder.Append(array[j]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601427B RID: 82555 RVA: 0x007CE33C File Offset: 0x007CC53C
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
			foreach (object obj in rootControl.Controls)
			{
				Control control = (Control)obj;
				Control control2 = SPDiffUtility.FindChildControlByIdRecursive(control, idOfControlToFind);
				if (control2 != null)
				{
					return control2;
				}
			}
			return null;
		}

		// Token: 0x0400D34F RID: 54095
		private static string m_InsertOpenTag = string.Concat(new string[]
		{
			"<span class=\"ms-diffinsert\" tabindex=\"0\" title=\"",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAdded", new object[0])),
			"\"><label class=\"ms-hidden\">",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAddedStart", new object[0])),
			"</label>"
		});

		// Token: 0x0400D350 RID: 54096
		private static string m_InsertCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffAddedEnd", new object[0])) + "</label></span>";

		// Token: 0x0400D351 RID: 54097
		private static string m_DeleteOpenTag = string.Concat(new string[]
		{
			"<span class=\"ms-diffdelete\" tabindex=\"0\" title=\"",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeleted", new object[0])),
			"\"><label class=\"ms-hidden\">",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeletedStart", new object[0])),
			"</label>"
		});

		// Token: 0x0400D352 RID: 54098
		private static string m_DeleteCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffDeletedEnd", new object[0])) + "</label></span>";

		// Token: 0x0400D353 RID: 54099
		private static string m_ChangeOpenTag = string.Concat(new string[]
		{
			"<span class=\"ms-diffinsert\" tabindex=\"0\" title=\"",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChanged", new object[0])),
			"\"><label class=\"ms-hidden\">",
			SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChangedStart", new object[0])),
			"</label>"
		});

		// Token: 0x0400D354 RID: 54100
		private static string m_ChangeCloseTag = "<label class=\"ms-hidden\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("VersionDiffChangedEnd", new object[0])) + "</label></span>";

		// Token: 0x0400D355 RID: 54101
		private static Regex s_reDelim;
	}
}
