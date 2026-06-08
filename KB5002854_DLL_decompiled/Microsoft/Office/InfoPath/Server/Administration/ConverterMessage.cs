using System.Globalization;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Administration;

public sealed class ConverterMessage
{
	public enum Feature
	{
		GenericXsf,
		XsfSchema,
		GenericXsl,
		GenericXPath,
		TemplateXml,
		Layout,
		Controls,
		BusinessLogic,
		Calculations,
		Validation,
		DigitalSignatures,
		DataAdapters,
		Submit,
		Views,
		Rules,
		ConditionalFormatting,
		VersionUpgrade
	}

	public enum Category
	{
		BrowserOptimization,
		BrowserCompatibility
	}

	public enum MessageType
	{
		Error,
		Information,
		Warning
	}

	public enum MessageId
	{
		None = 0,
		ErrorCorruptXsn = 1,
		WarningAssemblyTrustLevelMismatch = 3,
		ErrorAssemblyLoadFailure = 4,
		ErrorReferencedAssemblyNotFound = 5,
		ErrorButtonDoesNotExistInView = 6,
		ErrorFormCodeNotSupported = 9,
		WarningFormCodeRequiresFullTrust = 10,
		WarningControlButtonDuplicateId = 11,
		ErrorButtonUnsupportedXDAction = 12,
		ErrorHyperlinkNoAnchor = 13,
		ErrorUnsupportedListControl = 14,
		ErrorUnsupportedChoiceTermControl = 15,
		ErrorUnsupportedComboBoxControl = 16,
		ErrorUnsupportedControl = 18,
		ErrorUnsupportedImageControl = 21,
		ErrorUnsupportedInkPictureControl = 22,
		ErrorUnsupportedHorizontalRegionControl = 23,
		ErrorUnsupportedMasterDetailControl = 24,
		ErrorUnsupportedMultiSelectListBoxControl = 25,
		ErrorUnsupportedRecursiveSectionControl = 26,
		ErrorUnsupportedScrollingRegionControl = 28,
		ErrorUnsupportedVerticalTextControl = 30,
		ErrorUnsupportedHorizontalRepeatingControl = 31,
		WarningCssExpectedClassName = 32,
		WarningCssExpectedId = 33,
		WarningCssExpectedPseudo = 34,
		WarningCssInvalid = 35,
		WarningCssUnexpectedCharacter = 36,
		ErrorCssUnexpectedEncodedIdentifier = 40,
		WarningCssUnsafe = 42,
		WarningCssUnterminatedString = 43,
		ErrorUnsupportedDigitalSignatureFormat = 44,
		ErrorInvalidLanguage = 45,
		ErrorVersionUpgradeXslMissing = 46,
		WarningUnsupportedLinkAttribute = 47,
		WarningUnsupportedHtmlAttribute = 48,
		ErrorUnsupportedHtmlAttribute = 49,
		WarningUnsupportedHtmlTag = 50,
		WarningFixupFontSize = 51,
		WarningFixupBorderMargin = 52,
		WarningUnknownListType = 53,
		WarningUnsupportedUnitInMarginBorder = 54,
		ErrorFullTrustNotSupported = 55,
		WarningFixupHtml = 56,
		ErrorImageNonLocalSource = 57,
		ErrorImageNoSource = 58,
		ErrorImageUnsupportedType = 59,
		ErrorInvalidDataObject = 60,
		ErrorInvalidDocumentSchemaLocation = 61,
		ErrorInvalidEvalExpressionArguments = 62,
		ErrorInvalidXPath = 63,
		ErrorInvalidXsd = 64,
		ErrorOneFragmentSupported = 65,
		ErrorPackageFileNotFound = 67,
		ErrorTemplatesCallMultipleMatch = 68,
		ErrorTemplatesCallNoMatch = 69,
		ErrorTemplatesFoundXDPreserve = 70,
		ErrorTemplatesMultipleForApplyTemplates = 71,
		ErrorTemplatesMultipleWithoutMode = 72,
		ErrorTemplatesNoMatchForApplyTemplates = 73,
		ErrorTemplatesNoTemplateWithoutMode = 74,
		ErrorTemplatesXslApplyImport = 75,
		ErrorTemplatesXslImport = 76,
		ErrorTemplatesXslInclude = 77,
		WarningFixupTextBoxHeight = 78,
		ErrorUnhandledException = 79,
		WarningDuplicateSolutionFileName = 83,
		WarningLanguageNotInstalled = 84,
		ErrorXPathParsingFailedFormCode = 86,
		ErrorXPathParsingFailedCalculations = 87,
		ErrorXPathParsingFailedConditionalFormatting = 88,
		ErrorXPathParsingFailedControls = 89,
		ErrorXPathParsingFailedDataAdapters = 90,
		ErrorXPathParsingFailedDigitalSignatures = 91,
		ErrorXPathParsingFailedGenericXsl = 92,
		ErrorXPathParsingFailedRules = 93,
		ErrorXPathParsingFailedValidation = 94,
		ErrorXPathParsingFailedViews = 95,
		WarningInvalidLcid = 96,
		ErrorNoServerView = 97,
		ErrorXsfSchemaValidation = 98,
		WarningUnsupportedPrintView = 101,
		ErrorXsfUnsupportedHwsAdapter = 102,
		ErrorUnsupportedHwsWorkflow = 103,
		ErrorUnsupportedRoles = 104,
		ErrorUnsupportedSaveEvent = 105,
		ErrorUnsupportedScripts = 106,
		WarningUnsupportedTaskPane = 107,
		ErrorUnsupportedMerge = 108,
		WarningUnsupportedPrintFooter = 109,
		WarningUnsupportedPrintHeader = 110,
		WarningUnsupportedMergedPrintView = 275,
		ErrorUnsupportedRuntimeCompatibility = 111,
		ErrorXslParseCharExpectedFoundEmpty = 112,
		ErrorXslParseCharExpectedFoundMore = 113,
		ErrorXslParseDoubleExpectedFoundElse = 114,
		ErrorXslParseIllegalImportHref = 115,
		ErrorXslParseIllegalIncludeHref = 116,
		ErrorXslParseIllegalNumberGroupingSize = 117,
		ErrorXslParseIllegalNumberLetterValue = 118,
		ErrorXslParseIllegalNumberLevel = 119,
		ErrorXslParseIllegalSortCaseOrder = 120,
		ErrorXslParseIllegalSortOrder = 121,
		ErrorXslParseImportNotAtTop = 122,
		ErrorXslParseInt32ExpectedFoundElse = 123,
		ErrorXslParseInvalidQName = 124,
		ErrorXslParseInvalidQNameRecovered = 125,
		ErrorXslParseInvalidXml = 126,
		ErrorXslParseMultipleOtherwise = 127,
		ErrorXslParseNoMatchAndNoName = 128,
		ErrorXslParseNoMatchThenNoMode = 129,
		ErrorXslParseNoXslWhen = 130,
		ErrorXslParseParameterNotAtTop = 131,
		ErrorXslParseUndeclaredQNameNamespace = 132,
		ErrorXslParseUnexpectedAttribute = 133,
		ErrorXslParseUnexpectedElement = 134,
		ErrorXslParseUnexpectedNode = 135,
		ErrorXslParseUnexpectedNodeType = 136,
		ErrorXslParseUnexpectedSortChild = 137,
		ErrorXslParseUnexpectedStyleSheetVersion = 138,
		ErrorXslParseUnexpectedText = 139,
		ErrorXslParseUnexpectedYesNo = 140,
		ErrorXslParseUnsupportedEntityRef = 141,
		ErrorXslParseVarChildAndSelect = 142,
		ErrorXslParseWhenAfterOtherwise = 143,
		ErrorMissingErrorMessage = 144,
		WarningUnsupportedValidationDialogBox = 146,
		ErrorDataAdapterNameAlreadyUsed = 147,
		ErrorUnsupportedOnAfterSubmitAction = 148,
		ErrorInvalidDataAdapterQuerySubmit = 149,
		ErrorUnsupportedDataAdapter = 150,
		ErrorDataAdapterPartFragmentMissingMatch = 151,
		ErrorDataAdapterPartFragmentMissingReplaceWith = 152,
		WarningDataAdapterUnsupportedUseDataSet = 153,
		ErrorDataAdapterUnsupportedDatabaseSubmit = 154,
		ErrorDataAdapterWebServiceMultipleDataSet = 155,
		ErrorEmptyDclValue = 158,
		ErrorFileNameContainsInvalidChars = 159,
		ErrorUnsupportedFiltersOnRepeatingSections = 160,
		ErrorUnsupportedFiltersOnRepeatingTables = 161,
		ErrorFormattingInfoExpectedComma = 162,
		ErrorFormCodeMemberVariables = 163,
		WarningFormCodeMemberVariables = 164,
		ErrorUnsupportedFormCodeNamespacesWindowsForms = 165,
		WarningUnsupportedNamespacesWindowsForms = 166,
		WarningFxCopFailedToRunRules = 167,
		WarningFxCopTooManyWarnings = 168,
		ErrorInvalidDatePickerFormat = 171,
		ErrorHtmlContainsQuoteInBodyAttribute = 172,
		ErrorHtmlNoControlGuid = 173,
		ErrorHtmlMarkersDoesntMatchOnFixedUpHtml = 174,
		ErrorInvalidHtml = 175,
		ErrorInvalidTemplateXml = 177,
		ErrorMissingDataAdapterParameterWebServiceQuery = 178,
		ErrorMissingDataAdapterParameterWebServiceSubmit = 179,
		ErrorMultipleDifferentRelativeLinks = 180,
		ErrorOMOperationNotAllowedAtThisTime = 181,
		ErrorRelativeQueryDclNotAllowedWebServiceQuery = 183,
		ErrorRelativeQueryDclNotAllowed = 184,
		ErrorRelativeQueryReplaceUriMustBeAbsolute = 185,
		ErrorRepeatingTableBadHtml = 186,
		WarningUnsupportedRepeatingTableBorderStyle = 187,
		WarningDialogInRule = 188,
		WarningRulePromptClose = 190,
		BindingInappropriateDatatype = 191,
		ErrorRulesRuleNotReferenced = 192,
		ErrorServerGenericError = 193,
		UnsupportedDatabaseError = 196,
		UnsupportedOMVersion = 197,
		ViewAttributeNotSupported = 199,
		ViewSwitchNoViewXsl = 200,
		XmlEventGetDomNotFound = 203,
		XPathAnalysisUnsupportedExpression = 204,
		XPathAnalysisUnsupportedXPathCantRegisterForCsa = 205,
		XPathAnalysisUnsupportedXPathCantSimplifyForBaseList = 206,
		XPathAnalysisUnsupportedXPathUnsupportedXPathTypeWhenFindingSourcesInSnippet = 207,
		XPathAnalysisUnsupportedXPathUnsupportedXPathTypeWhenFindingTargetsInSnippet = 208,
		XPathAnalysisUnsupportedXPathXpathIsNotSimpleWhenFindingTargetsInSnippet = 209,
		XsdDuplicateNamespace = 210,
		XsdNotInSolution = 211,
		XsfCantCreateInvalidAuxDomSeed = 212,
		XsfCantCreateInvalidTemplateSeed = 213,
		XsfCantCreateInvalidTemplateSeedInvalidPI = 214,
		XsfCantCreateInvalidTemplateSeedInvalidXml = 215,
		XsfCantCreateInvalidTemplateSeedVersionMismatch = 216,
		XsfCantCreateInvalidTemplateUrnMismatch = 217,
		XsfCantCreateNoSeed = 218,
		XsfCantCreateSeedFileMissing = 219,
		XsfFilesDuplicatePropertyName = 220,
		XsfInvalidMenuButton = 221,
		XsfInvalidToolBarButton = 222,
		XsfParseEmptyDataBlockName = 223,
		XsfParseNullNodeOrAttributeSignatureLocation = 234,
		XsfParseNullNodeOrAttributeSignatureMode = 235,
		XsfParseNullNodeOrAttributeSignatureModeUnsupportedValue = 236,
		XsfParseNullNodeOrAttributeSignedData = 237,
		XsfParseUnsupportedSignatureXPath = 238,
		ErrorXPathParsingFailedGenericXsf = 239,
		ErrorUnsupportedNumberedListControl = 240,
		ErrorUnsupportedBulletedListControl = 241,
		ErrorUnsupportedPlainListControl = 242,
		WarningPostbackOnDataChangeLeaf = 243,
		WarningPostbackOnDataChangeStructural = 244,
		WarningPostbackOnDataChangeAncestor = 245,
		WarningPostbackSummaryMessage = 246,
		ErrorUnsupportedDateTimeFormatting = 247,
		ErrorUnsupportedDateFormat = 248,
		ErrorUnsupportedTimeFormat = 249,
		ErrorRestrictedNotSupported = 250,
		FxCopDetectUnsupportedFunctions = 251,
		ErrorConverterXsfUnsupportedPublishUrl = 252,
		WarningRichTextXsfNotValid = 256,
		WarningPostbackFixedSection = 257,
		WarningPostbackSectionBoundToRoot = 258,
		WarningPostbackOnRootBinding = 259,
		ErrorBindingXPathParsingFailed = 260,
		ErrorFileAttachmentAllowableFileTypesSet = 261,
		ErrorFileAttachmentConditionalFormatting = 262,
		WarningPostbackStructuralFixed = 263,
		WarningPostbackOnRulesButton = 264,
		ErrorDuplicateSolutionFileName = 265,
		ErrorOMInternalStartupFailed = 266,
		ErrorGenericCorruptXsn = 267,
		ErrorMobileNotSupported = 268,
		ErrorUnboundRichText = 269,
		ErrorUnboundFileAttachment = 270,
		ErrorXsnAuthoredByLaterVersion = 272,
		ConverterXslStackOverflow = 273,
		ConverterXPathStackOverflow = 274,
		ErrorUnsupportedSignatureInListForm = 276,
		DataAdapterListItemPublishLocationMismatch = 278,
		ErrorUnsupportedRepeatingChoiceGroupControl = 279,
		ErrorUnsupportedRepeatingChoiceTermControl = 280,
		ErrorChoiceSectionNotInsideGroup = 281,
		ErrorXsfUnsupportedFeatureBdcAdditionalAdapters = 282,
		ErrorUnsupportedSignatureLineControl = 283,
		ErrorUnsupportedListItemFormattedControl = 284,
		WarningSignSignatureLineRule = 285,
		BusinessLogicReferencedOptionalAssemblyNotFoundAtConversion = 286,
		ErrorUnsupportedFilter = 287,
		UnsupportedBindingExpression = 289,
		ErrorControlBadHtml = 290,
		ErrorXslParseInvalidXslFormat = 291,
		WarningXslParseInvalidObjectTag = 292,
		XmlDataAdapterHasLocalOrUncFilePath = 294,
		EmailAdapterInUserCodeSolution = 295,
		WebPartInputPromotedFieldsInUserCodeSolution = 296,
		EntityPickerInUserCodeSolution = 297,
		ButtonControlSetToNeverPostBack = 298,
		UserSolutionActivationFailure = 299,
		UserCodeServiceFailure = 300,
		ManagedMetadataFieldInUserCodeSolution = 301,
		AdapterSubmitToHostInUserCodeSolution = 302,
		ErrorUnsupportedTextIndentation = 303,
		PeoplePickerControlInUserCodeSolution = 304,
		ErrorUnboundListControl = 305
	}

	private ConverterLogEntry _entry;

	private MessageId _messageId;

	private MessageType _logAction;

	private Feature _component;

	private Category _category;

	private string _shortMessage;

	private string _detailedMessage;

	private ConverterSourceLocation _sourceLocation;

	public MessageId Id
	{
		get
		{
			if (_entry == null)
			{
				return _messageId;
			}
			return _entry.MessageInfo.Id;
		}
		set
		{
			EnsureWritable();
			_messageId = value;
		}
	}

	public MessageType Type
	{
		get
		{
			if (_entry == null)
			{
				return _logAction;
			}
			return ConverterLogEntry.GetActionInfo(_entry.MessageInfo.Action).Id;
		}
		set
		{
			EnsureWritable();
			_logAction = value;
		}
	}

	public Feature Component
	{
		get
		{
			if (_entry == null)
			{
				return _component;
			}
			return ConverterLogEntry.GetFeatureInfo(_entry.MessageInfo.Feature).Id;
		}
		set
		{
			EnsureWritable();
			_component = value;
		}
	}

	public Category DesignCategory
	{
		get
		{
			if (_entry == null)
			{
				return _category;
			}
			return ConverterLogEntry.GetCategoryInfo(_entry.MessageInfo.Category).Id;
		}
		set
		{
			EnsureWritable();
			_category = value;
		}
	}

	public string ShortMessage
	{
		get
		{
			if (_entry == null)
			{
				return _shortMessage;
			}
			return _entry.ShortMessage;
		}
		set
		{
			EnsureWritable();
			_shortMessage = value;
		}
	}

	public string DetailedMessage
	{
		get
		{
			if (_entry == null)
			{
				return _detailedMessage;
			}
			return _entry.DetailedMessage;
		}
		set
		{
			EnsureWritable();
			_detailedMessage = value;
		}
	}

	public ConverterSourceLocation SourceLocation
	{
		get
		{
			if (_entry != null && _sourceLocation == null)
			{
				_sourceLocation = new ConverterSourceLocation(_entry.Location);
			}
			return _sourceLocation;
		}
		set
		{
			EnsureWritable();
			_sourceLocation = value;
		}
	}

	internal ConverterMessage(ConverterLogEntry entry)
	{
		_entry = entry;
	}

	public ConverterMessage()
	{
	}

	private void EnsureWritable()
	{
		if (_entry != null)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ReadOnlyInvalidOperation)));
		}
	}

	internal void Serialize(XmlWriter writer)
	{
		if (_entry != null)
		{
			writer.WriteStartElement("Message", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteAttributeString("Id", ((int)Id).ToString(CultureInfo.InvariantCulture));
			writer.WriteAttributeString("Type", ConverterLogEntry.GetActionInfo(_entry.MessageInfo.Action).SerializationValue);
			writer.WriteAttributeString("Feature", ConverterLogEntry.GetFeatureInfo(_entry.MessageInfo.Feature).SerializationValue);
			writer.WriteAttributeString("Category", ConverterLogEntry.GetCategoryInfo(_entry.MessageInfo.Category).SerializationValue);
			writer.WriteStartElement("ShortMessage", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
			writer.WriteString(ShortMessage);
			writer.WriteEndElement();
			string detailedMessage = DetailedMessage;
			if (!string.IsNullOrEmpty(detailedMessage))
			{
				writer.WriteStartElement("DetailedMessage", "http://schemas.microsoft.com/office/infopath/2007/formsServices");
				writer.WriteString(detailedMessage);
				writer.WriteEndElement();
			}
			SourceLocation.Serialize(writer);
			writer.WriteEndElement();
		}
	}
}
