using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Reporting.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AuditCustomQuery : CustomQueryControl
{
	protected const int iWebRestrictionAllWebs = 0;

	protected CheckBox CheckBoxAuditView;

	protected CheckBox CheckBoxAuditUpdate;

	protected CheckBox CheckBoxAuditCheckInOut;

	protected CheckBox CheckBoxAuditMoveCopy;

	protected CheckBox CheckBoxAuditDeleteRestore;

	protected CheckBox CheckBoxAuditWorkflow;

	protected CheckBox CheckBoxAuditCustom;

	protected CheckBox CheckBoxAuditChange;

	protected CheckBox CheckBoxAuditColumnContentType;

	protected CheckBox CheckBoxAuditSearch;

	protected CheckBox CheckBoxAuditPerms;

	protected HtmlInputHidden serializedId;

	protected InputFormSection ifsLocation;

	protected CheckBox CheckBoxLocationList;

	protected InputFormTextBox TxtReportRestrictedList;

	protected DateTimeControl DTCStartDate;

	protected DateTimeControl DTCEndDate;

	protected PeopleEditor userPicker;

	protected SPWeb Web;

	private Hashtable m_query = new Hashtable();

	public override Hashtable Query
	{
		get
		{
			GetQueryFromControls(m_query);
			return m_query;
		}
		set
		{
			if (value != null)
			{
				m_query = value;
			}
			else
			{
				m_query = new Hashtable();
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPContext context = SPContext.GetContext(Context);
		Web = context.Web;
		CommonUtilities.InitializeDatePickerControl(context, DTCStartDate, false, false, false, false);
		CommonUtilities.InitializeDatePickerControl(context, DTCEndDate, false, false, false, false);
		RunReports.GetTargetListAndItem(base.Request, Web, out var _, out var item);
		if (!base.IsPostBack)
		{
			CheckBoxLocationList.Attributes.Add("onclick", "EnableDisableListRestriction()");
			if (item != null)
			{
				((Control)(object)ifsLocation).Visible = false;
				m_query["web"] = item.Web.ID.ToString();
				m_query["List"] = item.ParentList.ID.ToString();
				m_query["ID"] = ((SPItem)item).ID.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				((TextBox)(object)TxtReportRestrictedList).Text = GetGlobalResourceObject("dlcpolicy", "auditcustquery_NoListChoice") as string;
			}
			UpdateControlsFromQuery();
		}
	}

	protected void UpdateControlsFromQuery()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected I4, but got Unknown
		if (m_query.Contains("EventMask"))
		{
			SetControlsFromAuditMask((SPAuditMaskType)m_query["EventMask"]);
		}
		else if (m_query.Contains("EventIds"))
		{
			object obj = m_query["EventIds"];
			if (obj is SPAuditEventType)
			{
				obj = new SPAuditEventType[1] { (SPAuditEventType)(int)(SPAuditEventType)obj };
			}
			SPAuditEventType[] controlsFromAuditIds = obj as SPAuditEventType[];
			SetControlsFromAuditIds(controlsFromAuditIds);
		}
		if (m_query.Contains("UserLogin"))
		{
			SetControlsFromUserLogin((string)m_query["UserLogin"]);
		}
		if (m_query.Contains("RangePreviousDays"))
		{
			SetControlsFromRangePreviousDays((int)m_query["RangePreviousDays"]);
			return;
		}
		if (m_query.Contains("RangeStart"))
		{
			SetControlsFromRangeStart((DateTime)m_query["RangeStart"]);
		}
		if (m_query.Contains("RangeEnd"))
		{
			SetControlsFromRangeEnd((DateTime)m_query["RangeEnd"]);
		}
	}

	protected void SetControlsFromUserLogin(string userLogin)
	{
		if (!string.IsNullOrEmpty(userLogin))
		{
			userPicker.CommaSeparatedAccounts = userLogin;
		}
	}

	protected void SetControlsFromRangePreviousDays(int prevDays)
	{
		DateTime now = DateTime.Now;
		DateTime controlsFromRangeStart = now.Subtract(new TimeSpan(prevDays, 0, 0, 0));
		SetControlsFromRangeStart(controlsFromRangeStart);
		SetControlsFromRangeEnd(now);
	}

	protected void SetControlsFromRangeStart(DateTime start)
	{
		DTCStartDate.SelectedDate = start;
	}

	protected void SetControlsFromRangeEnd(DateTime end)
	{
		DTCEndDate.SelectedDate = end;
	}

	protected void SetControlsFromAuditIds(SPAuditEventType[] events)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected I4, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		SPAuditMaskType val = (SPAuditMaskType)0;
		if (events != null)
		{
			foreach (SPAuditEventType val2 in events)
			{
				switch (val2 - 1)
				{
				case 0:
				case 1:
					val = (SPAuditMaskType)(val | 3);
					continue;
				case 2:
					val = (SPAuditMaskType)(val | 4);
					continue;
				case 3:
					val = (SPAuditMaskType)(val | 8);
					continue;
				case 4:
				case 16:
					val = (SPAuditMaskType)(val | 0x10);
					continue;
				case 5:
					val = (SPAuditMaskType)(val | 0x20);
					continue;
				case 6:
					val = (SPAuditMaskType)(val | 8);
					continue;
				case 7:
					val = (SPAuditMaskType)(val | 0x80);
					continue;
				case 9:
					val = (SPAuditMaskType)(val | 0x200);
					continue;
				case 11:
					val = (SPAuditMaskType)(val | 0x800);
					continue;
				case 12:
					val = (SPAuditMaskType)(val | 0x1000);
					continue;
				case 15:
					val = (SPAuditMaskType)(val | 0x1000);
					continue;
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
					val = (SPAuditMaskType)(val | 0x100);
					continue;
				case 8:
				case 10:
				case 13:
				case 14:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
					continue;
				}
				if ((int)val2 == 100)
				{
				}
			}
		}
		SetControlsFromAuditMask(val);
	}

	protected void SetControlsFromAuditMask(SPAuditMaskType flags)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between Unknown and I4
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Invalid comparison between Unknown and I4
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		CheckBoxAuditView.Checked = (flags & 4) != 0;
		CheckBoxAuditUpdate.Checked = (flags & 0x10) != 0;
		CheckBoxAuditCheckInOut.Checked = (flags & 3) != 0;
		CheckBoxAuditMoveCopy.Checked = (flags & 0x1800) != 0;
		CheckBoxAuditDeleteRestore.Checked = (flags & 0x208) != 0;
		CheckBoxAuditWorkflow.Checked = (flags & 0x400) != 0;
		CheckBoxAuditColumnContentType.Checked = (flags & 0x20) != 0;
		CheckBoxAuditSearch.Checked = (flags & 0x2000) != 0;
		CheckBoxAuditPerms.Checked = (flags & 0x100) != 0;
		bool flag = (flags & -1) == -1;
		CheckBoxAuditCustom.Checked = flag;
		CheckBoxAuditChange.Checked = flag;
	}

	private void GetQueryFromControls(Hashtable htResult)
	{
		htResult.Remove("EventMask");
		SPAuditEventType[] auditEventsFromControls = GetAuditEventsFromControls();
		SPAuditEventType[] array = MergeEventIds((SPAuditEventType[])htResult["EventIds"], auditEventsFromControls);
		htResult.Remove("EventIds");
		if (array != null && array.Length > 0)
		{
			htResult["EventIds"] = array;
		}
		string userLoginFromControls = GetUserLoginFromControls();
		htResult.Remove("UserLogin");
		if (!string.IsNullOrEmpty(userLoginFromControls))
		{
			htResult["UserLogin"] = userLoginFromControls;
		}
		if (!htResult.ContainsKey("ID"))
		{
			htResult.Remove("List");
			htResult.Remove("web");
			if (GetListFromControls(out var webId, out var listId))
			{
				if (webId != Guid.Empty)
				{
					htResult["web"] = webId.ToString();
				}
				if (listId != Guid.Empty)
				{
					htResult["List"] = listId.ToString();
				}
			}
		}
		DateTime rangeStartFromControls = GetRangeStartFromControls();
		htResult.Remove("RangeStart");
		if (rangeStartFromControls > DateTime.MinValue)
		{
			htResult["RangeStart"] = rangeStartFromControls;
		}
		DateTime rangeEndFromControls = GetRangeEndFromControls();
		htResult.Remove("RangeEnd");
		if (rangeEndFromControls < DateTime.MaxValue)
		{
			htResult["RangeEnd"] = rangeEndFromControls;
		}
		htResult.Remove("RangePreviousDays");
	}

	protected SPAuditEventType[] MergeEventIds(SPAuditEventType[] rgaetA, SPAuditEventType[] rgaetB)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected I4, but got Unknown
		Hashtable hashtable = new Hashtable();
		if (rgaetA != null)
		{
			for (int i = 0; i < rgaetA.Length; i++)
			{
				hashtable[rgaetA[i]] = rgaetA[i];
			}
		}
		if (rgaetB != null)
		{
			for (int j = 0; j < rgaetB.Length; j++)
			{
				hashtable[rgaetB[j]] = rgaetB[j];
			}
		}
		SPAuditEventType[] array = (SPAuditEventType[])(object)new SPAuditEventType[hashtable.Count];
		IDictionaryEnumerator enumerator = hashtable.GetEnumerator();
		int num = 0;
		while (enumerator.MoveNext())
		{
			array[num] = (SPAuditEventType)(int)(SPAuditEventType)enumerator.Key;
			num++;
		}
		return array;
	}

	protected SPAuditEventType[] GetAuditEventsFromControls()
	{
		ArrayList arrayList = new ArrayList();
		if (CheckBoxAuditView.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)3);
		}
		if (CheckBoxAuditUpdate.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)5);
			arrayList.Add((object)(SPAuditEventType)17);
		}
		if (CheckBoxAuditCheckInOut.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)1);
			arrayList.Add((object)(SPAuditEventType)2);
		}
		if (CheckBoxAuditMoveCopy.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)13);
			arrayList.Add((object)(SPAuditEventType)16);
			arrayList.Add((object)(SPAuditEventType)12);
		}
		if (CheckBoxAuditDeleteRestore.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)4);
			arrayList.Add((object)(SPAuditEventType)7);
			arrayList.Add((object)(SPAuditEventType)10);
		}
		if (CheckBoxAuditWorkflow.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)11);
		}
		if (CheckBoxAuditCustom.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)100);
		}
		if (CheckBoxAuditChange.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)14);
			arrayList.Add((object)(SPAuditEventType)50);
		}
		if (CheckBoxAuditColumnContentType.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)6);
			arrayList.Add((object)(SPAuditEventType)8);
		}
		if (CheckBoxAuditSearch.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)15);
		}
		if (CheckBoxAuditPerms.Checked)
		{
			arrayList.Add((object)(SPAuditEventType)30);
			arrayList.Add((object)(SPAuditEventType)31);
			arrayList.Add((object)(SPAuditEventType)32);
			arrayList.Add((object)(SPAuditEventType)33);
			arrayList.Add((object)(SPAuditEventType)34);
			arrayList.Add((object)(SPAuditEventType)35);
			arrayList.Add((object)(SPAuditEventType)36);
			arrayList.Add((object)(SPAuditEventType)37);
			arrayList.Add((object)(SPAuditEventType)38);
			arrayList.Add((object)(SPAuditEventType)39);
			arrayList.Add((object)(SPAuditEventType)40);
			arrayList.Add((object)(SPAuditEventType)51);
			arrayList.Add((object)(SPAuditEventType)52);
		}
		return (SPAuditEventType[])arrayList.ToArray(typeof(SPAuditEventType));
	}

	protected string GetUserLoginFromControls()
	{
		string text = userPicker.CommaSeparatedAccounts;
		if (string.IsNullOrEmpty(text))
		{
			text = null;
		}
		return text;
	}

	protected bool GetListFromControls(out Guid webId, out Guid listId)
	{
		if (CheckBoxLocationList.Checked && ((TextBox)(object)TxtReportRestrictedList).Text != GetGlobalResourceObject("dlcpolicy", "auditcustquery_NoListChoice") as string)
		{
			ObjectSerializer.GetIdsFromSerializedId(serializedId.Value, ref listId, ref webId);
			return true;
		}
		webId = Guid.Empty;
		listId = Guid.Empty;
		return false;
	}

	protected DateTime GetRangeStartFromControls()
	{
		DateTime result = DateTime.MinValue;
		if (!DTCStartDate.IsDateEmpty)
		{
			result = DTCStartDate.SelectedDate;
			result = DateTime.SpecifyKind(result, DateTimeKind.Local);
		}
		return result;
	}

	protected DateTime GetRangeEndFromControls()
	{
		DateTime result = DateTime.MaxValue;
		if (!DTCEndDate.IsDateEmpty)
		{
			result = DTCEndDate.SelectedDate;
			result = DateTime.SpecifyKind(result, DateTimeKind.Local);
		}
		return result;
	}
}
