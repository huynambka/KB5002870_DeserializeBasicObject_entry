using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[Guid("7B1F9D93-9376-4E56-B9C0-A5122C367A42")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:AdvancedSearchBox")]
public sealed class AdvancedSearchBox : WebPart, IDesignTimeHtmlProvider, INamingContainer
{
	private const string WebPartControlsIdPrefix = "ASB_";

	private const string TextQuerySectionIdPrefix = "ASB_TQS_";

	private const string PropertiesSectionIdPrefix = "ASB_PS_";

	private const string ScopingSectionIdPrefix = "ASB_SS_";

	private const string ButtonSectionIdPrefix = "ASB_BS_";

	private const string TipsSectionIdPrefix = "ASB_TS_";

	private const string IdOuterTable = "ASB_OT";

	private const string IdPrefixAndQuery = "ASB_TQS_AndQ_";

	private const string IdPrefixPhraseQuery = "ASB_TQS_PhraseQ_";

	private const string IdPrefixOrQuery = "ASB_TQS_OrQ_";

	private const string IdPrefixNotQuery = "ASB_TQS_NotQ_";

	private const string IdPrefixScopeCheckBox = "ASB_SS_scb_";

	private const string IdPrefixLangsCheckBox = "ASB_SS_lcb_";

	private const string IdResultTypeList = "ASB_SS_rtlb";

	private const string IdPrefixPropNameSelect = "ASB_PS_plb_";

	private const string IdPrefixPropOperatorSelect = "ASB_PS_olb_";

	private const string IdPrefixPropValueTextBox = "ASB_PS_pvtb_";

	private const string IdPrefixPropAndOrSelect = "ASB_PS_lolb_";

	private const char HebrewStartChar = '\u0590';

	private const char HebrewEndChar = '\u05ff';

	private const string regexInvalidParenthesis = "^[^()]*$";

	private const int MaxProperties = 5;

	private const int MaxTextBoxLength = 200;

	private const string mDoAdvanceSearchScript = " \r\n//GENERAL COMMENTS\r\n//This script is written in such wy that the exact text can appear as is as part \r\n// of cs source code or as a standalone js file. This is achieved by not using\r\n// double quotes at at all. Single quotes are used as string delimiters, and when\r\n// the double quote character is necessary String.fromCharCode(34)\r\n\r\nfunction DoAdvancedSearch(queryParameterName, resultsPage, //Page to which the query will be posted\r\n                          idOuterTable, idAndQueryTextBox, idPhraseQueryTextBox,\r\n                          idOrQueryTextBox, idNotQueryTextBox, idPrefixScopeCheckBox,\r\n                          idPrefixLangsCheckBox, idResultTypeList,\r\n                          idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                          idPrefixPropValueTextBox, idPrefixPropAndOrSelect) {\r\n\r\n    if (ValidateForm()) {\r\n        var elements = findElements(idOuterTable, idAndQueryTextBox,\r\n                                    idPhraseQueryTextBox, idOrQueryTextBox,\r\n                                    idNotQueryTextBox, idPrefixScopeCheckBox,\r\n                                    idPrefixLangsCheckBox, idResultTypeList,\r\n                                    idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                                    idPrefixPropValueTextBox, idPrefixPropAndOrSelect);\r\n\r\n        var query = ComposeQuery(elements);\r\n        if (query != '') \r\n        {\r\n            var url = resultsPage + '?' + queryParameterName + '=' + query;\r\n            STSNavigate(url);\r\n        }\r\n        else\r\n        {\r\n            alert(emptyQueryMessage);\r\n        }\r\n    }\r\n}\r\n\r\nfunction ComposeQuery(elements) {\r\n    return encodeURIComponent(ConcatenateQueryParts(\r\n        ComposeTextSectionQuery(elements),\r\n        ComposeScopingSectionQuery(elements),\r\n        ComposePropertySectionQuery(elements)\r\n    ));\r\n}\r\n\r\n//The text section includes the four  boxes: Exact Phrase, All of these Words, \r\n//Any of these Words and None of These Words. (UI LAbel: Find documents with...)\r\nfunction ComposeTextSectionQuery(elements) {\r\n    var allQuery = elements.AndQueryTextBox.value != '' ? 'ALL(' + elements.AndQueryTextBox.value + ')' : '';\r\n    var phraseQuery = elements.PhraseQueryTextBox.value != '' ? enquote(elements.PhraseQueryTextBox.value): '';\r\n    var anyQuery = elements.OrQueryTextBox.value != '' ? 'ANY(' + elements.OrQueryTextBox.value + ')': '';\r\n    var noneQuery = elements.NotQueryTextBox.value ? 'NONE(' + elements.NotQueryTextBox.value + ')' : '';\r\n\r\n    //var allQuery = elements.AndQueryTextBox.value != '' ? splitAndConcatenate(elements.AndQueryTextBox.value, ' AND ') : '';\r\n    //var phraseQuery = elements.PhraseQueryTextBox.value != '' ? enquote(elements.PhraseQueryTextBox.value) : '';\r\n    //var anyQuery = elements.OrQueryTextBox.value != '' ? splitAndConcatenate(elements.OrQueryTextBox.value, ' OR ') : '';\r\n    //var noneQuery = elements.NotQueryTextBox.value ? splitAndPrepend(elements.NotQueryTextBox.value, ' -') : '';\r\n\r\n    return ConcatenateQueryParts(allQuery, phraseQuery, anyQuery, noneQuery);\r\n}\r\n\r\n//The scope section includes the Result Type and Language \r\n// selections (UI Label: Narrow the search...)\r\nfunction ComposeScopingSectionQuery(elements) {\r\n    var scopeQuery = ComposeScopeQuery(elements.ScopeCheckBoxArray);\r\n    var languageQuery = ComposeLanguageQuery(elements.LangCheckBoxArray);\r\n    var resultTypeQuery = ComposeResultTypeQuery(elements.ResultTypeList);\r\n\r\n    return ConcatenateQueryParts(scopeQuery, languageQuery, resultTypeQuery);\r\n}\r\n\r\nfunction ComposeScopeQuery(ScopeCheckBoxArray) {\r\n    var queryParts = []; //Query part array\r\n    for (var i = 0; i < ScopeCheckBoxArray.length; i++) {\r\n        if (ScopeCheckBoxArray[i].checked) {\r\n            queryParts.push('scope:' + enquote(arrScopeNames[i]));\r\n        }\r\n    }\r\n    var query = ConcatenateQueryPartsWithSeparator(' OR ', queryParts);\r\n\r\n    return query == '' ? '' : '(' + query + ')'; //enclose in parenthesis and return\r\n}\r\n\r\nfunction ComposeLanguageQuery(LangCheckBoxArray) {\r\n    var queryParts = []; //Query part array\r\n    for (var i = 0; i < LangCheckBoxArray.length; i++) {\r\n        if (LangCheckBoxArray[i].checked) {\r\n            //The language code is embedded in the id, as everything that follows\r\n            //the last underscore\r\n            var startLanguageCode = LangCheckBoxArray[i].id.lastIndexOf('_') + 1;\r\n            var languageCode = LangCheckBoxArray[i].id.substr(startLanguageCode);\r\n\r\n            queryParts.push('DetectedLanguage=' + enquote(languageCode));\r\n        }\r\n    }\r\n    var query = ConcatenateQueryPartsWithSeparator(' OR ', queryParts);\r\n\r\n    return query == '' ? '' : '(' + query + ')'; //enclose in parenthesis and return\r\n}\r\n\r\nfunction ComposeResultTypeQuery(ResultTypeList) {\r\n    if (ResultTypeList.selectedIndex === -1 || \r\n        !arrResTypeQuery[ResultTypeList.selectedIndex])\r\n        return '';\r\n    else\r\n        return '(' + arrResTypeQuery[ResultTypeList.selectedIndex] + ')';\r\n}\r\n\r\n//The property section includes the properties that the user can add to his\r\n// query like author or date of creation (UI Label: Add property restrictions...)\r\nfunction ComposePropertySectionQuery(elements) {\r\n    var queryParts = [];\r\n    var querySeparators = [];\r\n    for (var i = 0; i < elements.PropNameSelectArray.length; i++) {\r\n        propNameSelect = elements.PropNameSelectArray[i];\r\n        propOperatorSelect = elements.PropOperatorSelectArray[i];\r\n        propAndOrSelect = elements.PropAndOrSelectArray[i];\r\n        if (propNameSelect.selectedIndex != 0) {\r\n            var propIndex = findInArray(arrPropNames, propNameSelect.value);\r\n            var propName = arrPropNames[propIndex];\r\n            var propDataType = arrPropDTs[propIndex];\r\n            var opIndex = findInArray(arrDTOps[propDataType], propOperatorSelect.value);\r\n\r\n            var propPrefix = arrDTOpsStrPrefix[propDataType][opIndex];\r\n            var propOperator = arrDTOpsStr[propDataType][opIndex];\r\n\r\n            //ex: -author:john (author does not contain string john)\r\n            //propPrefix is '-' (does not)\r\n            //propName = 'author'\r\n            //propOperator is ':' (contains)\r\n            //provValue is 'john'\r\n\r\n            var propValue = elements.PropValueTextboxArray[i].value;\r\n            if ((propValue.indexOf(' ') != -1) ||    //if there's a space in there we should enquote it\r\n                (propName.toLowerCase() === 'path')) //or if property is path (Bug 14:731216) \r\n            {\r\n                propValue = enquote(propValue);\r\n            }\r\n        \r\n            if (propDataType == 4)\r\n            {\r\n                if (opIndex == 0)\r\n                {\r\n                    propValue = '1';\r\n                }\r\n                else if (opIndex == 1)\r\n                {\r\n                    propValue = '0';\r\n                }\r\n            }\r\n\r\n            // Path should be changed to SPSiteUrl when operator contains or not contains\r\n            if ((propName.toLowerCase() === 'path') && (propOperator === ':'))\r\n            {\r\n                propName = 'SPSiteUrl';\r\n            }\r\n\r\n            queryParts.push(propPrefix + propName + propOperator + propValue);\r\n            querySeparators.push(arrAndOrKeywords[propAndOrSelect.selectedIndex]);\r\n\r\n        }\r\n    }\r\n\r\n    var query = ConcatenateQueryPartsWithSeparator(querySeparators, queryParts);\r\n\r\n    if (queryParts.length > 1)\r\n        return '(' + query + ')'; //enclose in parenthesis and return\r\n    else\r\n        return query;\r\n\r\n}\r\n\r\nfunction ValidateForm() {\r\n    return ValidateSection(''); //validate all sections\r\n}\r\n\r\n//uses the default ASP.net validation mechanism to do the validation for us\r\n//Page_ClientValidate is a function defined by ASP.net that is called by the\r\n//button's submit action. As were defining a custom action for it (DoAdvancedSearch)\r\n//we will reimplent this validation check.\r\nfunction ValidateSection(sectionName) {\r\n    var validationResult = true;\r\n\r\n    if (typeof (Page_ClientValidate) == 'function') {\r\n        validationResult = Page_ClientValidate(sectionName);\r\n    }\r\n\r\n    return validationResult;\r\n}\r\n\r\nfunction createEmptyElements()\r\n{\r\n    var elements = new Object();\r\n    \r\n    //The text section controls might not be in the page, because they might\r\n    //be disabled in the webpart configurations, so we initialize their values\r\n    //inside elements with a empty object, so that it can be accessed by the \r\n    //rest of the page's logic and considered as an empty textbox. \r\n    var emptyControl = {'value': ''}; //object with empty value property\r\n    elements.AndQueryTextBox    = emptyControl;\r\n    elements.PhraseQueryTextBox = emptyControl;\r\n    elements.OrQueryTextBox     = emptyControl;\r\n    elements.NotQueryTextBox    = emptyControl;\r\n    elements.ResultTypeList     = {'selectedIndex': -1};\r\n\r\n    elements.ScopeCheckBoxArray = [];\r\n    elements.LangCheckBoxArray = [];\r\n    elements.PropNameSelectArray = [];\r\n    elements.PropOperatorSelectArray = [];\r\n    elements.PropValueTextboxArray = [];\r\n    elements.PropAndOrSelectArray = [];\r\n    \r\n    return elements;\r\n}\r\n\r\n//finds all the controls whose data we must access and collect references to them in a single returned object\r\nfunction findElements(idOuterTable, idAndQueryTextBox, idPhraseQueryTextBox, idOrQueryTextBox, idNotQueryTextBox,\r\n                      idPrefixScopeCheckBox, idPrefixLangsCheckBox, idResultTypeList,\r\n                      idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                      idPrefixPropValueTextBox, idPrefixPropAndOrSelect) {\r\n    var inputFields = document.getElementById(idOuterTable).getElementsByTagName('input');\r\n    var selectFields = document.getElementById(idOuterTable).getElementsByTagName('select');\r\n\r\n    var elements = createEmptyElements();\r\n   \r\n    for (var i = 0; i < inputFields.length; i++) {\r\n        if (matchRegex(idAndQueryTextBox, inputFields[i].id)) {\r\n            elements.AndQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPhraseQueryTextBox, inputFields[i].id)) {\r\n            elements.PhraseQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idOrQueryTextBox, inputFields[i].id)) {\r\n            elements.OrQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idNotQueryTextBox, inputFields[i].id)) {\r\n            elements.NotQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixScopeCheckBox, inputFields[i].id)) {\r\n            elements.ScopeCheckBoxArray[elements.ScopeCheckBoxArray.length] = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixLangsCheckBox, inputFields[i].id)) {\r\n            elements.LangCheckBoxArray[elements.LangCheckBoxArray.length] = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropValueTextBox, inputFields[i].id)) {\r\n            elements.PropValueTextboxArray[elements.PropValueTextboxArray.length] = inputFields[i];\r\n        }\r\n    }\r\n\r\n    for (i = 0; i < selectFields.length; i++) {\r\n        if (matchRegex(idResultTypeList, selectFields[i].id)) {\r\n            elements.ResultTypeList = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropNameSelect, selectFields[i].id)) {\r\n            elements.PropNameSelectArray[elements.PropNameSelectArray.length] = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropOperatorSelect, selectFields[i].id)) {\r\n            elements.PropOperatorSelectArray[elements.PropOperatorSelectArray.length] = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropAndOrSelect, selectFields[i].id)) {\r\n            elements.PropAndOrSelectArray[elements.PropAndOrSelectArray.length] = selectFields[i];\r\n        }\r\n    }\r\n    return elements;\r\n}\r\n\r\nfunction matchStartRegex(pattern, text) {\r\n    return RegExp('^' + pattern + '.*$').test(text);\r\n}\r\n\r\nfunction matchEndRegex(pattern, text) {\r\n    return RegExp('^.*' + pattern + '$').test(text);\r\n}\r\n\r\nfunction matchRegex(pattern, text) {\r\n    return RegExp('^.*' + pattern + '.*$').test(text);\r\n}\r\n\r\nfunction copyArray(arr1, arr2) {\r\n    for (var i = 0; i < arr2.length; i++) {\r\n        arr1[i] = arr2[i];\r\n    }\r\n}\r\n//concatenate the query parts together, taking care to only add spaces\r\n//between them if they are non empty\r\nfunction ConcatenateQueryParts(argQueryParts) {\r\n    var queryParts;\r\n    //queryParts is a an array that might pe passes as the only argument to this function\r\n    //or is composed of all the argumets passed to it (So it is either argQueryParts or \r\n    // arguments\r\n    if (!isArray(argQueryParts)) {\r\n        queryParts = [];\r\n        copyArray(queryParts, arguments);\r\n    }\r\n    else {\r\n        queryParts = argQueryParts;\r\n    }\r\n    if (queryParts.length == 0)\r\n        return '';\r\n    \r\n    return ConcatenateQueryPartsWithSeparator(' ', queryParts);\r\n}\r\n\r\n//separatorArg might be a single value, that is used to concatenate all query parts\r\n//or an array of separators. In that case, each separator is used in succession.\r\n//argQueryParts micht be an array with the query parts, if not thetthen the parts \r\n//were passed as a series of arguments starting with argQueryParts\r\nfunction ConcatenateQueryPartsWithSeparator(separatorArg, argQueryParts) {\r\n    //function might be called with an array in queryParts or with the parameters expanded.\r\n    // e.g. ConcatenateQueryPartsWithSeparator(' ', 'query1', 'query2')\r\n    //In the second case we build the array by slicing arguments\r\n    var queryParts;\r\n    if (!isArray(argQueryParts)) {\r\n        queryParts = [];\r\n        copyArray(queryParts, sliceArray(arguments,1));\r\n    }\r\n    else {\r\n        queryParts = argQueryParts;\r\n    }\r\n\r\n    if (queryParts.length == 0)\r\n        return '';\r\n\r\n    var query = queryParts[0];\r\n\r\n    for (var i = 1; i < queryParts.length; i++) {\r\n        //we might have an array of separators or only a single one\r\n        if (isArray(separatorArg)) {\r\n            separator = separatorArg[i - 1];\r\n        }\r\n        else {\r\n            separator = separatorArg;\r\n        }\r\n\r\n        query += (query != '' && queryParts[i] != '') ? separator : '';\r\n        query += queryParts[i];\r\n    }\r\n\r\n    return query;\r\n}\r\n\r\nfunction enquote(str) {\r\n    return String.fromCharCode(34) + str + String.fromCharCode(34);\r\n}\r\n\r\nfunction isArray(obj) {\r\n    return obj instanceof Array;\r\n}\r\n\r\nfunction splitAndPrepend(str, prefix) {\r\n    var tokens = str.split(' ');\r\n    var result = '';\r\n    for (var i = 0; i < tokens.length; i++) {\r\n        if (tokens[i]) {\r\n            result += prefix + tokens[i];\r\n        }\r\n    }\r\n    return result;\r\n}\r\n\r\nfunction splitAndConcatenate(str, prefix) {\r\n    var tokens = str.split(' ');\r\n    return ConcatenateQueryPartsWithSeparator(prefix, tokens);\r\n}\r\n\r\nfunction findInArray(arr, obj) \r\n{\r\n    for (var i = 0; i < arr.length; i++)\r\n    {\r\n        if (arr[i] == obj) \r\n        {\r\n            return i;\r\n        }\r\n    }\r\n    return -1;\r\n}\r\n\r\nfunction sliceArray(arr, firstIndex) \r\n{\r\n    var result = [];\r\n\r\n    for (var i = firstIndex; i < arr.length; i++) \r\n    {\r\n        result.push(arr[i]);\r\n    }\r\n    return result;\r\n}\r\n";

	private Table OuterTable;

	private TextBox AndQueryTextBox;

	private TextBox PhraseQueryTextBox;

	private TextBox OrQueryTextBox;

	private TextBox NotQueryTextBox;

	private int uiVersion = 15;

	private RegularExpressionValidator ValidatorAndQueryChars;

	private RegularExpressionValidator ValidatorAndQuerySyntax;

	private RegularExpressionValidator ValidatorOrQueryChars;

	private RegularExpressionValidator ValidatorOrQuerySyntax;

	private RegularExpressionValidator ValidatorNotQueryChars;

	private RegularExpressionValidator ValidatorNotQuerySyntax;

	private RegularExpressionValidator ValidatorPhraseQuery;

	private RegularExpressionValidator[] ValidatorPropValue;

	private AdSearchDropDownList[] PropertyDropDownListArray;

	private AdSearchDropDownList[] OperatorDropDownListArray;

	private TextBox[] PropValueTextBoxArray;

	private AdSearchDropDownList[] AndOrDropDownListArray;

	private HtmlGenericControl[] AddLinkArray;

	private HtmlGenericControl[] RemoveLinkArray;

	private AdSearchDropDownList ResultTypeList;

	private ArrayList ScopeCheckBoxAL;

	private ArrayList LangsCheckBoxAL;

	private Button SearchButton;

	private Label SearchTips;

	private Dictionary<string, SearchResultType> ResultTypesDict;

	private Dictionary<string, PropertyDetail> PropertiesDict;

	private Dictionary<string, string> AvailableLanguages;

	private ArrayList DisplayedLanguagesList;

	private StringBuilder PropNamesArrayScript;

	private StringBuilder PropDispNamesArrayScript;

	private StringBuilder PropDataTypeArrayScript;

	private StringBuilder ResultTypePropMapArrayScript;

	private StringBuilder ResultTypeQueryArrayScript;

	private StringBuilder ScopeNameArrayScript;

	private readonly string regexInvalidQuotes = string.Format(CultureInfo.InvariantCulture, ".*[{0}-{1}].*|^[^\"]*$", new object[2] { '\u0590', '\u05ff' });

	private readonly string regexUnmatchedQuotes = string.Format(CultureInfo.InvariantCulture, ".*[{0}-{1}].*|[^\"]*([\"][^\"]*[\"][^\"]*)*", new object[2] { '\u0590', '\u05ff' });

	private string errorMessage;

	private int _MaxPropertiesForAnyResultType = -1;

	private string AllOfTheseWordsLocalizedString = string.Empty;

	private string AnyOfTheseWordsLocalizedString = string.Empty;

	private string NoneOfTheseWordsLocalizedString = string.Empty;

	private string TheExactPhraseLocalizedString = string.Empty;

	private string SearchLocalizedString = string.Empty;

	private string SearchTipsString1 = string.Empty;

	private string SearchTipsString2 = string.Empty;

	private string PropLabelLocalizedString = string.Empty;

	private string PickPropLocalizedString = string.Empty;

	private string AddLocalizedString = string.Empty;

	private string RemoveLocalizedString = string.Empty;

	private string OnlyTheScopesLocalizedString = string.Empty;

	private string OnlyTheLangsLocalizedString = string.Empty;

	private string ResultTypeLocalizedString = string.Empty;

	private string AllOfTheseWordsAccessKey = string.Empty;

	private string SearchServiceNotAvailableString = string.Empty;

	private string TextDataTypePropertyList = string.Empty;

	private string DateTimeDataTypePropertyList = string.Empty;

	private string mProcessedDoAdvanceSearchScript;

	private string mSearchResultPageURL = string.Empty;

	private string mTextQuerySectionLabelText = string.Empty;

	private bool mShowAndQueryTextBox;

	private string mAndQueryTextBoxLabelText = string.Empty;

	private bool mShowPhraseQueryTextBox;

	private string mPhraseQueryTextBoxLabelText = string.Empty;

	private bool mShowOrQueryTextBox;

	private string mOrQueryTextBoxLabelText = string.Empty;

	private bool mShowNotQueryTextBox;

	private string mNotQueryTextBoxLabelText = string.Empty;

	private string mScopeSectionLabelText = string.Empty;

	private bool mShowScopes;

	private string mScopeLabelText = string.Empty;

	private string mDisplayGroup = StringResourceManager.GetString(LocStringId.ScopeDisplayGroup_AdvancedSearch_Name);

	private bool mShowLanguageOptions = true;

	private string mLanguagesLabelText = string.Empty;

	private bool mShowResultTypePicker = true;

	private string mResultTypeLabelText = string.Empty;

	private bool mShowPropertiesSection;

	private string mPropertiesSectionLabelText = string.Empty;

	private string mPropertiesXml = string.Empty;

	private string DoAdvanceSearchScript
	{
		get
		{
			if (mProcessedDoAdvanceSearchScript == null)
			{
				mProcessedDoAdvanceSearchScript = Regex.Replace(" \r\n//GENERAL COMMENTS\r\n//This script is written in such wy that the exact text can appear as is as part \r\n// of cs source code or as a standalone js file. This is achieved by not using\r\n// double quotes at at all. Single quotes are used as string delimiters, and when\r\n// the double quote character is necessary String.fromCharCode(34)\r\n\r\nfunction DoAdvancedSearch(queryParameterName, resultsPage, //Page to which the query will be posted\r\n                          idOuterTable, idAndQueryTextBox, idPhraseQueryTextBox,\r\n                          idOrQueryTextBox, idNotQueryTextBox, idPrefixScopeCheckBox,\r\n                          idPrefixLangsCheckBox, idResultTypeList,\r\n                          idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                          idPrefixPropValueTextBox, idPrefixPropAndOrSelect) {\r\n\r\n    if (ValidateForm()) {\r\n        var elements = findElements(idOuterTable, idAndQueryTextBox,\r\n                                    idPhraseQueryTextBox, idOrQueryTextBox,\r\n                                    idNotQueryTextBox, idPrefixScopeCheckBox,\r\n                                    idPrefixLangsCheckBox, idResultTypeList,\r\n                                    idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                                    idPrefixPropValueTextBox, idPrefixPropAndOrSelect);\r\n\r\n        var query = ComposeQuery(elements);\r\n        if (query != '') \r\n        {\r\n            var url = resultsPage + '?' + queryParameterName + '=' + query;\r\n            STSNavigate(url);\r\n        }\r\n        else\r\n        {\r\n            alert(emptyQueryMessage);\r\n        }\r\n    }\r\n}\r\n\r\nfunction ComposeQuery(elements) {\r\n    return encodeURIComponent(ConcatenateQueryParts(\r\n        ComposeTextSectionQuery(elements),\r\n        ComposeScopingSectionQuery(elements),\r\n        ComposePropertySectionQuery(elements)\r\n    ));\r\n}\r\n\r\n//The text section includes the four  boxes: Exact Phrase, All of these Words, \r\n//Any of these Words and None of These Words. (UI LAbel: Find documents with...)\r\nfunction ComposeTextSectionQuery(elements) {\r\n    var allQuery = elements.AndQueryTextBox.value != '' ? 'ALL(' + elements.AndQueryTextBox.value + ')' : '';\r\n    var phraseQuery = elements.PhraseQueryTextBox.value != '' ? enquote(elements.PhraseQueryTextBox.value): '';\r\n    var anyQuery = elements.OrQueryTextBox.value != '' ? 'ANY(' + elements.OrQueryTextBox.value + ')': '';\r\n    var noneQuery = elements.NotQueryTextBox.value ? 'NONE(' + elements.NotQueryTextBox.value + ')' : '';\r\n\r\n    //var allQuery = elements.AndQueryTextBox.value != '' ? splitAndConcatenate(elements.AndQueryTextBox.value, ' AND ') : '';\r\n    //var phraseQuery = elements.PhraseQueryTextBox.value != '' ? enquote(elements.PhraseQueryTextBox.value) : '';\r\n    //var anyQuery = elements.OrQueryTextBox.value != '' ? splitAndConcatenate(elements.OrQueryTextBox.value, ' OR ') : '';\r\n    //var noneQuery = elements.NotQueryTextBox.value ? splitAndPrepend(elements.NotQueryTextBox.value, ' -') : '';\r\n\r\n    return ConcatenateQueryParts(allQuery, phraseQuery, anyQuery, noneQuery);\r\n}\r\n\r\n//The scope section includes the Result Type and Language \r\n// selections (UI Label: Narrow the search...)\r\nfunction ComposeScopingSectionQuery(elements) {\r\n    var scopeQuery = ComposeScopeQuery(elements.ScopeCheckBoxArray);\r\n    var languageQuery = ComposeLanguageQuery(elements.LangCheckBoxArray);\r\n    var resultTypeQuery = ComposeResultTypeQuery(elements.ResultTypeList);\r\n\r\n    return ConcatenateQueryParts(scopeQuery, languageQuery, resultTypeQuery);\r\n}\r\n\r\nfunction ComposeScopeQuery(ScopeCheckBoxArray) {\r\n    var queryParts = []; //Query part array\r\n    for (var i = 0; i < ScopeCheckBoxArray.length; i++) {\r\n        if (ScopeCheckBoxArray[i].checked) {\r\n            queryParts.push('scope:' + enquote(arrScopeNames[i]));\r\n        }\r\n    }\r\n    var query = ConcatenateQueryPartsWithSeparator(' OR ', queryParts);\r\n\r\n    return query == '' ? '' : '(' + query + ')'; //enclose in parenthesis and return\r\n}\r\n\r\nfunction ComposeLanguageQuery(LangCheckBoxArray) {\r\n    var queryParts = []; //Query part array\r\n    for (var i = 0; i < LangCheckBoxArray.length; i++) {\r\n        if (LangCheckBoxArray[i].checked) {\r\n            //The language code is embedded in the id, as everything that follows\r\n            //the last underscore\r\n            var startLanguageCode = LangCheckBoxArray[i].id.lastIndexOf('_') + 1;\r\n            var languageCode = LangCheckBoxArray[i].id.substr(startLanguageCode);\r\n\r\n            queryParts.push('DetectedLanguage=' + enquote(languageCode));\r\n        }\r\n    }\r\n    var query = ConcatenateQueryPartsWithSeparator(' OR ', queryParts);\r\n\r\n    return query == '' ? '' : '(' + query + ')'; //enclose in parenthesis and return\r\n}\r\n\r\nfunction ComposeResultTypeQuery(ResultTypeList) {\r\n    if (ResultTypeList.selectedIndex === -1 || \r\n        !arrResTypeQuery[ResultTypeList.selectedIndex])\r\n        return '';\r\n    else\r\n        return '(' + arrResTypeQuery[ResultTypeList.selectedIndex] + ')';\r\n}\r\n\r\n//The property section includes the properties that the user can add to his\r\n// query like author or date of creation (UI Label: Add property restrictions...)\r\nfunction ComposePropertySectionQuery(elements) {\r\n    var queryParts = [];\r\n    var querySeparators = [];\r\n    for (var i = 0; i < elements.PropNameSelectArray.length; i++) {\r\n        propNameSelect = elements.PropNameSelectArray[i];\r\n        propOperatorSelect = elements.PropOperatorSelectArray[i];\r\n        propAndOrSelect = elements.PropAndOrSelectArray[i];\r\n        if (propNameSelect.selectedIndex != 0) {\r\n            var propIndex = findInArray(arrPropNames, propNameSelect.value);\r\n            var propName = arrPropNames[propIndex];\r\n            var propDataType = arrPropDTs[propIndex];\r\n            var opIndex = findInArray(arrDTOps[propDataType], propOperatorSelect.value);\r\n\r\n            var propPrefix = arrDTOpsStrPrefix[propDataType][opIndex];\r\n            var propOperator = arrDTOpsStr[propDataType][opIndex];\r\n\r\n            //ex: -author:john (author does not contain string john)\r\n            //propPrefix is '-' (does not)\r\n            //propName = 'author'\r\n            //propOperator is ':' (contains)\r\n            //provValue is 'john'\r\n\r\n            var propValue = elements.PropValueTextboxArray[i].value;\r\n            if ((propValue.indexOf(' ') != -1) ||    //if there's a space in there we should enquote it\r\n                (propName.toLowerCase() === 'path')) //or if property is path (Bug 14:731216) \r\n            {\r\n                propValue = enquote(propValue);\r\n            }\r\n        \r\n            if (propDataType == 4)\r\n            {\r\n                if (opIndex == 0)\r\n                {\r\n                    propValue = '1';\r\n                }\r\n                else if (opIndex == 1)\r\n                {\r\n                    propValue = '0';\r\n                }\r\n            }\r\n\r\n            // Path should be changed to SPSiteUrl when operator contains or not contains\r\n            if ((propName.toLowerCase() === 'path') && (propOperator === ':'))\r\n            {\r\n                propName = 'SPSiteUrl';\r\n            }\r\n\r\n            queryParts.push(propPrefix + propName + propOperator + propValue);\r\n            querySeparators.push(arrAndOrKeywords[propAndOrSelect.selectedIndex]);\r\n\r\n        }\r\n    }\r\n\r\n    var query = ConcatenateQueryPartsWithSeparator(querySeparators, queryParts);\r\n\r\n    if (queryParts.length > 1)\r\n        return '(' + query + ')'; //enclose in parenthesis and return\r\n    else\r\n        return query;\r\n\r\n}\r\n\r\nfunction ValidateForm() {\r\n    return ValidateSection(''); //validate all sections\r\n}\r\n\r\n//uses the default ASP.net validation mechanism to do the validation for us\r\n//Page_ClientValidate is a function defined by ASP.net that is called by the\r\n//button's submit action. As were defining a custom action for it (DoAdvancedSearch)\r\n//we will reimplent this validation check.\r\nfunction ValidateSection(sectionName) {\r\n    var validationResult = true;\r\n\r\n    if (typeof (Page_ClientValidate) == 'function') {\r\n        validationResult = Page_ClientValidate(sectionName);\r\n    }\r\n\r\n    return validationResult;\r\n}\r\n\r\nfunction createEmptyElements()\r\n{\r\n    var elements = new Object();\r\n    \r\n    //The text section controls might not be in the page, because they might\r\n    //be disabled in the webpart configurations, so we initialize their values\r\n    //inside elements with a empty object, so that it can be accessed by the \r\n    //rest of the page's logic and considered as an empty textbox. \r\n    var emptyControl = {'value': ''}; //object with empty value property\r\n    elements.AndQueryTextBox    = emptyControl;\r\n    elements.PhraseQueryTextBox = emptyControl;\r\n    elements.OrQueryTextBox     = emptyControl;\r\n    elements.NotQueryTextBox    = emptyControl;\r\n    elements.ResultTypeList     = {'selectedIndex': -1};\r\n\r\n    elements.ScopeCheckBoxArray = [];\r\n    elements.LangCheckBoxArray = [];\r\n    elements.PropNameSelectArray = [];\r\n    elements.PropOperatorSelectArray = [];\r\n    elements.PropValueTextboxArray = [];\r\n    elements.PropAndOrSelectArray = [];\r\n    \r\n    return elements;\r\n}\r\n\r\n//finds all the controls whose data we must access and collect references to them in a single returned object\r\nfunction findElements(idOuterTable, idAndQueryTextBox, idPhraseQueryTextBox, idOrQueryTextBox, idNotQueryTextBox,\r\n                      idPrefixScopeCheckBox, idPrefixLangsCheckBox, idResultTypeList,\r\n                      idPrefixPropNameSelect, idPrefixPropOperatorSelect,\r\n                      idPrefixPropValueTextBox, idPrefixPropAndOrSelect) {\r\n    var inputFields = document.getElementById(idOuterTable).getElementsByTagName('input');\r\n    var selectFields = document.getElementById(idOuterTable).getElementsByTagName('select');\r\n\r\n    var elements = createEmptyElements();\r\n   \r\n    for (var i = 0; i < inputFields.length; i++) {\r\n        if (matchRegex(idAndQueryTextBox, inputFields[i].id)) {\r\n            elements.AndQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPhraseQueryTextBox, inputFields[i].id)) {\r\n            elements.PhraseQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idOrQueryTextBox, inputFields[i].id)) {\r\n            elements.OrQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idNotQueryTextBox, inputFields[i].id)) {\r\n            elements.NotQueryTextBox = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixScopeCheckBox, inputFields[i].id)) {\r\n            elements.ScopeCheckBoxArray[elements.ScopeCheckBoxArray.length] = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixLangsCheckBox, inputFields[i].id)) {\r\n            elements.LangCheckBoxArray[elements.LangCheckBoxArray.length] = inputFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropValueTextBox, inputFields[i].id)) {\r\n            elements.PropValueTextboxArray[elements.PropValueTextboxArray.length] = inputFields[i];\r\n        }\r\n    }\r\n\r\n    for (i = 0; i < selectFields.length; i++) {\r\n        if (matchRegex(idResultTypeList, selectFields[i].id)) {\r\n            elements.ResultTypeList = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropNameSelect, selectFields[i].id)) {\r\n            elements.PropNameSelectArray[elements.PropNameSelectArray.length] = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropOperatorSelect, selectFields[i].id)) {\r\n            elements.PropOperatorSelectArray[elements.PropOperatorSelectArray.length] = selectFields[i];\r\n        }\r\n        else if (matchRegex(idPrefixPropAndOrSelect, selectFields[i].id)) {\r\n            elements.PropAndOrSelectArray[elements.PropAndOrSelectArray.length] = selectFields[i];\r\n        }\r\n    }\r\n    return elements;\r\n}\r\n\r\nfunction matchStartRegex(pattern, text) {\r\n    return RegExp('^' + pattern + '.*$').test(text);\r\n}\r\n\r\nfunction matchEndRegex(pattern, text) {\r\n    return RegExp('^.*' + pattern + '$').test(text);\r\n}\r\n\r\nfunction matchRegex(pattern, text) {\r\n    return RegExp('^.*' + pattern + '.*$').test(text);\r\n}\r\n\r\nfunction copyArray(arr1, arr2) {\r\n    for (var i = 0; i < arr2.length; i++) {\r\n        arr1[i] = arr2[i];\r\n    }\r\n}\r\n//concatenate the query parts together, taking care to only add spaces\r\n//between them if they are non empty\r\nfunction ConcatenateQueryParts(argQueryParts) {\r\n    var queryParts;\r\n    //queryParts is a an array that might pe passes as the only argument to this function\r\n    //or is composed of all the argumets passed to it (So it is either argQueryParts or \r\n    // arguments\r\n    if (!isArray(argQueryParts)) {\r\n        queryParts = [];\r\n        copyArray(queryParts, arguments);\r\n    }\r\n    else {\r\n        queryParts = argQueryParts;\r\n    }\r\n    if (queryParts.length == 0)\r\n        return '';\r\n    \r\n    return ConcatenateQueryPartsWithSeparator(' ', queryParts);\r\n}\r\n\r\n//separatorArg might be a single value, that is used to concatenate all query parts\r\n//or an array of separators. In that case, each separator is used in succession.\r\n//argQueryParts micht be an array with the query parts, if not thetthen the parts \r\n//were passed as a series of arguments starting with argQueryParts\r\nfunction ConcatenateQueryPartsWithSeparator(separatorArg, argQueryParts) {\r\n    //function might be called with an array in queryParts or with the parameters expanded.\r\n    // e.g. ConcatenateQueryPartsWithSeparator(' ', 'query1', 'query2')\r\n    //In the second case we build the array by slicing arguments\r\n    var queryParts;\r\n    if (!isArray(argQueryParts)) {\r\n        queryParts = [];\r\n        copyArray(queryParts, sliceArray(arguments,1));\r\n    }\r\n    else {\r\n        queryParts = argQueryParts;\r\n    }\r\n\r\n    if (queryParts.length == 0)\r\n        return '';\r\n\r\n    var query = queryParts[0];\r\n\r\n    for (var i = 1; i < queryParts.length; i++) {\r\n        //we might have an array of separators or only a single one\r\n        if (isArray(separatorArg)) {\r\n            separator = separatorArg[i - 1];\r\n        }\r\n        else {\r\n            separator = separatorArg;\r\n        }\r\n\r\n        query += (query != '' && queryParts[i] != '') ? separator : '';\r\n        query += queryParts[i];\r\n    }\r\n\r\n    return query;\r\n}\r\n\r\nfunction enquote(str) {\r\n    return String.fromCharCode(34) + str + String.fromCharCode(34);\r\n}\r\n\r\nfunction isArray(obj) {\r\n    return obj instanceof Array;\r\n}\r\n\r\nfunction splitAndPrepend(str, prefix) {\r\n    var tokens = str.split(' ');\r\n    var result = '';\r\n    for (var i = 0; i < tokens.length; i++) {\r\n        if (tokens[i]) {\r\n            result += prefix + tokens[i];\r\n        }\r\n    }\r\n    return result;\r\n}\r\n\r\nfunction splitAndConcatenate(str, prefix) {\r\n    var tokens = str.split(' ');\r\n    return ConcatenateQueryPartsWithSeparator(prefix, tokens);\r\n}\r\n\r\nfunction findInArray(arr, obj) \r\n{\r\n    for (var i = 0; i < arr.length; i++)\r\n    {\r\n        if (arr[i] == obj) \r\n        {\r\n            return i;\r\n        }\r\n    }\r\n    return -1;\r\n}\r\n\r\nfunction sliceArray(arr, firstIndex) \r\n{\r\n    var result = [];\r\n\r\n    for (var i = firstIndex; i < arr.length; i++) \r\n    {\r\n        result.push(arr[i]);\r\n    }\r\n    return result;\r\n}\r\n", "[/]{2}.*[\\n]", "\n");
			}
			return mProcessedDoAdvanceSearchScript;
		}
	}

	[DefaultValue("SEARCH_HOME")]
	[Resources("AdvancedSearchBox_TargetSearchURL", "", "AdvancedSearchBox_TargetSearchURL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchResultPageURL
	{
		get
		{
			return mSearchResultPageURL;
		}
		set
		{
			if ("SEARCH_HOME" == value)
			{
				mSearchResultPageURL = string.Empty;
				return;
			}
			mSearchResultPageURL = value;
			string.IsNullOrEmpty(mSearchResultPageURL);
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_TextQuerySectionLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_SectionLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string TextQuerySectionLabelText
	{
		get
		{
			return mTextQuerySectionLabelText;
		}
		set
		{
			mTextQuerySectionLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowAndQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_ShowAndQueryLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowAndQueryTextBox
	{
		get
		{
			return mShowAndQueryTextBox;
		}
		set
		{
			mShowAndQueryTextBox = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_AndQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_AndQueryLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string AndQueryTextBoxLabelText
	{
		get
		{
			return mAndQueryTextBoxLabelText;
		}
		set
		{
			mAndQueryTextBoxLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowPhraseQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_ShowPhraseQueryLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowPhraseQueryTextBox
	{
		get
		{
			return mShowPhraseQueryTextBox;
		}
		set
		{
			mShowPhraseQueryTextBox = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_PhraseQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_PhraseQueryLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PhraseQueryTextBoxLabelText
	{
		get
		{
			return mPhraseQueryTextBoxLabelText;
		}
		set
		{
			mPhraseQueryTextBoxLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowOrQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_ShowOrQueryLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowOrQueryTextBox
	{
		get
		{
			return mShowOrQueryTextBox;
		}
		set
		{
			mShowOrQueryTextBox = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_OrQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_OrQueryLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string OrQueryTextBoxLabelText
	{
		get
		{
			return mOrQueryTextBoxLabelText;
		}
		set
		{
			mOrQueryTextBoxLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowNotQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_ShowNotQueryLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowNotQueryTextBox
	{
		get
		{
			return mShowNotQueryTextBox;
		}
		set
		{
			mShowNotQueryTextBox = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_NotQueryLabel_Text", "AdvancedSearchBox_ToolPart_TextQuerySection", "AdvancedSearchBox_ToolPart_NotQueryLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string NotQueryTextBoxLabelText
	{
		get
		{
			return mNotQueryTextBoxLabelText;
		}
		set
		{
			mNotQueryTextBoxLabelText = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ScopeSectionLabelText
	{
		get
		{
			return mScopeSectionLabelText;
		}
		set
		{
			mScopeSectionLabelText = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowScopes
	{
		get
		{
			return mShowScopes;
		}
		set
		{
			mShowScopes = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ScopeLabelText
	{
		get
		{
			return mScopeLabelText;
		}
		set
		{
			mScopeLabelText = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DisplayGroup
	{
		get
		{
			return mDisplayGroup;
		}
		set
		{
			mDisplayGroup = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowLanguagesLabel_Text", "AdvancedSearchBox_ToolPart_ScopeSection", "AdvancedSearchBox_ToolPart_ShowLanguagesLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowLanguageOptions
	{
		get
		{
			return mShowLanguageOptions;
		}
		set
		{
			mShowLanguageOptions = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_LanguagesLabel_Text", "AdvancedSearchBox_ToolPart_ScopeSection", "AdvancedSearchBox_ToolPart_LanguagesLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string LanguagesLabelText
	{
		get
		{
			return mLanguagesLabelText;
		}
		set
		{
			mLanguagesLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowResultTypeLabel_Text", "AdvancedSearchBox_ToolPart_ScopeSection", "AdvancedSearchBox_ToolPart_ShowResultTypeLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowResultTypePicker
	{
		get
		{
			return mShowResultTypePicker;
		}
		set
		{
			mShowResultTypePicker = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ResultTypeLabel_Text", "AdvancedSearchBox_ToolPart_ScopeSection", "AdvancedSearchBox_ToolPart_ResultTypeLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ResultTypeLabelText
	{
		get
		{
			return mResultTypeLabelText;
		}
		set
		{
			mResultTypeLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_ShowPropertiesLabel_Text", "AdvancedSearchBox_ToolPart_PropertiesSection", "AdvancedSearchBox_ToolPart_ShowPropertiesLabel_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowPropertiesSection
	{
		get
		{
			return mShowPropertiesSection;
		}
		set
		{
			mShowPropertiesSection = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_PropertiesSectionLabel_Text", "AdvancedSearchBox_ToolPart_PropertiesSection", "AdvancedSearchBox_ToolPart_SectionLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PropertiesSectionLabelText
	{
		get
		{
			return mPropertiesSectionLabelText;
		}
		set
		{
			mPropertiesSectionLabelText = value;
		}
	}

	[Browsable(true)]
	[Resources("AdvancedSearchBox_ToolPart_Propeties_Text", "AdvancedSearchBox_ToolPart_PropertiesSection", "AdvancedSearchBox_ToolPart_Properties_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string Properties
	{
		get
		{
			return mPropertiesXml;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				ValidatePropertiesXml(value);
				mPropertiesXml = value;
			}
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		if (string.IsNullOrEmpty(errorMessage))
		{
			((WebPart)this).RenderWebPart(output);
		}
		else
		{
			SPHttpUtility.HtmlEncode(errorMessage, (TextWriter)output);
		}
	}

	protected override void CreateChildControls()
	{
		SPContext current = SPContext.Current;
		if (current != null)
		{
			uiVersion = current.Web.UIVersion;
		}
		try
		{
			if (string.IsNullOrEmpty(mSearchResultPageURL))
			{
				SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
				SPWeb rootWeb = contextSite.RootWeb;
				if (rootWeb.AllProperties["SRCH_ENH_FTR_URL"] is string text)
				{
					mSearchResultPageURL = text + "/results.aspx";
				}
				else
				{
					mSearchResultPageURL = contextSite.ServerRelativeUrl + "/results.aspx";
				}
			}
			((Control)this).CreateChildControls();
			Table table = new Table();
			table.ID = "ASB_OT";
			table.Attributes.Add("class", "srch-advancedtable");
			((Control)(object)this).Controls.Add(table);
			GetLocalizedText();
			CreateTextQuerySectionChildControls(table);
			CreateScopingSectionChildControls(table);
			CreatePropertiesSectionChildControls(table);
			CreateButtonSectionChildControls(table);
			CreateSearchTipsSectionChildControls(table);
			OuterTable = table;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684896310u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "AdvancedSearchBox class encountered unexpected error: {0}.", ex.GetType());
			errorMessage = ex.Message;
		}
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return ((WebPart)this).LoadResource(strId);
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		return stringWriter.ToString();
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(Properties))
			{
				string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OrderedDispalyLanguageIDs);
				string[] array = locResourceString.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null && array.Length > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					string format = "\r\n        <Language LangRef=\"{0}\"/>";
					string[] array2 = array;
					foreach (string text in array2)
					{
						if (!string.IsNullOrEmpty(text))
						{
							stringBuilder.Append(string.Format(format, text));
						}
					}
					Properties = string.Format(AdvancedSearchCommon.AdvancedSearchPropertiesXml, stringBuilder.ToString());
				}
				else
				{
					Properties = string.Format(AdvancedSearchCommon.AdvancedSearchPropertiesXml, string.Empty);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684896311u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "AdvancedSearchBox class encountered unexpected error: {0}.", ex.GetType());
			errorMessage = ex.Message;
		}
		((WebPart)this).OnInit(e);
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			if (string.IsNullOrEmpty(errorMessage))
			{
				string scripts = GetScripts();
				SPPageContentManager.RegisterClientScriptBlock((Control)(object)this, ((object)this).GetType(), "__ASB_SCRIPTS__", scripts);
				SPPageContentManager.RegisterHiddenField((Control)(object)this, "ASB_TextDT_Props", TextDataTypePropertyList);
				SPPageContentManager.RegisterHiddenField((Control)(object)this, "ASB_DateTimeDT_Props", DateTimeDataTypePropertyList);
				SPPageContentManager.RegisterHiddenField((Control)(object)this, "ASB_ResType_Query", "");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684896312u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "AdvancedSearchBox class encountered unexpected error: {0}.", ex.GetType());
			errorMessage = ex.Message;
		}
		CssRegistration.Register("Themable/search.css");
	}

	private string GetOOBValueIfEmpty(string labelText, LocStringId resourceId)
	{
		if (!string.IsNullOrEmpty(labelText))
		{
			return labelText;
		}
		return WebPartPlatform.Current.GetLocResourceString(resourceId);
	}

	private void CreateTextQuerySectionChildControls(Table parentTable)
	{
		CreateTextQuerySectionValidators();
		bool flag = true;
		string oOBValueIfEmpty = GetOOBValueIfEmpty(TextQuerySectionLabelText, LocStringId.AdvancedSearch_FindDocsWith_Title);
		bool isVisible = !string.IsNullOrEmpty(oOBValueIfEmpty) && (ShowAndQueryTextBox || ShowNotQueryTextBox || ShowOrQueryTextBox || ShowPhraseQueryTextBox);
		CreateSectionLabelRow(oOBValueIfEmpty, "ASB_TQS_", parentTable, isVisible);
		string empty = string.Empty;
		empty = ((!string.IsNullOrEmpty(AndQueryTextBoxLabelText)) ? SPHttpUtility.HtmlEncode(AndQueryTextBoxLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(AllOfTheseWordsLocalizedString));
		AndQueryTextBox = CreateRowWithLabelAndTextBox(empty, AllOfTheseWordsAccessKey, "ASB_TQS_AndQ_", parentTable, ShowAndQueryTextBox, new BaseValidator[2] { ValidatorAndQueryChars, ValidatorAndQuerySyntax });
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && !string.IsNullOrEmpty(((Control)(object)this).Page.Request.QueryString["k"]))
		{
			string text = ((Control)(object)this).Page.Request.QueryString["k"];
			if (!text.Contains("("))
			{
				AndQueryTextBox.Text = text;
			}
		}
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && flag)
		{
			AndQueryTextBox.Focus();
			flag = false;
		}
		string empty2 = string.Empty;
		empty2 = ((!string.IsNullOrEmpty(PhraseQueryTextBoxLabelText)) ? SPHttpUtility.HtmlEncode(PhraseQueryTextBoxLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(TheExactPhraseLocalizedString));
		PhraseQueryTextBox = CreateRowWithLabelAndTextBox(empty2, "ASB_TQS_PhraseQ_", parentTable, ShowPhraseQueryTextBox, new BaseValidator[1] { ValidatorPhraseQuery });
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && flag)
		{
			PhraseQueryTextBox.Focus();
			flag = false;
		}
		string empty3 = string.Empty;
		empty3 = ((!string.IsNullOrEmpty(OrQueryTextBoxLabelText)) ? SPHttpUtility.HtmlEncode(OrQueryTextBoxLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(AnyOfTheseWordsLocalizedString));
		OrQueryTextBox = CreateRowWithLabelAndTextBox(empty3, "ASB_TQS_OrQ_", parentTable, ShowOrQueryTextBox, new BaseValidator[2] { ValidatorOrQueryChars, ValidatorOrQuerySyntax });
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && flag)
		{
			OrQueryTextBox.Focus();
			flag = false;
		}
		string empty4 = string.Empty;
		empty4 = ((!string.IsNullOrEmpty(NotQueryTextBoxLabelText)) ? SPHttpUtility.HtmlEncode(NotQueryTextBoxLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(NoneOfTheseWordsLocalizedString));
		NotQueryTextBox = CreateRowWithLabelAndTextBox(empty4, "ASB_TQS_NotQ_", parentTable, ShowNotQueryTextBox, new BaseValidator[2] { ValidatorNotQueryChars, ValidatorNotQuerySyntax });
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && flag)
		{
			NotQueryTextBox.Focus();
			flag = false;
		}
	}

	private void CreateTextQuerySectionValidators()
	{
		string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_AnyAllNoneTextBox_ErrorMessage_InvalidChars);
		string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_ErrorMessage_UnmatchedQuotes);
		string locResourceString3 = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_PhraseQueryTextBox_ErrorMessage_InvalidChars);
		ValidatorAndQueryChars = CreateRegularExpressionValidator("^[^()]*$", locResourceString, "");
		ValidatorAndQuerySyntax = CreateRegularExpressionValidator(regexUnmatchedQuotes, locResourceString2, "");
		ValidatorOrQueryChars = CreateRegularExpressionValidator("^[^()]*$", locResourceString, "");
		ValidatorOrQuerySyntax = CreateRegularExpressionValidator(regexUnmatchedQuotes, locResourceString2, "");
		ValidatorNotQueryChars = CreateRegularExpressionValidator("^[^()]*$", locResourceString, "");
		ValidatorNotQuerySyntax = CreateRegularExpressionValidator(regexUnmatchedQuotes, locResourceString2, "");
		ValidatorPhraseQuery = CreateRegularExpressionValidator(regexInvalidQuotes, locResourceString3, "");
	}

	private void CreateScopingSectionChildControls(Table parentTable)
	{
		string oOBValueIfEmpty = GetOOBValueIfEmpty(ScopeSectionLabelText, LocStringId.AdvancedSearch_NarrowSearch_Title);
		if (!string.IsNullOrEmpty(oOBValueIfEmpty))
		{
			CreateSectionLabelRow(oOBValueIfEmpty, "ASB_SS_", parentTable, ShowScopes);
		}
		CreateScopeRows(parentTable);
		parentTable.Controls.Add(new TableRow());
		CreateLanguageRows(parentTable);
		parentTable.Controls.Add(new TableRow());
		CreateResultTypeRow(parentTable);
	}

	private void CreatePropertiesSectionChildControls(Table parentTable)
	{
		bool isVisible = ShowPropertiesSection && ShowResultTypePicker;
		string oOBValueIfEmpty = GetOOBValueIfEmpty(PropertiesSectionLabelText, LocStringId.AdvancedSearch_AddPropRestrictions_Title);
		if (!string.IsNullOrEmpty(oOBValueIfEmpty))
		{
			CreateSectionLabelRow(oOBValueIfEmpty, "ASB_PS_", parentTable, isVisible);
		}
		ValidatorPropValue = new RegularExpressionValidator[5];
		CreatePropertyRows(parentTable, isVisible);
	}

	private RegularExpressionValidator CreateRegularExpressionValidator(string regex, string errorMessage, string controlToValidate)
	{
		RegularExpressionValidator regularExpressionValidator = new RegularExpressionValidator();
		regularExpressionValidator.Display = ValidatorDisplay.Dynamic;
		regularExpressionValidator.ValidationExpression = regex;
		regularExpressionValidator.ErrorMessage = errorMessage;
		regularExpressionValidator.ControlToValidate = controlToValidate;
		return regularExpressionValidator;
	}

	private void CreateButtonSectionChildControls(Table parentTable)
	{
		TableRow tableRow = new TableRow();
		parentTable.Rows.Add(tableRow);
		TableCell cell = new TableCell();
		tableRow.Cells.Add(cell);
		TableCell tableCell = new TableCell();
		tableCell.CssClass = "ms-advsrchbutton";
		tableRow.Cells.Add(tableCell);
		string searchLocalizedString = SearchLocalizedString;
		SearchButton = new Button();
		SearchButton.Text = searchLocalizedString;
		SearchButton.ID = "ASB_BS_SRCH_1";
		SearchButton.ToolTip = searchLocalizedString;
		SearchButton.OnClientClick = "SearchButtonOnClick(); return false;";
		tableCell.Controls.Add(SearchButton);
	}

	private void CreateSearchTipsSectionChildControls(Table parentTable)
	{
		TableRow tableRow = new TableRow();
		parentTable.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableRow.Cells.Add(tableCell);
		tableCell.CssClass = "ms-advsrchtips";
		tableCell.ColumnSpan = 2;
		SearchTips = new Label();
		string text = SPHttpUtility.HtmlEncode(SearchTipsString1);
		string text2 = SPHttpUtility.HtmlEncode(SearchTipsString2);
		string empty = string.Empty;
		empty = ((!SearchHelper.IsSearchSKU) ? string.Format(CultureInfo.InvariantCulture, "{0} <a href='javascript:HelpWindowKey(\"WSSEndUser_SearchTips\")'> {1} </a>", new object[2] { text, text2 }) : string.Format(CultureInfo.InvariantCulture, "{0} <a href='javascript:HelpWindowKey(\"MSSEndUser_SearchTips\")'> {1} </a>", new object[2] { text, text2 }));
		SearchTips.Text = SPHttpUtility.NoEncode(empty);
		SearchTips.ID = "ASB_TS_SRCH_1";
		tableCell.Controls.Add(SearchTips);
	}

	private void GetLocalizedText()
	{
		AllOfTheseWordsLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_AllOfTheseWords_Text);
		AllOfTheseWordsAccessKey = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_AllOfTheseWords_AcessKey);
		AnyOfTheseWordsLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_AnyOfTheseWords_Text);
		NoneOfTheseWordsLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_NoneOfTheseWords_Text);
		TheExactPhraseLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_TheExactPhrase_Text);
		SearchLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_Search_Text);
		SearchTipsString1 = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_SearchTips_Text_Part1);
		SearchTipsString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_SearchTips_Text_Part2);
		PropLabelLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_PropLabel_Text);
		PickPropLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_PickProp_Text);
		AddLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_Add_Text);
		RemoveLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_Remove_Text);
		OnlyTheScopesLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_OnlyTheScopes_Text);
		OnlyTheLangsLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_OnlyTheLanguages_Text);
		ResultTypeLocalizedString = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_ResultType_Text);
		SearchServiceNotAvailableString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchServiceNotAvailable);
	}

	private TextBox CreateRowWithLabelAndTextBox(string encodedLabelText, string idPrefix, Table parentTable, bool isVisible, BaseValidator[] validators)
	{
		return CreateRowWithLabelAndTextBox(encodedLabelText, string.Empty, idPrefix, parentTable, isVisible, validators);
	}

	private TextBox CreateRowWithLabelAndTextBox(string encodedLabelText, string accessKey, string idPrefix, Table parentTable, bool isVisible, BaseValidator[] validators)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-advsrchText-v1");
		tableRow.Cells.Add(tableCell);
		Label label = new Label();
		label.Text = encodedLabelText;
		label.ID = idPrefix + "lb";
		tableCell.Controls.Add(label);
		TableCell tableCell2 = new TableCell();
		tableCell2.Attributes.Add("class", "ms-advsrchText-v2");
		tableRow.Cells.Add(tableCell2);
		TextBox textBox = new TextBox();
		textBox.ID = idPrefix + "tb";
		textBox.Attributes.Add("class", "ms-advsrchText-v2box");
		textBox.MaxLength = 200;
		if (!string.IsNullOrEmpty(accessKey) && accessKey.Length == 1)
		{
			textBox.AccessKey = accessKey;
		}
		tableCell2.Controls.Add(textBox);
		if (!((Control)this).DesignMode)
		{
			foreach (BaseValidator baseValidator in validators)
			{
				baseValidator.ControlToValidate = textBox.ID;
				tableCell2.Controls.Add(baseValidator);
			}
		}
		tableRow.Visible = isVisible;
		parentTable.Rows.Add(tableRow);
		label.AssociatedControlID = textBox.ID;
		return textBox;
	}

	private void CreateSectionLabelRow(string labelText, string idPrefix, Table parentTable, bool isVisible)
	{
		int columnSpan = 2;
		if (ShowPropertiesSection && ShowResultTypePicker)
		{
			columnSpan = 3;
		}
		TableRow tableRow = new TableRow();
		tableRow.Visible = isVisible;
		tableRow.ID = idPrefix + "SLR";
		parentTable.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = columnSpan;
		tableRow.Cells.Add(tableCell);
		tableCell.Attributes.Add("class", "ms-advsrchHeadingText");
		LiteralControl literalControl = new LiteralControl();
		literalControl.Text = "<h3 class=\"ms-advsearch-header\">";
		literalControl.Text += "<div class=\"ms-advsearch-header\">";
		literalControl.Text += SPHttpUtility.HtmlEncode(labelText);
		literalControl.Text += "</div>";
		literalControl.Text += "</h3></td>";
		tableRow.ID = idPrefix + "SL";
		tableCell.Controls.Add(literalControl);
	}

	private static void AddEmptyOptions(AdSearchDropDownList DDList, int ExpectedOptionCount)
	{
		if (DDList == null)
		{
			throw new ArgumentNullException("DDList");
		}
		int count = DDList.Items.Count;
		if (count < ExpectedOptionCount)
		{
			for (int i = 0; i < ExpectedOptionCount - count; i++)
			{
				DDList.Items.Add(new ListItem(string.Empty, string.Empty));
			}
		}
	}

	private int GetMaxPropertyCountForAnyResultType()
	{
		if (_MaxPropertiesForAnyResultType < 0)
		{
			int num = 1;
			if (ResultTypesDict == null)
			{
				return num;
			}
			foreach (string key in ResultTypesDict.Keys)
			{
				num = ((num < ResultTypesDict[key].Properties.Count) ? ResultTypesDict[key].Properties.Count : num);
			}
			_MaxPropertiesForAnyResultType = num + 1;
		}
		return _MaxPropertiesForAnyResultType;
	}

	private void CreatePropertyRows(Table parentTable, bool isVisible)
	{
		PropertyDropDownListArray = new AdSearchDropDownList[5];
		OperatorDropDownListArray = new AdSearchDropDownList[5];
		PropValueTextBoxArray = new TextBox[5];
		AndOrDropDownListArray = new AdSearchDropDownList[5];
		AddLinkArray = new HtmlGenericControl[5];
		RemoveLinkArray = new HtmlGenericControl[5];
		HtmlGenericControl htmlGenericControl = null;
		HtmlGenericControl htmlGenericControl2 = null;
		NameValueCollection nameValueCollection = null;
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime)
		{
			nameValueCollection = ((Control)(object)this).Page.Request.Form;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < 5; i++)
		{
			flag2 = false;
			TableRow tableRow = new TableRow();
			tableRow.Visible = isVisible;
			parentTable.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Cells.Add(tableCell);
			tableCell.Attributes.Add("class", "ms-advsrchText-v1");
			if (i == 0)
			{
				Label label = new Label();
				label.Text = SPHttpUtility.HtmlEncode(PropLabelLocalizedString);
				tableCell.Controls.Add(label);
			}
			TableCell tableCell2 = new TableCell();
			tableCell2.Attributes.Add("class", "ms-advsrchText-v2");
			tableRow.Cells.Add(tableCell2);
			AdSearchDropDownList adSearchDropDownList = CreatePropertyDropdown(i);
			tableCell2.Controls.Add(adSearchDropDownList);
			if (nameValueCollection != null && !string.IsNullOrEmpty(nameValueCollection[adSearchDropDownList.UniqueID]))
			{
				adSearchDropDownList.SelectedValue = nameValueCollection[adSearchDropDownList.UniqueID];
			}
			if (flag || (i > 0 && adSearchDropDownList.SelectedIndex <= 0))
			{
				adSearchDropDownList.Attributes.Add("style", "display: none");
				flag2 = true;
			}
			PropertyDropDownListArray[i] = adSearchDropDownList;
			AdSearchDropDownList adSearchDropDownList2 = CreateOperatorDropdown(i, adSearchDropDownList, flag2, nameValueCollection);
			tableCell2.Controls.Add(adSearchDropDownList2);
			if (nameValueCollection != null && !string.IsNullOrEmpty(nameValueCollection[adSearchDropDownList2.UniqueID]))
			{
				adSearchDropDownList2.SelectedValue = nameValueCollection[adSearchDropDownList2.UniqueID];
			}
			OperatorDropDownListArray[i] = adSearchDropDownList2;
			TextBox textBox = CreatePropertyValueTextbox(flag2, i);
			tableCell2.Controls.Add(textBox);
			PropValueTextBoxArray[i] = textBox;
			AdSearchDropDownList adSearchDropDownList3 = CreateAndOrDropdown(flag2, i);
			tableCell2.Controls.Add(adSearchDropDownList3);
			AndOrDropDownListArray[i] = adSearchDropDownList3;
			ValidatorPropValue[i] = CreateRegularExpressionValidator(regexInvalidQuotes, WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_PhraseQueryTextBox_ErrorMessage_InvalidChars), textBox.ID);
			string text = string.Empty;
			HtmlGenericControl htmlGenericControl3 = null;
			if (i < 4)
			{
				htmlGenericControl3 = new HtmlGenericControl("a");
				htmlGenericControl3.ID = "ASB_PS_lnk_" + i.ToString(CultureInfo.InvariantCulture.NumberFormat);
				htmlGenericControl3.InnerHtml = "<img src=\"_layouts/images/advadd.png\" class=\"ms-advsrch-img\" />";
				htmlGenericControl3.Attributes.Add("title", AddLocalizedString);
				if (flag2)
				{
					htmlGenericControl3.Attributes.Add("style", "display: none");
				}
				tableCell2.Controls.Add(htmlGenericControl3);
				text = htmlGenericControl3.ClientID;
			}
			AddLinkArray[i] = htmlGenericControl3;
			string text2 = string.Empty;
			HtmlGenericControl htmlGenericControl4 = null;
			if (i > 0)
			{
				htmlGenericControl4 = new HtmlGenericControl("a");
				htmlGenericControl4.ID = "ASB_PS_lnk_remove" + i.ToString(CultureInfo.InvariantCulture.NumberFormat);
				htmlGenericControl4.InnerHtml = "<img src=\"_layouts/images/advminus.png\" class=\"ms-advsrch-img\" />";
				htmlGenericControl4.Attributes.Add("title", RemoveLocalizedString);
				if (flag2)
				{
					htmlGenericControl4.Attributes.Add("style", "display: none");
				}
				tableCell2.Controls.Add(htmlGenericControl4);
				text2 = htmlGenericControl4.ClientID;
				htmlGenericControl4.Attributes.Add("href", "javascript:RemoveLastProp('" + htmlGenericControl.ClientID + "','" + ((htmlGenericControl2 != null) ? htmlGenericControl2.ClientID : "") + "','" + adSearchDropDownList.ClientID + "','" + adSearchDropDownList2.ClientID + "','" + textBox.ClientID + "','" + adSearchDropDownList3.ClientID + "','" + text + "','" + text2 + "');");
			}
			RemoveLinkArray[i] = htmlGenericControl4;
			if (i > 0)
			{
				htmlGenericControl.Attributes.Add("href", "javascript:DisplayNextProp('" + htmlGenericControl.ClientID + "','" + ((htmlGenericControl2 != null) ? htmlGenericControl2.ClientID : " ") + "','" + adSearchDropDownList.ClientID + "','" + adSearchDropDownList2.ClientID + "','" + textBox.ClientID + "','" + adSearchDropDownList3.ClientID + "','" + text + "','" + text2 + "');");
			}
			htmlGenericControl = htmlGenericControl3;
			htmlGenericControl2 = htmlGenericControl4;
			adSearchDropDownList.Attributes.Add("onchange", "javascript:ChangeOperatorDDL(this,'" + adSearchDropDownList2.ClientID + "','" + ResultTypeList.ClientID + "');");
			flag = flag2;
			if (!((Control)this).DesignMode)
			{
				tableCell2.Controls.Add(ValidatorPropValue[i]);
			}
		}
	}

	private AdSearchDropDownList CreatePropertyDropdown(int index)
	{
		AdSearchDropDownList adSearchDropDownList = new AdSearchDropDownList();
		adSearchDropDownList.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_ResultType_Title);
		adSearchDropDownList.Attributes.Add("class", "ms-advsrchPropertyDDL");
		adSearchDropDownList.ID = "ASB_PS_plb_" + index.ToString(CultureInfo.InvariantCulture.NumberFormat);
		ListItem item = new ListItem(PickPropLocalizedString, WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyPicker));
		adSearchDropDownList.Items.Add(item);
		string selectedValue = ResultTypeList.SelectedValue;
		StringEnumerator enumerator = ResultTypesDict[selectedValue].Properties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				PropertyDetail propertyDetail = PropertiesDict[current];
				ListItem item2 = new ListItem(propertyDetail.DisplayName, propertyDetail.Name);
				adSearchDropDownList.Items.Add(item2);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		AddEmptyOptions(adSearchDropDownList, GetMaxPropertyCountForAnyResultType());
		return adSearchDropDownList;
	}

	private AdSearchDropDownList CreateOperatorDropdown(int index, AdSearchDropDownList propertyList, bool isCurrentRowHidden, NameValueCollection form)
	{
		AdSearchDropDownList adSearchDropDownList = new AdSearchDropDownList();
		adSearchDropDownList.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_Operator_Title);
		adSearchDropDownList.Attributes.Add("class", "ms-advsrchOperatorDDL");
		adSearchDropDownList.ID = "ASB_PS_olb_" + index.ToString(CultureInfo.InvariantCulture.NumberFormat);
		if (form != null && !string.IsNullOrEmpty(form[propertyList.UniqueID]) && PropertiesDict.ContainsKey(form[propertyList.UniqueID]))
		{
			PropertyDetail propertyDetail = PropertiesDict[form[propertyList.UniqueID]];
			adSearchDropDownList.DataSource = AdvancedSearchCommon.GetOperators(propertyDetail.DataType);
		}
		else
		{
			adSearchDropDownList.DataSource = AdvancedSearchCommon.GetOperators("text");
		}
		adSearchDropDownList.DataBind();
		if (isCurrentRowHidden)
		{
			adSearchDropDownList.Attributes.Add("style", "display: none");
		}
		adSearchDropDownList.EnableViewState = true;
		return adSearchDropDownList;
	}

	private static TextBox CreatePropertyValueTextbox(bool isHidden, int i)
	{
		TextBox textBox = new TextBox();
		textBox.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_SearchPhrase_Title);
		textBox.Attributes.Add("class", "ms-advsrchPropValue");
		textBox.ID = "ASB_PS_pvtb_" + i.ToString(CultureInfo.InvariantCulture.NumberFormat);
		textBox.MaxLength = 200;
		if (isHidden)
		{
			textBox.Attributes.Add("style", "display: none");
		}
		return textBox;
	}

	private static AdSearchDropDownList CreateAndOrDropdown(bool isCurrentRowHidden, int i)
	{
		StringCollection logicalOperators = AdvancedSearchCommon.GetLogicalOperators();
		AdSearchDropDownList adSearchDropDownList = new AdSearchDropDownList();
		adSearchDropDownList.ID = "ASB_PS_lolb_" + i.ToString(CultureInfo.InvariantCulture.NumberFormat);
		adSearchDropDownList.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_AndOr_Title);
		adSearchDropDownList.Attributes.Add("class", "ms-advsrchAndOrDDL");
		adSearchDropDownList.DataSource = logicalOperators;
		adSearchDropDownList.DataBind();
		if (isCurrentRowHidden)
		{
			adSearchDropDownList.Attributes.Add("style", "display: none");
		}
		return adSearchDropDownList;
	}

	private void CreateScopeRows(Table parentTable)
	{
		ScopeNameArrayScript = new StringBuilder("var arrScopeNames = [];\n");
		ScopeInformation defaultScope;
		IEnumerator scopeEnumerator = GetScopeEnumerator(out defaultScope);
		if (scopeEnumerator == null)
		{
			return;
		}
		int num = 0;
		ScopeCheckBoxAL = new ArrayList();
		while (scopeEnumerator.MoveNext())
		{
			ScopeInformation scopeInformation = (ScopeInformation)scopeEnumerator.Current;
			if (scopeInformation.IsReady)
			{
				TableRow tableRow = new TableRow();
				tableRow.Visible = ShowScopes;
				parentTable.Rows.Add(tableRow);
				TableCell tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-advsrchText-v1");
				tableRow.Cells.Add(tableCell);
				if (num == 0)
				{
					string empty = string.Empty;
					empty = ((!string.IsNullOrEmpty(ScopeLabelText)) ? SPHttpUtility.HtmlEncode(ScopeLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(OnlyTheScopesLocalizedString));
					Label label = new Label();
					label.Text = empty;
					tableCell.Controls.Add(label);
				}
				TableCell tableCell2 = new TableCell();
				tableCell2.Attributes.Add("class", "ms-advsrchText-v2");
				tableRow.Cells.Add(tableCell2);
				CheckBox checkBox = new CheckBox();
				checkBox.Text = SPHttpUtility.HtmlEncode(scopeInformation.Name);
				checkBox.ID = "ASB_SS_scb_" + num.ToString(CultureInfo.InvariantCulture.NumberFormat) + "_" + scopeInformation.ID.ToString(CultureInfo.InvariantCulture.NumberFormat);
				checkBox.Checked = scopeInformation == defaultScope;
				tableCell2.Controls.Add(checkBox);
				ScopeCheckBoxAL.Add(checkBox);
				AdvancedSearchCommon.AssignToArrayMemberInScript(ScopeNameArrayScript, "arrScopeNames", num, scopeInformation.Name);
				num++;
			}
		}
		if (defaultScope != null && defaultScope.IsReady)
		{
			SPPageContentManager.RegisterHiddenField((Control)(object)this, "ASB_SS_shf_" + defaultScope.ID.ToString(CultureInfo.InvariantCulture.NumberFormat), "");
		}
	}

	private void CreateLanguageRows(Table parentTable)
	{
		int num = 0;
		LangsCheckBoxAL = new ArrayList();
		foreach (string displayedLanguages in DisplayedLanguagesList)
		{
			string text2 = AvailableLanguages[displayedLanguages];
			TableRow tableRow = new TableRow();
			tableRow.Visible = ShowLanguageOptions;
			parentTable.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-advsrchText-v1");
			tableRow.Cells.Add(tableCell);
			if (num == 0)
			{
				string empty = string.Empty;
				empty = ((!string.IsNullOrEmpty(LanguagesLabelText)) ? SPHttpUtility.HtmlEncode(LanguagesLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(OnlyTheLangsLocalizedString));
				Label label = new Label();
				label.Text = empty;
				tableCell.Controls.Add(label);
			}
			TableCell tableCell2 = new TableCell();
			tableCell2.Attributes.Add("class", "ms-advsrchText-v2");
			tableRow.Cells.Add(tableCell2);
			CheckBox checkBox = new CheckBox();
			checkBox.Text = SPHttpUtility.HtmlEncode(text2);
			checkBox.ID = "ASB_SS_lcb_" + num.ToString(CultureInfo.InvariantCulture.NumberFormat) + "_" + displayedLanguages;
			tableCell2.Controls.Add(checkBox);
			LangsCheckBoxAL.Add(checkBox);
			num++;
		}
	}

	private void CreateResultTypeRow(Table parentTable)
	{
		TableRow tableRow = new TableRow();
		tableRow.Visible = ShowResultTypePicker;
		parentTable.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-advsrchText-v1");
		tableRow.Cells.Add(tableCell);
		string empty = string.Empty;
		empty = ((!string.IsNullOrEmpty(ResultTypeLabelText)) ? SPHttpUtility.HtmlEncode(ResultTypeLabelText) : SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(ResultTypeLocalizedString));
		Label label = new Label();
		label.Text = empty;
		tableCell.Controls.Add(label);
		TableCell tableCell2 = new TableCell();
		tableCell2.Attributes.Add("class", "ms-advsrchText-v2");
		tableCell2.ColumnSpan = 2;
		tableRow.Cells.Add(tableCell2);
		AdSearchDropDownList adSearchDropDownList = new AdSearchDropDownList();
		adSearchDropDownList.ID = "ASB_SS_rtlb";
		adSearchDropDownList.ToolTip = WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_DocumentType_Title);
		foreach (string key in ResultTypesDict.Keys)
		{
			string displayName = ResultTypesDict[key].DisplayName;
			ListItem item = new ListItem(displayName, key);
			adSearchDropDownList.Items.Add(item);
		}
		adSearchDropDownList.Attributes.Add("onchange", "if(typeof(ResultTypeOnChange) == 'function') ResultTypeOnChange(this);");
		tableCell2.Controls.Add(adSearchDropDownList);
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && !string.IsNullOrEmpty(((Control)(object)this).Page.Request.Form[adSearchDropDownList.UniqueID]))
		{
			adSearchDropDownList.SelectedValue = ((Control)(object)this).Page.Request.Form[adSearchDropDownList.UniqueID];
		}
		ResultTypeList = adSearchDropDownList;
		label.AssociatedControlID = adSearchDropDownList.ID;
	}

	private void HandleXmlUpgrade(XmlDocument propertiesDoc)
	{
		foreach (XmlElement item in propertiesDoc.SelectNodes("//LangDef[@LangID='4' or translate(@LangID, 'ZH','zh')='zh']"))
		{
			XmlNode xmlNode = item;
			XmlNode xmlNode2 = item.Clone();
			xmlNode.ParentNode.InsertAfter(xmlNode2, xmlNode);
			xmlNode.Attributes["LangID"].Value = "zh-cn";
			xmlNode.Attributes["DisplayName"].Value = StringResourceManager.GetString(LocStringId.DualChineseSearch_SIMPLIFIED_CHINESE);
			xmlNode2.Attributes["LangID"].Value = "zh-tw";
			xmlNode2.Attributes["DisplayName"].Value = StringResourceManager.GetString(LocStringId.DualChineseSearch_TRADITIONAL_CHINESE);
		}
		foreach (XmlElement item2 in propertiesDoc.SelectNodes("//Language[@LangRef='4' or translate(@LangRef, 'ZH','zh')='zh']"))
		{
			XmlNode xmlNode3 = item2;
			XmlNode xmlNode4 = item2.Clone();
			xmlNode3.ParentNode.InsertAfter(xmlNode4, xmlNode3);
			xmlNode3.Attributes["LangRef"].Value = "zh-cn";
			xmlNode4.Attributes["LangRef"].Value = "zh-tw";
		}
	}

	private void ParseLanguageInfo(XmlDocument propertiesDoc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ArrayList arrayList = new ArrayList();
		XmlNodeList elementsByTagName = propertiesDoc.GetElementsByTagName("LangDef");
		foreach (XmlElement item in elementsByTagName)
		{
			string attribute = item.GetAttribute("DisplayName");
			string attribute2 = item.GetAttribute("LangID");
			attribute2 = ConvertLangId(attribute2);
			if (!dictionary.ContainsKey(attribute2))
			{
				dictionary.Add(attribute2, attribute);
			}
		}
		XmlNodeList elementsByTagName2 = propertiesDoc.GetElementsByTagName("Language");
		foreach (XmlElement item2 in elementsByTagName2)
		{
			string attribute3 = item2.GetAttribute("LangRef");
			attribute3 = ConvertLangId(attribute3);
			if (dictionary.ContainsKey(attribute3))
			{
				arrayList.Add(attribute3);
			}
		}
		AvailableLanguages = dictionary;
		DisplayedLanguagesList = arrayList;
	}

	private void ParsePropertyInfo(XmlDocument propertiesDoc)
	{
		Dictionary<string, PropertyDetail> dictionary = new Dictionary<string, PropertyDetail>();
		Dictionary<string, SearchResultType> dictionary2 = new Dictionary<string, SearchResultType>();
		GetLocalizedText();
		PropNamesArrayScript = new StringBuilder("var arrPropNames = [];\n arrPropNames[0] = '(Pick Property)';\n");
		PropDispNamesArrayScript = new StringBuilder("var arrPropDispNames = [];\n arrPropDispNames[0] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(PickPropLocalizedString) + "';\n");
		PropDataTypeArrayScript = new StringBuilder("var arrPropDTs = [];\n arrPropDTs[0]=0;\n");
		XmlNodeList elementsByTagName = propertiesDoc.GetElementsByTagName("PropertyDef");
		int num = 1;
		foreach (XmlElement item in elementsByTagName)
		{
			if (item == null)
			{
				continue;
			}
			string attribute = item.GetAttribute("Name");
			string attribute2 = item.GetAttribute("DataType");
			string attribute3 = item.GetAttribute("DisplayName");
			if (dictionary.ContainsKey(attribute))
			{
				continue;
			}
			PropertyDetail value = new PropertyDetail(attribute, attribute3, attribute2, num);
			dictionary.Add(attribute, value);
			AdvancedSearchCommon.AssignToArrayMemberInScript(PropNamesArrayScript, "arrPropNames", num, attribute);
			AdvancedSearchCommon.AssignToArrayMemberInScript(PropDispNamesArrayScript, "arrPropDispNames", num, attribute3);
			AdvancedSearchCommon.AssignToArrayMemberInScript(PropDataTypeArrayScript, "arrPropDTs", num, AdvancedSearchCommon.GetIDForDataType(attribute2));
			if (AdvancedSearchCommon.IsText(attribute2))
			{
				if (string.IsNullOrEmpty(TextDataTypePropertyList))
				{
					TextDataTypePropertyList = attribute;
				}
				else
				{
					TextDataTypePropertyList = TextDataTypePropertyList + "#;#" + attribute;
				}
			}
			if (AdvancedSearchCommon.IsDateTime(attribute2))
			{
				if (string.IsNullOrEmpty(DateTimeDataTypePropertyList))
				{
					DateTimeDataTypePropertyList = attribute;
				}
				else
				{
					DateTimeDataTypePropertyList = DateTimeDataTypePropertyList + "#;#" + attribute;
				}
			}
			num++;
		}
		XmlNodeList elementsByTagName2 = propertiesDoc.GetElementsByTagName("ResultType");
		ResultTypePropMapArrayScript = new StringBuilder("var arrResTypePropMap = [];\n");
		ResultTypeQueryArrayScript = new StringBuilder("var arrResTypeQuery = [];\n");
		int num2 = 0;
		foreach (XmlElement item2 in elementsByTagName2)
		{
			string attribute4 = item2.GetAttribute("Name");
			string attribute5 = item2.GetAttribute("DisplayName");
			ResultTypePropMapArrayScript.Append("arrResTypePropMap[");
			ResultTypePropMapArrayScript.Append(num2++);
			ResultTypePropMapArrayScript.Append("] = [];\n");
			ResultTypePropMapArrayScript.Append("arrResTypePropMap[");
			ResultTypePropMapArrayScript.Append(num2 - 1);
			ResultTypePropMapArrayScript.Append("][0] = 0;\n");
			XmlNodeList elementsByTagName3 = item2.GetElementsByTagName("PropertyRef");
			StringCollection stringCollection = new StringCollection();
			int num3 = 1;
			foreach (XmlElement item3 in elementsByTagName3)
			{
				string attribute6 = item3.GetAttribute("Name");
				if (dictionary.ContainsKey(attribute6))
				{
					int iD = dictionary[attribute6].ID;
					AdvancedSearchCommon.AssignToMatrixMemberInScript(ResultTypePropMapArrayScript, "arrResTypePropMap", num2 - 1, num3++, iD);
					stringCollection.Add(attribute6);
				}
			}
			XmlNodeList elementsByTagName4 = item2.GetElementsByTagName("KeywordQuery");
			string text = string.Empty;
			if (elementsByTagName4 != null && elementsByTagName4.Count > 0)
			{
				text = elementsByTagName4.Item(0).InnerText;
				if (string.IsNullOrEmpty(text))
				{
					text = string.Empty;
				}
			}
			else
			{
				ULS.SendTraceTag(1685021233u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "AdvancedSearchBox: KeywordQuery element of the Properties XML Absent (ResultType Name = '{0}'). Falling back to the Query Element. You should edit that XML file and create a KeywordQuery child tag in place of the deprecated Query tag, for  each ResultType tag.", "<PII name>");
				elementsByTagName4 = item2.GetElementsByTagName("Query");
				if (elementsByTagName4 != null && elementsByTagName4.Count > 0)
				{
					text = ConvertDocumentTypeQuerySyntax(elementsByTagName4.Item(0).InnerText);
				}
			}
			AdvancedSearchCommon.AssignToArrayMemberInScript(ResultTypeQueryArrayScript, "arrResTypeQuery", num2 - 1, text);
			SearchResultType value2 = new SearchResultType(attribute4, attribute5, stringCollection, text);
			dictionary2.Add(attribute4, value2);
		}
		ResultTypesDict = dictionary2;
		PropertiesDict = dictionary;
	}

	private void ValidatePropertiesXml(string propertiesXml)
	{
		if (!string.IsNullOrEmpty(propertiesXml))
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader reader = XmlReader.Create(new StringReader(propertiesXml), settings))
			{
				xmlDocument.Load(reader);
			}
			HandleXmlUpgrade(xmlDocument);
			ParseLanguageInfo(xmlDocument);
			ParsePropertyInfo(xmlDocument);
		}
	}

	private static string ConvertDocumentTypeQuerySyntax(string query)
	{
		if (string.IsNullOrEmpty(query))
		{
			return string.Empty;
		}
		query = Regex.Replace(query, "\\bAND\\b", "AND", RegexOptions.IgnoreCase);
		query = Regex.Replace(query, "\\bOR\\b", "OR", RegexOptions.IgnoreCase);
		query = Regex.Replace(query, "\\bNOT\\b", "NOT", RegexOptions.IgnoreCase);
		query = Regex.Replace(query, "\\s*((=|!=|<>|>|<|>=|<=))\\s*", (Match match) => match.Value.Trim());
		query = Regex.Replace(query, "\\b(?<propName>\\w+)\\s*(?<operator>(=|!=|<>|>|<|>=|<=))'\\s*(?<propValue>[^']*)'", (Match match) => string.Format("{0}{1}\"{2}\"", match.Groups["propName"], match.Groups["operator"], match.Groups["propValue"]));
		query = query.Replace("!=", "<>");
		query = Regex.Replace(query, "\\bIsDocument\\s*=\\s*1\\b", "IsDocument=\"true\"");
		query = Regex.Replace(query, "\\bIsDocument\\s*=\\s*0\\b", "IsDocument=\"false\"");
		return query;
	}

	private static string ConvertLangId(string landId)
	{
		if (int.TryParse(landId, out var result))
		{
			try
			{
				CultureInfo cultureInfo = new CultureInfo(result);
				return cultureInfo.TwoLetterISOLanguageName;
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1685021234u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "User's advanced search configuration XML contains a unrecognized langid: {0}. This either means that the lang id is wrong or that there's no installed support for it in the machine's OS.", landId);
				return landId;
			}
		}
		return landId;
	}

	private static StringBuilder CreateControlCollectionIDScriptArray(string ScriptArrayName, Control[] ControlArray)
	{
		if (string.IsNullOrEmpty(ScriptArrayName))
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"\nvar {ScriptArrayName} = [];\n");
		int num = 0;
		if (ControlArray != null)
		{
			foreach (Control control in ControlArray)
			{
				string text = ((control == null) ? string.Empty : control.ClientID);
				stringBuilder.Append($"{ScriptArrayName}[");
				stringBuilder.Append(num++);
				stringBuilder.Append("] = '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
				stringBuilder.Append("';\n");
			}
		}
		return stringBuilder;
	}

	private string GetScripts()
	{
		StringBuilder stringBuilder = new StringBuilder("\r\n                function ResetPageHashCode()\r\n                {\r\n                    var f = document.forms[0];\r\n                    if (null != f && null != f.elements['MSO_PageHashCode'])\r\n\t\t        f.elements['MSO_PageHashCode'].parentNode.removeChild(f.elements['MSO_PageHashCode']);\r\n\t\t            _spFormOnSubmitCalled = false;\r\n                }\r\n                    ");
		stringBuilder.Append(ResultTypePropMapArrayScript.ToString());
		stringBuilder.Append(ResultTypeQueryArrayScript.ToString());
		stringBuilder.Append(ScopeNameArrayScript.ToString());
		stringBuilder.Append(PropNamesArrayScript.ToString());
		stringBuilder.Append(PropDispNamesArrayScript.ToString());
		stringBuilder.Append(AdvancedSearchCommon.GetScript());
		stringBuilder.Append(PropDataTypeArrayScript.ToString());
		stringBuilder.AppendLine("\r\n                function UpdateResultTypeQueryHiddenField(resTypeddl)\r\n                {\r\n                    var hiddenField = document.getElementById('ASB_ResType_Query');\r\n                    if (resTypeddl && hiddenField && arrResTypeQuery &&\r\n                        resTypeddl.selectedIndex >= 0 &&\r\n                        resTypeddl.selectedIndex < arrResTypeQuery.length)\r\n                    {\r\n                        hiddenField.value = arrResTypeQuery[resTypeddl.selectedIndex];\r\n                    }\r\n                }\r\n                function ResultTypeOnChange(resTypeddl)\r\n                {\r\n                    if(typeof(UpdateResultTypeQueryHiddenField) == 'function') \r\n                        UpdateResultTypeQueryHiddenField(resTypeddl);\r\n                    if(typeof(ChangePropertyDropdownList) == 'function') \r\n                        ChangePropertyDropdownList(resTypeddl);\r\n                }");
		if (AndOrDropDownListArray != null && AndOrDropDownListArray.Length > 0)
		{
			StringBuilder stringBuilder2 = CreateControlCollectionIDScriptArray("arrPropBoxIDs", PropertyDropDownListArray);
			StringBuilder stringBuilder3 = CreateControlCollectionIDScriptArray("arrPropTBIDs", PropValueTextBoxArray);
			StringBuilder stringBuilder4 = CreateControlCollectionIDScriptArray("arrAndOrBoxIDs", AndOrDropDownListArray);
			StringBuilder stringBuilder5 = CreateControlCollectionIDScriptArray("arrOpDDLIDs", OperatorDropDownListArray);
			StringBuilder stringBuilder6 = CreateControlCollectionIDScriptArray("arraddLnkIDs", AddLinkArray);
			StringBuilder stringBuilder7 = CreateControlCollectionIDScriptArray("arrremLnkIDs", RemoveLinkArray);
			stringBuilder.Append("\r\n                    function DisplayNextProp(curaddLinkID, curRemoveLinkID, propDDLID, opDDLID, propValTBID, andOrCtrlID, addLnkID, removeLinkID)\r\n                    {\r\n                        var curAddLink = document.getElementById(curaddLinkID);\r\n                        if(curAddLink != null)\r\n                        {\r\n                            curAddLink.style.display = 'none';\r\n                        }\r\n                        var curRemoveLink = document.getElementById(curRemoveLinkID);\r\n                        if(curRemoveLink != null)\r\n                        {\r\n                            curRemoveLink.style.display = 'none';\r\n                        }\r\n                        var propDDL = document.getElementById(propDDLID);\r\n                        if(propDDL != null)\r\n                        {\r\n                            propDDL.style.display = '';\r\n                        }\r\n                        var opDDL = document.getElementById(opDDLID);\r\n                        if(opDDL != null)\r\n                        {\r\n                            opDDL.style.display = '';\r\n                        }\r\n                        var propValTB = document.getElementById(propValTBID);\r\n                        if(propValTB != null)\r\n                        {\r\n                            propValTB.style.display = '';\r\n                        }\r\n                        var addLnk = document.getElementById(addLnkID);\r\n                        if(addLnk != null)\r\n                        {\r\n                            addLnk.style.display = '';\r\n                        }\r\n                        var removeLnk = document.getElementById(removeLinkID);\r\n                        if(removeLnk != null)\r\n                        {\r\n                            removeLnk.style.display = '';\r\n                        }\r\n                        var andOrCtrl = document.getElementById(andOrCtrlID);\r\n                        if(andOrCtrl != null)\r\n                        {\r\n                            andOrCtrl.style.display = '';\r\n                        }\r\n\r\n                    }\r\n                    function RemoveLastProp(prevaddLinkID, prevRemoveLinkID, propDDLID, opDDLID, propValTBID, andOrCtrlID, addLnkID, removeLinkID)\r\n                    {\r\n                        var prevAddLink = document.getElementById(prevaddLinkID);\r\n                        if(prevAddLink != null)\r\n                        {\r\n                            prevAddLink.style.display = '';\r\n                        }\r\n                        var prevRemoveLink = document.getElementById(prevRemoveLinkID);\r\n                        if(prevRemoveLink != null)\r\n                        {\r\n                            prevRemoveLink.style.display = '';\r\n                        }\r\n                        var propDDL = document.getElementById(propDDLID);\r\n                        if(propDDL != null)\r\n                        {\r\n                            propDDL.selectedIndex = 0;\r\n                            propDDL.style.display = 'none';\r\n                        }\r\n                        var opDDL = document.getElementById(opDDLID);\r\n                        if(opDDL != null)\r\n                        {\r\n                            opDDL.selectedIndex = 0;\r\n                            opDDL.style.display = 'none';\r\n                        }\r\n                        var propValTB = document.getElementById(propValTBID);\r\n                        if(propValTB != null)\r\n                        {\r\n                            propValTB.value = '';\r\n                            propValTB.style.display = 'none';\r\n                        }\r\n                        var addLnk = document.getElementById(addLnkID);\r\n                        if(addLnk != null)\r\n                        {\r\n                            addLnk.style.display = 'none';\r\n                        }\r\n                        var removeLnk = document.getElementById(removeLinkID);\r\n                        if(removeLnk != null)\r\n                        {\r\n                            removeLnk.style.display = 'none';\r\n                        }\r\n                        var andOrCtrl = document.getElementById(andOrCtrlID);\r\n                        if(andOrCtrl != null)\r\n                        {\r\n                            andOrCtrl.style.display = 'none';\r\n                        }\r\n\r\n                    }\r\n                 ");
			stringBuilder.Append("\r\n                    function ChangePropertyDropdownList(resTypeddl)\r\n                    {\r\n                    ");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("\r\n                        var selIndex = resTypeddl.selectedIndex;\r\n                        for(i = 0; i < arrPropBoxIDs.length; i++)\r\n                        {\r\n                            var elm = document.getElementById(arrPropBoxIDs[i]);\r\n                            if(elm != null)\r\n                            {\r\n                                for(j=elm.length-1; j>=0; j--)\r\n                                {\r\n                                    elm.remove(j);\r\n                                }\r\n                                for(j=0; j<arrResTypePropMap[selIndex].length; j++)\r\n                                {\r\n                                    var opt = new Option();\r\n                                    opt.text = arrPropDispNames[arrResTypePropMap[selIndex][j]];\r\n                                    opt.value = arrPropNames[arrResTypePropMap[selIndex][j]];\r\n                                    elm.options[j] = opt;\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n                    function ChangeOperatorDDL(propDDL, opDDLID, resTypeddlID, selIndex)\r\n                    {\r\n                        var propIndex = propDDL.selectedIndex;\r\n                        var opDDL = document.getElementById(opDDLID);\r\n                        if(opDDL == null)\r\n                        {\r\n                            return;\r\n                        }\r\n                        var resTypeddl = document.getElementById(resTypeddlID);\r\n                        if(resTypeddl == null)\r\n                        {\r\n                            return;\r\n                        }\r\n    \r\n                        var resTypeIndex = resTypeddl.selectedIndex;\r\n                        for(j=opDDL.length-1; j>=0; j--)\r\n                        {\r\n                            opDDL.remove(j);\r\n                        }\r\n                        var dataTypeIndex = 0;\r\n                        if(propIndex < arrResTypePropMap[resTypeIndex].length)\r\n                        {\r\n                            dataTypeIndex = arrPropDTs[arrResTypePropMap[resTypeIndex][propIndex]];\r\n                        }\r\n                        for(i=0; i<arrDTOps[dataTypeIndex].length; i++)\r\n                        {\r\n                            var opt = new Option();\r\n                            opt.text = arrDTOps[dataTypeIndex][i];\r\n                            opt.value = arrDTOps[dataTypeIndex][i];\r\n                            opDDL.options[i] = opt;\r\n                        }\r\n                        if(selIndex != null && selIndex > 0)\r\n                        {\r\n                            opDDL.selectedIndex = selIndex;\r\n                        }\r\n                    }\r\n                        ");
			stringBuilder.Append("\r\n                function ReloadData()\r\n                {\r\n                    var restypedllId = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ResultTypeList.ClientID) + "';\r\n                    var resTypeddl = document.getElementById(restypedllId);\r\n                    if(resTypeddl == null)\r\n                    {\r\n                       return;\r\n                    }\r\n                    ");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append(stringBuilder5.ToString());
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append(stringBuilder4.ToString());
			stringBuilder.Append(stringBuilder6.ToString());
			stringBuilder.Append(stringBuilder7.ToString());
			stringBuilder.Append("\r\n                    var arrPropBoxSelID = [];\r\n                    for(i = 0; i < arrPropBoxIDs.length; i++)\r\n                    {\r\n                        var elm = document.getElementById(arrPropBoxIDs[i]);\r\n                        if(elm != null)\r\n                        {\r\n                           arrPropBoxSelID[i] = elm.selectedIndex ;\r\n                        }\r\n                    }\r\n                    var arrOpDDLSelIndices = [];\r\n                    for(i = 0; i < arrOpDDLIDs.length; i++)\r\n                    {\r\n                        var elm = document.getElementById(arrOpDDLIDs[i]);\r\n                        if(elm != null)\r\n                        {\r\n                           arrOpDDLSelIndices[i] = elm.selectedIndex;\r\n                        }\r\n                    }\r\n                    ChangePropertyDropdownList(resTypeddl);\r\n                    UpdateResultTypeQueryHiddenField(resTypeddl);\r\n                    var isPrevRowhidden = false;\r\n                    var isCurRowHidden = false;\r\n                    for(k = 0;  k< arrPropBoxIDs.length; k++)\r\n                    {\r\n                        var elm = document.getElementById(arrPropBoxIDs[k]);\r\n                        if(elm != null)\r\n                        {\r\n                           elm.selectedIndex = arrPropBoxSelID[k];\r\n                           ChangeOperatorDDL(elm, arrOpDDLIDs[k], restypedllId, arrOpDDLSelIndices[k]); \r\n                           \r\n                           if( !isPrevRowhidden && (k <= 0 || arrPropBoxSelID[k] > 0))\r\n                           {\r\n                               if(k > 0)\r\n                                   DisplayNextProp(arraddLnkIDs[k-1], arrremLnkIDs[k-1], arrPropBoxIDs[k], arrOpDDLIDs[k], arrPropTBIDs[k], arrAndOrBoxIDs[k], arraddLnkIDs[k], arrremLnkIDs[k]);   \r\n                               isCurRowHidden = false;\r\n                           }\r\n                           else if(k > 0)\r\n                           {\r\n                               isCurRowHidden = true;\r\n                           }\r\n                           isPrevRowhidden = isCurRowHidden;\r\n                        }\r\n                    }\r\n                    ");
			stringBuilder.Append("\r\n                }");
			stringBuilder.Append("\r\n                _spBodyOnLoadFunctionNames.push('ReloadData');");
		}
		string doAdvanceSearchScript = DoAdvanceSearchScript;
		stringBuilder.Append(Regex.Replace(doAdvanceSearchScript, "[/]{2}.*[\\n]", "\n"));
		stringBuilder.Append("function SearchButtonOnClick()\r\n                {\r\n                    ResetPageHashCode();\r\n                    DoAdvancedSearch(\r\n            ");
		stringBuilder.Append('\'');
		encodeAndAppend(stringBuilder, "k");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, SearchResultPageURL);
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, OuterTable.ClientID);
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_TQS_AndQ_tb");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_TQS_PhraseQ_tb");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_TQS_OrQ_tb");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_TQS_NotQ_tb");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_SS_scb_");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_SS_lcb_");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_SS_rtlb");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_PS_plb_");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_PS_olb_");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_PS_pvtb_");
		stringBuilder.Append("', '");
		encodeAndAppend(stringBuilder, "ASB_PS_lolb_");
		stringBuilder.Append("');");
		stringBuilder.Append("\r\n                }\r\n            ");
		return stringBuilder.ToString();
	}

	private static void encodeAndAppend(StringBuilder sb, string js)
	{
		sb.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(js));
	}

	private IEnumerator GetScopeEnumerator(out ScopeInformation defaultScope)
	{
		defaultScope = null;
		ScopeCache scopeCache = ScopeCache.GetScopeCache(SPServiceContext.Current);
		if (scopeCache == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(DisplayGroup))
		{
			ScopeDisplayGroupInformation group = null;
			if (scopeCache.TryGetScopeDisplayGroup(SPContext.Current.Site.ID, DisplayGroup, out group))
			{
				defaultScope = group.DefaultScope;
				return group.Scopes.GetEnumerator();
			}
			ULS.SendTraceTag(1684896313u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Could not get the configured display group.", DisplayGroup);
		}
		List<ScopeInformation> list = new List<ScopeInformation>();
		list.AddRange(scopeCache.GetSharedScopes());
		list.AddRange(scopeCache.GetScopes(SPContext.Current.Site.ID));
		return list.GetEnumerator();
	}
}
