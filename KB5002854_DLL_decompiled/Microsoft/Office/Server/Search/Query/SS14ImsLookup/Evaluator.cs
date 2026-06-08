using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Ims;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

internal class Evaluator : ProducerEvaluator<Operator>
{
	private sealed class Producer : TransformationBasedProducer<Operator>
	{
		private const string SynonymDelimiter = " OR ";

		private IUpdateableResultTableCollectionField field;

		protected override void Initialize(TransformationHandler handler)
		{
			field = (IUpdateableResultTableCollectionField)handler.GetHolderFor("Result");
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Expected O, but got Unknown
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			QueryProperties val = null;
			string propertiesString = record["QueryProperties"].Value as string;
			val = QueryPropertiesExtension.DeserializeFromStringField(propertiesString);
			try
			{
				int num = ((RecordProducerBase<Operator>)(object)this).InputProperties.RecordSetType.RecordType.Position("TextualQueryText");
				if (num > -1)
				{
					object value = record["TextualQueryText"].Value;
					ITextualField val2 = (ITextualField)((value is ITextualField) ? value : null);
					if (val2 != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						IAnnotationStoreReader val3 = ((IAnnotatableField)val2).AnnotationStore.OpenReader();
						try
						{
							IEnumerable<IAnnotation> enumerable = val3.Query((SortOrder)0);
							if (enumerable != null)
							{
								Range val4 = default(Range);
								((Range)(ref val4))._002Ector(0L, 0L);
								foreach (IAnnotation item in enumerable)
								{
									try
									{
										if (!string.Equals(item.Name, "pronunciation", StringComparison.OrdinalIgnoreCase) && !string.Equals(item.Name, "expertise", StringComparison.OrdinalIgnoreCase))
										{
											continue;
										}
										Range range = item.Range;
										IEnumerable<KeyValuePair<string, string>> attributes = item.Attributes;
										foreach (KeyValuePair<string, string> item2 in attributes)
										{
											if (string.Equals(item2.Key, "altname", StringComparison.OrdinalIgnoreCase))
											{
												if (((Range)(ref range)).Equals(val4))
												{
													stringBuilder.Append(" OR ");
													stringBuilder.Append("\"").Append(item2.Value).Append("\"");
												}
												else if (stringBuilder.Length == 0)
												{
													stringBuilder.Append("(\"").Append(item2.Value).Append("\"");
												}
												else
												{
													stringBuilder.Append(") AND (\"").Append(item2.Value).Append("\"");
												}
											}
										}
										val4 = range;
									}
									catch (Exception ex)
									{
										_ = ex.Message;
									}
								}
							}
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
						if (stringBuilder.Length > 0 && val != null && !string.IsNullOrEmpty(val.QueryText))
						{
							string text = " OR " + "(" + stringBuilder.ToString() + "))";
							val.QueryText = "\"" + val.QueryText + "\"" + text;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				_ = ex2.Message;
			}
			SPServiceApplication obj = ((IEnumerable<SPServiceApplication>)SearchService.Service.SearchApplications).First();
			SearchServiceApplication val5 = (SearchServiceApplication)(object)((obj is SearchServiceApplication) ? obj : null);
			if ((SPPersistedObject)(object)val5 != (SPPersistedObject)null)
			{
				ResultTableCollection resultTableCollectionValue = val5.ExecuteQueryForImsOperator(val);
				field.ResultTableCollectionValue = resultTableCollectionValue;
			}
			else
			{
				field.ResultTableCollectionValue = new ResultTableCollection();
			}
			base.SetNextRecord();
		}
	}

	protected override IRecordProducer GetProducer(Operator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new Producer();
	}
}
