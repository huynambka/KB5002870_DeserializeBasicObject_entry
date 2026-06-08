using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class MetricsPage : OperationsPage
{
	private const string DEFAULT_SEVERITY_VALUE = "-2";

	private const string BLANK_SEVERITY_VALUE = "-1";

	protected TextBox TxtLogDirectory;

	protected TextBox TxtDaysToKeepLogs;

	protected TextBox TxtLogMaxSpaceGB;

	protected CheckBox ChkLogMaxSpaceEnabled;

	protected CheckBox ChkFloodProtection;

	protected DropDownList DdlEventLevel;

	protected DropDownList DdlTraceLevel;

	protected Button BtnSave;

	protected TreeView TVCategories;

	private static string GetEventSeverityString(EventSeverity EventSeverity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		string result = null;
		if ((int)EventSeverity <= 40)
		{
			if ((int)EventSeverity <= 10)
			{
				if ((int)EventSeverity != 0)
				{
					if ((int)EventSeverity == 10)
					{
						goto IL_006d;
					}
				}
				else
				{
					result = SPResource.GetString("ULSLevel_None", new object[0]);
				}
			}
			else
			{
				if ((int)EventSeverity == 20 || (int)EventSeverity == 30)
				{
					goto IL_006d;
				}
				if ((int)EventSeverity == 40)
				{
					result = SPResource.GetString("ULSEventLevel_Error", new object[0]);
				}
			}
		}
		else if ((int)EventSeverity <= 70)
		{
			if ((int)EventSeverity != 50 && (int)EventSeverity != 60)
			{
				if ((int)EventSeverity == 70)
				{
					goto IL_00a6;
				}
			}
			else
			{
				result = SPResource.GetString("ULSEventLevel_Warning", new object[0]);
			}
		}
		else
		{
			if ((int)EventSeverity == 80)
			{
				goto IL_00a6;
			}
			if ((int)EventSeverity == 90 || (int)EventSeverity == 100)
			{
				result = SPResource.GetString("ULSEventLevel_Verbose", new object[0]);
			}
		}
		goto IL_00ca;
		IL_006d:
		result = SPResource.GetString("ULSEventLevel_Critical", new object[0]);
		goto IL_00ca;
		IL_00ca:
		return result;
		IL_00a6:
		result = SPResource.GetString("ULSEventLevel_Information", new object[0]);
		goto IL_00ca;
	}

	private static string GetTraceSeverityString(TraceSeverity TraceSeverity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		string result = null;
		if ((int)TraceSeverity <= 15)
		{
			if ((int)TraceSeverity != 0)
			{
				if ((int)TraceSeverity != 10)
				{
					if ((int)TraceSeverity == 15)
					{
						result = SPResource.GetString("ULSTraceLevel_Monitorable", new object[0]);
					}
				}
				else
				{
					result = SPResource.GetString("ULSTraceLevel_Unexpected", new object[0]);
				}
			}
			else
			{
				result = SPResource.GetString("ULSLevel_None", new object[0]);
			}
		}
		else if ((int)TraceSeverity <= 50)
		{
			if ((int)TraceSeverity != 20)
			{
				if ((int)TraceSeverity == 50)
				{
					result = SPResource.GetString("ULSTraceLevel_Medium", new object[0]);
				}
			}
			else
			{
				result = SPResource.GetString("ULSTraceLevel_High", new object[0]);
			}
		}
		else if ((int)TraceSeverity != 100)
		{
			if ((int)TraceSeverity == 200)
			{
				result = SPResource.GetString("ULSTraceLevel_VerboseEx", new object[0]);
			}
		}
		else
		{
			result = SPResource.GetString("ULSTraceLevel_Verbose", new object[0]);
		}
		return result;
	}

	private TreeNode BuildCategoryNode(SPDiagnosticsArea area, SPDiagnosticsCategory cat, out bool isCatCustomized)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		isCatCustomized = false;
		string arg = "";
		string arg2 = "";
		if (cat.EventSeverity != cat.DefaultEventSeverity)
		{
			isCatCustomized = true;
			arg = "class='ms-treenode-bold'";
			string s = SPResource.GetString("metrics_CategoryCustomizedTooltip", new object[1] { GetEventSeverityString(cat.DefaultEventSeverity) });
			arg2 = string.Format(CultureInfo.InvariantCulture, "title=\"{0}\"", new object[1] { HttpUtility.HtmlAttributeEncode(s) });
		}
		string arg3 = "";
		string arg4 = "";
		if (cat.TraceSeverity != cat.DefaultTraceSeverity)
		{
			isCatCustomized = true;
			arg3 = "class='ms-treenode-bold'";
			string s2 = SPResource.GetString("metrics_CategoryCustomizedTooltip", new object[1] { GetTraceSeverityString(cat.DefaultTraceSeverity) });
			arg4 = string.Format(CultureInfo.InvariantCulture, "title=\"{0}\"", new object[1] { HttpUtility.HtmlAttributeEncode(s2) });
		}
		string arg5 = "";
		if (((SPDiagnosticsItem)cat).Hidden || ((SPDiagnosticsItem)area).Hidden || isCatCustomized)
		{
			arg5 = string.Format(CultureInfo.InvariantCulture, "class='{0} {1}'", new object[2]
			{
				(((SPDiagnosticsItem)cat).Hidden || ((SPDiagnosticsItem)area).Hidden) ? "ms-treenode-italic" : "",
				isCatCustomized ? "ms-treenode-bold" : ""
			});
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<div style='width:58%' {0}>", arg5).Append(((SPDiagnosticsItem)cat).LocalizedName).Append("</div>");
		stringBuilder.AppendFormat("<div style='width:21%' {0} {1}>", arg, arg2).Append(GetEventSeverityString(cat.EventSeverity)).Append("</div>");
		stringBuilder.AppendFormat("<div {0} {1}>", arg3, arg4).Append(GetTraceSeverityString(cat.TraceSeverity)).Append("</div>");
		TreeNode treeNode = new TreeNode(stringBuilder.ToString());
		treeNode.SelectAction = TreeNodeSelectAction.None;
		treeNode.Value = CategoryToString(cat);
		treeNode.ToolTip = string.Empty;
		return treeNode;
	}

	private void SortTreeNodes(TreeNode topNode)
	{
		List<TreeNode> list = new List<TreeNode>();
		foreach (TreeNode childNode in topNode.ChildNodes)
		{
			list.Add(childNode);
		}
		list.Sort((TreeNode x, TreeNode y) => x.Value.CompareTo(y.Value));
		topNode.ChildNodes.Clear();
		foreach (TreeNode item3 in list)
		{
			topNode.ChildNodes.Add(item3);
		}
		foreach (TreeNode childNode2 in topNode.ChildNodes)
		{
			list.Clear();
			foreach (TreeNode childNode3 in childNode2.ChildNodes)
			{
				list.Add(childNode3);
			}
			list.Sort((TreeNode x, TreeNode y) => x.Value.CompareTo(y.Value));
			childNode2.ChildNodes.Clear();
			foreach (TreeNode item4 in list)
			{
				childNode2.ChildNodes.Add(item4);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected I4, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected I4, but got Unknown
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		bool flag = SPRequestParameterUtility.QueryStringEquals(base.Request, "hidden", "true", StringComparison.OrdinalIgnoreCase);
		bool flag2 = SPRequestParameterUtility.QueryStringEquals(base.Request, "verboseex", "true", StringComparison.OrdinalIgnoreCase);
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		TxtLogDirectory.Text = SPHttpUtility.NoEncode(local.LogLocation);
		TxtDaysToKeepLogs.Text = SPHttpUtility.NoEncode((object)local.DaysToKeepLogs);
		ChkLogMaxSpaceEnabled.Checked = local.LogMaxDiskSpaceUsageEnabled;
		TxtLogMaxSpaceGB.Text = SPHttpUtility.NoEncode((object)local.LogDiskSpaceUsageGB);
		TxtLogMaxSpaceGB.Enabled = local.LogMaxDiskSpaceUsageEnabled;
		ChkFloodProtection.Checked = local.EventLogFloodProtectionEnabled;
		EventSeverity[] array = (EventSeverity[])(object)new EventSeverity[6]
		{
			default(EventSeverity),
			(EventSeverity)30,
			(EventSeverity)40,
			(EventSeverity)50,
			(EventSeverity)80,
			(EventSeverity)100
		};
		EventSeverity[] array2 = array;
		foreach (EventSeverity val in array2)
		{
			DdlEventLevel.Items.Add(new ListItem(GetEventSeverityString(val), ((int)val).ToString()));
		}
		TraceSeverity[] array3 = (TraceSeverity[])(object)new TraceSeverity[7]
		{
			default(TraceSeverity),
			(TraceSeverity)10,
			(TraceSeverity)15,
			(TraceSeverity)20,
			(TraceSeverity)50,
			(TraceSeverity)100,
			(TraceSeverity)200
		};
		TraceSeverity[] array4 = array3;
		foreach (TraceSeverity val2 in array4)
		{
			if ((int)val2 != 200 || flag2)
			{
				DdlTraceLevel.Items.Add(new ListItem(GetTraceSeverityString(val2), ((int)val2).ToString()));
			}
		}
		TreeNode treeNode = new TreeNode(SPResource.GetString("metrics_all", new object[0]));
		treeNode.SelectAction = TreeNodeSelectAction.None;
		TVCategories.Nodes.Add(treeNode);
		foreach (SPDiagnosticsServiceBase allDiagnosticsService in SPDiagnosticsService.GetAllDiagnosticsServices(SPFarm.Local))
		{
			foreach (SPDiagnosticsArea area in allDiagnosticsService.Areas)
			{
				if (((SPDiagnosticsItem)area).Hidden && !flag)
				{
					continue;
				}
				string text = ((SPDiagnosticsItem)area).Name.Replace(TVCategories.PathSeparator, ' ');
				string text2 = string.Format(CultureInfo.InvariantCulture, "<div>{0}</div>", new object[1] { ((SPDiagnosticsItem)area).LocalizedName });
				TreeNode treeNode2 = TVCategories.FindNode(treeNode.Text + TVCategories.PathSeparator + text);
				if (treeNode2 == null)
				{
					treeNode2 = new TreeNode(text2, text);
					treeNode2.SelectAction = TreeNodeSelectAction.None;
					treeNode.ChildNodes.Add(treeNode2);
				}
				foreach (SPDiagnosticsCategory category in area.Categories)
				{
					if (!((SPDiagnosticsItem)category).Hidden || flag)
					{
						bool isCatCustomized = false;
						TreeNode child = BuildCategoryNode(area, category, out isCatCustomized);
						treeNode2.ChildNodes.Add(child);
						if (isCatCustomized && treeNode2.Text == text2)
						{
							treeNode2.Text = string.Format(CultureInfo.InvariantCulture, "<div class='ms-treenode-bold'>{0}</div>", new object[1] { ((SPDiagnosticsItem)area).LocalizedName });
						}
					}
				}
			}
		}
		SortTreeNodes(treeNode);
	}

	protected void CustomLogDirectoryValidation(object sender, ServerValidateEventArgs e)
	{
		e.IsValid = SPUtilityInternal.IsLogLocationValid(TxtLogDirectory.Text, 224);
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsValid)
		{
			return;
		}
		SPLongOperation val = new SPLongOperation((Page)this);
		val.Begin();
		SPDiagnosticsService local = SPDiagnosticsService.Local;
		local.LogLocation = TxtLogDirectory.Text.Trim();
		local.DaysToKeepLogs = int.Parse(TxtDaysToKeepLogs.Text);
		local.LogMaxDiskSpaceUsageEnabled = ChkLogMaxSpaceEnabled.Checked;
		if (local.LogMaxDiskSpaceUsageEnabled)
		{
			local.LogDiskSpaceUsageGB = int.Parse(TxtLogMaxSpaceGB.Text);
		}
		local.EventLogFloodProtectionEnabled = ChkFloodProtection.Checked;
		((SPPersistedObject)local).Update();
		if (TVCategories.CheckedNodes.Count > 0)
		{
			TraceSeverity? val2 = null;
			EventSeverity? val3 = null;
			bool flag = false;
			bool flag2 = false;
			if (SPUtilityInternal.StsCompareStrings("-2", DdlTraceLevel.SelectedValue))
			{
				flag = true;
			}
			else if (!SPUtilityInternal.StsCompareStrings("-1", DdlTraceLevel.SelectedValue))
			{
				val2 = (TraceSeverity)int.Parse(DdlTraceLevel.SelectedValue);
			}
			if (SPUtilityInternal.StsCompareStrings("-2", DdlEventLevel.SelectedValue))
			{
				flag2 = true;
			}
			else if (!SPUtilityInternal.StsCompareStrings("-1", DdlEventLevel.SelectedValue))
			{
				val3 = (EventSeverity)int.Parse(DdlEventLevel.SelectedValue);
			}
			foreach (SPDiagnosticsServiceBase allDiagnosticsService in SPDiagnosticsService.GetAllDiagnosticsServices(SPFarm.Local))
			{
				SPDiagnosticsServiceBase diagnosticsService = SPDiagnosticsService.GetDiagnosticsService(SPFarm.Local, ((SPPersistedObject)allDiagnosticsService).Id);
				if (!((SPPersistedObject)(object)diagnosticsService != (SPPersistedObject)null))
				{
					continue;
				}
				bool flag3 = false;
				foreach (TreeNode checkedNode in TVCategories.CheckedNodes)
				{
					if (string.IsNullOrEmpty(checkedNode.Value))
					{
						continue;
					}
					SPDiagnosticsCategory val4 = StringToCategory(diagnosticsService, checkedNode.Value);
					if (val4 != null)
					{
						if (flag)
						{
							val4.TraceSeverity = val4.DefaultTraceSeverity;
						}
						if (flag2)
						{
							val4.EventSeverity = val4.DefaultEventSeverity;
						}
						if (val2.HasValue)
						{
							val4.TraceSeverity = val2.Value;
						}
						if (val3.HasValue)
						{
							val4.EventSeverity = val3.Value;
						}
						flag3 = true;
					}
				}
				if (flag3)
				{
					((SPPersistedObject)diagnosticsService).Update();
				}
			}
		}
		val.End(PageToRedirectOnOK, (SPRedirectFlags)16, Context, (string)null);
	}

	private static string CategoryToString(SPDiagnosticsCategory category)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3]
		{
			((SPPersistedObject)category.Area.DiagnosticsService).Id,
			((SPDiagnosticsItem)category.Area).Name,
			((SPDiagnosticsItem)category).Name
		});
	}

	public static SPDiagnosticsCategory StringToCategory(SPDiagnosticsServiceBase manager, string categoryDescriptor)
	{
		string[] array = categoryDescriptor.Split(new char[1] { ':' }, 3);
		if (array.Length == 3)
		{
			Guid guid = new Guid(array[0]);
			string text = array[1];
			string text2 = array[2];
			if (object.Equals(guid, ((SPPersistedObject)manager).Id))
			{
				SPDiagnosticsArea val = manager.Areas[text];
				if (val != null)
				{
					return val.Categories[text2];
				}
			}
		}
		return null;
	}
}
