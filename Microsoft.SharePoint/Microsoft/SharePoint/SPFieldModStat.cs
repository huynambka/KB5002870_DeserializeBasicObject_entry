using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001407 RID: 5127
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldModStat : SPFieldChoice
	{
		// Token: 0x0600CD69 RID: 52585 RVA: 0x00520EAC File Offset: 0x0051F0AC
		public SPFieldModStat(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD6A RID: 52586 RVA: 0x00520EB6 File Offset: 0x0051F0B6
		internal SPFieldModStat(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E3F RID: 15935
		// (get) Token: 0x0600CD6B RID: 52587 RVA: 0x00520EC0 File Offset: 0x0051F0C0
		public override Type FieldValueType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x17003E40 RID: 15936
		// (get) Token: 0x0600CD6C RID: 52588 RVA: 0x00520ECC File Offset: 0x0051F0CC
		internal override bool ShowInVersionHistoryDefault
		{
			get
			{
				return !base.Hidden;
			}
		}

		// Token: 0x17003E41 RID: 15937
		// (get) Token: 0x0600CD6D RID: 52589 RVA: 0x00520ED7 File Offset: 0x0051F0D7
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileModStatField();
			}
		}

		// Token: 0x0600CD6E RID: 52590 RVA: 0x00520EDE File Offset: 0x0051F0DE
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600CD6F RID: 52591 RVA: 0x00520EFC File Offset: 0x0051F0FC
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			if (this.statusApproved == null)
			{
				this.statusApproved = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusApproved", new object[0]);
				this.statusRejected = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusRejected", new object[0]);
				this.statusPending = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusPending", new object[0]);
				this.statusDraft = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusDraft", new object[0]);
				this.statusScheduled = SPResource.GetString(CultureInfo.CurrentUICulture, "ModerationStatusScheduled", new object[0]);
			}
			string text;
			if (value is string)
			{
				text = (string)value;
			}
			else
			{
				text = Convert.ToString(value, CultureInfo.InvariantCulture);
			}
			if (text == null || text.Length != 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			string text2;
			switch (text[0])
			{
			case '0':
				text2 = this.statusApproved;
				break;
			case '1':
				text2 = this.statusRejected;
				break;
			case '2':
				text2 = this.statusPending;
				break;
			case '3':
				text2 = this.statusDraft;
				break;
			case '4':
				text2 = this.statusScheduled;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return text2;
		}

		// Token: 0x0600CD70 RID: 52592 RVA: 0x00521030 File Offset: 0x0051F230
		public static string TextFieldValueFromValue(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			string text;
			switch (Convert.ToInt32(value, CultureInfo.InvariantCulture))
			{
			case 0:
				text = SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusApproved", new object[0]);
				break;
			case 1:
				text = SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusRejected", new object[0]);
				break;
			case 2:
				text = SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusPending", new object[0]);
				break;
			case 3:
				text = SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusDraft", new object[0]);
				break;
			case 4:
				text = SPResource.GetString(CultureInfo.InvariantCulture, "ModerationStatusScheduled", new object[0]);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			return text;
		}

		// Token: 0x040083A5 RID: 33701
		private string statusApproved;

		// Token: 0x040083A6 RID: 33702
		private string statusRejected;

		// Token: 0x040083A7 RID: 33703
		private string statusPending;

		// Token: 0x040083A8 RID: 33704
		private string statusDraft;

		// Token: 0x040083A9 RID: 33705
		private string statusScheduled;
	}
}
