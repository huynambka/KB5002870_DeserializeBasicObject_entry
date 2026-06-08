using System;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.ContentProcessing.Operators;

[Operator("ContentEnrichmentClient")]
[Serializable]
public class ContentEnrichmentClientOperator : TypedOperatorBase<ContentEnrichmentClientOperator>
{
	private const int DefaultTimeout = 5000;

	private const int DefaultMaxFieldSize = 2048;

	private const int DefaultMaxRecordSize = 8196;

	private const int DefaultMaxRawDataSize = 8196;

	private static Schema CachedSchema = null;

	private static DateTime CachedSchemaChangeTime = DateTime.MinValue;

	private static readonly object SchemaLock = new object();

	internal Dictionary<string, ITypeDescriptor> PropertiesInBucket { get; set; }

	[Property(Name = "overrideConfiguration")]
	public bool OverrideConfiguration { get; set; }

	[Property(Name = "managedPropertyBucket")]
	public string ManagedPropertyBucket { get; set; }

	[Property(Name = "rawDataField")]
	public string RawDataField { get; set; }

	[Property(Name = "debugMode")]
	public bool DebugMode { get; set; }

	[Property(Name = "sendRawData")]
	public bool SendRawData { get; set; }

	[Property(Name = "endpoint")]
	public string Endpoint { get; set; }

	[Property(Name = "timeout")]
	public int Timeout { get; set; }

	[Property(Name = "maxFieldSize")]
	public int MaxFieldSize { get; set; }

	[Property(Name = "maxRecordSize")]
	public int MaxRecordSize { get; set; }

	[Property(Name = "maxRawDataSize")]
	public int MaxRawDataSize { get; set; }

	[Property(Name = "Trigger")]
	public string Trigger { get; set; }

	[Property(Name = "hiddenFields")]
	public List<string> HiddenFields { get; set; }

	[Property(Name = "readOnlyFields")]
	public List<string> ReadOnlyFields { get; set; }

	[Property(Name = "failureMode")]
	public FailureMode FailureMode { get; set; }

	[Property(Name = "inputFields")]
	public List<string> InputFields { get; set; }

	[Property(Name = "outputFields")]
	public List<string> OutputFields { get; set; }

	public ManagedPropertyCollection ManagedProperties { get; set; }

	public ContentEnrichmentClientOperator()
	{
		OverrideConfiguration = false;
		DebugMode = false;
		MaxFieldSize = 2048;
		MaxRecordSize = 8196;
		MaxRawDataSize = 8196;
		Timeout = 5000;
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		status.SetSingleOutput(base.SingleInput.RecordSetType);
		if (OverrideConfiguration)
		{
			return;
		}
		SearchServiceApplication searchServiceApplication = GetSearchServiceApplication();
		Endpoint = searchServiceApplication.ContentProcessingEnrichmentServiceEndpoint;
		if (string.IsNullOrEmpty(Endpoint))
		{
			return;
		}
		Timeout = searchServiceApplication.ContentProcessingEnrichmentServiceTimeout;
		FailureMode = searchServiceApplication.ContentProcessingEnrichmentServiceFailureMode;
		SendRawData = searchServiceApplication.ContentProcessingEnrichmentServiceSendRawData;
		MaxRawDataSize = searchServiceApplication.ContentProcessingEnrichmentServiceMaxRawDataSize;
		if (SendRawData && !string.IsNullOrEmpty(RawDataField) && !ValidationUtils.ValidateTypedInputFieldExistence(status, RawDataField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, inputEdges))
		{
			status.AddError("The configured field does not exist in the record schema, or does not have the correct type.", "RawDataField");
		}
		ManagedPropertyCollection managedPropertyCollection = (ManagedProperties = GetManagedProperties(searchServiceApplication));
		DebugMode = searchServiceApplication.ContentProcessingEnrichmentServiceDebugMode;
		if (DebugMode)
		{
			InputFields = new List<string>();
			{
				foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)base.SingleInput.RecordSetType.RecordType)
				{
					if (managedPropertyCollection.Contains(item.Name) && !ContentEnrichmentConfiguration.HiddenFields.Contains(item.Name))
					{
						InputFields.Add(item.Name);
					}
				}
				return;
			}
		}
		Trigger = searchServiceApplication.ContentProcessingEnrichmentServiceTrigger;
		if (!string.IsNullOrEmpty(Trigger))
		{
			PropertiesInBucket = new Dictionary<string, ITypeDescriptor>();
			IRecordTypeDescriptor recordType = base.SingleInput.RecordSetType.RecordType;
			int num = recordType.Position(ManagedPropertyBucket);
			foreach (ManagedProperty item2 in managedPropertyCollection)
			{
				string key = item2.Name;
				ITypeDescriptor evaluationType = GetEvaluationType(item2);
				if (!recordType.Contains(item2.Name))
				{
					PropertiesInBucket.Add(key, evaluationType);
				}
			}
			try
			{
				EvaluatorFunctionBinder.BindPredicate(Trigger, recordType, (IEvaluationContext)null, ContentEnrichmentConfiguration.AllowedFunctions, PropertiesInBucket, num);
			}
			catch (Exception)
			{
				status.AddError("Failed to validate Trigger expression.");
			}
		}
		InputFields = searchServiceApplication.ContentProcessingEnrichmentServiceInputFields;
		OutputFields = searchServiceApplication.ContentProcessingEnrichmentServiceOutputFields;
		if ((InputFields == null || InputFields.Count == 0) && !SendRawData)
		{
			status.AddError("InputFields was empty.");
			return;
		}
		if (OutputFields != null)
		{
			foreach (string outputField in OutputFields)
			{
				if (!managedPropertyCollection.Contains(outputField))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "The managed property {0}, which was specified as an output of the service, did not exist in the schema", new object[1] { outputField });
					status.AddError(message);
					return;
				}
			}
		}
		if (InputFields == null)
		{
			return;
		}
		foreach (string inputField in InputFields)
		{
			if (!managedPropertyCollection.Contains(inputField))
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "The managed property {0}, which was specified as an input of the service, did not exist in the schema", new object[1] { inputField });
				status.AddError(message2);
				break;
			}
		}
	}

	private static ManagedPropertyCollection GetManagedProperties(SearchServiceApplication searchApp)
	{
		lock (SchemaLock)
		{
			if (CachedSchema == null)
			{
				CachedSchema = new Schema(searchApp.CreateSchemaDatabase, searchApp, includeHiddenproperties: false, new SearchObjectOwner(SearchObjectLevel.Ssa), skipPropertyAccessControl: true);
				CachedSchemaChangeTime = CachedSchema.LastChangeTime;
				ULS.SendTraceTag(17909701u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Created content enrichment schema cache with change time {0}", new object[1] { CachedSchemaChangeTime });
			}
			else
			{
				DateTime lastChangeTime;
				try
				{
					lastChangeTime = CachedSchema.LastChangeTime;
				}
				catch (DatabaseException ex)
				{
					ULS.SendTraceTag(17909702u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Failed to query last change time for schema, resetting: {0}", new object[1] { ex });
					CachedSchema = null;
					CachedSchemaChangeTime = DateTime.MinValue;
					throw;
				}
				if (lastChangeTime > CachedSchemaChangeTime)
				{
					ULS.SendTraceTag(17909703u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Content enrichment schema cache expired, resetting. Last change time = {0}, Cached time = {1}", new object[2] { lastChangeTime, CachedSchemaChangeTime });
					CachedSchema.ResetManagedProperties();
					CachedSchemaChangeTime = lastChangeTime;
				}
			}
			return CachedSchema.AllManagedProperties;
		}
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
		catch (FaultException<SearchServiceApplicationFault>)
		{
			return null;
		}
	}

	private static ITypeDescriptor GetEvaluationType(ManagedProperty property)
	{
		ITypeDescriptor val;
		switch (property.ManagedType)
		{
		case ManagedDataType.Integer:
			val = (ITypeDescriptor)(object)BuiltInTypes.Int64Type;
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

	private static SearchServiceApplication GetSearchServiceApplication()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplication searchServiceApplication = SsaUtil.GetSearchServiceApplication(CtsSharePointOperatorSource.LocalNode);
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			throw new EvaluationException("Unable to locate Search Service Application");
		}
		return searchServiceApplication;
	}
}
