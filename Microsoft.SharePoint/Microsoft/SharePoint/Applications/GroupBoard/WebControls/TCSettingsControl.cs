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

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003592 RID: 13714
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TCSettingsControl : WebControl
	{
		// Token: 0x1700A3C6 RID: 41926
		// (get) Token: 0x0601FE38 RID: 130616 RVA: 0x00B0CF23 File Offset: 0x00B0B123
		// (set) Token: 0x0601FE39 RID: 130617 RVA: 0x00B0CF48 File Offset: 0x00B0B148
		internal ITimeCardSettings Settings
		{
			get
			{
				if (this.m_Settings == null)
				{
					this.m_Settings = TimeCardSettings.Create(GroupBoardUtility.TimeCardList.ID);
				}
				return this.m_Settings;
			}
			set
			{
				this.m_Settings = value;
			}
		}

		// Token: 0x1700A3C7 RID: 41927
		// (get) Token: 0x0601FE3A RID: 130618 RVA: 0x00B0CF51 File Offset: 0x00B0B151
		// (set) Token: 0x0601FE3B RID: 130619 RVA: 0x00B0CF59 File Offset: 0x00B0B159
		public string JSObjectName
		{
			get
			{
				return this.m_JSObjectName;
			}
			set
			{
				this.m_JSObjectName = value;
			}
		}

		// Token: 0x0601FE3C RID: 130620 RVA: 0x00B0CF64 File Offset: 0x00B0B164
		public string MakeScriptLiteral()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language=\"JavaScript\">");
			stringBuilder.Append(this.MakeNonTaggedScriptLiteral());
			stringBuilder.Append("</script>");
			return stringBuilder.ToString();
		}

		// Token: 0x0601FE3D RID: 130621 RVA: 0x00B0CFA4 File Offset: 0x00B0B1A4
		internal string MakeNonTaggedScriptLiteral()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("var {0} = new Object();", this.JSObjectName);
			stringBuilder.AppendFormat("{0}.scheduledStart = \"{1}\";", this.JSObjectName, this.Settings.OfficeStart.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.scheduledEnd = \"{1}\";", this.JSObjectName, this.Settings.OfficeEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.morningStart = \"{1}\";", this.JSObjectName, this.Settings.MorningStart.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.morningEnd = \"{1}\";", this.JSObjectName, this.Settings.MorningEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.afternoonStart = \"{1}\";", this.JSObjectName, this.Settings.AfternoonStart.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.afternoonEnd = \"{1}\";", this.JSObjectName, this.Settings.AfternoonEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.startTimeOfADay = \"{1}\";", this.JSObjectName, this.Settings.StartTimeOfADay.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.nightWorkStart = \"{1}\";", this.JSObjectName, this.Settings.MidnightStart.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.nightWorkEnd = \"{1}\";", this.JSObjectName, this.Settings.MidnightEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.flex = {1};", this.JSObjectName, this.Settings.Flex ? "true" : "false");
			stringBuilder.AppendFormat("{0}.calcDetails = {1};", this.JSObjectName, this.Settings.CalcDetails ? "true" : "false");
			stringBuilder.AppendFormat("{0}.coreTimeStart = \"{1}\";", this.JSObjectName, this.Settings.CoreTimeStart.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.coreTimeEnd = \"{1}\";", this.JSObjectName, this.Settings.CoreTimeEnd.ToString("HH:mm", CultureInfo.CurrentCulture));
			stringBuilder.AppendFormat("{0}.timeUnit = {1};", this.JSObjectName, this.Settings.TimeUnit);
			stringBuilder.AppendFormat("{0}.restUnit = \"{1}\";", this.JSObjectName, SPHttpUtility.EcmaScriptStringLiteralEncode(this.Settings.RestTimeUnit));
			return stringBuilder.ToString();
		}

		// Token: 0x0601FE3E RID: 130622 RVA: 0x00B0D278 File Offset: 0x00B0B478
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, "__GbwTCSettings__" + this.ClientID))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(Page), "__GbwTCSettings__" + this.ClientID, this.MakeNonTaggedScriptLiteral());
			}
			CssRegistration.Register("groupboard.css");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "timecard.js", false, true);
			}
			else
			{
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "timecard.js", true, true);
			}
			base.OnPreRender(e);
		}

		// Token: 0x04019FF5 RID: 106485
		private ITimeCardSettings m_Settings;

		// Token: 0x04019FF6 RID: 106486
		private string m_JSObjectName;
	}
}
