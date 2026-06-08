using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Web.Design;

[Serializable]
public class RegisterDirective
{
	private string regTagPrefix;

	private string regTagName;

	private string regNamespace;

	private string regSrc;

	private string regAssembly;

	private string regTagPrefixKey;

	private bool regPersisted;

	private bool regModified;

	private bool regIsImplicit;

	private string regSrcAppRelPath;

	public string TagPrefix => regTagPrefix;

	public string TagName => regTagName;

	public string Namespace => regNamespace;

	public string Assembly => regAssembly;

	public string Src => regSrc;

	public string SrcAppRelPath => regSrcAppRelPath;

	public string TagPrefixKey
	{
		get
		{
			if (regTagPrefixKey == null)
			{
				string tagPrefix = TagPrefix;
				string tagName = TagName;
				if (tagPrefix != null && tagPrefix.Length > 0)
				{
					regTagPrefixKey = tagPrefix;
					if (tagName != null && tagName.Length > 0)
					{
						regTagPrefixKey = regTagPrefixKey + ":" + tagName;
					}
					regTagPrefixKey = regTagPrefixKey.ToLower(CultureInfo.InvariantCulture);
				}
			}
			return regTagPrefixKey;
		}
	}

	public bool IsImplicit => regIsImplicit;

	public bool IsUserControl
	{
		get
		{
			string tagPrefix = TagPrefix;
			if (tagPrefix != null && tagPrefix.Length > 0)
			{
				string tagName = TagName;
				if (tagName != null && tagName.Length > 0)
				{
					string src = Src;
					if (src != null && src.Length > 0)
					{
						string text = Namespace;
						if (text == null || text.Length == 0)
						{
							string assembly = Assembly;
							if (assembly == null || assembly.Length == 0)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}
	}

	public bool IsCustomControl
	{
		get
		{
			string tagPrefix = TagPrefix;
			if (tagPrefix != null && tagPrefix.Length > 0)
			{
				string tagName = TagName;
				if (tagName == null || tagName.Length == 0)
				{
					string src = Src;
					if (src == null || src.Length == 0)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public bool IsValid
	{
		get
		{
			bool isCustomControl = IsCustomControl;
			bool isUserControl = IsUserControl;
			if ((isUserControl && !isCustomControl) || (isCustomControl && !isUserControl))
			{
				return true;
			}
			return false;
		}
	}

	public bool IsModified => regModified;

	protected RegisterDirective()
	{
	}

	public RegisterDirective(IServiceProvider serviceProvider, string tagPrefix, string typeNamespace, string assemblyName, string tagName, string src, bool persisted, bool isImplicit)
	{
		regModified = true;
		regPersisted = persisted;
		regIsImplicit = isImplicit;
		regTagPrefix = tagPrefix;
		regTagName = tagName;
		regNamespace = typeNamespace;
		regAssembly = assemblyName;
		SetSrc(serviceProvider, src);
	}

	protected void SetSrc(IServiceProvider serviceProvider, string src)
	{
		regSrc = src;
		if (regSrc == null)
		{
		}
	}

	public void GetHtml(TextWriter sw, bool includeCodeAssembly)
	{
		sw.Write("<%@ Register");
		string tagPrefix = TagPrefix;
		if (tagPrefix != null && tagPrefix.Length > 0)
		{
			sw.Write(" TagPrefix=\"");
			sw.Write(tagPrefix);
			sw.Write("\"");
		}
		string tagName = TagName;
		if (tagName != null && tagName.Length > 0)
		{
			sw.Write(" TagName=\"");
			sw.Write(tagName);
			sw.Write("\"");
		}
		string text = Namespace;
		if (text != null && text.Length > 0)
		{
			sw.Write(" Namespace=\"");
			sw.Write(text);
			sw.Write("\"");
		}
		string assembly = Assembly;
		if (assembly != null && assembly.Length > 0)
		{
			sw.Write(" Assembly=\"");
			sw.Write(assembly);
			sw.Write("\"");
		}
		else if (includeCodeAssembly && IsCustomControl)
		{
			sw.Write(" Assembly=\"__code\"");
		}
		string src = Src;
		if (src != null && src.Length > 0)
		{
			sw.Write(" Src=\"");
			sw.Write(src);
			sw.Write("\"");
		}
		sw.Write(" %>");
	}

	public bool PersistHtml(TextWriter sw)
	{
		regModified = false;
		if (!regPersisted)
		{
			GetHtml(sw, includeCodeAssembly: false);
			regPersisted = true;
			return true;
		}
		return false;
	}

	public string ConstructCustomControlTypeName(string className)
	{
		if (className == null || className.Length == 0 || !IsCustomControl)
		{
			return null;
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		string text = Namespace;
		if (text != null && text.Length > 0)
		{
			stringWriter.Write(Namespace);
			stringWriter.Write(".");
		}
		stringWriter.Write(className);
		string text2 = Assembly;
		if (text2 == null || text2.Length == 0)
		{
			text2 = "__code";
		}
		stringWriter.Write(", ");
		stringWriter.Write(text2);
		return stringWriter.ToString();
	}

	public static bool operator ==(RegisterDirective rd1, RegisterDirective rd2)
	{
		return Equals(rd1, rd2);
	}

	public static bool operator !=(RegisterDirective rd1, RegisterDirective rd2)
	{
		return !Equals(rd1, rd2);
	}

	public override bool Equals(object val2)
	{
		return Equals(this, val2);
	}

	public new static bool Equals(object val1, object val2)
	{
		if (val1 == null)
		{
			if (val2 == null)
			{
				return true;
			}
			return false;
		}
		if (val2 == null)
		{
			return false;
		}
		RegisterDirective registerDirective = val1 as RegisterDirective;
		RegisterDirective registerDirective2 = val2 as RegisterDirective;
		if (registerDirective != null && registerDirective2 != null && (((registerDirective.TagPrefix == null || registerDirective.TagPrefix.Length == 0) && (registerDirective2.TagPrefix == null || registerDirective2.TagPrefix.Length == 0)) || registerDirective.TagPrefix == registerDirective2.TagPrefix) && (((registerDirective.TagName == null || registerDirective.TagName.Length == 0) && (registerDirective2.TagName == null || registerDirective2.TagName.Length == 0)) || registerDirective.TagName == registerDirective2.TagName) && (((registerDirective.Namespace == null || registerDirective.Namespace.Length == 0) && (registerDirective2.Namespace == null || registerDirective2.Namespace.Length == 0)) || registerDirective.Namespace == registerDirective2.Namespace) && (((registerDirective.Assembly == null || registerDirective.Assembly.Length == 0) && (registerDirective2.Assembly == null || registerDirective2.Assembly.Length == 0)) || registerDirective.Assembly == registerDirective2.Assembly) && (((registerDirective.Src == null || registerDirective.Src.Length == 0) && (registerDirective2.Src == null || registerDirective2.Src.Length == 0)) || registerDirective.Src == registerDirective2.Src))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
