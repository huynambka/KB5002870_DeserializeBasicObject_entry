using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class XmlStyleCallstackDeobfuscator : ACallstackDeobfuscator
{
	private const string XmlSentinel = "<function depth";

	private static readonly Regex SignatureRegex = new Regex("(_?[a-zA-Z0-9_]+)_([_\\$]?[a-zA-Z0-9]+)(\\$prototype)?[_\\$]?(.+)*", RegexOptions.Compiled);

	private static readonly Regex NameSpaceRegex = new Regex("(?<=[a-zA-Z0-9]+)_(?=[a-zA-Z0-9]+)", RegexOptions.Compiled);

	public XmlStyleCallstackDeobfuscator(MethodNameResolver methodNameResolver)
		: base(methodNameResolver)
	{
	}

	public bool IsXmlStyleCallstack(string callstack)
	{
		return callstack.Contains("<function depth");
	}

	public override string Deobfuscate(string xmlStyleCallstack, bool deobfuscateWithSourceMaps = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		xmlStyleCallstack = new XmlAmpersandEncoder(xmlStyleCallstack).EncodeAmpersands();
		XDocument xDocument;
		try
		{
			xDocument = XDocument.Parse(xmlStyleCallstack, LoadOptions.None);
		}
		catch (Exception ex)
		{
			Log.TraceTag(6099721u, (LogCategory)385, Log.Level.Warning, "Error parsing IE 8/9 callstack [Callstack: {0}] [Exception: {1}]", xmlStyleCallstack, ex);
			return string.Empty;
		}
		foreach (var item in from function in xDocument.Descendants("function")
			select new
			{
				Signature = function.Attribute("signature"),
				Anonymous = function.Value
			})
		{
			string text = (string)item.Signature;
			string anonymous = item.Anonymous;
			string text2 = "()";
			int num = text.IndexOf("(", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				text2 = text.Substring(num).Trim();
			}
			else
			{
				num = text.Length;
			}
			string text3 = text.Substring(0, num).Trim();
			if (text3 == "anonymous" && anonymous != string.Empty)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Anonymous {0} {1}\n", new object[2] { anonymous, text2 });
				continue;
			}
			Match match = SignatureRegex.Match(text3);
			if (!match.Success)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Unknown Format: {0}\n", new object[1] { text3 });
				continue;
			}
			string text4 = NameSpaceRegex.Replace(match.Groups[1].Value, ".");
			string obfuscatedName = ((match.Groups[4].Value == string.Empty) ? string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				text4,
				match.Groups[2].Value
			}) : ((!(match.Groups[3].Value == string.Empty)) ? string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", text4, match.Groups[2].Value, "prototype", match.Groups[4].Value) : string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", new object[3]
			{
				text4,
				match.Groups[2].Value,
				match.Groups[4].Value
			})));
			MethodNameResolver.TryGetMethodNameFromObfuscatedName(obfuscatedName, out var deobfuscatedName);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1} {2}\n", new object[3] { deobfuscatedName, text2, anonymous });
		}
		return stringBuilder.ToString();
	}
}
