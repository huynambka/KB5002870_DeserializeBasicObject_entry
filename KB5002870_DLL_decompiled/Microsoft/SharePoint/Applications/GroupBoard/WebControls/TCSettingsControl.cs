using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TCSettingsControl : WebControl
{
	private ITimeCardSettings m_Settings;

	private string m_JSObjectName;

	internal ITimeCardSettings Settings
	{
		get
		{
			if (m_Settings == null)
			{
				m_Settings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
			}
			return m_Settings;
		}
		set
		{
			m_Settings = value;
		}
	}

	public string JSObjectName
	{
		get
		{
			return m_JSObjectName;
		}
		set
		{
			m_JSObjectName = value;
		}
	}

	public string MakeScriptLiteral()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<script language=\"JavaScript\">");
		stringBuilder.Append(MakeNonTaggedScriptLiteral());
		stringBuilder.Append("</script>");
		return stringBuilder.ToString();
	}

	internal string MakeNonTaggedScriptLiteral()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("var {0} = new Object();", JSObjectName);
		stringBuilder.AppendFormat("{0}.scheduledStart = \"{1}\";", JSObjectName, Settings.OfficeStart.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.scheduledEnd = \"{1}\";", JSObjectName, Settings.OfficeEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.morningStart = \"{1}\";", JSObjectName, Settings.MorningStart.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.morningEnd = \"{1}\";", JSObjectName, Settings.MorningEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.afternoonStart = \"{1}\";", JSObjectName, Settings.AfternoonStart.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.afternoonEnd = \"{1}\";", JSObjectName, Settings.AfternoonEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.startTimeOfADay = \"{1}\";", JSObjectName, Settings.StartTimeOfADay.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.nightWorkStart = \"{1}\";", JSObjectName, Settings.MidnightStart.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.nightWorkEnd = \"{1}\";", JSObjectName, Settings.MidnightEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.flex = {1};", JSObjectName, Settings.Flex ? "true" : "false");
		stringBuilder.AppendFormat("{0}.calcDetails = {1};", JSObjectName, Settings.CalcDetails ? "true" : "false");
		stringBuilder.AppendFormat("{0}.coreTimeStart = \"{1}\";", JSObjectName, Settings.CoreTimeStart.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.coreTimeEnd = \"{1}\";", JSObjectName, Settings.CoreTimeEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
		stringBuilder.AppendFormat("{0}.timeUnit = {1};", JSObjectName, Settings.TimeUnit);
		stringBuilder.AppendFormat("{0}.restUnit = \"{1}\";", JSObjectName, SPHttpUtility.EcmaScriptStringLiteralEncode(Settings.RestTimeUnit));
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, "__GbwTCSettings__" + ClientID))
		{
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(Page), "__GbwTCSettings__" + ClientID, MakeNonTaggedScriptLiteral());
		}
		CssRegistration.Register("groupboard.css");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "timecard.js", localizable: false, defer: true);
		}
		else
		{
			ScriptLink.RegisterScriptAfterUI(this, Page, "timecard.js", localizable: true, defer: true);
		}
		base.OnPreRender(e);
	}
}
