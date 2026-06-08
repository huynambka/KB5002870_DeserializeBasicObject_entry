using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal sealed class SmtContextManager
{
	private const string Source = "Source";

	private const string CancelSource = "CancelSource";

	private const string SmtContext = "SmtContext";

	private const string SmtContextExpanded = "SmtContextExpanded";

	private const string SmtContextExpandedTrue = "True";

	private const string SmtFilter = "Filter";

	private const string SmtLroContext = "lro";

	private const string ContextParams = "ContextParams";

	private SmtInternalSettings settings;

	private StringCollection contextSensitiveSettings;

	private string currentSmtContext;

	private string cachedSource = string.Empty;

	private string cachedAbsoluteSource = string.Empty;

	internal SmtInternalSettings InternalSettings
	{
		get
		{
			if (settings == null)
			{
				settings = SmtInternalSettings.RequestInstance();
				settings.ParametersChanged += SettingsParametersChangedEventHandler;
				((IStateManager)settings).TrackViewState();
			}
			return settings;
		}
	}

	internal StringCollection ContextSensitiveSettings
	{
		get
		{
			if (contextSensitiveSettings == null)
			{
				contextSensitiveSettings = GetCommonContextSettings();
			}
			return contextSensitiveSettings;
		}
	}

	internal string CurrentSmtContext
	{
		get
		{
			if (currentSmtContext == null)
			{
				string text = HttpContext.Current.Request.QueryString["SmtContext"];
				if (text != null)
				{
					ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(text);
					currentSmtContext = ((objectSerializer.Type != "SmtObjectTypeUnknown") ? text : null);
				}
				else
				{
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					if (contextWeb != null)
					{
						ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(contextWeb);
						currentSmtContext = objectSerializer2.Id;
					}
					else
					{
						currentSmtContext = string.Empty;
					}
				}
			}
			return currentSmtContext;
		}
		set
		{
			currentSmtContext = value;
		}
	}

	internal static bool CurrentSmtContextExpanded
	{
		get
		{
			string text = HttpContext.Current.Request.QueryString["SmtContextExpanded"];
			return text == "True";
		}
	}

	private static StringCollection GetCommonContextSettings()
	{
		if (HttpContext.Current.Items["ContextParams"] == null)
		{
			HttpContext.Current.Items["ContextParams"] = new StringCollection();
		}
		return HttpContext.Current.Items["ContextParams"] as StringCollection;
	}

	private void SettingsParametersChangedEventHandler(object o, EventArgs e)
	{
		ULS.SendTraceTag(876114796u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtContextManager.InternalSettingsChangedEventHandler - Settings Parameters changed");
	}

	internal SmtContextManager()
	{
	}

	internal string BuildSourceQuery(string identityValue, bool smtContextExpanded)
	{
		return BuildSourceQuery(identityValue, smtContextExpanded, useRelativeUrl: true);
	}

	internal string BuildSourceQuery(string identityValue, bool smtContextExpanded, bool useRelativeUrl)
	{
		string text = buildSmtContextUrl(identityValue, smtContextExpanded, useRelativeUrl);
		return SPHttpUtility.UrlKeyValueEncode("Source", SPHttpUtility.UrlPathEncode(text, true));
	}

	internal string BuildCancelSourceQuery(string identityValue, bool smtContextExpanded)
	{
		string text = buildSmtContextUrl(identityValue, smtContextExpanded, serverRelative: true);
		return SPHttpUtility.UrlKeyValueEncode("CancelSource", SPHttpUtility.UrlPathEncode(text, true));
	}

	internal static string ConvertSourceToCancelSource(string sourcequery)
	{
		if (string.IsNullOrEmpty(sourcequery))
		{
			return string.Empty;
		}
		if (sourcequery.StartsWith("Source=", StringComparison.OrdinalIgnoreCase))
		{
			string text = sourcequery.Substring("Source".Length, checked(sourcequery.Length - "Source".Length));
			return "CancelSource" + text;
		}
		return string.Empty;
	}

	internal string BuildRelativeUrl(string identityValue, bool smtContextExpanded)
	{
		return buildSmtContextUrl(identityValue, smtContextExpanded, serverRelative: true);
	}

	private string buildSmtContextUrl(string identityValue, bool smtContextExpanded, bool serverRelative)
	{
		checked
		{
			if (string.IsNullOrEmpty(cachedSource))
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				bool flag = CurrentSmtContext.Equals(identityValue);
				string text = CommonUtilities.CurrentUri.Scheme + "://" + CommonUtilities.CurrentUri.Host + ":" + CommonUtilities.CurrentUri.Port.ToString(CultureInfo.InvariantCulture);
				string text2 = HttpContext.Current.Request.RawUrl;
				int num = text2.IndexOf("?", StringComparison.Ordinal);
				if (num >= 0)
				{
					text2 = text2.Substring(0, num);
				}
				text2 = RemoveBadCharsFromUrl(text2);
				stringBuilder.Append(text2);
				string value = "&";
				bool flag2 = false;
				NameValueCollection queryString = HttpContext.Current.Request.QueryString;
				string[] allKeys = queryString.AllKeys;
				for (int i = 0; i < allKeys.Length; i++)
				{
					if (!(allKeys[i] != "SmtContext") || !(allKeys[i] != "SmtContextExpanded") || InternalSettings.Contains(allKeys[i]) || string.IsNullOrEmpty(allKeys[i]) || allKeys[i].Equals("Source") || allKeys[i].Equals("Filter", StringComparison.OrdinalIgnoreCase) || allKeys[i].Equals("lro"))
					{
						continue;
					}
					string[] values = queryString.GetValues(allKeys[i]);
					for (int j = 0; j < values.Length; j++)
					{
						if (!flag2)
						{
							stringBuilder.Append("?");
							flag2 = true;
						}
						else
						{
							stringBuilder.Append(value);
						}
						stringBuilder.Append(allKeys[i]);
						stringBuilder.Append("=");
						stringBuilder.Append(values[j]);
					}
				}
				if (!flag2)
				{
					stringBuilder.Append("?");
					flag2 = true;
				}
				else
				{
					stringBuilder.Append(value);
				}
				stringBuilder.Append("SmtContext");
				stringBuilder.Append("=");
				stringBuilder.Append(identityValue);
				if (smtContextExpanded)
				{
					stringBuilder.Append(value);
					stringBuilder.Append("SmtContextExpanded");
					stringBuilder.Append("=");
					stringBuilder.Append("True");
				}
				stringBuilder.Append(value);
				stringBuilder.Append("Filter");
				stringBuilder.Append("=1");
				InternalSettings.UpdateValues();
				IOrderedDictionary values2 = InternalSettings.GetValues();
				bool flag3 = false;
				bool flag4 = true;
				for (int k = 0; k < InternalSettings.Count; k++)
				{
					ControlParameter controlParameter = InternalSettings[k] as ControlParameter;
					object obj = values2[controlParameter.Name];
					if (controlParameter.Name == "pgidx" && Convert.ToInt32(obj, CultureInfo.InvariantCulture) == 0)
					{
						continue;
					}
					if (controlParameter.Name == "vrmode" && !(bool)obj)
					{
						flag4 = false;
					}
					if (obj != null && (flag || !ContextSensitiveSettings.Contains(controlParameter.Name)))
					{
						if (controlParameter.Name == "sort")
						{
							flag3 = true;
						}
						if ((!(controlParameter.Name == "dir") || flag3) && (!(controlParameter.Name == "vr") || flag4))
						{
							stringBuilder.Append(value);
							stringBuilder.Append(controlParameter.Name);
							stringBuilder.Append("=");
							stringBuilder.Append(obj.ToString());
						}
					}
				}
				cachedSource = stringBuilder.ToString();
				cachedAbsoluteSource = text + stringBuilder.ToString();
			}
			if (!serverRelative)
			{
				return cachedAbsoluteSource;
			}
			return cachedSource;
		}
	}

	private static string RemoveBadCharsFromUrl(string incomingUrl)
	{
		if (string.IsNullOrEmpty(incomingUrl))
		{
			return string.Empty;
		}
		char[] array = new char[21]
		{
			'\0', '\u0001', '\u0002', '\u0003', '\u0004', '\u0005', '\u0006', '\a', '\b', '\t',
			'\u0010', '\u0011', '\u0012', '\u0013', '\u0014', '\u0015', '\u0016', '\u0017', '\u0018', '\u0019',
			'\ufeff'
		};
		char[] array2 = incomingUrl.ToCharArray();
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			for (int i = 0; i < array2.Length; i++)
			{
				bool flag = false;
				for (int j = 0; j < array.Length; j++)
				{
					if (array2[i] == array[j])
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					stringBuilder.Append(array2[i]);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
