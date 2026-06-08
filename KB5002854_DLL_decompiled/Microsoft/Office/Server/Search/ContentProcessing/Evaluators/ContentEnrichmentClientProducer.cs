using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.Types;
using Microsoft.Ceres.ContentEngine.Util.Exceptions;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators.Expressions;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.Office.Server.Search.ContentProcessing.Evaluators.ContentEnrichment;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;
using Microsoft.Office.Server.Search.ContentProcessingEnrichment;
using Microsoft.Office.Server.Search.ContentProcessingEnrichment.PropertyTypes;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

internal class ContentEnrichmentClientProducer : SingleOutputProducer<ContentEnrichmentClientOperator>
{
	private readonly ContentEnrichmentClientOperator op;

	private readonly IEvaluationContext context;

	private readonly IRecordSetTypeDescriptor typeDesc;

	private IUpdateableRecord holder;

	private bool isNoop;

	private bool safeToPassOnRecord;

	private Item holderItem;

	private List<AbstractProperty> itemPropertiesHolder;

	private IUpdateableBucketField managedBucketHolder;

	private Action updateActions;

	private Trigger trigger;

	private List<string> inputFields;

	private List<string> outputFields;

	private WebserviceClient client;

	private int maxItemSizeBytes;

	private int maxRawDataSizeBytes;

	private IBlobField rawDataField;

	internal ContentEnrichmentClientProducer(ContentEnrichmentClientOperator contentEnrichmentClientOperator, IRecordSetTypeDescriptor typeDescriptor, IEvaluationContext ctx)
	{
		op = contentEnrichmentClientOperator;
		typeDesc = typeDescriptor;
		context = ctx;
	}

	protected override void ReleaseManagedResources()
	{
		if (client != null)
		{
			client.Dispose();
		}
		((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).ReleaseManagedResources();
	}

	protected override void Initialize()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).OutputProperties = new RecordSetProperties(((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).OutputType, (IRecord)(object)holder, val);
		if (((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).InputProperties.ReusesRecords)
		{
			safeToPassOnRecord = true;
		}
		if (string.IsNullOrEmpty(op.Endpoint))
		{
			isNoop = true;
			return;
		}
		maxItemSizeBytes = op.MaxRecordSize * 1024;
		maxRawDataSizeBytes = op.MaxRawDataSize * 1024;
		inputFields = op.InputFields;
		outputFields = op.OutputFields;
		itemPropertiesHolder = new List<AbstractProperty>(op.InputFields.Count);
		ref IUpdateableBucketField reference = ref managedBucketHolder;
		IUpdateableField obj = holder[op.ManagedPropertyBucket];
		reference = (IUpdateableBucketField)(object)((obj is IUpdateableBucketField) ? obj : null);
		if (op.SendRawData)
		{
			ref IBlobField reference2 = ref rawDataField;
			IUpdateableField obj2 = holder[op.RawDataField];
			reference2 = (IBlobField)(object)((obj2 is IBlobField) ? obj2 : null);
		}
		if (!string.IsNullOrEmpty(op.Trigger))
		{
			trigger = new Trigger(op.Trigger, ((RecordProducerBase<ContentEnrichmentClientOperator>)(object)this).OutputType.RecordType, op.ManagedPropertyBucket, op.PropertiesInBucket);
			if (!trigger.ParseTrigger(context))
			{
				HandleError(3204, new ParseException());
			}
		}
		client = new WebserviceClient(op.Endpoint, op.Timeout, maxItemSizeBytes);
		Item val2 = new Item();
		val2.ItemProperties = itemPropertiesHolder;
		holderItem = val2;
	}

	private void SetSafeRecord(IRecord record)
	{
		if (safeToPassOnRecord)
		{
			base.SetNextRecord(record);
			return;
		}
		holder.UpdateFrom(record);
		base.SetNextRecord((IRecord)(object)holder);
	}

	public override void ProcessRecord(IRecord record)
	{
		if (isNoop)
		{
			SetSafeRecord(record);
			return;
		}
		if (trigger != null && !trigger.Execute(record))
		{
			SetSafeRecord(record);
			return;
		}
		holder.UpdateFrom(record);
		itemPropertiesHolder.Clear();
		holderItem.RawData = null;
		try
		{
			PopulatePayload(itemPropertiesHolder, holderItem);
		}
		catch (Exception innerException)
		{
			HandleError(3205, innerException);
			base.SetNextRecord((IRecord)(object)holder);
			return;
		}
		ProcessedItem item;
		try
		{
			item = client.Call(holderItem);
		}
		catch (TimeoutException innerException2)
		{
			HandleError(3201, innerException2);
			base.SetNextRecord((IRecord)(object)holder);
			return;
		}
		catch (Exception innerException3)
		{
			HandleError(3206, innerException3);
			base.SetNextRecord((IRecord)(object)holder);
			return;
		}
		if (op.DebugMode)
		{
			base.SetNextRecord((IRecord)(object)holder);
			return;
		}
		try
		{
			StoreResult(item);
		}
		catch (Exception innerException4)
		{
			HandleError(3208, innerException4);
			holder.UpdateFrom(record);
		}
		base.SetNextRecord((IRecord)(object)holder);
	}

	private void StoreResult(ProcessedItem item)
	{
		updateActions = null;
		if (item == null)
		{
			if (context.Logger.IsFinest())
			{
				context.Logger.Finest("The external ContentProcessingService returned an empty reply.", new object[0]);
			}
			return;
		}
		if (item.ErrorCode > 0)
		{
			HandleError(3200, null, item.ErrorCode.ToString());
			return;
		}
		if (item.ItemProperties == null)
		{
			if (context.Logger.IsFinest())
			{
				context.Logger.Finest("The external ContentProcessingService returned an empty Item.", new object[0]);
			}
			return;
		}
		ManagedPropertyCollection managedProperties = op.ManagedProperties;
		IUpdateableListField<ManagedProperty> val = (IUpdateableListField<ManagedProperty>)(object)holder["ManagedPropertiesInfo"];
		Dictionary<string, ManagedProperty> dictionary = new Dictionary<string, ManagedProperty>();
		foreach (ManagedProperty item2 in val.List)
		{
			dictionary[item2.Name] = item2;
		}
		foreach (AbstractProperty item3 in item.ItemProperties.Where((AbstractProperty prop) => prop.Name != null))
		{
			if (!outputFields.Contains(item3.Name))
			{
				HandleError(3207, null, item3.Name);
				return;
			}
			if (!SetValue(item3))
			{
				return;
			}
			if (!dictionary.ContainsKey(item3.Name) && managedProperties.managedPropertiesDictionary.ContainsKey(item3.Name))
			{
				ManagedProperty admManagedProperty = managedProperties.managedPropertiesDictionary[item3.Name];
				ManagedProperty val2 = MapAdmManagedPropertyToCeresManagedProperty(admManagedProperty);
				val.Add(val2);
			}
		}
		val.Sort();
		if (updateActions != null)
		{
			updateActions();
		}
		else if (context.Logger.IsFinest())
		{
			context.Logger.Finest("Nothing to store from the ContentProcessingService", new object[0]);
		}
	}

	private ManagedProperty MapAdmManagedPropertyToCeresManagedProperty(ManagedProperty admManagedProperty)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		ManagedPropertyDataType val = (ManagedPropertyDataType)(admManagedProperty.managedType switch
		{
			ManagedDataType.Unsupported => 0, 
			ManagedDataType.Text => 1, 
			ManagedDataType.Integer => 2, 
			ManagedDataType.Double => 3, 
			ManagedDataType.Decimal => 4, 
			ManagedDataType.DateTime => 5, 
			ManagedDataType.YesNo => 6, 
			ManagedDataType.Binary => 7, 
			_ => 0, 
		});
		return new ManagedProperty(admManagedProperty.name, val, admManagedProperty.maxIndexedStringChars, admManagedProperty.maxRetrievedChars, 0, admManagedProperty.decimalPlaces, admManagedProperty.queryable, admManagedProperty.sortable, admManagedProperty.refinable, admManagedProperty.retrievable, admManagedProperty.searchable, admManagedProperty.hasMultipleValues, admManagedProperty.noWordBreaker, admManagedProperty.languageNeutralWordBreaker, admManagedProperty.tokenNormalization, admManagedProperty.schemaId, false);
	}

	private bool SetValue(AbstractProperty property)
	{
		int position = typeDesc.RecordType.Position(property.Name);
		if (position >= 0)
		{
			ITypeDescriptor type = typeDesc.RecordType[position].Type;
			if (!TypeConversions.IsCompatible(type, property))
			{
				HandleError(3203, null, property.Name, ((object)property).GetType().ToString(), TypeConversions.GetPropertyType(type).ToString());
				return false;
			}
			updateActions = (Action)Delegate.Combine(updateActions, (Action)delegate
			{
				holder[position].Value = property.ObjectValue;
			});
		}
		int num = ((IBucketField)managedBucketHolder).Position(property.Name);
		if (num < 0)
		{
			Tuple<ITypeDescriptor, IField> newField = TypeConversions.PropertyToField(property);
			if (newField != null)
			{
				updateActions = (Action)Delegate.Combine(updateActions, (Action)delegate
				{
					managedBucketHolder.AddField(property.Name, newField.Item2, newField.Item1);
				});
				return true;
			}
			return false;
		}
		IUpdateableField duplicateBucketField = ((IBucketField)managedBucketHolder)[num].Duplicate();
		ITypeDescriptor bucketFieldDescriptor = managedBucketHolder.BucketValue[num].Key.Type;
		if (TypeConversions.IsCompatible(bucketFieldDescriptor, property))
		{
			duplicateBucketField.Value = property.ObjectValue;
			updateActions = (Action)Delegate.Combine(updateActions, (Action)delegate
			{
				managedBucketHolder.SetImmutableField(property.Name, (IField)(object)duplicateBucketField, bucketFieldDescriptor);
			});
			return true;
		}
		HandleError(3203, null, property.Name, ((object)property).GetType().ToString(), TypeConversions.GetPropertyType(bucketFieldDescriptor).ToString());
		return false;
	}

	private void PopulatePayload(List<AbstractProperty> itemProperties, Item item)
	{
		long num = 0L;
		foreach (string inputField in inputFields)
		{
			int num2 = typeDesc.RecordType.Position(inputField);
			if (num2 >= 0)
			{
				IUpdateableField val = holder[num2];
				if (!Fields.IsNull((IField)(object)val))
				{
					AbstractProperty val2 = TypeConversions.FieldToProperty(typeDesc.RecordType[num2].Type, (IField)(object)holder[num2], inputField);
					if (val2 != null)
					{
						num += ((ISizeEstimable)val).SizeEstimate;
						itemProperties.Add(val2);
					}
				}
				continue;
			}
			int num3 = ((IBucketField)managedBucketHolder).Position(inputField);
			if (num3 < 0)
			{
				continue;
			}
			IField val3 = ((IBucketField)managedBucketHolder)[num3];
			if (!Fields.IsNull(val3))
			{
				AbstractProperty val4 = TypeConversions.FieldToProperty(managedBucketHolder.BucketValue[num3].Key.Type, ((IBucketField)managedBucketHolder)[num3], inputField);
				if (val4 != null)
				{
					num += ((ISizeEstimable)val3).SizeEstimate;
					itemProperties.Add(val4);
				}
			}
		}
		if (op.DebugMode)
		{
			foreach (KeyValuePair<FieldOccurrence, IField> item2 in managedBucketHolder.BucketValue)
			{
				if (!ContentEnrichmentConfiguration.HiddenFields.Contains(item2.Key.Name) && !Fields.IsNull(item2.Value))
				{
					AbstractProperty val5 = TypeConversions.FieldToProperty(item2.Key.Type, item2.Value, item2.Key.Name);
					if (val5 != null)
					{
						itemProperties.Add(val5);
					}
				}
			}
		}
		else if (num >= maxItemSizeBytes)
		{
			throw new ArgumentOutOfRangeException("itemProperties");
		}
		if (op.SendRawData && !Fields.IsNull((IField)(object)rawDataField) && rawDataField.Length() <= maxRawDataSizeBytes)
		{
			item.RawData = rawDataField.BlobValue;
		}
	}

	private void HandleError(int errorCode, Exception innerException, params string[] parameters)
	{
		Exception ex = CtsProcessingErrors.CreateError(errorCode, innerException, (object[])parameters);
		if (op.FailureMode == FailureMode.Error)
		{
			context.Logger.ErrorE((object)"ContentProcessingEnrichmentClientEvaluator", ex);
			throw ex;
		}
		context.Logger.WarningE((object)"ContentProcessingEnrichmentClientEvaluator", ex);
	}
}
