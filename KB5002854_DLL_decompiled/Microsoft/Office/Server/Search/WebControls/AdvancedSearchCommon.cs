using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

internal class AdvancedSearchCommon
{
	private const int _opContain = 0;

	private const int _opNotContain = 1;

	private const int _opEqual = 2;

	private const int _opNotEqual = 3;

	private const int _opLater = 4;

	private const int _opGreater = 5;

	private const int _opEarlier = 6;

	private const int _opLess = 7;

	private const int _opTrue = 8;

	private const int _opFalse = 9;

	private static string[] DataTypes = new string[6] { "text", "integer", "decimal", "datetime", "boolean", "url" };

	private static string[] LogicalOperatorsNames = new string[2] { "And", "Or" };

	public static string AdvancedSearchPropertiesXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n<root xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">\r\n    <LangDefs>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Arabic));
			stringBuilder.Append("\" LangID=\"ar\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Bengali));
			stringBuilder.Append("\" LangID=\"bn\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Bulgarian));
			stringBuilder.Append("\" LangID=\"bg\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Catalan));
			stringBuilder.Append("\" LangID=\"ca\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_SIMPLIFIED_CHINESE));
			stringBuilder.Append("\" LangID=\"zh-cn\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.DualChineseSearch_TRADITIONAL_CHINESE));
			stringBuilder.Append("\" LangID=\"zh-tw\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Croatian));
			stringBuilder.Append("\" LangID=\"hr\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Czech));
			stringBuilder.Append("\" LangID=\"cs\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Danish));
			stringBuilder.Append("\" LangID=\"da\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Dutch));
			stringBuilder.Append("\" LangID=\"nl\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_English));
			stringBuilder.Append("\" LangID=\"en\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Finnish));
			stringBuilder.Append("\" LangID=\"fi\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_French));
			stringBuilder.Append("\" LangID=\"fr\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_German));
			stringBuilder.Append("\" LangID=\"de\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Greek));
			stringBuilder.Append("\" LangID=\"el\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Gujrati));
			stringBuilder.Append("\" LangID=\"gu\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Hebrew));
			stringBuilder.Append("\" LangID=\"he\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Hindi));
			stringBuilder.Append("\" LangID=\"hi\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Hungarian));
			stringBuilder.Append("\" LangID=\"hu\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Icelandic));
			stringBuilder.Append("\" LangID=\"is\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Indonesian));
			stringBuilder.Append("\" LangID=\"id\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Italian));
			stringBuilder.Append("\" LangID=\"it\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Japanese));
			stringBuilder.Append("\" LangID=\"ja\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Kannada));
			stringBuilder.Append("\" LangID=\"kn\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Korean));
			stringBuilder.Append("\" LangID=\"ko\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Latvian));
			stringBuilder.Append("\" LangID=\"lv\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Lithuanian));
			stringBuilder.Append("\" LangID=\"lt\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Malay));
			stringBuilder.Append("\" LangID=\"ms\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Malayalam));
			stringBuilder.Append("\" LangID=\"ml\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Marathi));
			stringBuilder.Append("\" LangID=\"mr\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Norwegian));
			stringBuilder.Append("\" LangID=\"no\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Polish));
			stringBuilder.Append("\" LangID=\"pl\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Portugese));
			stringBuilder.Append("\" LangID=\"pt\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Punjabi));
			stringBuilder.Append("\" LangID=\"pa\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Romanian));
			stringBuilder.Append("\" LangID=\"ro\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Russian));
			stringBuilder.Append("\" LangID=\"ru\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Slovak));
			stringBuilder.Append("\" LangID=\"sk\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Slovenian));
			stringBuilder.Append("\" LangID=\"sl\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Spanish));
			stringBuilder.Append("\" LangID=\"es\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Swedish));
			stringBuilder.Append("\" LangID=\"sv\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Tamil));
			stringBuilder.Append("\" LangID=\"ta\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Telugu));
			stringBuilder.Append("\" LangID=\"te\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Thai));
			stringBuilder.Append("\" LangID=\"th\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Turkish));
			stringBuilder.Append("\" LangID=\"tr\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Ukrainian));
			stringBuilder.Append("\" LangID=\"uk\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Urdu));
			stringBuilder.Append("\" LangID=\"ur\"/>\r\n        <LangDef DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_Vietnamese));
			stringBuilder.Append("\" LangID=\"vi\"/>\r\n    </LangDefs>\r\n    <Languages>\r\n        {0}\r\n    </Languages>\r\n    <PropertyDefs>\r\n        <PropertyDef Name=\"Path\" DataType=\"url\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyPath));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"Size\" DataType=\"integer\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertySize));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"Write\" DataType=\"datetime\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyWrite));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"FileName\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyFilename));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"Description\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyDescription));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"Title\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyTitle));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"Author\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyAuthor));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"DocSubject\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyDocSubject));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"DocKeywords\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyDocKeywords));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"DocComments\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyDocComments));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"CreatedBy\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyCreatedBy));
			stringBuilder.Append("\"/>\r\n        <PropertyDef Name=\"ModifiedBy\" DataType=\"text\" DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_PropertyModifiedBy));
			stringBuilder.Append("\"/>\r\n    </PropertyDefs>\r\n    <ResultTypes>\r\n        <ResultType DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_ResultTypeAll));
			stringBuilder.Append("\" Name=\"default\">\r\n            <KeywordQuery/>\r\n            <PropertyRef Name=\"Author\" />\r\n            <PropertyRef Name=\"Description\" />\r\n            <PropertyRef Name=\"FileName\" />\r\n            <PropertyRef Name=\"Size\" />\r\n            <PropertyRef Name=\"Path\" />\r\n            <PropertyRef Name=\"Write\" />\r\n            <PropertyRef Name=\"CreatedBy\" />\r\n            <PropertyRef Name=\"ModifiedBy\" />\r\n        </ResultType>\r\n        <ResultType DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_ResultTypeDocs));
			stringBuilder.Append("\" Name=\"documents\">\r\n            <KeywordQuery>IsDocument=\"True\"</KeywordQuery>\r\n            <PropertyRef Name=\"Author\" />\r\n            <PropertyRef Name=\"DocComments\"/>\r\n            <PropertyRef Name=\"Description\" />\r\n            <PropertyRef Name=\"DocKeywords\"/>\r\n            <PropertyRef Name=\"FileName\" />\r\n            <PropertyRef Name=\"Size\" />\r\n            <PropertyRef Name=\"DocSubject\"/>\r\n            <PropertyRef Name=\"Path\" />\r\n            <PropertyRef Name=\"Write\" />\r\n            <PropertyRef Name=\"CreatedBy\" />\r\n            <PropertyRef Name=\"ModifiedBy\" />\r\n            <PropertyRef Name=\"Title\"/>\r\n        </ResultType>\r\n        <ResultType DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_ResultTypeWord));
			stringBuilder.Append("\" Name=\"worddocuments\">\r\n            <KeywordQuery>FileExtension=\"doc\" OR FileExtension=\"docx\" OR FileExtension=\"dot\" OR FileExtension=\"docm\" OR FileExtension=\"odt\"</KeywordQuery>\r\n            <PropertyRef Name=\"Author\" />\r\n            <PropertyRef Name=\"DocComments\"/>\r\n            <PropertyRef Name=\"Description\" />\r\n            <PropertyRef Name=\"DocKeywords\"/>\r\n            <PropertyRef Name=\"FileName\" />\r\n            <PropertyRef Name=\"Size\" />\r\n            <PropertyRef Name=\"DocSubject\"/>\r\n            <PropertyRef Name=\"Path\" />\r\n            <PropertyRef Name=\"Write\" />\r\n            <PropertyRef Name=\"CreatedBy\" />\r\n            <PropertyRef Name=\"ModifiedBy\" />\r\n            <PropertyRef Name=\"Title\"/>\r\n        </ResultType>\r\n        <ResultType DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_ResultTypeExcel));
			stringBuilder.Append("\" Name=\"exceldocuments\">\r\n            <KeywordQuery>FileExtension=\"xls\" OR FileExtension=\"xlsx\" OR FileExtension=\"xlsm\" OR FileExtension=\"xlsb\" OR FileExtension=\"ods\"</KeywordQuery>\r\n            <PropertyRef Name=\"Author\" />\r\n            <PropertyRef Name=\"DocComments\"/>\r\n            <PropertyRef Name=\"Description\" />\r\n            <PropertyRef Name=\"DocKeywords\"/>\r\n            <PropertyRef Name=\"FileName\" />\r\n            <PropertyRef Name=\"Size\" />\r\n            <PropertyRef Name=\"DocSubject\"/>\r\n            <PropertyRef Name=\"Path\" />\r\n            <PropertyRef Name=\"Write\" />\r\n            <PropertyRef Name=\"CreatedBy\" />\r\n            <PropertyRef Name=\"ModifiedBy\" />\r\n            <PropertyRef Name=\"Title\"/>\r\n        </ResultType>\r\n        <ResultType DisplayName=\"");
			stringBuilder.Append(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_ResultTypePresentations));
			stringBuilder.Append("\" Name=\"presentations\">\r\n            <KeywordQuery>FileExtension=\"ppt\" OR FileExtension=\"pptx\" OR FileExtension=\"pptm\" OR FileExtension=\"odp\"</KeywordQuery>\r\n            <PropertyRef Name=\"Author\" />\r\n            <PropertyRef Name=\"DocComments\"/>\r\n            <PropertyRef Name=\"Description\" />\r\n            <PropertyRef Name=\"DocKeywords\"/>\r\n            <PropertyRef Name=\"FileName\" />\r\n            <PropertyRef Name=\"Size\" />\r\n            <PropertyRef Name=\"DocSubject\"/>\r\n            <PropertyRef Name=\"Path\" />\r\n            <PropertyRef Name=\"Write\" />\r\n            <PropertyRef Name=\"CreatedBy\" />\r\n            <PropertyRef Name=\"ModifiedBy\" />\r\n            <PropertyRef Name=\"Title\"/>\r\n        </ResultType>\r\n    </ResultTypes>\r\n</root>\r\n");
			return stringBuilder.ToString();
		}
	}

	private static string[] OperatorStrings => new string[10]
	{
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorContain),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorNotContain),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorEqual),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorNotEqual),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorLater),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorGreater),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorEarlier),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorLess),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorTrue),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_OperatorFalse)
	};

	private static string[] OperatorKeywordStrings => new string[10] { ":", ":", "=", "<>", ">=", ">", "<=", "<", ":", ":" };

	private static string[] OperatorKeywordsPrefixStrings => new string[10] { "", "-", "", "", "", "", "", "", "", "" };

	private static string[][] Operators
	{
		get
		{
			string[] operatorStrings = OperatorStrings;
			return new string[6][]
			{
				new string[4]
				{
					operatorStrings[0],
					operatorStrings[1],
					operatorStrings[2],
					operatorStrings[3]
				},
				new string[4]
				{
					operatorStrings[2],
					operatorStrings[3],
					operatorStrings[5],
					operatorStrings[7]
				},
				new string[4]
				{
					operatorStrings[2],
					operatorStrings[3],
					operatorStrings[5],
					operatorStrings[7]
				},
				new string[3]
				{
					operatorStrings[2],
					operatorStrings[6],
					operatorStrings[4]
				},
				new string[2]
				{
					operatorStrings[8],
					operatorStrings[9]
				},
				new string[4]
				{
					operatorStrings[0],
					operatorStrings[1],
					operatorStrings[2],
					operatorStrings[3]
				}
			};
		}
	}

	private static string[][] OperatorKeywords
	{
		get
		{
			string[] operatorKeywordStrings = OperatorKeywordStrings;
			return new string[6][]
			{
				new string[4]
				{
					operatorKeywordStrings[0],
					operatorKeywordStrings[1],
					operatorKeywordStrings[2],
					operatorKeywordStrings[3]
				},
				new string[4]
				{
					operatorKeywordStrings[2],
					operatorKeywordStrings[3],
					operatorKeywordStrings[5],
					operatorKeywordStrings[7]
				},
				new string[4]
				{
					operatorKeywordStrings[2],
					operatorKeywordStrings[3],
					operatorKeywordStrings[5],
					operatorKeywordStrings[7]
				},
				new string[3]
				{
					operatorKeywordStrings[2],
					operatorKeywordStrings[6],
					operatorKeywordStrings[4]
				},
				new string[2]
				{
					operatorKeywordStrings[8],
					operatorKeywordStrings[9]
				},
				new string[4]
				{
					operatorKeywordStrings[0],
					operatorKeywordStrings[1],
					operatorKeywordStrings[2],
					operatorKeywordStrings[3]
				}
			};
		}
	}

	private static string[][] OperatorKeywordsPrefix
	{
		get
		{
			string[] operatorKeywordsPrefixStrings = OperatorKeywordsPrefixStrings;
			return new string[6][]
			{
				new string[4]
				{
					operatorKeywordsPrefixStrings[0],
					operatorKeywordsPrefixStrings[1],
					operatorKeywordsPrefixStrings[2],
					operatorKeywordsPrefixStrings[3]
				},
				new string[4]
				{
					operatorKeywordsPrefixStrings[2],
					operatorKeywordsPrefixStrings[3],
					operatorKeywordsPrefixStrings[5],
					operatorKeywordsPrefixStrings[7]
				},
				new string[4]
				{
					operatorKeywordsPrefixStrings[2],
					operatorKeywordsPrefixStrings[3],
					operatorKeywordsPrefixStrings[5],
					operatorKeywordsPrefixStrings[7]
				},
				new string[3]
				{
					operatorKeywordsPrefixStrings[2],
					operatorKeywordsPrefixStrings[6],
					operatorKeywordsPrefixStrings[4]
				},
				new string[2]
				{
					operatorKeywordsPrefixStrings[8],
					operatorKeywordsPrefixStrings[9]
				},
				new string[4]
				{
					operatorKeywordsPrefixStrings[0],
					operatorKeywordsPrefixStrings[1],
					operatorKeywordsPrefixStrings[2],
					operatorKeywordsPrefixStrings[3]
				}
			};
		}
	}

	private static string[] LogicalOperators => new string[2]
	{
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_LogicalOperatorAnd),
		WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearch_LogicalOperatorOr)
	};

	private static string[] LogicalOperatorKeywordStrings => new string[2] { " AND ", " OR " };

	public static bool IsAllowedDataType(string DataType)
	{
		if (GetIDForDataType(DataType) >= 0)
		{
			return true;
		}
		return false;
	}

	public static int GetIDForDataType(string DataType)
	{
		if (!string.IsNullOrEmpty(DataType))
		{
			return DataType.ToLowerInvariant() switch
			{
				"text" => 0, 
				"integer" => 1, 
				"decimal" => 2, 
				"datetime" => 3, 
				"boolean" => 4, 
				"url" => 5, 
				_ => -1, 
			};
		}
		return -1;
	}

	public static bool IsBoolean(string DataType)
	{
		if (GetIDForDataType(DataType) == 4)
		{
			return true;
		}
		return false;
	}

	public static bool IsNumeric(string DataType)
	{
		int iDForDataType = GetIDForDataType(DataType);
		if (iDForDataType == 1 || iDForDataType == 2)
		{
			return true;
		}
		return false;
	}

	public static bool IsDateTime(string DataType)
	{
		int iDForDataType = GetIDForDataType(DataType);
		if (iDForDataType == 3)
		{
			return true;
		}
		return false;
	}

	public static bool IsText(string DataType)
	{
		if (GetIDForDataType(DataType) == 0)
		{
			return true;
		}
		return false;
	}

	public static StringCollection GetOperators(string DataType)
	{
		StringCollection stringCollection = new StringCollection();
		int num = -1;
		if ((num = GetIDForDataType(DataType)) >= 0)
		{
			for (int i = 0; i < Operators[num].Length; i++)
			{
				stringCollection.Add(Operators[num][i]);
			}
		}
		return stringCollection;
	}

	public static StringCollection GetLogicalOperators()
	{
		StringCollection stringCollection = new StringCollection();
		string[] logicalOperators = LogicalOperators;
		foreach (string value in logicalOperators)
		{
			stringCollection.Add(value);
		}
		return stringCollection;
	}

	public static bool IsOperatorBooleanOperator(string op)
	{
		string[] operatorStrings = OperatorStrings;
		if (string.Compare(op, operatorStrings[8], ignoreCase: true, CultureInfo.CurrentCulture) == 0 || string.Compare(op, operatorStrings[9], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return true;
		}
		return false;
	}

	public static string GetSQLLogicalOperatorByName(string op)
	{
		string[] logicalOperators = LogicalOperators;
		for (int i = 0; i < logicalOperators.Length; i++)
		{
			if (string.Compare(op, logicalOperators[i], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
			{
				return LogicalOperatorsNames[i];
			}
		}
		throw new Exception("Unknown logical operator: " + op);
	}

	public static string GetSQLOperatorForOperator(string op)
	{
		if (string.IsNullOrEmpty(op))
		{
			return string.Empty;
		}
		string[] operatorStrings = OperatorStrings;
		if (string.Compare(op, operatorStrings[0], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " like ";
		}
		if (string.Compare(op, operatorStrings[1], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " not like ";
		}
		if (string.Compare(op, operatorStrings[2], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " = ";
		}
		if (string.Compare(op, operatorStrings[3], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " <> ";
		}
		if (string.Compare(op, operatorStrings[4], ignoreCase: true, CultureInfo.CurrentCulture) == 0 || string.Compare(op, operatorStrings[5], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " > ";
		}
		if (string.Compare(op, operatorStrings[6], ignoreCase: true, CultureInfo.CurrentCulture) == 0 || string.Compare(op, operatorStrings[7], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " < ";
		}
		if (string.Compare(op, operatorStrings[8], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " = true ";
		}
		if (string.Compare(op, operatorStrings[9], ignoreCase: true, CultureInfo.CurrentCulture) == 0)
		{
			return " = false ";
		}
		return string.Empty;
	}

	internal static void AssignToMatrixMemberInScript(StringBuilder script, string arrayName, int i, int k, object value)
	{
		script.Append(arrayName);
		script.Append('[');
		script.Append(i);
		script.Append(']');
		if (k >= 0)
		{
			script.Append('[');
			script.Append(k);
			script.Append(']');
		}
		script.Append(" = ");
		if (value is string text)
		{
			script.Append('\'');
			script.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
			script.Append('\'');
		}
		else
		{
			script.Append(value);
		}
		script.Append(";\n");
	}

	internal static void AssignToArrayMemberInScript(StringBuilder script, string arrayName, int i, object value)
	{
		AssignToMatrixMemberInScript(script, arrayName, i, -1, value);
	}

	public static string GetScript()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("var arrDTOps = new Array();\n");
		stringBuilder.Append("var arrDTOpsStr = new Array();\n");
		stringBuilder.Append("var arrDTOpsStrPrefix = new Array();\n");
		for (int i = 0; i < DataTypes.Length; i++)
		{
			stringBuilder.Append("arrDTOps[");
			stringBuilder.Append(i);
			stringBuilder.Append("] = new Array();\n");
			stringBuilder.Append("arrDTOpsStr[");
			stringBuilder.Append(i);
			stringBuilder.Append("] = new Array();\n");
			stringBuilder.Append("arrDTOpsStrPrefix[");
			stringBuilder.Append(i);
			stringBuilder.Append("] = new Array();\n");
			for (int j = 0; j < Operators[i].Length; j++)
			{
				AssignToMatrixMemberInScript(stringBuilder, "arrDTOps", i, j, Operators[i][j]);
				AssignToMatrixMemberInScript(stringBuilder, "arrDTOpsStr", i, j, OperatorKeywords[i][j]);
				AssignToMatrixMemberInScript(stringBuilder, "arrDTOpsStrPrefix", i, j, OperatorKeywordsPrefix[i][j]);
			}
		}
		stringBuilder.Append("var arrAndOrKeywords = new Array();\n");
		for (int k = 0; k < LogicalOperatorKeywordStrings.Length; k++)
		{
			stringBuilder.Append("arrAndOrKeywords[");
			stringBuilder.Append(k);
			stringBuilder.Append("] = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(LogicalOperatorKeywordStrings[k]));
			stringBuilder.Append("';\n");
		}
		stringBuilder.Append("var emptyQueryMessage = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.AdvancedSearchBox_ErrorMessage_EmptyQuery)));
		stringBuilder.Append("';\n");
		return stringBuilder.ToString();
	}
}
