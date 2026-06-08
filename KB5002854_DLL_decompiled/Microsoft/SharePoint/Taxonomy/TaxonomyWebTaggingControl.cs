using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Html")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TaxonomyWebTaggingControl : WebControl
{
	private bool allowFillIn;

	private bool isSpanTermSets;

	private bool isSpanTermStores;

	private bool isIgnoreFormatting;

	private bool isIncludeDeprecated;

	private bool isIncludeUnavailable;

	private bool isDisplayPickerButton = true;

	private bool isIncludePathData;

	private bool isUseCommaAsDelimiter;

	private bool isIncludeTermSetName;

	private bool isAddTerms;

	private bool excludeKeyword;

	private string heightCss = "ms-taxonomy-height";

	private string asteriskErrorMessage;

	private string widthCss = "ms-taxonomy-width";

	private string javascriptOnValidation = string.Empty;

	private HtmlGenericControl container;

	private HtmlInputHidden inputField;

	private List<Guid> sspId = new List<Guid>();

	private Guid groupId = Guid.Empty;

	private List<Guid> termSetId = new List<Guid>();

	private Guid anchorId = Guid.Empty;

	private bool isMulti;

	private int language;

	private bool isUIRightToLeft;

	private Uri webServiceUrl;

	private string fieldName = Resources.GetString("FieldToolTip");

	private string fieldId = Guid.Empty.ToString();

	public string Text
	{
		get
		{
			EnsureChildControls();
			return inputField.Value.Replace("%B", TaxonomyField.TaxonomyGuidLabelDelimiter.ToString()).Replace("%C", TaxonomyField.TaxonomyMultipleTermDelimiter.ToString()).Replace("%P", "%");
		}
		set
		{
			EnsureChildControls();
			inputField.Value = (string.IsNullOrEmpty(value) ? value : value.Replace("%", "%P"));
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string SSPList
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (SspId != null && SspId.Count != 0)
			{
				foreach (Guid item in SspId)
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(item.ToString());
				}
			}
			else
			{
				stringBuilder.Append(Guid.Empty.ToString());
			}
			return stringBuilder.ToString();
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			sspId = new List<Guid>();
			string[] array = value.Split(';');
			for (int i = 0; i < array.Length; i = checked(i + 1))
			{
				try
				{
					SspId.Add(new Guid(array[i].Trim()));
				}
				catch (FormatException)
				{
					SspId.Add(Guid.Empty);
				}
			}
		}
	}

	public List<Guid> SspId => sspId;

	public bool IsUIRightToLeft
	{
		get
		{
			return isUIRightToLeft;
		}
		set
		{
			isUIRightToLeft = value;
		}
	}

	public Guid GroupId
	{
		get
		{
			return groupId;
		}
		set
		{
			groupId = value;
		}
	}

	public string ContainerId
	{
		get
		{
			EnsureChildControls();
			return container.ClientID;
		}
	}

	public bool Disabled { get; set; }

	internal HtmlGenericControl Container => container;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string TermSetList
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (TermSetId != null && TermSetId.Count != 0)
			{
				foreach (Guid item in TermSetId)
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(item.ToString());
				}
			}
			else
			{
				stringBuilder.Append(Guid.Empty.ToString());
			}
			return stringBuilder.ToString();
		}
		set
		{
			if (TermSetId == null)
			{
				termSetId = new List<Guid>();
			}
			else if (TermSetId.Count != 0)
			{
				TermSetId.Clear();
			}
			if (!string.IsNullOrEmpty(value))
			{
				string[] array = value.Split(';');
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					try
					{
						TermSetId.Add(new Guid(array[i]));
					}
					catch (FormatException)
					{
						TermSetId.Add(Guid.Empty);
					}
				}
			}
			else
			{
				TermSetId.Add(Guid.Empty);
			}
		}
	}

	public List<Guid> TermSetId => termSetId;

	public Guid AnchorId
	{
		get
		{
			return anchorId;
		}
		set
		{
			anchorId = value;
		}
	}

	public int Language
	{
		get
		{
			return language;
		}
		set
		{
			language = value;
		}
	}

	public bool IsMulti
	{
		get
		{
			return isMulti;
		}
		set
		{
			isMulti = value;
		}
	}

	public bool AllowFillIn
	{
		get
		{
			return allowFillIn;
		}
		set
		{
			allowFillIn = value;
		}
	}

	public bool IsSpanTermSets
	{
		get
		{
			return isSpanTermSets;
		}
		set
		{
			isSpanTermSets = value;
			if (value)
			{
				TermSetList = null;
			}
		}
	}

	public bool IsSpanTermStores
	{
		get
		{
			if (IsSpanTermSets)
			{
				return isSpanTermStores;
			}
			return false;
		}
		set
		{
			isSpanTermStores = value;
		}
	}

	public bool IsIgnoreFormatting
	{
		get
		{
			return isIgnoreFormatting;
		}
		set
		{
			isIgnoreFormatting = value;
		}
	}

	public bool IsIncludeDeprecated
	{
		get
		{
			return isIncludeDeprecated;
		}
		set
		{
			isIncludeDeprecated = value;
		}
	}

	public bool IsIncludeUnavailable
	{
		get
		{
			return isIncludeUnavailable;
		}
		set
		{
			isIncludeUnavailable = value;
		}
	}

	public bool IsDisplayPickerButton
	{
		get
		{
			return isDisplayPickerButton;
		}
		set
		{
			isDisplayPickerButton = value;
		}
	}

	public bool IsIncludePathData
	{
		get
		{
			return isIncludePathData;
		}
		set
		{
			isIncludePathData = value;
		}
	}

	public bool IsUseCommaAsDelimiter
	{
		get
		{
			return isUseCommaAsDelimiter;
		}
		set
		{
			isUseCommaAsDelimiter = value;
		}
	}

	public bool IsIncludeTermSetName
	{
		get
		{
			return isIncludeTermSetName;
		}
		set
		{
			isIncludeTermSetName = value;
		}
	}

	public bool IsAddTerms
	{
		get
		{
			return isAddTerms;
		}
		set
		{
			isAddTerms = value;
		}
	}

	public bool ExcludeKeyword
	{
		get
		{
			return excludeKeyword;
		}
		set
		{
			excludeKeyword = value;
		}
	}

	public Uri WebServiceUrl
	{
		get
		{
			if (webServiceUrl == null)
			{
				webServiceUrl = TaxonomyInternalService.GetWebServiceUrl(SPContext.Current.Web);
			}
			return webServiceUrl;
		}
		set
		{
			webServiceUrl = value;
		}
	}

	public string FieldName
	{
		get
		{
			return fieldName;
		}
		set
		{
			fieldName = value;
		}
	}

	public string FieldId
	{
		get
		{
			return fieldId;
		}
		set
		{
			fieldId = value;
		}
	}

	public string HeightCss
	{
		get
		{
			return heightCss;
		}
		set
		{
			heightCss = value;
		}
	}

	public string WidthCss
	{
		get
		{
			return widthCss;
		}
		set
		{
			widthCss = value;
		}
	}

	public bool Validate(out string reason)
	{
		Text = TaxonomyItem.NormalizeName(Text);
		Dictionary<string, Guid> newTerms = null;
		reason = string.Empty;
		if (Disabled)
		{
			return true;
		}
		char[] trimChars = new char[1] { ';' };
		string text = Text.Trim(trimChars);
		bool result = true;
		if (string.IsNullOrEmpty(text))
		{
			return true;
		}
		if (inputField.Value.Contains("%B") || inputField.Value.Contains("%C"))
		{
			reason = Resources.GetString("TermNotValid");
			return false;
		}
		TaxonomySession taxonomySession = null;
		TermStore termStore = null;
		List<TermSet> list = null;
		if (!CommonUtilities.SplitTermsString(text, IsUseCommaAsDelimiter, out var terms))
		{
			reason = Resources.GetString("BadDataFromTaggingUI");
			return false;
		}
		text = text.Replace("\"", "");
		if (!IsMulti && terms.Length > 1)
		{
			reason = Resources.GetString("NotMultipleValueType");
			result = false;
		}
		string[] array = terms;
		checked
		{
			foreach (string text2 in array)
			{
				string[] array2 = text2.Split('|');
				if (array2.Length < 2)
				{
					reason = Resources.GetString("BadDataFromTaggingUI");
					result = false;
				}
				if (taxonomySession == null)
				{
					taxonomySession = new TaxonomySession(SPContext.Current.Site);
					if (IsSpanTermStores)
					{
						termStore = taxonomySession.DefaultKeywordsTermStore;
					}
					else if (SspId.Count > 0)
					{
						termStore = taxonomySession.TermStores[SspId[0]];
					}
				}
				if (termStore != null || IsSpanTermStores)
				{
					if (array2[array2.Length - 1] == TaxonomyField.INVALID_GUID.ToString())
					{
						if (!IsSpanTermStores && list == null && termStore != null)
						{
							list = new List<TermSet>();
							foreach (Guid item in TermSetId)
							{
								TermSet termSet = termStore.GetTermSet(item);
								if (termSet != null)
								{
									list.Add(termSet);
								}
							}
						}
						try
						{
							if (!((!IsSpanTermSets) ? ResolveBoundTerm(termStore, list, ref newTerms, array2[0], ref text, out reason) : ResolveUnboundTerm(taxonomySession, termStore, ref newTerms, array2[0], ref text, out reason)))
							{
								result = false;
							}
						}
						catch (ArgumentException)
						{
							reason = Resources.GetString("TermNotValid");
							result = false;
						}
					}
					else if (array2[array2.Length - 1] == "11111111-1111-1111-1111-111111111111")
					{
						reason = Resources.GetString("AmbiguousTerm");
						result = false;
					}
					else
					{
						if (!(array2[array2.Length - 1] == "22222222-2222-2222-2222-222222222222") || !IsAddTerms)
						{
							continue;
						}
						if (isSpanTermSets)
						{
							if (!AddNewKeyword(taxonomySession, ref newTerms, array2[0], ref text, "22222222-2222-2222-2222-222222222222", out reason))
							{
								result = false;
							}
						}
						else if (TermSetId.Count == 1)
						{
							if (!AddNewTerm(termStore.GetTermSet(TermSetId[0]), ref newTerms, array2[0], ref text, "22222222-2222-2222-2222-222222222222", out reason))
							{
								result = false;
							}
						}
						else
						{
							reason = Resources.GetString("InlineEditNotSupportedWithMultipleTermSets");
							result = false;
						}
					}
				}
				else
				{
					reason = Resources.GetString("ErrorTermStoreNotFound");
					result = false;
				}
			}
			if (newTerms != null && newTerms.Count > 0)
			{
				termStore?.CommitAll();
			}
			Text = text;
			return result;
		}
	}

	public List<Term> GetValidatedTerms()
	{
		List<Term> list = new List<Term>();
		if (SPContext.Current == null)
		{
			return list;
		}
		List<Guid> list2 = SspId;
		List<Guid> list3 = TermSetId;
		string text = Text;
		char[] separator = new char[1] { ';' };
		string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
			if (array3.Length != 2 || !Guid.TryParse(array3[1], out var result) || result == Guid.Empty || result == TaxonomyField.INVALID_GUID)
			{
				continue;
			}
			Term term = null;
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			foreach (Guid item in list2)
			{
				TermStore termStore = taxonomySession.TermStores[item];
				foreach (Guid item2 in list3)
				{
					term = ((!(item2 != Guid.Empty)) ? termStore.GetTerm(result) : termStore.GetTerm(item2, result));
					if (term != null)
					{
						list.Add(term);
						break;
					}
				}
				if (term != null)
				{
					break;
				}
			}
		}
		return list;
	}

	public bool SetValidatedTerms(List<Term> terms, out string reason)
	{
		CommonUtilities.ConfirmNotNull(terms, "terms");
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Term term in terms)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(TaxonomyField.TaxonomyMultipleTermDelimiter);
			}
			stringBuilder.Append(term.Name);
			stringBuilder.Append(TaxonomyField.TaxonomyGuidLabelDelimiter);
			stringBuilder.Append(term.Id);
		}
		Text = stringBuilder.ToString();
		return Validate(out reason);
	}

	public void SetCannotBeBlankErrorMessage(string errorMessage)
	{
		asteriskErrorMessage = errorMessage;
	}

	internal void CallJavascriptOnValidation(string javascript)
	{
		javascriptOnValidation = javascript;
	}

	internal void ScopeToField(TaxonomyField taxField)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			Language = CultureInfo.CurrentUICulture.LCID;
		}
		WidthCss = "ms-long";
		if (taxField != null)
		{
			SSPList = taxField.SspId.ToString();
			TermSetList = taxField.TermSetId.ToString();
			AnchorId = taxField.AnchorId;
			Disabled = !taxField.IsTermSetValid || !taxField.IsAnchorValid;
			IsMulti = ((SPFieldLookup)taxField).AllowMultipleValues;
			IsAddTerms = taxField.Open && (taxField.IsKeyword || taxField.CreateValuesInEditForm);
			IsSpanTermSets = taxField.IsKeyword;
			IsSpanTermStores = taxField.IsKeyword;
			AllowFillIn = taxField.Open;
			IsUseCommaAsDelimiter = true;
			WebServiceUrl = TaxonomyInternalService.GetWebServiceUrl(taxField.Web);
			FieldName = ((SPField)taxField).Title;
			FieldId = ((SPField)taxField).Id.ToString();
		}
		SPFeature val = SPContext.Current.Site.Features[FeatureIds.Taxonomy];
		if (val == null)
		{
			Enabled = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		CssRegistration.Register(SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection/" + SPUtility.ContextLayoutsFolder + "/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/WebTaggingUI.css"));
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		container.Attributes["class"] = "ms-taxonomy " + heightCss + " " + widthCss;
		if (!CommonUtility.CurrentUri.ToString().Contains("Postback.FormServer.aspx"))
		{
			ScriptLink.RegisterScriptAfterUI(Page, "ScriptResources.resx", false, true);
			ScriptLink.RegisterOnDemand(Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(Page, "SP.UI.Rte.js", false);
			ScriptLink.RegisterOnDemand(Page, "ScriptForWebTaggingUI.js", false);
			string text = "TaxonomyWebTaggingIncludeOnce";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), text, getJavascriptBlock());
			}
			text = "load_" + ClientID;
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, GetType(), text))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text, getOnloadJavascript());
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	protected override void CreateChildControls()
	{
		inputField = new HtmlInputHidden();
		container = new HtmlGenericControl("DIV");
		if (SPUtility.CheckForCustomToolpane(CommonUtility.CurrentUri.AbsoluteUri))
		{
			container.InnerText = Resources.GetString("DoNotEditTaxonomyInSPD");
		}
		Controls.Add(inputField);
		Controls.Add(container);
		base.CreateChildControls();
	}

	private static bool AddNewKeyword(TaxonomySession session, ref Dictionary<string, Guid> newKeywords, string label, ref string result, string currentId, out string reason)
	{
		bool result2 = false;
		TermStore termStore = null;
		reason = string.Empty;
		if (session == null)
		{
			session = new TaxonomySession(SPContext.Current.Site);
		}
		if (termStore == null)
		{
			termStore = session.DefaultKeywordsTermStore;
		}
		if (termStore != null)
		{
			result2 = AddNewTerm(termStore.KeywordsTermSet, ref newKeywords, label, ref result, currentId, out reason);
		}
		else
		{
			reason = Resources.GetString("TermStoreDefaultKeywordsNotSet");
		}
		return result2;
	}

	private static bool AddNewTerm(TermSet termSet, ref Dictionary<string, Guid> newTerms, string label, ref string result, string currentId, out string reason)
	{
		reason = string.Empty;
		if (newTerms == null)
		{
			newTerms = new Dictionary<string, Guid>();
		}
		try
		{
			string key = label.ToUpperInvariant();
			if (newTerms.ContainsKey(key))
			{
				result = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + currentId, label + TaxonomyField.TaxonomyGuidLabelDelimiter + newTerms[key].ToString());
			}
			else
			{
				if (termSet == null || !termSet.IsOpenForTermCreation)
				{
					reason = Resources.GetString("TermSetNotAvailableOrOpenForTermCreation");
					return false;
				}
				TermCollection terms = termSet.GetTerms(label, termSet.TermStore.WorkingLanguage, defaultLabelOnly: true, StringMatchOption.ExactMatch, 1, trimUnavailable: false);
				Term term = null;
				if (terms == null || terms.Count == 0)
				{
					term = termSet.CreateTerm(label, termSet.TermStore.WorkingLanguage);
					newTerms.Add(key, term.Id);
				}
				else
				{
					foreach (Term item in terms)
					{
						if (item.IsAvailableForTagging)
						{
							term = item;
							break;
						}
					}
					if (term == null)
					{
						reason = Resources.GetString("ErrorDuplicatedUnavailableTerm");
						return false;
					}
				}
				result = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + currentId, label + TaxonomyField.TaxonomyGuidLabelDelimiter + term.Id.ToString());
			}
		}
		catch (InvalidOperationException)
		{
			reason = Resources.GetString("TermNotValid");
			return false;
		}
		return true;
	}

	private bool ResolveUnboundTerm(TaxonomySession session, TermStore termStore, ref Dictionary<string, Guid> newKeywords, string label, ref string result, out string reason)
	{
		reason = string.Empty;
		TermCollection termCollection = null;
		if (IsSpanTermStores)
		{
			termCollection = session.GetTerms(label, -2, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, !isIncludeUnavailable, !isIncludeDeprecated);
		}
		else if (termStore != null)
		{
			termCollection = termStore.GetTerms(label, -2, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, !isIncludeUnavailable, !isIncludeDeprecated, excludeKeyword);
		}
		if (termCollection != null)
		{
			if (termCollection.Count == 2)
			{
				reason = Resources.GetString("AmbiguousTerm");
				Text = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + TaxonomyField.INVALID_GUID.ToString(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + "11111111-1111-1111-1111-111111111111");
				return false;
			}
			if (termCollection.Count == 0)
			{
				if (!isAddTerms)
				{
					reason = Resources.GetString("ClosedTermSetError");
					return false;
				}
				if (!AddNewKeyword(session, ref newKeywords, label, ref result, TaxonomyField.INVALID_GUID.ToString(), out reason))
				{
					return false;
				}
			}
			else
			{
				result = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + Guid.Empty.ToString(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + termCollection[0].Id.ToString());
			}
			return true;
		}
		reason = Resources.GetString("ErrorTermStoreNotFound");
		return false;
	}

	private bool ResolveBoundTerm(TermStore termStore, List<TermSet> termSets, ref Dictionary<string, Guid> newTerms, string label, ref string result, out string reason)
	{
		reason = string.Empty;
		TermCollection termCollection = null;
		foreach (TermSet termSet in termSets)
		{
			if (termCollection == null)
			{
				termCollection = termSet.GetTerms(label, termStore.WorkingLanguage, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, trimUnavailable: true);
			}
			else
			{
				termCollection.InternalCollection.AddRange(termSet.GetTerms(label, termStore.WorkingLanguage, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, trimUnavailable: true));
			}
		}
		if (termCollection.Count == 2)
		{
			reason = Resources.GetString("AmbiguousTerm");
			Text = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + Guid.Empty.ToString(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + "11111111-1111-1111-1111-111111111111");
			return false;
		}
		if (termCollection.Count == 0)
		{
			if (!IsAddTerms || termSets.Count != 1)
			{
				if (!AllowFillIn)
				{
					reason = Resources.GetString("ClosedTermSetError");
				}
				else
				{
					reason = Resources.GetString("TermNotValid");
				}
				return false;
			}
			if (!AddNewTerm(termSets[0], ref newTerms, label, ref result, TaxonomyField.INVALID_GUID.ToString(), out reason))
			{
				return false;
			}
		}
		else
		{
			result = result.Replace(label + TaxonomyField.TaxonomyGuidLabelDelimiter + Guid.Empty.ToString(), label + TaxonomyField.TaxonomyGuidLabelDelimiter + termCollection[0].Id.ToString());
		}
		return true;
	}

	private static string getJavascriptBlock()
	{
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			return "\r\nSP.SOD.executeFunc('ScriptForWebTaggingUI.js', 'Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI', null);\r\n";
		}
		return "\r\nfunction loadTagging()\r\n{\r\n    EnsureScript('ScriptForWebTaggingUI.js', typeof(Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI), null);\r\n}\r\nfunction loadRTE()\r\n{\r\n    EnsureScript('SP.UI.Rte.js', typeof(RTE), null);\r\n    ExecuteOrDelayUntilScriptLoaded(loadTagging, 'SP.UI.Rte.js');\r\n}\r\nfunction loadSP()\r\n{\r\n    EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n    ExecuteOrDelayUntilScriptLoaded(loadRTE, 'SP.js');\r\n}\r\n_spBodyOnLoadFunctionNames.push('loadSP');\r\n";
	}

	private string getOnloadJavascript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine();
		stringBuilder.Append("{");
		stringBuilder.Append("var tagUI = document.getElementById('");
		stringBuilder.Append(SPEncode.ScriptEncode(container.ClientID));
		stringBuilder.Append("');");
		stringBuilder.Append("if (tagUI)");
		stringBuilder.Append("{");
		stringBuilder.Append("tagUI['InputFieldId'] = '");
		stringBuilder.Append(SPEncode.ScriptEncode(inputField.ClientID));
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['SspId'] = '");
		stringBuilder.Append(SSPList);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['GroupId'] = '");
		stringBuilder.Append(GroupId);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['TermSetId'] = '");
		stringBuilder.Append(TermSetList);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['AnchorId'] = '");
		stringBuilder.Append(AnchorId);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['IsMulti'] = ");
		stringBuilder.Append(IsMulti.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['AllowFillIn'] = ");
		stringBuilder.Append(AllowFillIn.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['WidthCSS'] = '");
		stringBuilder.Append(widthCss);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['JavascriptOnValidation'] = \"");
		stringBuilder.Append(javascriptOnValidation);
		stringBuilder.Append("\";");
		if (!string.IsNullOrEmpty(asteriskErrorMessage))
		{
			stringBuilder.Append("tagUI['asteriskError'] = '");
			stringBuilder.Append(asteriskErrorMessage);
			stringBuilder.Append("';");
		}
		stringBuilder.Append("tagUI['Lcid'] = ");
		if (language != 0)
		{
			stringBuilder.Append(language);
		}
		else
		{
			TaxonomySession taxonomySession = new TaxonomySession(SPContext.Current.Site);
			TermStore defaultKeywordsTermStore = taxonomySession.DefaultKeywordsTermStore;
			if (defaultKeywordsTermStore != null)
			{
				stringBuilder.Append(defaultKeywordsTermStore.WorkingLanguage);
			}
			else if (taxonomySession.TermStores != null && taxonomySession.TermStores.Count > 0)
			{
				stringBuilder.Append(taxonomySession.TermStores[0].WorkingLanguage);
			}
			else
			{
				stringBuilder.Append(1033);
			}
		}
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsSpanTermSets'] = ");
		stringBuilder.Append(IsSpanTermSets.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsSpanTermStores'] = ");
		stringBuilder.Append(IsSpanTermStores.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsIgnoreFormatting'] = ");
		stringBuilder.Append(IsIgnoreFormatting.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsIncludeDeprecated'] = ");
		stringBuilder.Append(IsIncludeDeprecated.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsIncludeUnavailable'] = ");
		stringBuilder.Append(IsIncludeUnavailable.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsIncludeTermSetName'] = ");
		stringBuilder.Append(IsIncludeTermSetName.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsAddTerms'] = ");
		stringBuilder.Append(IsAddTerms.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsIncludePathData'] = ");
		stringBuilder.Append(IsIncludePathData.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['IsUseCommaAsDelimiter'] = ");
		stringBuilder.Append(IsUseCommaAsDelimiter.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['Disable'] = ");
		stringBuilder.Append((Disabled || !Enabled).ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['ExcludeKeyword'] = ");
		stringBuilder.Append(ExcludeKeyword.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		stringBuilder.Append("tagUI['WebServiceUrl'] = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(WebServiceUrl.AbsoluteUri));
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['FieldName'] = '");
		stringBuilder.Append(SPEncode.ScriptEncode(FieldName));
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['FieldId'] = '");
		stringBuilder.Append(FieldId);
		stringBuilder.Append("';");
		stringBuilder.Append("tagUI['DisplayPickerButton'] = ");
		stringBuilder.Append(IsDisplayPickerButton.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";");
		string value = SPEncode.ScriptEncode(container.ClientID);
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			stringBuilder.Append("\r\n    var _emmTaggingLoadCall;\r\n    if (_emmTaggingLoadCall == null)\r\n    {\r\n        _emmTaggingLoadCall = true;\r\n        SP.SOD.executeFunc('ScriptForWebTaggingUI.js', 'Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI.taggingLoad', \r\n            function () { Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI.resetEventsRegistered(); }\r\n        );\r\n    }\r\n    SP.SOD.executeFunc('ScriptForWebTaggingUI.js', 'Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI.onLoad', \r\n        function () { Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI.onLoad('");
			stringBuilder.Append(value);
			stringBuilder.Append("'); }\r\n    );");
		}
		else
		{
			stringBuilder.Append("function ");
			stringBuilder.Append(value);
			stringBuilder.Append("_load() { Microsoft.SharePoint.Taxonomy.ScriptForWebTaggingUI.onLoad('");
			stringBuilder.Append(value);
			stringBuilder.Append("');");
			stringBuilder.Append("}");
			stringBuilder.Append("if (typeof(_spBodyOnLoadCalled) == 'undefined' || _spBodyOnLoadCalled)\r\n                        {\r\n                            var _emmOnloadCalled;\r\n                            if (_emmOnloadCalled)\r\n                            {\r\n                                window.setTimeout(");
			stringBuilder.Append(value);
			stringBuilder.Append("_load, 0);\r\n                            }\r\n                            else\r\n                            {\r\n                                var _emmOnLoadFunctionNames;\r\n                                if (_emmOnLoadFunctionNames == null)\r\n                                {\r\n                                    _emmOnLoadFunctionNames = new Array();\r\n                                }\r\n                                _emmOnLoadFunctionNames.push('");
			stringBuilder.Append(value);
			stringBuilder.Append("_load');");
			stringBuilder.Append("    }\r\n                        }\r\n                        else\r\n                        {\r\n                            var _emmOnLoadFunctionNames;\r\n                            if (_emmOnLoadFunctionNames == null)\r\n                            {\r\n                                _emmOnLoadFunctionNames = new Array();\r\n                            }\r\n                            _emmOnLoadFunctionNames.push('");
			stringBuilder.Append(value);
			stringBuilder.Append("_load');\r\n                       }");
		}
		stringBuilder.AppendLine("}}");
		return stringBuilder.ToString();
	}
}
