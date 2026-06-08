using System.Collections;
using System.Globalization;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class MasterPageCompatibilityParser : CompatibilityParser
{
	private bool _hasScriptManager;

	internal bool _addScriptManager;

	public MasterPageCompatibilityParser(string publicKeyToken, bool ghostedPage, string pageText)
		: base(publicKeyToken, ghostedPage, pageText)
	{
	}

	public override bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList)
	{
		string updateInfo;
		return RenderForCompat(out updatedContent, out renamedWebPartZoneIdArrayList, out updateInfo, showServerSideMarkup: false, showDiff: false);
	}

	public override bool RenderForCompat(out string updatedContent, out ArrayList renamedWebPartZoneIdArrayList, out string updateInfo, bool showServerSideMarkup, bool showDiff)
	{
		bool flag = false;
		renamedWebPartZoneIdArrayList = null;
		updatedContent = null;
		updateInfo = null;
		Parse(inDesign: false);
		if (!_usingMasterPageFile && !_hasScriptManager && _hasFormTag)
		{
			_addScriptManager = true;
		}
		if (_compatRecordArrayList.Count > 0)
		{
			CompatParserOutput compatParserOutput = new CompatParserOutput(this, _pageText.Length);
			flag = RenderToParserOutput(compatParserOutput, out updateInfo);
			if (flag)
			{
				updatedContent = compatParserOutput.Text;
			}
		}
		return flag;
	}

	protected override bool OnMasterDirective()
	{
		TagParser currentTag = base.CurrentTag;
		if (currentTag.ContainsAttribute("MasterPageFile"))
		{
			_usingMasterPageFile = true;
		}
		return false;
	}

	protected override bool OnPageDirective()
	{
		string message = string.Format(CultureInfo.InvariantCulture, "Master page should not contains Page directive.");
		_abortRecord = new AbortFixupCompatRecord(base.CurrentTag, message);
		_compatRecordArrayList.Add(_abortRecord);
		return true;
	}

	protected override bool OnUnknownDirective()
	{
		return false;
	}

	protected override bool OnBadDirective()
	{
		return false;
	}

	protected override int OnInvalidASPBlock(int textPos)
	{
		return textPos;
	}

	protected override bool OnRegisterDirective()
	{
		return false;
	}

	protected override bool OnBeginTag()
	{
		if (!base.CurrentTag.ContainsRunAt)
		{
			return false;
		}
		if (base.CurrentTag.CompareName("script") == 0)
		{
			return false;
		}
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
			string message = string.Format(CultureInfo.InvariantCulture, "Error parsing tag {0} attributes.", new object[1] { base.CurrentTag.Name });
			_abortRecord = new AbortFixupCompatRecord(base.CurrentTag, message);
			_compatRecordArrayList.Add(_abortRecord);
			return false;
		}
		TagTypeName tagTypeName = TagTypeName.Unknown;
		string name = base.CurrentTag.Name;
		switch (name.ToLowerInvariant())
		{
		case "form":
			tagTypeName = TagTypeName.HtmlForm;
			break;
		case "asp:scriptmanager":
			tagTypeName = TagTypeName.ScriptManager;
			break;
		}
		int num = name.IndexOf(':');
		if (tagTypeName == TagTypeName.Unknown && num > 0)
		{
			string prefix = name.Substring(0, num);
			string text = name.Substring(num + 1);
			RegisterTagData registerTagData = GetRegisterTagData(prefix);
			if (registerTagData != null)
			{
				registerTagData.IsReferenced = true;
				if (registerTagData.AssemblyName != null && registerTagData.AssemblyName.Name != null)
				{
					string text2 = (registerTagData.NamespaceName + "." + text).ToLowerInvariant();
					switch (registerTagData.AssemblyName.Name.ToLowerInvariant())
					{
					case "system.web":
					{
						string text4;
						if ((text4 = text2) != null && text4 == "system.web.ui.htmlcontrols.htmlform")
						{
							tagTypeName = TagTypeName.HtmlForm;
						}
						break;
					}
					case "system.web.extensions":
					{
						string text3;
						if ((text3 = text2) != null && text3 == "system.web.ui.scriptmanager")
						{
							tagTypeName = TagTypeName.ScriptManager;
						}
						break;
					}
					}
				}
			}
		}
		switch (tagTypeName)
		{
		case TagTypeName.ScriptManager:
			_hasScriptManager = true;
			break;
		case TagTypeName.HtmlForm:
		{
			_hasFormTag = true;
			InsertScriptManagerTagCompatRecord value = new InsertScriptManagerTagCompatRecord(base.CurrentTag.EndPos + 1);
			_compatRecordArrayList.Add(value);
			break;
		}
		}
		return true;
	}
}
