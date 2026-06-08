using System;
using System.Net;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200085E RID: 2142
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsCondition : SPAutoSerializingObject
	{
		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x060057CD RID: 22477 RVA: 0x002A4540 File Offset: 0x002A2740
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x060057CE RID: 22478 RVA: 0x002A4548 File Offset: 0x002A2748
		public string Pattern
		{
			get
			{
				return this.m_Pattern;
			}
		}

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x060057CF RID: 22479 RVA: 0x002A4550 File Offset: 0x002A2750
		public SPDiagnosticsConditionField Field
		{
			get
			{
				return this.m_Field;
			}
		}

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x060057D0 RID: 22480 RVA: 0x002A4558 File Offset: 0x002A2758
		public DateTime Expiration
		{
			get
			{
				return this.m_ExpTime;
			}
		}

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x060057D1 RID: 22481 RVA: 0x002A4560 File Offset: 0x002A2760
		public bool IsExpired
		{
			get
			{
				return DateTime.Compare(DateTime.UtcNow, this.m_ExpTime) >= 0;
			}
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x002A4578 File Offset: 0x002A2778
		public SPDiagnosticsCondition()
		{
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x002A4580 File Offset: 0x002A2780
		public SPDiagnosticsCondition(string name, string pattern, SPDiagnosticsConditionField field, uint expiration)
			: this(name, pattern, field)
		{
			if (string.IsNullOrWhiteSpace(name) && this.NeedsName(field))
			{
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrWhiteSpace(pattern))
			{
				throw new ArgumentNullException("pattern");
			}
			if (expiration > 525600U)
			{
				throw new ArgumentOutOfRangeException("expiration");
			}
			this.m_ExpTime = DateTime.UtcNow.AddMinutes(expiration);
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x002A45F0 File Offset: 0x002A27F0
		internal SPDiagnosticsCondition(string name, string pattern, SPDiagnosticsConditionField field)
		{
			this.m_ExpTime = DateTime.MaxValue;
			this.m_Name = name;
			this.m_Pattern = pattern;
			this.m_Field = field;
			this.m_Regex = SPDiagnosticsCondition.BuildRegex(pattern);
			SPDiagnosticsCondition.UpdateMachineName();
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x002A462C File Offset: 0x002A282C
		internal bool Matches(HttpRequest request)
		{
			if (this.IsExpired)
			{
				return false;
			}
			bool flag = (string.IsNullOrEmpty(this.m_Name) && this.NeedsName(this.m_Field)) || null == this.m_Regex;
			if (flag)
			{
				return false;
			}
			string text = null;
			switch (this.m_Field)
			{
			case SPDiagnosticsConditionField.Cookie:
			{
				HttpCookie httpCookie = request.Cookies[this.m_Name];
				if (httpCookie != null)
				{
					text = httpCookie.Value;
				}
				break;
			}
			case SPDiagnosticsConditionField.Header:
				text = request.Headers[this.m_Name];
				break;
			case SPDiagnosticsConditionField.Url:
				text = request.Url.ToString();
				break;
			case SPDiagnosticsConditionField.UrlParam:
				text = SPRequestParameterUtility.GetValue<string>(request, this.m_Name);
				break;
			case SPDiagnosticsConditionField.MachineName:
				text = SPDiagnosticsCondition.s_MachineName;
				break;
			}
			return text != null && this.m_Regex.Match(text).Success;
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x002A4700 File Offset: 0x002A2900
		internal bool Matches(string userName)
		{
			if (this.IsExpired)
			{
				return false;
			}
			bool flag = (string.IsNullOrEmpty(this.m_Name) && this.NeedsName(this.m_Field)) || null == this.m_Regex;
			return !flag && this.m_Field == SPDiagnosticsConditionField.UserId && this.m_Regex.Match(userName).Success;
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x002A4760 File Offset: 0x002A2960
		private static Regex BuildRegex(string pattern)
		{
			if (pattern == null)
			{
				return null;
			}
			pattern = Regex.Escape(pattern);
			pattern = pattern.Replace("\\*", "(.*?)").Replace("\\?", ".");
			return new Regex("(?>^" + pattern + "$)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x002A47B4 File Offset: 0x002A29B4
		private static void UpdateMachineName()
		{
			if (SPDiagnosticsCondition.s_MachineName == null)
			{
				try
				{
					SPDiagnosticsCondition.s_MachineName = Dns.GetHostName();
				}
				catch
				{
					ULS.SendTraceTag(2187799U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not resolve full machine name from DNS for diagnostics conditions.");
					SPDiagnosticsCondition.s_MachineName = Environment.MachineName;
				}
			}
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x002A4808 File Offset: 0x002A2A08
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			this.m_Regex = SPDiagnosticsCondition.BuildRegex(this.m_Pattern);
			SPDiagnosticsCondition.UpdateMachineName();
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x002A4826 File Offset: 0x002A2A26
		private bool NeedsName(SPDiagnosticsConditionField field)
		{
			return SPDiagnosticsConditionField.Url != field && SPDiagnosticsConditionField.MachineName != field && SPDiagnosticsConditionField.UserId != field;
		}

		// Token: 0x04003577 RID: 13687
		[Persisted]
		private DateTime m_ExpTime;

		// Token: 0x04003578 RID: 13688
		[Persisted]
		private string m_Name;

		// Token: 0x04003579 RID: 13689
		[Persisted]
		private string m_Pattern;

		// Token: 0x0400357A RID: 13690
		[Persisted]
		private SPDiagnosticsConditionField m_Field;

		// Token: 0x0400357B RID: 13691
		private Regex m_Regex;

		// Token: 0x0400357C RID: 13692
		private static string s_MachineName;
	}
}
