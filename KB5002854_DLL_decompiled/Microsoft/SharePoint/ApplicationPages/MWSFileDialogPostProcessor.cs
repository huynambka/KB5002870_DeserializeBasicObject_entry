using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

[ClassInterface(ClassInterfaceType.None)]
[Guid("BDEADF27-C265-11d0-BCED-00A0C90AB50F")]
public sealed class MWSFileDialogPostProcessor : MarshalByRefObject, IFileDialogPostProcessor
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Process(Guid guidSite, Guid guidWeb, Guid guidList, WffRequestType iWffRequestType, string strLocation, string strDefaultPresentation, ref string strAlternatePresentation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		if (((int)iWffRequestType != 0 && (int)iWffRequestType != 1) || guidList == Guid.Empty)
		{
			return;
		}
		SPSite val = null;
		SPWeb val2 = null;
		try
		{
			val = new SPSite(guidSite, (SPUrlZone)0);
			val2 = val.OpenWeb(guidWeb);
			if (SPMeeting.GetMeetingInformation(val2).MeetingCount == 0)
			{
				return;
			}
			SPListCollection lists = val2.Lists;
			SPList val3 = lists[guidList];
			if ((int)val3.BaseType != 1 || !val3.MultipleDataList || !SPUtilityInternal.StsCompareStrings(val3.RootFolder.ServerRelativeUrl, strLocation))
			{
				return;
			}
			SPList val4 = null;
			foreach (SPList item in (SPBaseCollection)lists)
			{
				SPList val5 = item;
				if ((int)val5.BaseTemplate == 200)
				{
					val4 = val5;
					break;
				}
			}
			SPQuery val6 = new SPQuery();
			val6.ViewFields = "<FieldRef Name=\"InstanceID\"/><FieldRef Name=\"EventDate\"/>";
			val6.Query = "<Where><Or><Eq><FieldRef Name=\"EventType\"/><Value Type=\"Integer\">0</Value></Eq><Eq><FieldRef Name=\"EventType\"/><Value Type=\"Integer\">2</Value></Eq></Or></Where>";
			val6.DatesInUtc = true;
			SPListItemCollection items = val4.GetItems(val6);
			if (((SPBaseCollection)items).Count == 0)
			{
				return;
			}
			HybridDictionary hybridDictionary = new HybridDictionary();
			foreach (SPListItem item2 in (SPBaseCollection)items)
			{
				SPListItem val7 = item2;
				string key = ((SPItem)val7)["InstanceID"].ToString();
				string value = SPUtility.FormatDate(val2, (DateTime)((SPItem)val7)["EventDate"], (SPDateFormat)1);
				hybridDictionary.Add(key, value);
			}
			StringBuilder stringBuilder = new StringBuilder();
			int length = "<TR fileattribute=folder".Length;
			int length2 = "<TD class=\"ms-vb\">".Length;
			int length3 = "<BODY".Length;
			int num = 0;
			int num2 = 0;
			num2 = strDefaultPresentation.IndexOf("<BODY", num);
			if (-1 == num2)
			{
				num2 = strDefaultPresentation.Length;
				stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num));
			}
			else
			{
				stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num + length3));
				num = num2 + length3;
				stringBuilder.Append(" doclibslist=1");
				while (true)
				{
					num2 = strDefaultPresentation.IndexOf("<TR fileattribute=folder", num);
					if (-1 == num2)
					{
						num2 = strDefaultPresentation.Length;
						stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num));
						break;
					}
					stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num + length));
					num = num2 + length;
					num2 = strDefaultPresentation.IndexOf("<TD class=\"ms-vb\">", num);
					if (-1 == num2)
					{
						num2 = strDefaultPresentation.Length;
						stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num));
						break;
					}
					stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num + length2));
					num = num2 + length2;
					num2 = strDefaultPresentation.IndexOf("<TD class=\"ms-vb\">", num);
					if (-1 == num2)
					{
						num2 = strDefaultPresentation.Length;
						stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num));
						break;
					}
					stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num + length2));
					num = num2 + length2;
					num2 = strDefaultPresentation.IndexOf("</TD>", num);
					if (-1 == num2)
					{
						num2 = strDefaultPresentation.Length;
						stringBuilder.Append(strDefaultPresentation.Substring(num, num2 - num));
						break;
					}
					string text = strDefaultPresentation.Substring(num, num2 - num);
					string text2 = (string)hybridDictionary[text];
					if (text2 != null)
					{
						stringBuilder.Append(text2);
					}
					else
					{
						stringBuilder.Append(text);
					}
					num = num2;
				}
			}
			strAlternatePresentation = stringBuilder.ToString();
		}
		catch
		{
		}
		finally
		{
			if (val2 != null)
			{
				val2.Close();
			}
			if (val != null)
			{
				val.Close();
			}
		}
	}
}
