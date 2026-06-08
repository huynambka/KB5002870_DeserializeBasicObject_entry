using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FCD RID: 8141
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPLongOperation : IDisposable
	{
		// Token: 0x17006082 RID: 24706
		// (get) Token: 0x06014126 RID: 82214 RVA: 0x007C6828 File Offset: 0x007C4A28
		// (set) Token: 0x06014127 RID: 82215 RVA: 0x007C685C File Offset: 0x007C4A5C
		internal static SPLongOperation CurrentLongOperation
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					return httpContext.Items[typeof(SPLongOperation)] as SPLongOperation;
				}
				return null;
			}
			private set
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null)
				{
					httpContext.Items[typeof(SPLongOperation)] = value;
				}
			}
		}

		// Token: 0x17006083 RID: 24707
		// (get) Token: 0x06014128 RID: 82216 RVA: 0x007C6888 File Offset: 0x007C4A88
		private static string GearFileContent
		{
			get
			{
				if (SPLongOperation.s_strGearFileContent == null)
				{
					string text = null;
					string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\gear.aspx", SPUtility.ContextCompatibilityLevel);
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							text = File.ReadAllText(versionedGenericSetupPath);
						}
					}
					catch (Exception)
					{
						throw;
					}
					text = text.Replace("<%--", "<!--");
					text = text.Replace("--%>", "-->");
					string text2 = "<%@[^%>]+%>";
					Regex regex = new Regex(text2);
					text = regex.Replace(text, "");
					SPLongOperation.s_strGearFileContent = text;
				}
				string text3 = "";
				if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					if (!SPKillSwitch.IsActivated(new Guid("9E8A77B4-7CAA-417F-B980-CA52EE8E5834"), "01/30/2018", "STS_XSSBugInWorkingOnItPage"))
					{
						text3 = SPLongOperation.s_strGearFileContent.Replace(SPLongOperation.s_strDefaultCSS, "<link rel='stylesheet' type='text/css' href=\"" + HttpUtility.HtmlAttributeEncode(CssLink.MakeCssUrl(SPContext.Current.Web, "default", false)) + "\" />");
					}
					else
					{
						text3 = SPLongOperation.s_strGearFileContent.Replace(SPLongOperation.s_strDefaultCSS, "<link rel='stylesheet' type='text/css' href='" + CssLink.MakeCssUrl(SPContext.Current.Web, "default", false) + "' />");
					}
				}
				return text3;
			}
		}

		// Token: 0x17006084 RID: 24708
		// (get) Token: 0x06014129 RID: 82217 RVA: 0x007C69DC File Offset: 0x007C4BDC
		private static Regex RegexResource
		{
			get
			{
				if (SPLongOperation.s_regexResource == null)
				{
					Regex regex = new Regex(SPLongOperation.RegexResourcePattern, RegexOptions.Compiled);
					SPLongOperation.s_regexResource = regex;
				}
				return SPLongOperation.s_regexResource;
			}
		}

		// Token: 0x0601412A RID: 82218 RVA: 0x007C6A08 File Offset: 0x007C4C08
		private static string ReplaceLocResourcePlaceholder(string input)
		{
			StringBuilder stringBuilder = new StringBuilder(input.Length);
			int num = 0;
			Match match = SPLongOperation.RegexResource.Match(input);
			while (match.Success)
			{
				stringBuilder.Append(input.Substring(num, match.Index - num));
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				string text = HttpContext.GetGlobalResourceObject(value, value2, CultureInfo.CurrentUICulture) as string;
				text = SPHttpUtility.HtmlEncode(text);
				stringBuilder.Append(text);
				num = match.Index + match.Length;
				match = match.NextMatch();
			}
			if (num < input.Length)
			{
				stringBuilder.Append(input.Substring(num, input.Length - num));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601412B RID: 82219 RVA: 0x007C6AD4 File Offset: 0x007C4CD4
		public SPLongOperation(Page page)
			: this()
		{
		}

		// Token: 0x0601412C RID: 82220 RVA: 0x007C6ADC File Offset: 0x007C4CDC
		internal SPLongOperation()
		{
			this.m_context = HttpContext.Current;
			this.m_ichLine = -1;
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				this.m_strLeadingHTML = SPResource.GetString("GearPleaseWait", new object[0]);
				return;
			}
			this.m_strLeadingHTML = SPResource.GetString("WorkingOnItMessage", new object[0]);
		}

		// Token: 0x17006085 RID: 24709
		// (get) Token: 0x0601412D RID: 82221 RVA: 0x007C6B37 File Offset: 0x007C4D37
		// (set) Token: 0x0601412E RID: 82222 RVA: 0x007C6B3F File Offset: 0x007C4D3F
		public string LeadingHTML
		{
			get
			{
				return this.m_strLeadingHTML;
			}
			set
			{
				this.m_strLeadingHTML = value;
			}
		}

		// Token: 0x17006086 RID: 24710
		// (get) Token: 0x0601412F RID: 82223 RVA: 0x007C6B48 File Offset: 0x007C4D48
		// (set) Token: 0x06014130 RID: 82224 RVA: 0x007C6B50 File Offset: 0x007C4D50
		public string TrailingHTML
		{
			get
			{
				return this.m_strTrailingHTML;
			}
			set
			{
				this.m_strTrailingHTML = value;
			}
		}

		// Token: 0x06014131 RID: 82225 RVA: 0x007C6B59 File Offset: 0x007C4D59
		public void Begin()
		{
			this.Begin(true);
		}

		// Token: 0x06014132 RID: 82226 RVA: 0x007C6B64 File Offset: 0x007C4D64
		internal void Begin(bool closeGearPageDiv)
		{
			if (this.m_bLongOperationStarted)
			{
				return;
			}
			if (!DeltaPage.IsRenderingDelta(this.m_context))
			{
				string text = SPLongOperation.GearFileContent;
				text = text.Replace("<%=System.Threading.Thread.CurrentThread.CurrentUICulture.LCID%>", Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
				this.m_srGearAspx = new StringReader(text);
				this.WriteGearToSearchString(SPLongOperation.m_strTargetDots);
				if (closeGearPageDiv)
				{
					this.WriteGearToSearchString("SPLongOperation.EndGearPageDiv");
					this.m_bGearPageDivEnded = true;
				}
			}
			else if (closeGearPageDiv)
			{
				this.m_bGearPageDivEnded = true;
			}
			SPLongOperation.CurrentLongOperation = this;
			this.m_bLongOperationStarted = true;
		}

		// Token: 0x06014133 RID: 82227 RVA: 0x007C6BFA File Offset: 0x007C4DFA
		public static void Begin(SPLongOperation.BeginOperation beginOperation)
		{
			SPLongOperation.Begin(null, null, beginOperation);
		}

		// Token: 0x06014134 RID: 82228 RVA: 0x007C6C04 File Offset: 0x007C4E04
		public static void Begin(string leadingHtml, string trailingHtml, SPLongOperation.BeginOperation beginOperation)
		{
			if (beginOperation == null)
			{
				throw new ArgumentNullException("beginOperation");
			}
			using (SPLongOperation splongOperation = new SPLongOperation())
			{
				if (leadingHtml != null)
				{
					splongOperation.LeadingHTML = leadingHtml;
				}
				else if (SPUtility.ContextCompatibilityLevel >= 15)
				{
					splongOperation.LeadingHTML = SPResource.GetString("WorkingOnItMessage", new object[0]);
				}
				if (trailingHtml != null)
				{
					splongOperation.TrailingHTML = trailingHtml;
				}
				splongOperation.Begin(true);
				try
				{
					beginOperation(splongOperation);
				}
				catch (Exception ex)
				{
					if (ex.GetType() != typeof(ThreadAbortException))
					{
						SPUtility.RedirectToErrorPage(ex.Message, null, null, HttpContext.Current);
					}
				}
			}
		}

		// Token: 0x06014135 RID: 82229 RVA: 0x007C6CC0 File Offset: 0x007C4EC0
		public void End(string strRedirectPage)
		{
			this.End(strRedirectPage, SPRedirectFlags.Static, HttpContext.Current, null);
		}

		// Token: 0x06014136 RID: 82230 RVA: 0x007C6CD0 File Offset: 0x007C4ED0
		public void End(string strProposedRedirect, SPRedirectFlags rgfRedirect, HttpContext context, string queryString)
		{
			this.End(strProposedRedirect, rgfRedirect, context, queryString, null);
		}

		// Token: 0x06014137 RID: 82231 RVA: 0x007C6CE0 File Offset: 0x007C4EE0
		public void End(string strProposedRedirect, SPRedirectFlags rgfRedirect, HttpContext context, string queryString, string strScript)
		{
			string text;
			if (!SPUtility.DetermineRedirectUrl(strProposedRedirect, rgfRedirect, context, queryString, out text))
			{
				text = strProposedRedirect;
			}
			if (DeltaPage.IsRenderingDelta(context))
			{
				DeltaPage deltaPage = context.Handler as DeltaPage;
				if (deltaPage != null)
				{
					deltaPage.Redirect(context, text, true);
				}
				this.m_bLongOperationEnded = true;
				SPLongOperation.CurrentLongOperation = null;
				return;
			}
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
			string text3 = string.Format(CultureInfo.InvariantCulture, "window.location.href = '{0}';", new object[] { text2 });
			if (strScript != null)
			{
				text3 = strScript + text3;
			}
			this.EndScript(text3);
		}

		// Token: 0x06014138 RID: 82232 RVA: 0x007C6D6B File Offset: 0x007C4F6B
		public void EndScript(string strScript)
		{
			this.EndScript(strScript, true);
		}

		// Token: 0x06014139 RID: 82233 RVA: 0x007C6D75 File Offset: 0x007C4F75
		internal void EndScriptAndContinueResponse(string strScript)
		{
			this.EndScript("\r\n            var gearPage = document.getElementById('ms-loading-box');\r\n            if(null != gearPage)\r\n            {\r\n                gearPage.parentNode.removeChild(gearPage);\r\n            }\r\n            var bodyElement = document.getElementById('ms-loading-body');\r\n            if (null != bodyElement)\r\n            {\r\n                bodyElement.id = '';\r\n            }" + (strScript ?? string.Empty), false);
		}

		// Token: 0x0601413A RID: 82234 RVA: 0x007C6D94 File Offset: 0x007C4F94
		private void EndScript(string strScript, bool endResponse)
		{
			if (this.m_bLongOperationEnded)
			{
				return;
			}
			this.m_bLongOperationEnded = true;
			if (this.m_ichLine > -1)
			{
				if (!this.m_bGearPageDivEnded)
				{
					this.WriteGearRestOfLine(SPLongOperation.m_strTargetDots);
					this.WriteGearToSearchString("SPLongOperation.EndGearPageDiv");
				}
				this.WriteGearRestOfLine("SPLongOperation.EndGearPageDiv");
			}
			this.WriteGearToSearchString(SPLongOperation.m_strNextPageScript);
			this.m_context.Response.Write(strScript);
			this.WriteGearRemaining();
			this.m_srGearAspx.Close();
			this.m_srGearAspx = null;
			if (endResponse)
			{
				this.m_context.Response.Flush();
				try
				{
					this.m_context.Response.End();
				}
				catch (ThreadAbortException)
				{
				}
			}
			SPLongOperation.CurrentLongOperation = null;
		}

		// Token: 0x0601413B RID: 82235 RVA: 0x007C6E58 File Offset: 0x007C5058
		private void WriteGearToSearchString(string strOfInterest)
		{
			while ((this.m_strLineGearAspx = this.m_srGearAspx.ReadLine()) != null)
			{
				this.m_ichLine = this.m_strLineGearAspx.IndexOf(strOfInterest);
				if (this.m_ichLine > -1)
				{
					this.m_context.Response.Write(SPLongOperation.ReplaceLocResourcePlaceholder(this.m_strLineGearAspx.Substring(0, this.m_ichLine)));
					break;
				}
				if (this.m_strLeadingHTML != null && this.m_strLineGearAspx.IndexOf(SPLongOperation.m_strTargetLeading) > -1)
				{
					this.m_context.Response.Write(this.m_strLeadingHTML + "\n");
				}
				else if (SPUtility.ContextCompatibilityLevel < 15 && this.m_strTrailingHTML != null && this.m_strLineGearAspx.IndexOf(SPLongOperation.m_strTargetTrailing) > -1)
				{
					this.m_context.Response.Write("<br /><br />" + this.m_strTrailingHTML + "\n");
				}
				else if (this.m_strLineGearAspx.IndexOf(SPLongOperation.s_strDialogCSS) > -1 && SPContext.Current.IsPopUI)
				{
					this.m_context.Response.Write("<link rel=\"stylesheet\" type=\"text/css\" href=\"/" + SPUtility.ContextLayoutsFolder + "/styles/dlgframe.css\"/>");
				}
				else
				{
					this.m_context.Response.Write(SPLongOperation.ReplaceLocResourcePlaceholder(this.m_strLineGearAspx + "\n"));
				}
			}
			this.m_context.Response.Flush();
		}

		// Token: 0x0601413C RID: 82236 RVA: 0x007C6FD0 File Offset: 0x007C51D0
		private void WriteGearRestOfLine(string strOfInterest)
		{
			if (this.m_ichLine > -1)
			{
				string text = this.m_strLineGearAspx.Substring(this.m_ichLine + strOfInterest.Length);
				this.m_context.Response.Write(SPLongOperation.ReplaceLocResourcePlaceholder(text + "\n"));
				this.m_ichLine = -1;
			}
		}

		// Token: 0x0601413D RID: 82237 RVA: 0x007C7028 File Offset: 0x007C5228
		private void WriteGearRemaining()
		{
			while ((this.m_strLineGearAspx = this.m_srGearAspx.ReadLine()) != null)
			{
				this.m_context.Response.Write(SPLongOperation.ReplaceLocResourcePlaceholder(this.m_strLineGearAspx + "\n"));
			}
		}

		// Token: 0x0601413E RID: 82238 RVA: 0x007C7072 File Offset: 0x007C5272
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0601413F RID: 82239 RVA: 0x007C707B File Offset: 0x007C527B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.m_srGearAspx != null)
				{
					this.m_srGearAspx.Dispose();
				}
				SPLongOperation.CurrentLongOperation = null;
			}
		}

		// Token: 0x0400D24C RID: 53836
		private const string END_GEAR_PAGE_DIV = "SPLongOperation.EndGearPageDiv";

		// Token: 0x0400D24D RID: 53837
		private const string GEAR_REMOVAL_SCRIPT = "\r\n            var gearPage = document.getElementById('ms-loading-box');\r\n            if(null != gearPage)\r\n            {\r\n                gearPage.parentNode.removeChild(gearPage);\r\n            }\r\n            var bodyElement = document.getElementById('ms-loading-body');\r\n            if (null != bodyElement)\r\n            {\r\n                bodyElement.id = '';\r\n            }";

		// Token: 0x0400D24E RID: 53838
		private TextReader m_srGearAspx;

		// Token: 0x0400D24F RID: 53839
		private string m_strLineGearAspx;

		// Token: 0x0400D250 RID: 53840
		private int m_ichLine;

		// Token: 0x0400D251 RID: 53841
		private string m_strLeadingHTML;

		// Token: 0x0400D252 RID: 53842
		private string m_strTrailingHTML;

		// Token: 0x0400D253 RID: 53843
		private HttpContext m_context;

		// Token: 0x0400D254 RID: 53844
		private bool m_bLongOperationStarted;

		// Token: 0x0400D255 RID: 53845
		private bool m_bGearPageDivEnded;

		// Token: 0x0400D256 RID: 53846
		private bool m_bLongOperationEnded;

		// Token: 0x0400D257 RID: 53847
		private static string m_strTargetDots = "SPLongOperation.Dots";

		// Token: 0x0400D258 RID: 53848
		private static string m_strTargetLeading = "<!-- LEADING HTML -->";

		// Token: 0x0400D259 RID: 53849
		private static string m_strTargetTrailing = "<!-- TRAILING HTML -->";

		// Token: 0x0400D25A RID: 53850
		private static string s_strDialogCSS = "<!-- DIALOG CSS -->";

		// Token: 0x0400D25B RID: 53851
		private static string s_strDefaultCSS = "<!-- DEFAULT CSS -->";

		// Token: 0x0400D25C RID: 53852
		private static string m_strNextPageScript = "SPLongOperation.NextPageScript";

		// Token: 0x0400D25D RID: 53853
		private static string s_strGearFileContent = null;

		// Token: 0x0400D25E RID: 53854
		private static string RegexResourcePattern = "<SharePoint:EncodedLiteral\\s+runat=['\"]server['\"]\\s+text=['\"]<%\\$\\w+:(?<filename>\\w+)\\W+(?<stringname>\\w+)%>['\"]\\s+EncodeMethod=['\"]HtmlEncode['\"]/>";

		// Token: 0x0400D25F RID: 53855
		private static Regex s_regexResource;

		// Token: 0x02001FCE RID: 8142
		// (Invoke) Token: 0x06014142 RID: 82242
		public delegate void BeginOperation(SPLongOperation longOperation);
	}
}
