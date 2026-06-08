using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.BuiltInFields;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.Security;

internal class SecurityTrimmerPostProducer : TransformationBasedProducer<SecurityTrimmerPostOperator>
{
	private Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod;

	private static string componentName = typeof(SecurityTrimmerPostProducer).FullName;

	private SecurityTrimmerSetup.TrimmerData[] trimmers;

	private IUpdateableRecord holder;

	private int outputFieldPos;

	private int searchAppIdFieldPos;

	private int resultTableFieldPos;

	public SecurityTrimmerPostProducer()
	{
		ssaFactoryMethod = SecurityTrimmerSetup.SsaAccessorCreator;
	}

	public SecurityTrimmerPostProducer(Func<Guid, ISearchServiceApplicationAccessor> ssaFactoryMethod)
	{
		this.ssaFactoryMethod = ssaFactoryMethod;
	}

	public override void ProcessRecordCore(IRecord record)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append("CurrentPrincipal: '");
			try
			{
				stringBuilder.Append(Thread.CurrentPrincipal.Identity.Name);
			}
			catch (Exception ex)
			{
				stringBuilder.Append("(failed: " + ex.Message + ")");
			}
			stringBuilder.Append("' CorrelationId: '").Append(ULS.CorrelationGetVisibleID()).Append("'");
			ULS.SendTraceTag(2199775u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + stringBuilder.ToString());
		}
		PopulateFields(record);
		Guid arg = Guid.Empty;
		IGuidField val = (IGuidField)((IFieldTuple)record)[searchAppIdFieldPos];
		if (val != null && !((IField)val).IsNull())
		{
			arg = val.GuidValue.GetValueOrDefault(Guid.Empty);
		}
		else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199776u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : SearchApp field not found");
		}
		if (outputFieldPos >= 0 && resultTableFieldPos >= 0)
		{
			ISearchServiceApplicationAccessor ssaAccessor = ssaFactoryMethod(arg);
			trimmers = SecurityTrimmerSetup.SetupTrimmers(setupPreTrimmers: false, ssaAccessor);
			if (trimmers != null)
			{
				ResultTableCollection inputResultTableCollection;
				IDictionary<string, object> sessionProperties;
				IIdentity userIdentity = SetupTrimForQuery(record, out inputResultTableCollection, out sessionProperties);
				if (inputResultTableCollection != null)
				{
					int count = inputResultTableCollection.Count;
					List<string> documentUrls = new List<string>(count);
					List<string> documentAcls = new List<string>(count);
					List<long> list = new List<long>(count);
					FillInUrlsAndAcls(documentUrls, documentAcls, list, inputResultTableCollection);
					BitArray output = InvokeTrimmers(userIdentity, documentUrls, documentAcls, list, sessionProperties);
					SetOutput(output);
				}
				else
				{
					ULS.SendTraceTag(2199777u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Did not find the result with field name " + ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.ResultTableCollectionFieldName);
				}
			}
			else if (((IFieldTuple)record)[outputFieldPos] != null)
			{
				holder[outputFieldPos].UpdateForOutput(((IFieldTuple)record)[outputFieldPos]);
			}
		}
		else
		{
			ULS.SendTraceTag(2199778u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Did not find any of the output or input fields");
		}
		SetMetaAndNextRecord(record);
	}

	protected override void Initialize(TransformationHandler handler)
	{
		IRecordImplDescriptor val = RecordImplDescriptors.StandardImplementation(((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).OutputType.RecordType);
		holder = val.CreateUpdatableRecord();
		outputFieldPos = ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.OutputFieldName);
		searchAppIdFieldPos = ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.SearchApplicationIdFieldName);
		resultTableFieldPos = ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.ResultTableCollectionFieldName);
		trimmers = null;
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2199779u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)200, componentName + " : Field position initialize: output={0}, searchapp={1}, resulttable={2}", new object[3] { outputFieldPos, searchAppIdFieldPos, resultTableFieldPos });
		}
	}

	private void SetMetaAndNextRecord(IRecord r)
	{
		holder.Metadata.UpdateFrom(r.Metadata);
		((SingleOutputProducer<SecurityTrimmerPostOperator>)(object)this).SetNextRecord((IRecord)(object)holder);
	}

	private void PopulateFields(IRecord r)
	{
		for (int i = 0; i < ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).OutputType.RecordType.Count; i++)
		{
			if (i != outputFieldPos && ((IFieldTuple)r)[i] != null)
			{
				holder[i].UpdateForOutput(((IFieldTuple)r)[i]);
			}
		}
	}

	private IIdentity SetupTrimForQuery(IRecord record, out ResultTableCollection inputResultTableCollection, out IDictionary<string, object> sessionProperties)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		IIdentity identity = Thread.CurrentPrincipal.Identity;
		sessionProperties = null;
		PagingCookie pagingCookie = PagingCookieCache.Instance.PagingCookie;
		if (pagingCookie != null)
		{
			sessionProperties = pagingCookie.SessionProperties;
		}
		inputResultTableCollection = null;
		IUpdateableResultTableCollectionField updateableResultTableCollectionField = (IUpdateableResultTableCollectionField)((IFieldTuple)record)[resultTableFieldPos];
		if (updateableResultTableCollectionField != null)
		{
			inputResultTableCollection = updateableResultTableCollectionField.ResultTableCollectionValue;
		}
		return identity;
	}

	private void FillInUrlsAndAcls(List<string> documentUrls, List<string> documentAcls, List<long> trimmerIds, ResultTableCollection inputResultTableCollection)
	{
		ResultTable val = inputResultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
		foreach (DataRow resultRow in val.ResultRows)
		{
			string item = string.Empty;
			if (resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName] == null || resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName] is DBNull)
			{
				ULS.SendTraceTag(2888600u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Result does not contain field needed for trimming: {0}", new object[1] { ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName });
			}
			else if (!(resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName] is string))
			{
				ULS.SendTraceTag(2888601u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Failed to get document crawl URL: {0} Value in result table was of type {1}, expected String.", new object[2]
				{
					((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName,
					resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName].GetType().ToString()
				});
			}
			else
			{
				item = (string)resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocUrlFieldName];
			}
			string item2 = string.Empty;
			if (resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName] == null || resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName] is DBNull)
			{
				ULS.SendTraceTag(2888602u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Result does not contain field optional for trimming: {0}", new object[1] { ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName });
			}
			else if (!(resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName] is string))
			{
				ULS.SendTraceTag(2888603u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Failed to docaclmeta field: {0} Value in result table was of type {1}, expected String.", new object[2]
				{
					((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName,
					resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName].GetType().ToString()
				});
			}
			else
			{
				item2 = (string)resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.DocAclMetaFieldName];
			}
			long item3 = -1L;
			if (resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName] == null || resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName] is DBNull)
			{
				ULS.SendTraceTag(2888604u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Result does not contain field needed for trimming: {0}", new object[1] { ((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName });
			}
			else if (!(resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName] is long))
			{
				ULS.SendTraceTag(2888605u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Failed to get trimmer ID: {0} Value in result table was of type {1}, expected Int64.", new object[2]
				{
					((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName,
					resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName].GetType().ToString()
				});
			}
			else
			{
				item3 = (long)resultRow[((RecordProducerBase<SecurityTrimmerPostOperator>)(object)this).Operator.TrimmerIdFieldName];
			}
			documentUrls.Add(item);
			documentAcls.Add(item2);
			trimmerIds.Add(item3);
		}
	}

	private BitArray InvokeTrimmers(IIdentity userIdentity, List<string> documentUrls, List<string> documentAcls, List<long> documentTrimmerIds, IDictionary<string, object> sessionProperties)
	{
		BitArray bitArray = new BitArray(documentUrls.Count, defaultValue: true);
		if (trimmers != null)
		{
			Dictionary<long, List<int>> dictionary = new Dictionary<long, List<int>>();
			for (int i = 0; i < trimmers.Length; i++)
			{
				List<int> list = new List<int>();
				for (int j = 0; j < documentTrimmerIds.Count; j++)
				{
					if (documentTrimmerIds[j] == trimmers[i].Id && documentTrimmerIds[j] >= 0)
					{
						list.Add(j);
					}
				}
				if (list.Count > 0)
				{
					dictionary.Add(trimmers[i].Id, list);
				}
			}
			for (int k = 0; k < trimmers.Length; k++)
			{
				foreach (KeyValuePair<long, List<int>> item in dictionary)
				{
					if (trimmers[k].Id == item.Key)
					{
						BitArray bitArray2 = Trim(k, item.Value, documentUrls, documentAcls, userIdentity, sessionProperties);
						if (bitArray2 == null)
						{
							ULS.SendTraceTag(2888606u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Trimmer returned a null-bitarray. Trimming all hits as a result.");
							bitArray2 = new BitArray(documentUrls.Count, defaultValue: false);
						}
						bitArray = bitArray.And(bitArray2);
					}
				}
			}
		}
		return bitArray;
	}

	private BitArray Trim(int trimmerIdx, List<int> mapping, List<string> documentUrls, List<string> documentAcls, IIdentity userIdentity, IDictionary<string, object> sessionProperties)
	{
		BitArray intermediate = null;
		try
		{
			if (trimmers[trimmerIdx].TrimmerPost != null)
			{
				intermediate = trimmers[trimmerIdx].TrimmerPost.CheckAccess(MapToList(mapping, documentUrls), MapToList(mapping, documentAcls), sessionProperties, userIdentity);
			}
			else if (trimmers[trimmerIdx].Trimmer2 != null)
			{
				intermediate = trimmers[trimmerIdx].Trimmer2.CheckAccess(MapToList(mapping, documentUrls), sessionProperties, userIdentity);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2888607u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Post-Trimmer failed. Message: " + ex.Message + ". Trimmer: " + trimmers[trimmerIdx].Id);
			throw;
		}
		return MapFromList(intermediate, mapping, documentUrls.Count);
	}

	private static IList<string> MapToList(IEnumerable<int> mapping, List<string> fullList)
	{
		return mapping.Select((int mapId) => fullList[mapId]).ToList();
	}

	private static BitArray MapFromList(BitArray intermediate, IList<int> mapping, int count)
	{
		BitArray bitArray = new BitArray(count, defaultValue: true);
		if (intermediate != null)
		{
			for (int i = 0; i < intermediate.Count; i++)
			{
				bitArray.Set(mapping[i], intermediate[i]);
			}
		}
		return bitArray;
	}

	private void SetOutput(BitArray finalTrimmed)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(2199812u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Setting output with array of length: " + finalTrimmed.Length);
		}
		ListDescriptor<bool?> val = StandardFields.ListDescriptor<bool?>((ITypeDescriptor)(object)BuiltInTypes.BooleanType);
		IUpdateableListField<bool?> val2 = (IUpdateableListField<bool?>)(object)((FieldImplDescriptorBase<ListType>)(object)val).CreateField();
		for (int i = 0; i < finalTrimmed.Length; i++)
		{
			val2.Add((bool?)finalTrimmed[i]);
		}
		((IUpdateableField)(IUpdateableListField<bool?>)(object)holder[outputFieldPos]).UpdateForOutput((IField)(object)val2);
	}
}
