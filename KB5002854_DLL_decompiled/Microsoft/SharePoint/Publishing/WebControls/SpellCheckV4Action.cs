using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SpellCheckV4Action : ConsoleAction
{
	[DataContract]
	internal class JsonLanguage
	{
		[DataMember]
		internal int lcid;

		[DataMember]
		internal string name;
	}

	[DataContract]
	internal class JsonSpellCheckLanguages
	{
		[DataMember]
		internal List<JsonLanguage> languages = new List<JsonLanguage>();

		[DataMember]
		internal string siteUrl;

		[DataMember]
		internal int defaultLanguage;
	}

	private static string spellingScriptsLoadingScript;

	private static string spellingScriptsLoadingScriptKey = "spellingScriptsLoadingScriptKey";

	public override SPBasePermissions UserRights => (SPBasePermissions)4;

	private static string SpellingScriptsLoadingScript
	{
		get
		{
			if (spellingScriptsLoadingScript == null)
			{
				string scriptInfoList = "\r\n[['SP.Ribbon.js', 'SP.Ribbon', true],\r\n['SP.UI.RTE.js', 'RTE', true],\r\n['SP.Publishing.Resources.resx', 'SP.Publishing.Resources', false],\r\n['SpellCheckEntirePage.js', 'ChunkToSpell', true],\r\n['SP.UI.Spellcheck.js', 'SP.UI.Spellcheck', true]]";
				spellingScriptsLoadingScript = PublishingRibbon.GetScriptLoadingScriptCode("EnsureSpellingScripts", scriptInfoList, "PublishingRibbonUpdateRibbon");
			}
			return spellingScriptsLoadingScript;
		}
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[2] { "Ribbon.EditingTools.CPEditTab", "Ribbon.ListForm.Edit" };
	}

	protected override bool ShouldRenderWithoutTabs()
	{
		return RTEV4Action.IsRteRenderingInEditMode();
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		dictionary.Add("SpellCheckEntirePage.js", SPUtility.ContextCompatibilityLevel < 15);
		dictionary.Add("SP.UI.Rte.js", value: false);
		dictionary.Add("SP.UI.Spellcheck.js", value: false);
		dictionary.Add("SP.Ribbon.js", value: false);
		dictionary.Add("SP.Publishing.Resources.resx", value: false);
		Dictionary<string, bool> scriptList = dictionary;
		PublishingRibbon.RegisterFilesOnDemand(Page, typeof(SpellCheckV4Action), scriptList, spellingScriptsLoadingScriptKey, SpellingScriptsLoadingScript);
		ICollection<int> list = SpellerLanguages.List;
		JsonSpellCheckLanguages jsonSpellCheckLanguages = new JsonSpellCheckLanguages();
		jsonSpellCheckLanguages.siteUrl = ConsoleUtilities.ContextualWeb.Url;
		jsonSpellCheckLanguages.defaultLanguage = SpellerLanguages.Default;
		if (!jsonSpellCheckLanguages.siteUrl.EndsWith("/", StringComparison.Ordinal))
		{
			jsonSpellCheckLanguages.siteUrl += "/";
		}
		foreach (int item in list)
		{
			JsonLanguage jsonLanguage = new JsonLanguage();
			jsonLanguage.lcid = item;
			string text = Resources.GetString("Language" + item.ToString(NumberFormatInfo.InvariantInfo));
			if (text == null)
			{
				ULS.SendTraceTag(1718892914u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "A speller of an unknown language is found. LCID: {0}", item);
				jsonLanguage.name = item.ToString(NumberFormatInfo.InvariantInfo);
			}
			else
			{
				jsonLanguage.name = text;
			}
			jsonSpellCheckLanguages.languages.Add(jsonLanguage);
		}
		jsonSpellCheckLanguages.languages.Sort((JsonLanguage langA, JsonLanguage langB) => string.Compare(langA.name, langB.name, StringComparison.CurrentCulture));
		jsonSpellCheckLanguages.OutputJson(Page, "spellcheck");
	}

	public override bool IsCurrentlyEnabled()
	{
		if (RTEV4Action.SkipRteRegistration(Page))
		{
			return false;
		}
		return true;
	}
}
