using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class CompatibilityParser : PageParser
{
	internal class RegisterTagData
	{
		internal string Prefix;

		internal string AssemblyNameString;

		internal AssemblyName AssemblyName;

		internal string NamespaceName;

		internal bool IsReferenced;

		internal RegisterTagData(string prefix, string assemblyNameString, AssemblyName assemblyName, string namespaceName)
		{
			Prefix = prefix;
			AssemblyNameString = assemblyNameString;
			AssemblyName = assemblyName;
			NamespaceName = namespaceName;
		}
	}

	internal enum TagTypeName : byte
	{
		Unknown,
		WebPartZone,
		WebPart,
		SPWebPartManager,
		CSSLink,
		Theme,
		HtmlForm,
		HtmlBody,
		ScriptManager
	}

	internal const string _webPartPagesNamespace = "Microsoft.SharePoint.WebPartPages";

	internal const string _sharepointNamespace = "Microsoft.SharePoint.WebControls";

	internal const string _webPartPagesTagPrefix = "WebPartPages";

	internal const string _sharePointTagPrefix = "SharePoint";

	private const string _webPartPageTypeFullName = "Microsoft.SharePoint.WebPartPages.WebPartPage";

	private const string _transactionAttribute = "Transaction";

	private const string _codeBehindAttribute = "CodeBehind";

	private const string _autoEventWireUpAttribute = "AutoEventWireUp";

	private const string _compilerOptionsAttribute = "CompilerOptions";

	private const string _enableSessionStateAttribute = "EnableSessionState";

	private const string _srcAttribute = "Src";

	private const string _traceAttribute = "Trace";

	private const string _traceModeAttribute = "TraceMode";

	private const string _bufferAttribute = "Buffer";

	private const string _enableViewStateAttribute = "EnableViewState";

	private const string _classNameAttribute = "ClassName";

	private const string _inheritsAttribute = "Inherits";

	internal const string _masterPageFileAttribute = "MasterPageFile";

	private const string IDAttribute = "ID";

	private const string OnLoadAttribute = "onload";

	private const string RunatAttribute = "runat";

	internal bool _ghostedPage;

	private string _publicKeyToken;

	internal string _WSS12AssemblyNameString;

	internal string _WSS12WebPartPageTypeAssemblyQualifiedName;

	protected ArrayList _compatRecordArrayList = new ArrayList(1);

	protected CompatRecord _abortRecord;

	internal bool _havePageDirective;

	internal bool _haveScriptTag;

	internal bool _pageContainsWebPartPagesNamespace;

	internal bool _pageContainsSharepointNamespace;

	internal bool _defaultRegisterDirectivesAdded;

	private static string[] _pageAttributesAlwaysRemoveArray = new string[8] { "Transaction", "CodeBehind", "AutoEventWireUp", "CompilerOptions", "EnableSessionState", "Src", "Trace", "TraceMode" };

	private static string[] _pageAttributesRemoveIfNotDerivedArray = new string[2] { "Buffer", "EnableViewState" };

	private ArrayList _renamedWebPartZoneIdArrayList;

	protected bool _usingMasterPageFile;

	private bool _hasWebPartManager;

	protected bool _hasFormTag;

	private Hashtable _registerTags;

	internal bool _addSPWebPartManager;

	internal bool _hasOwsCSSReference;

	internal bool _hasCSSLink;

	internal bool _addCSSLink;

	protected override bool IgnoreDuplicateAttributes => true;

	protected override bool ContinueParsing
	{
		get
		{
			if (_abortRecord != null)
			{
				return false;
			}
			return true;
		}
	}

	public CompatibilityParser(string publicKeyToken, bool ghostedPage, string pageText)
		: base(null, pageText, null)
	{
		_publicKeyToken = publicKeyToken;
		_WSS12AssemblyNameString = "Microsoft.SharePoint, Version=12.0.0.0, Culture=neutral, PublicKeyToken=" + _publicKeyToken;
		_WSS12WebPartPageTypeAssemblyQualifiedName = "Microsoft.SharePoint.WebPartPages.WebPartPage, " + _WSS12AssemblyNameString;
		_ghostedPage = ghostedPage;
	}

	public virtual bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList)
	{
		string updateInfo;
		return RenderForCompat(out updatedContent, out renamedWebPartZoneIdArrayList, out updateInfo, showServerSideMarkup: false, showDiff: false);
	}

	public virtual bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList, out string updateInfo, bool showServerSideMarkup, bool showDiff)
	{
		bool flag = false;
		updatedContent = null;
		renamedWebPartZoneIdArrayList = null;
		updateInfo = null;
		Parse(inDesign: false);
		if (!_usingMasterPageFile && !_hasWebPartManager && _hasFormTag)
		{
			_addSPWebPartManager = true;
			if (GetTagPrefix("Microsoft.SharePoint.WebPartPages") == null)
			{
				_pageContainsWebPartPagesNamespace = true;
			}
		}
		if (!_usingMasterPageFile && _hasOwsCSSReference && !_hasCSSLink)
		{
			_addCSSLink = true;
			if (GetTagPrefix("Microsoft.SharePoint.WebControls") == null)
			{
				_pageContainsSharepointNamespace = true;
			}
		}
		EnsureDefaultRegisterDirectives(0, insertAt: true);
		if (!_havePageDirective)
		{
			InsertPageDirectiveCompatRecord value = new InsertPageDirectiveCompatRecord(0);
			_compatRecordArrayList.Insert(0, value);
		}
		if (_compatRecordArrayList.Count > 0)
		{
			CompatParserOutput compatParserOutput = new CompatParserOutput(this, _pageText.Length);
			flag = RenderToParserOutput(compatParserOutput, out updateInfo);
			if (flag)
			{
				updatedContent = compatParserOutput.Text;
				if (!_ghostedPage)
				{
					renamedWebPartZoneIdArrayList = _renamedWebPartZoneIdArrayList;
				}
			}
		}
		return flag;
	}

	internal bool RenderToParserOutput(CompatParserOutput output, out string updateInfo)
	{
		bool result = false;
		updateInfo = null;
		int num = 0;
		int num2 = 0;
		while (num2 < _compatRecordArrayList.Count)
		{
			CompatRecord compatRecord = (CompatRecord)_compatRecordArrayList[num2];
			output.Write(_pageText.Substring(num, compatRecord.StartPos - num));
			if (compatRecord.WriteRecord(this))
			{
				result = true;
				compatRecord.SetOutputInformation(output.LineNumber, output.LinePosition);
				output.Write(compatRecord);
				num = compatRecord.StartPos + compatRecord.Length;
				num2++;
			}
			else
			{
				num = compatRecord.StartPos;
				_compatRecordArrayList.RemoveAt(num2);
			}
		}
		if (_abortRecord != null)
		{
			output.Write(_pageText.Substring(num, _abortRecord.StartPos - num));
			_abortRecord.SetOutputInformation(output.LineNumber, output.LinePosition);
			num = _abortRecord.StartPos;
		}
		output.Write(_pageText.Substring(num));
		return result;
	}

	internal static void Upgrade20PageContent(byte[] wss20Content, int charSet, byte ghostedPage, bool masterPage, out byte contentUpdated, out byte[] updatedContent, out ushort numZonesRenamed, out string[] wss20ZoneIds, out string[] updatedZoneId)
	{
		contentUpdated = 0;
		updatedContent = null;
		numZonesRenamed = 0;
		wss20ZoneIds = null;
		updatedZoneId = null;
		Encoding encoding = Encoding.GetEncoding(charSet);
		byte[] array = encoding.GetPreamble();
		if (array != null && array.Length <= wss20Content.Length)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != wss20Content[i])
				{
					array = null;
					break;
				}
			}
		}
		else
		{
			array = null;
		}
		string pageText = encoding.GetString(wss20Content);
		CompatibilityParser compatibilityParser = null;
		compatibilityParser = ((!masterPage) ? new CompatibilityParser("71e9bce111e9429c", (ghostedPage != 0) ? true : false, pageText) : new MasterPageCompatibilityParser("71e9bce111e9429c", (ghostedPage != 0) ? true : false, pageText));
		if (!compatibilityParser.RenderForCompat(out var updatedContent2, out var renamedWebPartZoneIdArrayList, out var _, showServerSideMarkup: false, showDiff: false))
		{
			return;
		}
		int byteCount = encoding.GetByteCount(updatedContent2);
		int num = ((array != null) ? array.Length : 0);
		updatedContent = new byte[num + byteCount];
		for (int j = 0; j < num; j++)
		{
			updatedContent[j] = array[j];
		}
		encoding.GetBytes(updatedContent2, 0, updatedContent2.Length, updatedContent, num);
		if (renamedWebPartZoneIdArrayList != null && renamedWebPartZoneIdArrayList.Count > 0)
		{
			numZonesRenamed = (ushort)renamedWebPartZoneIdArrayList.Count;
			wss20ZoneIds = new string[renamedWebPartZoneIdArrayList.Count];
			updatedZoneId = new string[renamedWebPartZoneIdArrayList.Count];
			int num2 = 0;
			foreach (RenamedIDAttribute item in renamedWebPartZoneIdArrayList)
			{
				wss20ZoneIds[num2] = item.OriginalID;
				updatedZoneId[num2] = item.NewID;
				num2++;
			}
		}
		contentUpdated = 1;
	}

	private void EnsureDefaultRegisterDirectives(int startPos, bool insertAt)
	{
		if (!_defaultRegisterDirectivesAdded)
		{
			InsertWebPartPagesRegisterDirectiveCompatRecord value = new InsertWebPartPagesRegisterDirectiveCompatRecord(startPos);
			InsertSharepointRegisterDirectiveCompatRecord value2 = new InsertSharepointRegisterDirectiveCompatRecord(startPos);
			if (insertAt)
			{
				_compatRecordArrayList.Insert(0, value);
				_compatRecordArrayList.Insert(0, value2);
			}
			else
			{
				_compatRecordArrayList.Add(value2);
				_compatRecordArrayList.Add(value);
			}
			_defaultRegisterDirectivesAdded = true;
		}
	}

	protected override bool OnAspComment()
	{
		return true;
	}

	protected override bool OnHtmlComment()
	{
		return false;
	}

	protected override bool OnMasterDirective()
	{
		return false;
	}

	protected override bool OnPageDirective()
	{
		PageDirectiveCompatRecord pageDirectiveCompatRecord = null;
		TagParser currentTag = base.CurrentTag;
		_havePageDirective = true;
		bool flag = false;
		if (!(currentTag.Attributes["Inherits"] is string { Length: >0 } text))
		{
			flag = true;
		}
		else
		{
			int num = text.IndexOf(',');
			if (0 > num)
			{
				string strA = text.Trim();
				if (string.Compare(strA, "Microsoft.SharePoint.WebPartPages.WebPartPage", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			if (pageDirectiveCompatRecord == null)
			{
				pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
			}
			pageDirectiveCompatRecord.ModifyAttribute("Inherits", _WSS12WebPartPageTypeAssemblyQualifiedName);
		}
		if (!_ghostedPage)
		{
			string[] pageAttributesAlwaysRemoveArray = _pageAttributesAlwaysRemoveArray;
			foreach (string text2 in pageAttributesAlwaysRemoveArray)
			{
				if (currentTag.ContainsAttribute(text2))
				{
					if (pageDirectiveCompatRecord == null)
					{
						pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
					}
					pageDirectiveCompatRecord.RemoveAttribute(text2);
				}
			}
		}
		if (currentTag.ContainsAttribute("ClassName"))
		{
			string text3 = currentTag.Attributes["ClassName"] as string;
			if (text3.Length == 0)
			{
				if (pageDirectiveCompatRecord == null)
				{
					pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
				}
				pageDirectiveCompatRecord.RemoveAttribute("ClassName");
			}
		}
		if (currentTag.ContainsAttribute("MasterPageFile"))
		{
			_usingMasterPageFile = true;
		}
		bool flag2 = true;
		if (currentTag.Attributes["Inherits"] is string { Length: >0 } text4)
		{
			int num2 = text4.IndexOf(',');
			if (0 < num2 && text4.Length > num2)
			{
				string text5 = text4.Substring(0, num2);
				string assemblyName = text4.Substring(num2 + 1);
				bool flag3 = false;
				try
				{
					AssemblyName assemblyName2 = new AssemblyName(assemblyName);
					AssemblyName assemblyName3 = new AssemblyName(_WSS12AssemblyNameString);
					if (string.Compare(assemblyName2.Name, assemblyName3.Name, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && assemblyName2.GetPublicKey() == assemblyName3.GetPublicKey())
					{
						flag3 = true;
						if (assemblyName2.Version != assemblyName3.Version)
						{
							if (pageDirectiveCompatRecord == null)
							{
								pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
							}
							pageDirectiveCompatRecord.ModifyAttribute("Inherits", _WSS12WebPartPageTypeAssemblyQualifiedName);
						}
					}
				}
				catch
				{
				}
				if (flag3)
				{
					text5 = text5.Trim();
					if (string.Compare(text5, "Microsoft.SharePoint.WebPartPages.WebPartPage", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
					{
						flag2 = false;
					}
				}
			}
		}
		if (!_ghostedPage && !flag2)
		{
			string[] pageAttributesRemoveIfNotDerivedArray = _pageAttributesRemoveIfNotDerivedArray;
			foreach (string text6 in pageAttributesRemoveIfNotDerivedArray)
			{
				if (currentTag.ContainsAttribute(text6))
				{
					if (pageDirectiveCompatRecord == null)
					{
						pageDirectiveCompatRecord = new PageDirectiveCompatRecord(currentTag);
					}
					pageDirectiveCompatRecord.RemoveAttribute(text6);
				}
			}
		}
		if (pageDirectiveCompatRecord != null)
		{
			_compatRecordArrayList.Add(pageDirectiveCompatRecord);
		}
		if (!_hasFormTag && !_pageContainsWebPartPagesNamespace && !_pageContainsSharepointNamespace)
		{
			EnsureDefaultRegisterDirectives(base.CurrentTag.EndPos + 1, insertAt: false);
		}
		return false;
	}

	protected override bool OnUnknownDirective()
	{
		bool flag = true;
		TagParser currentTag = base.CurrentTag;
		if (currentTag.ParseName())
		{
			switch (currentTag.Name.ToLower(CultureInfo.InvariantCulture))
			{
			case "assembly":
			case "implements":
			case "reference":
				flag = true;
				break;
			case "import":
				flag = true;
				if (currentTag.ParseAttributes() && currentTag.Attributes.Count == 1 && !currentTag.ContainsDuplicateAttributes && currentTag.Attributes["Namespace"] is string { Length: >0 } text)
				{
					switch (text)
					{
					case "Microsoft.SharePoint":
					case "Microsoft.SharePoint.Administration":
					case "Microsoft.SharePoint.ApplicationPages":
					case "Microsoft.SharePoint.ApplicationRuntime":
					case "Microsoft.SharePoint.Dsp":
					case "Microsoft.SharePoint.Library":
					case "Microsoft.SharePoint.Meetings":
					case "Microsoft.SharePoint.SoapServer":
					case "Microsoft.SharePoint.Utilities":
					case "Microsoft.SharePoint.WebControls":
					case "Microsoft.SharePoint.WebPartPages":
					case "Microsoft.SharePoint.WebPartPages.Communication":
						flag = false;
						break;
					}
				}
				break;
			}
		}
		if (flag)
		{
			RemoveTagCompatRecord value = new RemoveTagCompatRecord(currentTag);
			_compatRecordArrayList.Add(value);
		}
		return true;
	}

	protected override bool OnBadDirective()
	{
		_abortRecord = new AbortFixupCompatRecord(base.CurrentTag, "Badly formed directive.");
		_compatRecordArrayList.Add(_abortRecord);
		return true;
	}

	protected override int OnInvalidASPBlock(int textPos)
	{
		InvalidAspBlockCompatRecord value = new InvalidAspBlockCompatRecord(textPos);
		_compatRecordArrayList.Add(value);
		return textPos;
	}

	protected override bool OnRegisterDirective()
	{
		IDictionary attributes = base.CurrentTag.Attributes;
		string text = (string)attributes["assembly"];
		string text2 = (string)attributes["tagprefix"];
		string text3 = (string)attributes["namespace"];
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (string key in attributes.Keys)
		{
			switch (key.ToLower(CultureInfo.InvariantCulture))
			{
			case "tagname":
				flag2 = true;
				break;
			case "src":
				flag3 = true;
				break;
			default:
				flag = true;
				break;
			case "assembly":
			case "tagprefix":
			case "namespace":
				break;
			}
		}
		if (text != null && text2 != null && text3 != null && !flag)
		{
			string text5 = text2.Trim();
			RegisterTagCompatRecord registerTagCompatRecord = new RegisterTagCompatRecord(text5, base.CurrentTag);
			if (flag3 || flag2)
			{
				if (flag3)
				{
					registerTagCompatRecord.RemoveAttribute("src");
				}
				if (flag2)
				{
					registerTagCompatRecord.RemoveAttribute("tagname");
				}
			}
			RegisterTagData registerTagData = AddRegisterTag(text5, text.Trim(), text3.Trim());
			if (registerTagData != null)
			{
				switch (text5.ToLowerInvariant())
				{
				case "webpartpages":
				case "sharepoint":
					registerTagData.IsReferenced = true;
					break;
				}
				if (registerTagData.AssemblyName != null && registerTagData.AssemblyName.Name != null && registerTagData.AssemblyName.Name.ToLowerInvariant() == "microsoft.sharepoint")
				{
					registerTagData.IsReferenced = true;
					if (registerTagData.AssemblyName.Version.Major != 12)
					{
						registerTagCompatRecord.ModifyAttribute("assembly", _WSS12AssemblyNameString);
					}
				}
			}
			if (registerTagCompatRecord != null)
			{
				_compatRecordArrayList.Add(registerTagCompatRecord);
			}
		}
		return true;
	}

	private RegisterTagData AddRegisterTag(string prefix, string assemblynameString, string namespaceName)
	{
		if (_registerTags == null)
		{
			_registerTags = new Hashtable(5);
		}
		AssemblyName assemblyName = null;
		try
		{
			assemblyName = new AssemblyName(assemblynameString);
		}
		catch
		{
		}
		RegisterTagData registerTagData = new RegisterTagData(prefix, assemblynameString, assemblyName, namespaceName);
		_registerTags[prefix.ToLowerInvariant()] = registerTagData;
		return registerTagData;
	}

	internal RegisterTagData GetRegisterTagData(string prefix)
	{
		RegisterTagData result = null;
		if (_registerTags != null && prefix != null)
		{
			result = _registerTags[prefix.ToLowerInvariant()] as RegisterTagData;
		}
		return result;
	}

	internal RegisterTagData GetTagPrefix(string namespaceUri)
	{
		if (_registerTags != null)
		{
			IDictionaryEnumerator enumerator = _registerTags.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Entry.Value is RegisterTagData { AssemblyName: not null } registerTagData && string.Compare(registerTagData.NamespaceName, namespaceUri, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && string.Compare(registerTagData.AssemblyName.Name, "Microsoft.Sharepoint", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return registerTagData;
				}
			}
		}
		return null;
	}

	protected override bool OnScriptTag()
	{
		_haveScriptTag = true;
		return true;
	}

	internal static string CreateValidLanguageIndependentIdentifier(string value)
	{
		if (value.Length == 0)
		{
			return string.Empty;
		}
		char[] array = value.ToCharArray();
		if (char.GetUnicodeCategory(array[0]) == UnicodeCategory.DecimalDigitNumber)
		{
			array[0] = '_';
		}
		for (int i = 0; i < array.Length; i++)
		{
			switch (char.GetUnicodeCategory(array[i]))
			{
			case UnicodeCategory.UppercaseLetter:
			case UnicodeCategory.LowercaseLetter:
			case UnicodeCategory.TitlecaseLetter:
			case UnicodeCategory.ModifierLetter:
			case UnicodeCategory.OtherLetter:
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.SpacingCombiningMark:
			case UnicodeCategory.DecimalDigitNumber:
			case UnicodeCategory.ConnectorPunctuation:
				continue;
			}
			array[i] = '_';
		}
		return new string(array);
	}

	internal static bool IsValidLanguageIndependentIdentifier(string value)
	{
		char[] array = value.ToCharArray();
		if (array.Length == 0)
		{
			return false;
		}
		if (char.GetUnicodeCategory(array[0]) == UnicodeCategory.DecimalDigitNumber)
		{
			return false;
		}
		char[] array2 = array;
		foreach (char c in array2)
		{
			switch (char.GetUnicodeCategory(c))
			{
			case UnicodeCategory.UppercaseLetter:
			case UnicodeCategory.LowercaseLetter:
			case UnicodeCategory.TitlecaseLetter:
			case UnicodeCategory.ModifierLetter:
			case UnicodeCategory.OtherLetter:
			case UnicodeCategory.NonSpacingMark:
			case UnicodeCategory.SpacingCombiningMark:
			case UnicodeCategory.DecimalDigitNumber:
			case UnicodeCategory.ConnectorPunctuation:
				continue;
			}
			return false;
		}
		return true;
	}

	protected override bool OnBeginTag()
	{
		if (base.CurrentTag.ContainsRunAt)
		{
			bool flag = false;
			try
			{
				flag = base.CurrentTag.ParseAttributes();
			}
			catch
			{
				flag = false;
			}
			if (!flag)
			{
				_abortRecord = new AbortFixupCompatRecord(base.CurrentTag, "Error parsing tag Attributes.");
				_compatRecordArrayList.Add(_abortRecord);
				return false;
			}
		}
		if (!base.CurrentTag.ContainsRunAt)
		{
			bool result = false;
			bool flag2 = false;
			try
			{
				flag2 = base.CurrentTag.ParseAttributes();
			}
			catch
			{
				flag2 = false;
			}
			if (flag2)
			{
				string name = base.CurrentTag.Name;
				string text;
				if (name != null && (text = name.ToLowerInvariant()) != null && text == "link" && base.CurrentTag.Attributes["href"] is string text2)
				{
					string text3 = text2.Trim();
					if (text3.EndsWith("/styles/ows.css", StringComparison.InvariantCultureIgnoreCase) && !_hasOwsCSSReference)
					{
						InsertCSSLinkTagCompatRecord value = new InsertCSSLinkTagCompatRecord(base.CurrentTag.StartPos);
						_compatRecordArrayList.Add(value);
						_hasOwsCSSReference = true;
						result = true;
					}
				}
			}
			return result;
		}
		if (base.CurrentTag.CompareName("script") == 0)
		{
			return false;
		}
		TagTypeName tagTypeName = TagTypeName.Unknown;
		string name2 = base.CurrentTag.Name;
		switch (name2)
		{
		case "WebPartPages:WebPartZone":
			tagTypeName = TagTypeName.WebPartZone;
			break;
		case "SharePoint:Theme":
			tagTypeName = TagTypeName.Theme;
			break;
		case "WebPartPages:SPWebPartManager":
			tagTypeName = TagTypeName.SPWebPartManager;
			break;
		default:
		{
			int num = name2.IndexOf(':');
			if (num < 0)
			{
				switch (name2.ToLowerInvariant())
				{
				case "form":
					tagTypeName = TagTypeName.HtmlForm;
					break;
				case "body":
					tagTypeName = TagTypeName.HtmlBody;
					break;
				}
				break;
			}
			string prefix = name2.Substring(0, num);
			string text4 = name2.Substring(num + 1);
			RegisterTagData registerTagData = GetRegisterTagData(prefix);
			if (registerTagData == null)
			{
				break;
			}
			registerTagData.IsReferenced = true;
			if (registerTagData.AssemblyName == null || registerTagData.AssemblyName.Name == null)
			{
				break;
			}
			string text5 = (registerTagData.NamespaceName + "." + text4).ToLowerInvariant();
			switch (registerTagData.AssemblyName.Name.ToLowerInvariant())
			{
			case "system.web":
			{
				string text6;
				if ((text6 = text5) != null && text6 == "system.web.ui.htmlcontrols.htmlform")
				{
					tagTypeName = TagTypeName.HtmlForm;
				}
				break;
			}
			case "microsoft.sharepoint":
				switch (text5)
				{
				case "microsoft.sharepoint.webpartpages.webpartzone":
					tagTypeName = TagTypeName.WebPartZone;
					break;
				case "microsoft.sharepoint.webpartpages.spwebpartmanager":
					tagTypeName = TagTypeName.SPWebPartManager;
					break;
				case "microsoft.sharepoint.webcontrols.csslink":
					tagTypeName = TagTypeName.CSSLink;
					break;
				}
				break;
			}
			break;
		}
		}
		ModifyTagCompatRecord modifyTagCompatRecord = null;
		if (base.CurrentTag.ContainsAttribute("__Preview"))
		{
			if (modifyTagCompatRecord == null)
			{
				modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
			}
			modifyTagCompatRecord.RemoveAttribute("__Preview");
		}
		if (base.CurrentTag.ContainsAttribute("__Error"))
		{
			if (modifyTagCompatRecord == null)
			{
				modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
			}
			modifyTagCompatRecord.RemoveAttribute("__Error");
		}
		if (base.CurrentTag.ContainsAttribute("ID"))
		{
			string text7 = base.CurrentTag.Attributes["ID"] as string;
			if (!IsValidLanguageIndependentIdentifier(text7))
			{
				if (modifyTagCompatRecord == null)
				{
					modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
				}
				string text8 = CreateValidLanguageIndependentIdentifier(text7);
				modifyTagCompatRecord.ModifyAttribute("ID", text8);
				if (TagTypeName.WebPartZone == tagTypeName)
				{
					if (_renamedWebPartZoneIdArrayList == null)
					{
						_renamedWebPartZoneIdArrayList = new ArrayList(5);
					}
					_renamedWebPartZoneIdArrayList.Add(new RenamedIDAttribute(text7, text8));
				}
			}
		}
		TagTypeName tagTypeName2 = tagTypeName;
		if (tagTypeName2 == TagTypeName.HtmlBody && base.CurrentTag.ContainsAttribute("onload"))
		{
			if (modifyTagCompatRecord == null)
			{
				modifyTagCompatRecord = new ModifyTagCompatRecord(base.CurrentTag);
			}
			string text9 = SPResource.GetString("CompatParserAttributeConflict", "onload", "runat", name2);
			string commentText = SPResource.GetString("CompatParserUpgradeComment", text9);
			modifyTagCompatRecord.RemoveAttribute("runat", commentText);
		}
		if (modifyTagCompatRecord != null)
		{
			_compatRecordArrayList.Add(modifyTagCompatRecord);
		}
		switch (tagTypeName)
		{
		case TagTypeName.WebPartZone:
			_pageContainsWebPartPagesNamespace = true;
			break;
		case TagTypeName.Theme:
			_pageContainsSharepointNamespace = true;
			break;
		case TagTypeName.SPWebPartManager:
			_hasWebPartManager = true;
			break;
		case TagTypeName.CSSLink:
			_hasCSSLink = true;
			break;
		case TagTypeName.HtmlForm:
		{
			_hasFormTag = true;
			InsertSPWebPartManagerTagCompatRecord value2 = new InsertSPWebPartManagerTagCompatRecord(base.CurrentTag.EndPos + 1);
			_compatRecordArrayList.Add(value2);
			break;
		}
		}
		return true;
	}

	protected override void OnEndOfFile()
	{
	}

	protected override bool OnBeforeCreateInstance(Type t)
	{
		return false;
	}

	protected override void AddControl(Control control, TagParser beginTag, bool childrenAsProperties, TagParser childTag)
	{
	}

	protected override void ProcessLiteral(int beginPos, int endPos)
	{
	}
}
