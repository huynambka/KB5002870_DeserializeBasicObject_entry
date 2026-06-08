using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class ScriptResxHandler : IHttpHandler, IRequiresCultureInfo
{
	private const string KeyCulture = "culture";

	private const string KeyName = "name";

	private const string KeySections = "sections";

	private const string KeyOutputType = "output";

	private const string ValueJsonOutput = "JSON";

	public bool IsReusable => false;

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public void ProcessRequest(HttpContext context)
	{
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(context.Request, "culture");
			string value2 = SPRequestParameterUtility.GetValue<string>(context.Request, "name");
			string value3 = SPRequestParameterUtility.GetValue<string>(context.Request, "sections");
			if (CultureInfo.GetCultureInfo(value) == null || string.IsNullOrEmpty(value2))
			{
				SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(string.IsNullOrEmpty(value3) ? new string[0] : (from x in value3.Split(',')
				select x.Trim()).Distinct());
			ResxScriptxInfo resxScriptxInfo = SPUtility.GetResxScriptxInfo(value2);
			SPUtility.ValidateScriptxSectionParameters(value2, resxScriptxInfo, (IEnumerable<string>)hashSet);
			ResxInfo resxInfo = SPUtility.GetResxInfo(value2, value);
			if (!resxInfo.FilePresent)
			{
				SPUtilityInternal.SendResponse(context, 404, (string)null, (string)null, (Dictionary<string, string>)null, false);
				return;
			}
			IEnumerable<KeyValuePair<string, string>> tokenValues = GetTokenValues(resxScriptxInfo, value2, resxInfo, hashSet);
			SendResponse(context, resxScriptxInfo, resxInfo, tokenValues);
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				throw;
			}
			ULS.SendTraceTag(2470538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Error when get script resource. Exception={0}", new object[1] { ex.ToString() });
			Exception ex2 = null;
			string errorMessageFromException = SPUtility.GetErrorMessageFromException(ex, false, ref ex2);
			SPUtilityInternal.SendResponse(context, 500, errorMessageFromException, (string)null, (Dictionary<string, string>)null, false);
		}
	}

	private IEnumerable<KeyValuePair<string, string>> GetTokenValues(ResxScriptxInfo scriptxInfo, string resxBaseName, ResxInfo resxInfo, IEnumerable<string> sections)
	{
		if (scriptxInfo.IncludeAllTokens(sections))
		{
			return resxInfo.TokenValues;
		}
		IEnumerable<string> source = sections.SelectMany((string section) => scriptxInfo.SectionInfo[section].Tokens);
		try
		{
			return source.Select((string token) => new KeyValuePair<string, string>(token, resxInfo.TokenValues[token])).ToArray();
		}
		catch (KeyNotFoundException)
		{
			SPUtility.ValidateScriptxTokenReferences(resxBaseName, scriptxInfo, resxInfo);
			return null;
		}
	}

	private static void SendResponse(HttpContext context, ResxScriptxInfo scriptxInfo, ResxInfo resxInfo, IEnumerable<KeyValuePair<string, string>> tokenValues)
	{
		context.Response.Cache.SetCacheability(HttpCacheability.Public);
		context.Response.Cache.SetMaxAge(TimeSpan.FromDays(365.0));
		context.Response.Cache.SetLastModified(resxInfo.LastModified);
		if (ShouldSend304(context, resxInfo.LastModified))
		{
			SPUtilityInternal.SendResponse(context, 304, (string)null, (string)null, (Dictionary<string, string>)null, false);
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(context.Request, "output");
		if (!string.IsNullOrEmpty(value) && value.ToUpperInvariant() == "JSON")
		{
			context.Response.ContentType = "application/json";
			context.Response.Write(BuildJsonOutput(tokenValues));
		}
		else
		{
			context.Response.ContentType = "application/x-javascript";
			context.Response.Write(BuildJScriptOutput(scriptxInfo, resxInfo, tokenValues));
		}
	}

	private static bool ShouldSend304(HttpContext context, DateTime lastModified)
	{
		string text = context.Request.Headers["If-Modified-Since"];
		if (!string.IsNullOrEmpty(text) && DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result) && lastModified <= result)
		{
			return true;
		}
		return false;
	}

	private static string BuildJScriptOutput(ResxScriptxInfo scriptxInfo, ResxInfo resxInfo, IEnumerable<KeyValuePair<string, string>> tokenValues)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (tokenValues != null && tokenValues.Any())
		{
			string text = resxInfo.JavascriptClassName;
			if (!string.IsNullOrEmpty(scriptxInfo.JavascriptClassName))
			{
				text = scriptxInfo.JavascriptClassName;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "Res";
			}
			if (text.Contains("."))
			{
				stringBuilder.AppendFormat("_EnsureJSNamespace('{0}');", text.Substring(0, text.LastIndexOf('.')));
				stringBuilder.AppendLine();
				stringBuilder.AppendFormat("{0}={{", text);
			}
			else
			{
				stringBuilder.AppendFormat("var {0}={{", text);
			}
			stringBuilder.Append(SPUtility.EnumerableToString<string>(tokenValues.Select((KeyValuePair<string, string> kvpair) => string.Format(CultureInfo.InvariantCulture, "{0}:'{1}'", new object[2]
			{
				scriptxInfo.CamelCaseIdentifiers ? CamelCaseName(kvpair.Key) : kvpair.Key,
				SPHttpUtility.EcmaScriptStringLiteralEncode(kvpair.Value)
			})), ","));
			stringBuilder.AppendLine("};");
		}
		stringBuilder.AppendLine("if (typeof(Sys)!='undefined' && Sys && Sys.Application) { Sys.Application.notifyScriptLoaded(); }");
		return stringBuilder.ToString();
	}

	private static string BuildJsonOutput(IEnumerable<KeyValuePair<string, string>> tokenValues)
	{
		if (tokenValues != null && tokenValues.Any())
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Serialize(tokenValues);
		}
		return string.Empty;
	}

	private static string CamelCaseName(string name)
	{
		int num = 0;
		for (int i = 0; i < name.Length && char.IsUpper(name, i); i++)
		{
			num++;
		}
		if (num == 0)
		{
			return name;
		}
		if (num == name.Length)
		{
			return name.ToLowerInvariant();
		}
		return name.Substring(0, num).ToLowerInvariant() + name.Substring(num);
	}
}
