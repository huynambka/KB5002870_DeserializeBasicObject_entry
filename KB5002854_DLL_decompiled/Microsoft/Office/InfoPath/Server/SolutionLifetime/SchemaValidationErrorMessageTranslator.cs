using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SchemaValidationErrorMessageTranslator
{
	private sealed class ErrorInfo
	{
		private readonly XmlSchemaValidationException _exception;

		private readonly XmlSchemaSet _schemas;

		private XmlNode _source;

		private string _mainResourceId;

		private string _detailsResourceId;

		private string _datatypeName;

		private XmlSchemaBuiltInDatatype _builtInDatatype;

		private EffectiveXmlSchemaDatatype _datatype;

		internal string MainResourceId
		{
			get
			{
				if (_mainResourceId == null)
				{
					_mainResourceId = SchemaValidation.ExtractErrorMessageResourceId(_exception);
				}
				return _mainResourceId;
			}
		}

		internal string DetailsResourceId
		{
			get
			{
				if (_detailsResourceId == null)
				{
					_detailsResourceId = SchemaValidation.ExtractErrorMessageResourceId((XmlSchemaException)DetailsException);
				}
				return _detailsResourceId;
			}
		}

		internal Exception DetailsException => _exception.InnerException;

		internal string DatatypeFixedValue => _source.NodeType switch
		{
			XmlNodeType.Attribute => _source.SchemaInfo.SchemaAttribute.FixedValue, 
			XmlNodeType.Element => _source.SchemaInfo.SchemaElement.FixedValue, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The source node, {0}, has an unexpected type: {1}", new object[2] { _source.Name, _source.NodeType })), 
		};

		internal string DatatypeName
		{
			get
			{
				if (_datatypeName == null)
				{
					_datatypeName = _source.SchemaInfo.SchemaType.QualifiedName.ToString();
				}
				return _datatypeName;
			}
		}

		internal XmlSchemaBuiltInDatatype BuiltInDatatype
		{
			get
			{
				if (_builtInDatatype == XmlSchemaBuiltInDatatype.Uninitialized)
				{
					if (string.IsNullOrEmpty(DatatypeName))
					{
						_builtInDatatype = XmlSchemaBuiltInDatatype.UserDerived;
					}
					else
					{
						XmlQualifiedName qualifiedName = XmlSchemaUtility.ParseQualifiedName(DatatypeName);
						_builtInDatatype = XmlSchemaUtility.TryParseDatatype(qualifiedName);
					}
					if (_builtInDatatype == XmlSchemaBuiltInDatatype.UserDerived)
					{
						EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = GetDatatype();
						if (effectiveXmlSchemaDatatype is ListEffectiveXmlSchemaDatatype listEffectiveXmlSchemaDatatype)
						{
							effectiveXmlSchemaDatatype = listEffectiveXmlSchemaDatatype.ItemDatatype;
						}
						switch (effectiveXmlSchemaDatatype.Variety)
						{
						case XmlSchemaDatatypeVariety.Atomic:
						{
							AtomicEffectiveXmlSchemaDatatype atomicEffectiveXmlSchemaDatatype = (AtomicEffectiveXmlSchemaDatatype)effectiveXmlSchemaDatatype;
							_builtInDatatype = atomicEffectiveXmlSchemaDatatype.UnderlyingDatatype;
							break;
						}
						case XmlSchemaDatatypeVariety.List:
						case XmlSchemaDatatypeVariety.Union:
							_builtInDatatype = XmlSchemaBuiltInDatatype.AnySimpleType;
							break;
						default:
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unknown datatype variety: {0}", new object[1] { effectiveXmlSchemaDatatype.Variety }));
						}
					}
				}
				return _builtInDatatype;
			}
		}

		internal ErrorInfo(XmlSchemaValidationException exception, XmlSchemaSet schemas)
		{
			_exception = exception;
			_schemas = schemas;
			_source = (XmlNode)_exception.SourceObject;
			_builtInDatatype = XmlSchemaBuiltInDatatype.Uninitialized;
		}

		internal EffectiveXmlSchemaDatatype GetDatatype()
		{
			if (_datatype == null)
			{
				switch (_source.NodeType)
				{
				case XmlNodeType.Attribute:
					_datatype = EffectiveXmlSchemaTypeFactory.ParseDatatype(_schemas, _source.SchemaInfo.SchemaAttribute, expectStructuralTypes: false);
					break;
				case XmlNodeType.Element:
					_datatype = EffectiveXmlSchemaTypeFactory.ParseDatatype(_schemas, _source.SchemaInfo.SchemaElement, expectStructuralTypes: false);
					break;
				default:
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The source node, {0}, has an unexpected type: {1}", new object[2] { _source.Name, _source.NodeType }));
				}
			}
			return _datatype;
		}

		internal string ConstructFriendlyValueOfViolatedFacet()
		{
			EffectiveXmlSchemaDatatype datatype = GetDatatype();
			try
			{
				return ConstructFriendlyValueOfViolatedFacetEx(datatype);
			}
			catch (NullReferenceException)
			{
			}
			if (datatype is ListEffectiveXmlSchemaDatatype datatype2)
			{
				try
				{
					return ConstructFriendlyValueOfViolatedFacetEx(datatype2);
				}
				catch (NullReferenceException)
				{
				}
			}
			return string.Empty;
		}

		internal string ConstructFriendlyValueOfViolatedFacetEx(EffectiveXmlSchemaDatatype datatype)
		{
			switch (DetailsResourceId)
			{
			case "Sch_MaxLengthConstraintFailed":
				return datatype.Facets.MaxLength.Value;
			case "Sch_MinLengthConstraintFailed":
				return datatype.Facets.MinLength.Value;
			case "Sch_LengthConstraintFailed":
				return datatype.Facets.Length.Value;
			case "Sch_MaxExclusiveConstraintFailed":
				return datatype.Facets.MaxExclusive.Value;
			case "Sch_MinExclusiveConstraintFailed":
				return datatype.Facets.MinExclusive.Value;
			case "Sch_MaxInclusiveConstraintFailed":
				return datatype.Facets.MaxInclusive.Value;
			case "Sch_MinInclusiveConstraintFailed":
				return datatype.Facets.MinInclusive.Value;
			case "Sch_EnumerationConstraintFailed":
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				if (datatype.Facets.Enumeration != null)
				{
					foreach (string value in datatype.Facets.Enumeration.Values)
					{
						stringBuilder2.AppendLine();
						stringBuilder2.Append(value);
					}
				}
				return stringBuilder2.ToString();
			}
			case "Sch_PatternConstraintFailed":
			{
				StringBuilder stringBuilder = new StringBuilder();
				PatternEffectiveXmlSchemaFacet pattern = datatype.Facets.Pattern;
				stringBuilder.Append(pattern.Values[0][0]);
				for (int i = 1; i < pattern.Values[0].Count; i++)
				{
					stringBuilder.Append("|");
					stringBuilder.Append(pattern.Values[0][i]);
				}
				return stringBuilder.ToString();
			}
			case "Sch_TotalDigitsConstraintFailed":
				return datatype.Facets.TotalDigits.Value;
			case "Sch_FractionDigitsConstraintFailed":
				return datatype.Facets.FractionDigits.Value;
			default:
				return null;
			}
		}
	}

	internal sealed class ErrorMessage
	{
		private InfoPathResourceManager.Ids _shortId;

		private InfoPathResourceManager.Ids _longId;

		private string[] _arguments;

		internal InfoPathResourceManager.Ids ShortId => _shortId;

		internal InfoPathResourceManager.Ids LongId => _longId;

		internal string[] Arguments
		{
			get
			{
				return _arguments;
			}
			set
			{
				_arguments = value;
			}
		}

		internal ErrorMessage(InfoPathResourceManager.Ids shortId)
		{
			_shortId = shortId;
		}

		internal ErrorMessage(InfoPathResourceManager.Ids shortId, InfoPathResourceManager.Ids longId)
			: this(shortId)
		{
			_longId = longId;
		}

		internal ErrorMessage Format(params string[] args)
		{
			ErrorMessage errorMessage = new ErrorMessage(_shortId, _longId);
			errorMessage.Arguments = args;
			return errorMessage;
		}
	}

	private const string MinLengthFacetResourceId = "Sch_MinLengthConstraintFailed";

	private const string MaxLengthFacetResourceId = "Sch_MaxLengthConstraintFailed";

	private const string LengthFacetResourceId = "Sch_LengthConstraintFailed";

	private const string MaxExclusiveFacetResourceId = "Sch_MaxExclusiveConstraintFailed";

	private const string MinExclusiveFacetResourceId = "Sch_MinExclusiveConstraintFailed";

	private const string MaxInclusiveFacetResourceId = "Sch_MaxInclusiveConstraintFailed";

	private const string MinInclusiveFacetResourceId = "Sch_MinInclusiveConstraintFailed";

	private const string EnumerationFacetResourceId = "Sch_EnumerationConstraintFailed";

	private const string PatternFacetResourceId = "Sch_PatternConstraintFailed";

	private const string TotalDigitsFacetResourceId = "Sch_TotalDigitsConstraintFailed";

	private const string FractionDigitsFacetResourceId = "Sch_FractionDigitsConstraintFailed";

	private static readonly ErrorMessage InvalidDataErrorMessage = new ErrorMessage(InfoPathResourceManager.Ids.XmlInvalidData);

	private static readonly ErrorMessage FixedValueErrorMessage = new ErrorMessage(InfoPathResourceManager.Ids.XmlFixedValue, InfoPathResourceManager.Ids.XmlFixedValueDetailed);

	private static readonly ErrorMessage FloatOverflowErrorMessage = new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeFloatCapacityExceeded);

	private static readonly ErrorMessage DoubleOverflowErrorMessage = new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeDoubleCapacityExceeded);

	private static readonly Dictionary<XmlSchemaBuiltInDatatype, ErrorMessage> DatatypeMessageMap = CreateDatatypeMessageMap();

	private static readonly Dictionary<string, Dictionary<string, ErrorMessage>> ValueSpecificFacetMessageMap = CreateValueSpecificFacetMessageMap();

	private static readonly Dictionary<string, ErrorMessage> FacetMessageMap = CreateFacetMessageMap();

	private static Dictionary<XmlSchemaBuiltInDatatype, ErrorMessage> CreateDatatypeMessageMap()
	{
		Dictionary<XmlSchemaBuiltInDatatype, ErrorMessage> dictionary = new Dictionary<XmlSchemaBuiltInDatatype, ErrorMessage>(EnumComparer.IntValue(XmlSchemaBuiltInDatatype.Uninitialized));
		dictionary.Add(XmlSchemaBuiltInDatatype.AnyUri, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseHyperlink));
		dictionary.Add(XmlSchemaBuiltInDatatype.Base64Binary, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseBase64));
		dictionary.Add(XmlSchemaBuiltInDatatype.Boolean, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseBoolean));
		dictionary.Add(XmlSchemaBuiltInDatatype.Byte, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseInteger, InfoPathResourceManager.Ids.XmlDatatypeParseByte));
		dictionary.Add(XmlSchemaBuiltInDatatype.Date, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseDate));
		dictionary.Add(XmlSchemaBuiltInDatatype.DateTime, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseDateAndTime));
		dictionary.Add(XmlSchemaBuiltInDatatype.Decimal, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNumber));
		dictionary.Add(XmlSchemaBuiltInDatatype.Double, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseDouble));
		dictionary.Add(XmlSchemaBuiltInDatatype.Duration, new ErrorMessage(InfoPathResourceManager.Ids.XmlInvalidDuration, InfoPathResourceManager.Ids.XmlInvalidDurationDetailed));
		dictionary.Add(XmlSchemaBuiltInDatatype.Entity, InvalidDataErrorMessage);
		dictionary.Add(XmlSchemaBuiltInDatatype.Float, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseFloat));
		dictionary.Add(XmlSchemaBuiltInDatatype.GDay, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseDay));
		dictionary.Add(XmlSchemaBuiltInDatatype.GMonth, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseMonth));
		dictionary.Add(XmlSchemaBuiltInDatatype.GMonthDay, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseMonthDay));
		dictionary.Add(XmlSchemaBuiltInDatatype.GYear, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseYear));
		dictionary.Add(XmlSchemaBuiltInDatatype.GYearMonth, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseYearMonth));
		dictionary.Add(XmlSchemaBuiltInDatatype.HexBinary, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseHexBinary));
		dictionary.Add(XmlSchemaBuiltInDatatype.Id, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseIdIdRef));
		dictionary.Add(XmlSchemaBuiltInDatatype.IdRef, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseIdIdRef));
		dictionary.Add(XmlSchemaBuiltInDatatype.Int, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseInteger, InfoPathResourceManager.Ids.XmlDatatypeParseInt));
		dictionary.Add(XmlSchemaBuiltInDatatype.Integer, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseInteger));
		dictionary.Add(XmlSchemaBuiltInDatatype.Language, new ErrorMessage(InfoPathResourceManager.Ids.XmlXmlLangInvalidId));
		dictionary.Add(XmlSchemaBuiltInDatatype.Long, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseInteger, InfoPathResourceManager.Ids.XmlDatatypeParseLong));
		dictionary.Add(XmlSchemaBuiltInDatatype.NCName, InvalidDataErrorMessage);
		dictionary.Add(XmlSchemaBuiltInDatatype.NegativeInteger, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNegative));
		dictionary.Add(XmlSchemaBuiltInDatatype.NmToken, InvalidDataErrorMessage);
		dictionary.Add(XmlSchemaBuiltInDatatype.NonNegativeInteger, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonnegative));
		dictionary.Add(XmlSchemaBuiltInDatatype.NonPositiveInteger, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonPositive));
		dictionary.Add(XmlSchemaBuiltInDatatype.NormalizedString, new ErrorMessage(InfoPathResourceManager.Ids.XmlNotNormalizedString));
		dictionary.Add(XmlSchemaBuiltInDatatype.Notation, InvalidDataErrorMessage);
		dictionary.Add(XmlSchemaBuiltInDatatype.PositiveInteger, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParsePositive));
		dictionary.Add(XmlSchemaBuiltInDatatype.QName, InvalidDataErrorMessage);
		dictionary.Add(XmlSchemaBuiltInDatatype.Short, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseInteger, InfoPathResourceManager.Ids.XmlDatatypeParseShort));
		dictionary.Add(XmlSchemaBuiltInDatatype.Time, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseTime));
		dictionary.Add(XmlSchemaBuiltInDatatype.Token, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseToken, InfoPathResourceManager.Ids.XmlDatatypeParseTokenLong));
		dictionary.Add(XmlSchemaBuiltInDatatype.UnsignedByte, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonnegative, InfoPathResourceManager.Ids.XmlDatatypeParseUnsignedByte));
		dictionary.Add(XmlSchemaBuiltInDatatype.UnsignedInt, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonnegative, InfoPathResourceManager.Ids.XmlDatatypeParseUnsignedInt));
		dictionary.Add(XmlSchemaBuiltInDatatype.UnsignedLong, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonnegative, InfoPathResourceManager.Ids.XmlDatatypeParseUnsignedLong));
		dictionary.Add(XmlSchemaBuiltInDatatype.UnsignedShort, new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeParseNonnegative, InfoPathResourceManager.Ids.XmlDatatypeParseUnsignedShort));
		return dictionary;
	}

	private static Dictionary<string, Dictionary<string, ErrorMessage>> CreateValueSpecificFacetMessageMap()
	{
		Dictionary<string, Dictionary<string, ErrorMessage>> dictionary = new Dictionary<string, Dictionary<string, ErrorMessage>>(StringComparer.Ordinal);
		Dictionary<string, ErrorMessage> dictionary2 = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary2.Add("1", new ErrorMessage(InfoPathResourceManager.Ids.XmlCannotBeEmpty));
		dictionary.Add("Sch_MinLengthConstraintFailed", dictionary2);
		dictionary2 = null;
		dictionary2 = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary2.Add("0", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintNegative));
		dictionary.Add("Sch_MaxExclusiveConstraintFailed", dictionary2);
		dictionary2 = null;
		dictionary2 = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary2.Add("0", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintPositive));
		dictionary.Add("Sch_MinExclusiveConstraintFailed", dictionary2);
		dictionary2 = null;
		dictionary2 = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary2.Add("-1", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintNegativeRestriction));
		dictionary2.Add("0", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintNonPositive));
		dictionary.Add("Sch_MaxInclusiveConstraintFailed", dictionary2);
		dictionary2 = null;
		dictionary2 = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary2.Add("0", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintNonnegative));
		dictionary2.Add("1", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintPositiveRestriction));
		dictionary.Add("Sch_MinInclusiveConstraintFailed", dictionary2);
		dictionary2 = null;
		return dictionary;
	}

	private static Dictionary<string, ErrorMessage> CreateFacetMessageMap()
	{
		Dictionary<string, ErrorMessage> dictionary = new Dictionary<string, ErrorMessage>(StringComparer.Ordinal);
		dictionary.Add("Sch_MinLengthConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlMinLengthViolation));
		dictionary.Add("Sch_MaxLengthConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlMaxLengthExceeded));
		dictionary.Add("Sch_LengthConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlLengthExceeded));
		dictionary.Add("Sch_MaxExclusiveConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintMaxExclusive));
		dictionary.Add("Sch_MinExclusiveConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintMinExclusive));
		dictionary.Add("Sch_MaxInclusiveConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintMaxInclusive));
		dictionary.Add("Sch_MinInclusiveConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlDatatypeConstraintMinInclusive));
		dictionary.Add("Sch_EnumerationConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlEnumerationViolation, InfoPathResourceManager.Ids.XmlSpecifiedEnumerationViolation));
		dictionary.Add("Sch_PatternConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlPatternViolation, InfoPathResourceManager.Ids.XmlSpecifiedPatternViolation));
		dictionary.Add("Sch_TotalDigitsConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlTotalDigitsViolation));
		dictionary.Add("Sch_FractionDigitsConstraintFailed", new ErrorMessage(InfoPathResourceManager.Ids.XmlFractionDigitsViolation));
		return dictionary;
	}

	[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
	internal static ErrorMessage TranslateToFriendlyErrorMessage(XmlSchemaValidationException exception, XmlSchemaSet schemas)
	{
		ErrorInfo errorInfo = new ErrorInfo(exception, schemas);
		ErrorMessage errorMessage = null;
		switch (errorInfo.MainResourceId)
		{
		case "Sch_ElementValueDataTypeDetailed":
		case "Sch_AttributeValueDataTypeDetailed":
			if (errorInfo.DetailsException is FormatException)
			{
				errorMessage = LookUpDatatypeErrorMessage(errorInfo);
			}
			else if (errorInfo.DetailsException is XmlSchemaException)
			{
				switch (errorInfo.DetailsResourceId)
				{
				case "Sch_EmptyAttributeValue":
				case "Sch_UnionFailedEx":
					errorMessage = LookUpDatatypeErrorMessage(errorInfo);
					break;
				default:
					errorMessage = LookUpFacetErrorMessage(errorInfo);
					break;
				}
			}
			else if (errorInfo.DetailsException is OverflowException)
			{
				switch (errorInfo.BuiltInDatatype)
				{
				case XmlSchemaBuiltInDatatype.Float:
					errorMessage = FloatOverflowErrorMessage;
					break;
				case XmlSchemaBuiltInDatatype.Double:
					errorMessage = DoubleOverflowErrorMessage;
					break;
				case XmlSchemaBuiltInDatatype.NonPositiveInteger:
				case XmlSchemaBuiltInDatatype.NegativeInteger:
				case XmlSchemaBuiltInDatatype.Long:
				case XmlSchemaBuiltInDatatype.Int:
				case XmlSchemaBuiltInDatatype.Short:
				case XmlSchemaBuiltInDatatype.Byte:
				case XmlSchemaBuiltInDatatype.NonNegativeInteger:
				case XmlSchemaBuiltInDatatype.UnsignedLong:
				case XmlSchemaBuiltInDatatype.UnsignedInt:
				case XmlSchemaBuiltInDatatype.UnsignedShort:
				case XmlSchemaBuiltInDatatype.UnsignedByte:
				case XmlSchemaBuiltInDatatype.PositiveInteger:
					errorMessage = LookUpDatatypeErrorMessage(errorInfo);
					break;
				default:
					errorMessage = LookUpDatatypeErrorMessage(errorInfo);
					break;
				}
			}
			else if (exception.InnerException is XmlException)
			{
				errorMessage = LookUpDatatypeErrorMessage(errorInfo);
			}
			break;
		case "Sch_FixedElementValue":
		case "Sch_FixedAttributeValue":
		{
			string[] args = new string[3]
			{
				string.Empty,
				string.Empty,
				errorInfo.DatatypeFixedValue
			};
			errorMessage = FixedValueErrorMessage.Format(args);
			break;
		}
		}
		if (errorMessage == null)
		{
			errorMessage = InvalidDataErrorMessage;
		}
		return errorMessage;
	}

	private static ErrorMessage LookUpDatatypeErrorMessage(ErrorInfo error)
	{
		if (DatatypeMessageMap.TryGetValue(error.BuiltInDatatype, out var value))
		{
			return value;
		}
		EffectiveXmlSchemaDatatype effectiveXmlSchemaDatatype = error.GetDatatype();
		if (effectiveXmlSchemaDatatype is ListEffectiveXmlSchemaDatatype listEffectiveXmlSchemaDatatype)
		{
			effectiveXmlSchemaDatatype = listEffectiveXmlSchemaDatatype.ItemDatatype;
		}
		switch (effectiveXmlSchemaDatatype.Variety)
		{
		case XmlSchemaDatatypeVariety.List:
		case XmlSchemaDatatypeVariety.Union:
			return InvalidDataErrorMessage;
		default:
			return null;
		}
	}

	private static ErrorMessage LookUpFacetErrorMessage(ErrorInfo error)
	{
		ErrorMessage value = null;
		if (ValueSpecificFacetMessageMap.TryGetValue(error.DetailsResourceId, out var value2))
		{
			string key;
			switch (error.DetailsResourceId)
			{
			case "Sch_MinLengthConstraintFailed":
			case "Sch_MaxInclusiveConstraintFailed":
			case "Sch_MaxExclusiveConstraintFailed":
			case "Sch_MinInclusiveConstraintFailed":
			case "Sch_MinExclusiveConstraintFailed":
				key = error.ConstructFriendlyValueOfViolatedFacet();
				break;
			default:
				key = string.Empty;
				break;
			}
			if (!value2.TryGetValue(key, out value))
			{
				value = null;
			}
		}
		if (value == null && !FacetMessageMap.TryGetValue(error.DetailsResourceId, out value))
		{
			value = null;
		}
		if (value != null)
		{
			value = FormatFacetErrorMessage(value, error);
		}
		return value;
	}

	private static ErrorMessage FormatFacetErrorMessage(ErrorMessage errorMessage, ErrorInfo error)
	{
		string[] array = new string[3]
		{
			string.Empty,
			string.Empty,
			string.Empty
		};
		string text = error.ConstructFriendlyValueOfViolatedFacet();
		if (text.Length == 0)
		{
			return new ErrorMessage(InfoPathResourceManager.Ids.XmlInvalidData, InfoPathResourceManager.Ids.IDS_Null).Format(array);
		}
		switch (error.DetailsResourceId)
		{
		case "Sch_MaxLengthConstraintFailed":
		case "Sch_MinLengthConstraintFailed":
		case "Sch_LengthConstraintFailed":
		case "Sch_MaxExclusiveConstraintFailed":
		case "Sch_MinExclusiveConstraintFailed":
		case "Sch_MaxInclusiveConstraintFailed":
		case "Sch_MinInclusiveConstraintFailed":
		case "Sch_PatternConstraintFailed":
		case "Sch_TotalDigitsConstraintFailed":
		case "Sch_FractionDigitsConstraintFailed":
			array[2] = text;
			break;
		case "Sch_EnumerationConstraintFailed":
			array[0] = text;
			break;
		default:
			return errorMessage;
		}
		return errorMessage.Format(array);
	}
}
