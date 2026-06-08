using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions;
using Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.ContentProcessing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContentEnrichmentConfiguration
{
	internal const int DefaultTimeout = 5000;

	internal const int DefaultMaxRawDataSize = 5120;

	internal const int MaxTimeout = 30000;

	internal const int MinTimeout = 100;

	private const FailureMode DefaultFailureMode = FailureMode.Error;

	private const bool DefaultDebugMode = false;

	private const bool DefaultSendRawData = false;

	internal static readonly List<string> HiddenFields = new List<string> { "docaclms", "docaclsp", "docacl", "docaclmeta", "docaclgrantaccesstoall" };

	internal static readonly Dictionary<Type, List<string>> AllowedFunctions = new Dictionary<Type, List<string>>
	{
		{
			typeof(CollectionFunctions),
			new List<string> { "Count", "DictionaryCount", "Item", "ListContains" }
		},
		{
			typeof(ConversionFunctions),
			new List<string> { "ToString" }
		},
		{
			typeof(DateFunctions),
			new List<string>
			{
				"Now", "ToDate", "Quarter", "Month", "Day", "Year", "DayOfYear", "DayOfWeek", "IsInsideRange", "GetDatePart",
				"GetDateDiff", "MilliSecond", "Second", "Minute", "Hour"
			}
		},
		{
			typeof(FileFunctions),
			new List<string> { "FileName", "Extension" }
		},
		{
			typeof(GeneralFunctions),
			new List<string> { "IsNull", "IsDate", "IfThenElse" }
		},
		{
			typeof(MathFunctions),
			new List<string> { "Sqrt", "Ceiling", "Floor" }
		},
		{
			typeof(StringFunctions),
			new List<string>
			{
				"IsNullOrEmpty", "ToLower", "Length", "StartsWith", "EndsWith", "Substring", "IndexOf", "LastIndexOf", "Contains", "Trim",
				"IsMatch", "Match", "Matches", "IndexOfRegex"
			}
		}
	};

	public string Endpoint { get; set; }

	public int Timeout { get; set; }

	public FailureMode FailureMode { get; set; }

	public List<string> InputProperties { get; set; }

	public List<string> OutputProperties { get; set; }

	public string Trigger { get; set; }

	public bool DebugMode { get; set; }

	public bool SendRawData { get; set; }

	public int MaxRawDataSize { get; set; }

	internal ContentEnrichmentConfiguration(string endPoint, int timeout, FailureMode failureMode, List<string> inputProperties, List<string> outputProperties, string trigger, bool debugMode, bool sendRawData, int maxRawDataSize)
	{
		Endpoint = endPoint;
		Timeout = timeout;
		FailureMode = failureMode;
		InputProperties = inputProperties;
		OutputProperties = outputProperties;
		Trigger = trigger;
		DebugMode = debugMode;
		SendRawData = sendRawData;
		MaxRawDataSize = maxRawDataSize;
	}

	internal ContentEnrichmentConfiguration()
	{
		Timeout = 5000;
		MaxRawDataSize = 5120;
		FailureMode = FailureMode.Error;
		DebugMode = false;
		SendRawData = false;
		InputProperties = new List<string>();
		OutputProperties = new List<string>();
	}

	public bool ValidateMaxRawDataSize()
	{
		return MaxRawDataSize > 0;
	}

	internal bool ValidateTrigger(SearchServiceApplication searchServiceApplication)
	{
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.Ssa);
		ManagedPropertyInfoCollection managedProperties = searchServiceApplication.GetManagedProperties(null, 0, owner);
		RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
		val.AddField("PropertiesBucket", (ITypeDescriptor)(object)BuiltInTypes.BucketType, true);
		Dictionary<string, ITypeDescriptor> dictionary = new Dictionary<string, ITypeDescriptor>();
		foreach (ManagedPropertyInfo item in managedProperties)
		{
			string name = item.Name;
			ITypeDescriptor evaluationType = GetEvaluationType(item);
			if (evaluationType != null)
			{
				if (Fields.IsValidFieldName(name))
				{
					val.AddField(name, evaluationType, true);
				}
				else
				{
					dictionary.Add(name, evaluationType);
				}
			}
		}
		IRecordTypeDescriptor val2 = val.Build();
		int bucketIndex = val2.Position("PropertiesBucket");
		List<string> identifiers;
		try
		{
			identifiers = FunctionBinder.GetIdentifiers(Trigger, typeof(bool?), val2, dictionary, bucketIndex);
		}
		catch (Exception)
		{
			return false;
		}
		if (!FunctionBinder.ValidateExpression(Trigger, typeof(bool?), AllowedFunctions, val2, dictionary, bucketIndex))
		{
			return false;
		}
		foreach (string item2 in identifiers)
		{
			ManagedPropertyInfo managedProperty = GetManagedProperty(item2, searchServiceApplication);
			if (managedProperty == null)
			{
				return false;
			}
			if (HiddenFields.Contains(item2.ToLower()))
			{
				return false;
			}
		}
		return true;
	}

	internal bool ValidateInputProperties(SearchServiceApplication searchServiceApplication)
	{
		if (InputProperties == null || InputProperties.Count == 0)
		{
			return false;
		}
		foreach (string inputProperty in InputProperties)
		{
			if (HiddenFields.Contains(inputProperty.ToLower()))
			{
				return false;
			}
			ManagedPropertyInfo managedProperty = GetManagedProperty(inputProperty, searchServiceApplication);
			if (managedProperty == null)
			{
				return false;
			}
		}
		return true;
	}

	internal bool ValidateOutputProperties(SearchServiceApplication searchServiceApplication)
	{
		foreach (string outputProperty in OutputProperties)
		{
			if (HiddenFields.Contains(outputProperty.ToLower()))
			{
				return false;
			}
			ManagedPropertyInfo managedProperty = GetManagedProperty(outputProperty, searchServiceApplication);
			if (managedProperty == null)
			{
				return false;
			}
			if (managedProperty.IsReadOnly || managedProperty.DeleteDisallowed || managedProperty.MappingDisallowed)
			{
				return false;
			}
		}
		return true;
	}

	private static ManagedPropertyInfo GetManagedProperty(string name, SearchServiceApplication searchApp)
	{
		SearchObjectOwner owner = new SearchObjectOwner(SearchObjectLevel.Ssa);
		try
		{
			return searchApp.GetManagedProperty(name, owner);
		}
		catch (ObjectNotFoundException)
		{
			return null;
		}
	}

	private static ITypeDescriptor GetEvaluationType(ManagedPropertyInfo property)
	{
		ITypeDescriptor val;
		switch (property.ManagedType)
		{
		case ManagedDataType.Integer:
			val = (ITypeDescriptor)(object)BuiltInTypes.Int32Type;
			break;
		case ManagedDataType.Binary:
			val = (ITypeDescriptor)(object)BuiltInTypes.BlobType;
			break;
		case ManagedDataType.DateTime:
			val = (ITypeDescriptor)(object)BuiltInTypes.DateTimeType;
			break;
		case ManagedDataType.Decimal:
			val = (ITypeDescriptor)(object)BuiltInTypes.DecimalType;
			break;
		case ManagedDataType.Double:
			val = (ITypeDescriptor)(object)BuiltInTypes.DoubleType;
			break;
		case ManagedDataType.Text:
			val = (ITypeDescriptor)(object)BuiltInTypes.StringType;
			break;
		case ManagedDataType.YesNo:
			val = (ITypeDescriptor)(object)BuiltInTypes.BooleanType;
			break;
		default:
			return null;
		}
		if (!property.HasMultipleValues)
		{
			return val;
		}
		return (ITypeDescriptor)(object)BuiltInTypes.ListType(val);
	}
}
