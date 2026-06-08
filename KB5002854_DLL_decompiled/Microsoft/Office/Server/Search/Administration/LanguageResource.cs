using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LanguageResource
{
	private CultureInfo _culture;

	private LanguageResourcePhraseList _querySuggestionsBlockList;

	private LanguageResourcePhraseList _querySuggestionsAlwaysSuggestList;

	private LanguageResourcePhraseList _spellingSuggestionsBlockList;

	private LanguageResourcePhraseList _spellingSuggestionsAlwaysSuggestList;

	private LanguageResourcePhraseList _nicknamesList;

	private LanguageResourcePhraseList _lastNameMapList;

	private LanguageResourcePhraseList _firstNameMapList;

	private LanguageResourcePhraseList _characterMapList;

	private LanguageResourcePhraseList _querySuggestionsSubstitution;

	private RankingManager _parent;

	public CultureInfo Culture => _culture;

	public LanguageResourcePhraseList QuerySuggestionsBlockList => _querySuggestionsBlockList;

	public LanguageResourcePhraseList QuerySuggestionsAlwaysSuggestList => _querySuggestionsAlwaysSuggestList;

	public LanguageResourcePhraseList SpellingSuggestionsBlockList => _spellingSuggestionsBlockList;

	public LanguageResourcePhraseList SpellingSuggestionsAlwaysSuggestList => _spellingSuggestionsAlwaysSuggestList;

	public LanguageResourcePhraseList NicknameList => _nicknamesList;

	public LanguageResourcePhraseList LastNameMapList => _lastNameMapList;

	public LanguageResourcePhraseList FirstNameMapList => _firstNameMapList;

	public LanguageResourcePhraseList CharacterMapList => _characterMapList;

	public LanguageResourcePhraseList QuerySuggestionsSubstitutions => _querySuggestionsSubstitution;

	private LanguageResourcePhraseList GetPhraseListByType(LanguageResourceType type)
	{
		return type switch
		{
			LanguageResourceType.QuerySuggestionBlockList => _querySuggestionsBlockList, 
			LanguageResourceType.QuerySuggestionAlwaysSuggest => _querySuggestionsAlwaysSuggestList, 
			LanguageResourceType.SpellingSuggestionBlockList => _spellingSuggestionsBlockList, 
			LanguageResourceType.SpellingSuggestionAlwaysSuggest => _spellingSuggestionsAlwaysSuggestList, 
			LanguageResourceType.Nickname => _nicknamesList, 
			LanguageResourceType.LastNameMap => _lastNameMapList, 
			LanguageResourceType.FirstNameMap => _firstNameMapList, 
			LanguageResourceType.CharacterMap => _characterMapList, 
			LanguageResourceType.QuerySuggestionSubstitution => _querySuggestionsSubstitution, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.UnrecognizedPhraseTypeException_FormatMessage), new object[1] { type })), 
		};
	}

	internal LanguageResource(RankingManager parent, CultureInfo culture)
	{
		_parent = parent;
		_culture = culture;
		_querySuggestionsBlockList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.QuerySuggestionBlockList);
		_querySuggestionsAlwaysSuggestList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.QuerySuggestionAlwaysSuggest);
		_spellingSuggestionsBlockList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.SpellingSuggestionBlockList);
		_spellingSuggestionsAlwaysSuggestList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.SpellingSuggestionAlwaysSuggest);
		_nicknamesList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.Nickname);
		_lastNameMapList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.LastNameMap);
		_firstNameMapList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.FirstNameMap);
		_characterMapList = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.CharacterMap);
		_querySuggestionsSubstitution = new LanguageResourcePhraseList(_parent, this, LanguageResourceType.QuerySuggestionSubstitution);
	}

	internal void InternalAddPhrase(LanguageResourcePhrase phrase)
	{
		LanguageResourcePhraseList phraseListByType = GetPhraseListByType(phrase.Type);
		phraseListByType.InternalAdd(phrase);
	}

	internal void InternalRemovePhrase(LanguageResourcePhrase phrase)
	{
		LanguageResourcePhraseList phraseListByType = GetPhraseListByType(phrase.Type);
		phraseListByType.InternalRemove(phrase);
	}
}
