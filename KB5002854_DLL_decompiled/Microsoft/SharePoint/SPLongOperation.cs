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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPLongOperation : IDisposable
{
	public delegate void BeginOperation(SPLongOperation longOperation);

	private const string END_GEAR_PAGE_DIV = "SPLongOperation.EndGearPageDiv";

	private const string GEAR_REMOVAL_SCRIPT = "\r\n            var gearPage = document.getElementById('ms-loading-box');\r\n            if(null != gearPage)\r\n            {\r\n                gearPage.parentNode.removeChild(gearPage);\r\n            }\r\n            var bodyElement = document.getElementById('ms-loading-body');\r\n            if (null != bodyElement)\r\n            {\r\n                bodyElement.id = '';\r\n            }";

	private TextReader m_srGearAspx;

	private string m_strLineGearAspx;

	private int m_ichLine;

	private string m_strLeadingHTML;

	private string m_strTrailingHTML;

	private HttpContext m_context;

	private bool m_bLongOperationStarted;

	private bool m_bGearPageDivEnded;

	private bool m_bLongOperationEnded;

	private static string m_strTargetDots = "SPLongOperation.Dots";

	private static string m_strTargetLeading = "<!-- LEADING HTML -->";

	private static string m_strTargetTrailing = "<!-- TRAILING HTML -->";

	private static string s_strDialogCSS = "<!-- DIALOG CSS -->";

	private static string s_strDefaultCSS = "<!-- DEFAULT CSS -->";

	private static string m_strNextPageScript = "SPLongOperation.NextPageScript";

	private static string s_strGearFileContent = null;

	private static string RegexResourcePattern = "<SharePoint:EncodedLiteral\\s+runat=['\"]server['\"]\\s+text=['\"]<%\\$\\w+:(?<filename>\\w+)\\W+(?<stringname>\\w+)%>['\"]\\s+EncodeMethod=['\"]HtmlEncode['\"]/>";

	private static Regex s_regexResource;

	internal static SPLongOperation CurrentLongOperation
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				return current.Items[typeof(SPLongOperation)] as SPLongOperation;
			}
			return null;
		}
		private set
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				current.Items[typeof(SPLongOperation)] = value;
			}
		}
	}

	private static string GearFileContent
	{
		get
		{
			if (s_strGearFileContent == null)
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
				string pattern = "<%@[^%>]+%>";
				Regex regex = new Regex(pattern);
				text = regex.Replace(text, "");
				s_strGearFileContent = text;
			}
			string result = "";
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				result = (SPKillSwitch.IsActivated(new Guid("9E8A77B4-7CAA-417F-B980-CA52EE8E5834"), "01/30/2018", "STS_XSSBugInWorkingOnItPage") ? s_strGearFileContent.Replace(s_strDefaultCSS, "<link rel='stylesheet' type='text/css' href='" + CssLink.MakeCssUrl(SPContext.Current.Web, "default", bInDesign: false) + "' />") : s_strGearFileContent.Replace(s_strDefaultCSS, "<link rel='stylesheet' type='text/css' href=\"" + HttpUtility.HtmlAttributeEncode(CssLink.MakeCssUrl(SPContext.Current.Web, "default", bInDesign: false)) + "\" />"));
			}
			return result;
		}
	}

	private static Regex RegexResource
	{
		get
		{
			if (s_regexResource == null)
			{
				Regex regex = new Regex(RegexResourcePattern, RegexOptions.Compiled);
				s_regexResource = regex;
			}
			return s_regexResource;
		}
	}

	public string LeadingHTML
	{
		get
		{
			return m_strLeadingHTML;
		}
		set
		{
			m_strLeadingHTML = value;
		}
	}

	public string TrailingHTML
	{
		get
		{
			return m_strTrailingHTML;
		}
		set
		{
			m_strTrailingHTML = value;
		}
	}

	private static string ReplaceLocResourcePlaceholder(string input)
	{
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		int num = 0;
		Match match = RegexResource.Match(input);
		while (match.Success)
		{
			stringBuilder.Append(input.Substring(num, match.Index - num));
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			string valueToEncode = HttpContext.GetGlobalResourceObject(value, value2, CultureInfo.CurrentUICulture) as string;
			valueToEncode = SPHttpUtility.HtmlEncode(valueToEncode);
			stringBuilder.Append(valueToEncode);
			num = match.Index + match.Length;
			match = match.NextMatch();
		}
		if (num < input.Length)
		{
			stringBuilder.Append(input.Substring(num, input.Length - num));
		}
		return stringBuilder.ToString();
	}

	public SPLongOperation(Page page)
		: this()
	{
	}

	internal SPLongOperation()
	{
		m_context = HttpContext.Current;
		m_ichLine = -1;
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			m_strLeadingHTML = SPResource.GetString("GearPleaseWait");
		}
		else
		{
			m_strLeadingHTML = SPResource.GetString("WorkingOnItMessage");
		}
	}

	public void Begin()
	{
		Begin(closeGearPageDiv: true);
	}

	internal void Begin(bool closeGearPageDiv)
	{
		if (m_bLongOperationStarted)
		{
			return;
		}
		if (!DeltaPage.IsRenderingDelta(m_context))
		{
			string gearFileContent = GearFileContent;
			gearFileContent = gearFileContent.Replace("<%=System.Threading.Thread.CurrentThread.CurrentUICulture.LCID%>", Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
			m_srGearAspx = new StringReader(gearFileContent);
			WriteGearToSearchString(m_strTargetDots);
			if (closeGearPageDiv)
			{
				WriteGearToSearchString("SPLongOperation.EndGearPageDiv");
				m_bGearPageDivEnded = true;
			}
		}
		else if (closeGearPageDiv)
		{
			m_bGearPageDivEnded = true;
		}
		CurrentLongOperation = this;
		m_bLongOperationStarted = true;
	}

	public static void Begin(BeginOperation beginOperation)
	{
		Begin(null, null, beginOperation);
	}

	public static void Begin(string leadingHtml, string trailingHtml, BeginOperation beginOperation)
	{
		if (beginOperation == null)
		{
			throw new ArgumentNullException("beginOperation");
		}
		using SPLongOperation sPLongOperation = new SPLongOperation();
		if (leadingHtml != null)
		{
			sPLongOperation.LeadingHTML = leadingHtml;
		}
		else if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			sPLongOperation.LeadingHTML = SPResource.GetString("WorkingOnItMessage");
		}
		if (trailingHtml != null)
		{
			sPLongOperation.TrailingHTML = trailingHtml;
		}
		sPLongOperation.Begin(closeGearPageDiv: true);
		try
		{
			beginOperation(sPLongOperation);
		}
		catch (Exception ex)
		{
			if (ex.GetType() != typeof(ThreadAbortException))
			{
				SPUtility.RedirectToErrorPage(ex.Message, null, null, HttpContext.Current);
			}
		}
	}

	public void End(string strRedirectPage)
	{
		End(strRedirectPage, SPRedirectFlags.Static, HttpContext.Current, null);
	}

	public void End(string strProposedRedirect, SPRedirectFlags rgfRedirect, HttpContext context, string queryString)
	{
		End(strProposedRedirect, rgfRedirect, context, queryString, null);
	}

	public void End(string strProposedRedirect, SPRedirectFlags rgfRedirect, HttpContext context, string queryString, string strScript)
	{
		if (!SPUtility.DetermineRedirectUrl(strProposedRedirect, rgfRedirect, context, queryString, out var urlRedirect))
		{
			urlRedirect = strProposedRedirect;
		}
		if (DeltaPage.IsRenderingDelta(context))
		{
			if (context.Handler is DeltaPage deltaPage)
			{
				deltaPage.Redirect(context, urlRedirect, fEndResponse: true);
			}
			m_bLongOperationEnded = true;
			CurrentLongOperation = null;
			return;
		}
		string text = SPHttpUtility.EcmaScriptStringLiteralEncode(urlRedirect);
		string text2 = string.Format(CultureInfo.InvariantCulture, "window.location.href = '{0}';", new object[1] { text });
		if (strScript != null)
		{
			text2 = strScript + text2;
		}
		EndScript(text2);
	}

	public void EndScript(string strScript)
	{
		EndScript(strScript, endResponse: true);
	}

	internal void EndScriptAndContinueResponse(string strScript)
	{
		EndScript("\r\n            var gearPage = document.getElementById('ms-loading-box');\r\n            if(null != gearPage)\r\n            {\r\n                gearPage.parentNode.removeChild(gearPage);\r\n            }\r\n            var bodyElement = document.getElementById('ms-loading-body');\r\n            if (null != bodyElement)\r\n            {\r\n                bodyElement.id = '';\r\n            }" + (strScript ?? string.Empty), endResponse: false);
	}

	private void EndScript(string strScript, bool endResponse)
	{
		if (m_bLongOperationEnded)
		{
			return;
		}
		m_bLongOperationEnded = true;
		if (m_ichLine > -1)
		{
			if (!m_bGearPageDivEnded)
			{
				WriteGearRestOfLine(m_strTargetDots);
				WriteGearToSearchString("SPLongOperation.EndGearPageDiv");
			}
			WriteGearRestOfLine("SPLongOperation.EndGearPageDiv");
		}
		WriteGearToSearchString(m_strNextPageScript);
		m_context.Response.Write(strScript);
		WriteGearRemaining();
		m_srGearAspx.Close();
		m_srGearAspx = null;
		if (endResponse)
		{
			m_context.Response.Flush();
			try
			{
				m_context.Response.End();
			}
			catch (ThreadAbortException)
			{
			}
		}
		CurrentLongOperation = null;
	}

	private void WriteGearToSearchString(string strOfInterest)
	{
		while ((m_strLineGearAspx = m_srGearAspx.ReadLine()) != null)
		{
			m_ichLine = m_strLineGearAspx.IndexOf(strOfInterest);
			if (m_ichLine > -1)
			{
				m_context.Response.Write(ReplaceLocResourcePlaceholder(m_strLineGearAspx.Substring(0, m_ichLine)));
				break;
			}
			if (m_strLeadingHTML != null && m_strLineGearAspx.IndexOf(m_strTargetLeading) > -1)
			{
				m_context.Response.Write(m_strLeadingHTML + "\n");
			}
			else if (SPUtility.ContextCompatibilityLevel < 15 && m_strTrailingHTML != null && m_strLineGearAspx.IndexOf(m_strTargetTrailing) > -1)
			{
				m_context.Response.Write("<br /><br />" + m_strTrailingHTML + "\n");
			}
			else if (m_strLineGearAspx.IndexOf(s_strDialogCSS) > -1 && SPContext.Current.IsPopUI)
			{
				m_context.Response.Write("<link rel=\"stylesheet\" type=\"text/css\" href=\"/" + SPUtility.ContextLayoutsFolder + "/styles/dlgframe.css\"/>");
			}
			else
			{
				m_context.Response.Write(ReplaceLocResourcePlaceholder(m_strLineGearAspx + "\n"));
			}
		}
		m_context.Response.Flush();
	}

	private void WriteGearRestOfLine(string strOfInterest)
	{
		if (m_ichLine > -1)
		{
			string text = m_strLineGearAspx.Substring(m_ichLine + strOfInterest.Length);
			m_context.Response.Write(ReplaceLocResourcePlaceholder(text + "\n"));
			m_ichLine = -1;
		}
	}

	private void WriteGearRemaining()
	{
		while ((m_strLineGearAspx = m_srGearAspx.ReadLine()) != null)
		{
			m_context.Response.Write(ReplaceLocResourcePlaceholder(m_strLineGearAspx + "\n"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Dispose(disposing: true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (m_srGearAspx != null)
			{
				m_srGearAspx.Dispose();
			}
			CurrentLongOperation = null;
		}
	}
}
