using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal class PersonalizationDataInjectionEvaluator : QueryPipelineEvaluatorBase<PersonalizationDataInjectionOperator>
{
	private sealed class PersonalizationDataInjectionProducer : QueryPipelineProducerBase<PersonalizationDataInjectionOperator>
	{
		private enum PersonalizationColumns
		{
			EditProfileUrl,
			ProfileViewsLastMonth,
			ProfileViewsLastWeek,
			ProfileQueriesFoundYou
		}

		private const string UserProfile_GUID = "UserProfile_GUID";

		private const string ProfileUrlSpliter = "Person.aspx?";

		private const string ProfileImmersiveUrlSpliter = "PersonImmersive.aspx?";

		private const string EditProfileSubPath = "_layouts/editprofile.aspx";

		private const int CountTopKeywordSearches = 5;

		private int m_currentProfileIdInputFieldIndex;

		private int m_resultCollectionFieldIndex;

		private int m_searchServiceApplicationFieldIndex;

		private int m_sourceIdFieldIndex;

		private List<string> m_personalizationColumns;

		public static readonly Guid PeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");

		internal PersonalizationDataInjectionProducer(IQueryPipelineService service)
			: base(service)
		{
			m_personalizationColumns = new List<string>(Enum.GetNames(typeof(PersonalizationColumns)));
		}

		protected override void Initialize(TransformationHandler handler)
		{
			m_currentProfileIdInputFieldIndex = ((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.CurrentProfileIdFieldName);
			m_searchServiceApplicationFieldIndex = ((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SearchApplicationIdFieldName);
			m_resultCollectionFieldIndex = ((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.ResultTableCollectionFieldName);
			m_sourceIdFieldIndex = ((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position(((RecordProducerBase<PersonalizationDataInjectionOperator>)(object)this).Operator.SourceIdField);
		}

		private void ProcessSelfSearchPersonalizationResults(DataRow currentRow)
		{
			string text = string.Empty;
			if (!currentRow.IsNull("Path"))
			{
				text = QueryLogger.NormalizeUrl((string)currentRow["Path"]);
			}
			if (string.IsNullOrEmpty(text) || text.Length > 1024)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2200079u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "ProfileUrl: <name>{0}</name> is malformed. Self Search information for this profile could not be evaluated.", new object[1] { text }));
				}
				return;
			}
			string text2 = string.Empty;
			int num = text.IndexOf("Person.aspx?", StringComparison.OrdinalIgnoreCase);
			if (num > -1)
			{
				text2 = text.Substring(0, num);
			}
			else
			{
				num = text.IndexOf("PersonImmersive.aspx?", StringComparison.OrdinalIgnoreCase);
				if (num > -1)
				{
					text2 = text.Substring(0, num);
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				currentRow["EditProfileUrl"] = text2 + "_layouts/editprofile.aspx";
			}
			try
			{
				int[] array = (((SPPersistedObject)(object)base.SearchServiceApplication != (SPPersistedObject)null) ? base.SearchServiceApplication.GetClickFrequenciesForUrl(text, DateTime.UtcNow.Date) : null);
				if (array != null)
				{
					currentRow["ProfileViewsLastMonth"] = array[0];
					currentRow["ProfileViewsLastWeek"] = array[1];
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(4333900u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "PersonalizationDataInjectionEvaluator.ProcessSelfSearchPersonalizationResults(): Call to SearchServiceApplication.GetClickFrequenciesForUrl(profileUrl, DateTime.UtcNow.Date) failed. Exception message: " + Logs.ExceptionInfo((Exception)ex));
			}
			try
			{
				string[] array2 = (((SPPersistedObject)(object)base.SearchServiceApplication != (SPPersistedObject)null) ? base.SearchServiceApplication.GetTopQueryStringsForUrl(text, 5) : null);
				if (array2 != null)
				{
					IEnumerable<string> enumerable = array2.Where((string val) => val != null && val.Length > 0);
					if (enumerable.Count() > 0)
					{
						currentRow["ProfileQueriesFoundYou"] = string.Join("; ", enumerable);
					}
				}
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(4333901u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, "PersonalizationDataInjectionEvaluator.ProcessSelfSearchPersonalizationResults(): Call to SearchServiceApplication.GetClickFrequenciesForUrl(profileUrl, CountTopKeywordSearches) failed. Exception message: " + Logs.ExceptionInfo((Exception)ex2));
			}
		}

		private void ProcessCore(IRecord record, ref ResultTableCollection resultTableCollection)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Expected O, but got Unknown
			Guid result = Guid.Empty;
			bool flag = false;
			IStringField val = (IStringField)((IFieldTuple)record)[m_currentProfileIdInputFieldIndex];
			if (((IField)val).IsNull())
			{
				ULS.SendTraceTag(2200080u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Field: PersonalizationData 'null'. Personalized Search queries will not work");
			}
			else if (!Guid.TryParse(val.StringValue, out result))
			{
				ULS.SendTraceTag(2200081u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : " + string.Format(CultureInfo.InvariantCulture, "Field PersonalizationData is malformed. Personalized Search queries will not work"));
			}
			Guid guid = Guid.Empty;
			IGuidField val2 = (IGuidField)((IFieldTuple)record)[m_searchServiceApplicationFieldIndex];
			if (!((IField)val2).IsNull())
			{
				guid = val2.GuidValue ?? Guid.Empty;
			}
			if (guid != Guid.Empty)
			{
				base.SearchServiceApplicationId = guid;
			}
			if (result != Guid.Empty)
			{
				flag = true;
			}
			if (!resultTableCollection.Exists(KnownTableTypes.RelevantResults))
			{
				return;
			}
			ResultTable val3 = resultTableCollection.Filter("TableType", KnownTableTypes.RelevantResults).FirstOrDefault();
			if (val3 == null)
			{
				return;
			}
			foreach (string personalizationColumn in m_personalizationColumns)
			{
				if (!val3.ContainsColumn(personalizationColumn))
				{
					val3.AddColumn(personalizationColumn);
				}
			}
			flag &= val3.Table.Columns.Contains("UserProfile_GUID");
			foreach (DataRow row in val3.Table.Rows)
			{
				if (!flag)
				{
					continue;
				}
				object obj = row["UserProfile_GUID"];
				Guid result2 = Guid.Empty;
				if (obj != null)
				{
					if (obj is string)
					{
						Guid.TryParse((string)obj, out result2);
					}
					else if (obj is Guid)
					{
						result2 = (Guid)obj;
					}
				}
				if (result2 != Guid.Empty && object.Equals(result, result2))
				{
					ProcessSelfSearchPersonalizationResults(row);
				}
			}
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Expected O, but got Unknown
			IResultTableCollectionField resultTableCollectionField = (IResultTableCollectionField)((IFieldTuple)record)[m_resultCollectionFieldIndex];
			Guid guid = ((IGuidField)((IFieldTuple)record)[m_sourceIdFieldIndex]).GuidValue ?? Guid.Empty;
			if (!((IField)resultTableCollectionField).IsNull() && object.Equals(guid, PeopleSourceGuid))
			{
				ResultTableCollection resultTableCollection = (ResultTableCollection)((IField)resultTableCollectionField).Value;
				if (resultTableCollection != null)
				{
					ProcessCore(record, ref resultTableCollection);
				}
			}
			((TransformationBasedProducer<PersonalizationDataInjectionOperator>)this).SetNextRecord();
		}
	}

	private static string componentName = typeof(PersonalizationDataInjectionEvaluator).FullName;

	internal PersonalizationDataInjectionEvaluator(IQueryPipelineService service)
		: base(service)
	{
	}

	protected override IRecordProducer GetProducer(PersonalizationDataInjectionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new PersonalizationDataInjectionProducer(base.QueryPipelineService);
	}
}
