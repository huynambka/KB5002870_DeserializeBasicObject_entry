using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.Evaluation.Processing.Utilities.Buffering;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Services;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal class RefinementIntervalMergeEvaluator : AbstractPullEvaluator
{
	private sealed class UpdateableOutputRecordData
	{
		private readonly List<string> refinementTokens;

		public string RefinementToken
		{
			get
			{
				int count = refinementTokens.Count;
				switch (count)
				{
				case 0:
					return "";
				case 1:
					return refinementTokens[0];
				default:
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("or(");
					stringBuilder.Append(refinementTokens[0]);
					for (int i = 1; i < count; i++)
					{
						stringBuilder.Append(", ");
						stringBuilder.Append(refinementTokens[i]);
					}
					stringBuilder.Append(")");
					return stringBuilder.ToString();
				}
				}
			}
		}

		public long RefinementCount { get; private set; }

		public UpdateableOutputRecordData()
		{
			RefinementCount = 0L;
			refinementTokens = new List<string>();
		}

		public void AddRecordEntryValues(string refinementToken, long refinementEntryCount)
		{
			refinementTokens.Add(refinementToken);
			RefinementCount += refinementEntryCount;
		}
	}

	private sealed class CustomRefinerIntervalBoundaryInfo
	{
		public List<int> StartingIntervalsIndexes { get; private set; }

		public List<int> EndingIntervalsIndexes { get; private set; }

		public string RefinementToken { get; set; }

		public long RefinementCount { get; set; }

		internal void AddStartingIntervalsIndex(int index)
		{
			StartingIntervalsIndexes.Add(index);
		}

		internal void AddEndingIntervalsIndex(int index)
		{
			EndingIntervalsIndexes.Add(index);
		}

		internal CustomRefinerIntervalBoundaryInfo()
		{
			StartingIntervalsIndexes = new List<int>();
			EndingIntervalsIndexes = new List<int>();
			RefinementToken = "";
			RefinementCount = 0L;
		}
	}

	private sealed class RefinerRecordSet : RecordSet
	{
		private readonly IList<IRecordSet> inputs;

		private readonly IRecordSet metadataInput;

		private IRecord savedRecordHolder;

		private readonly IRecordSet refinerInput;

		private readonly SafeRecordMaker safeRecordMaker;

		private readonly int customRefinersPosition;

		private readonly int refinerNamePosition;

		private readonly int refinementNamePosition;

		private readonly int refinementValuePosition;

		private readonly int refinementTokenPosition;

		private readonly int refinementCountPosition;

		private int sequenceId;

		private bool metadataIsHandled;

		private readonly IFifoRecordBuffer recordBuffer;

		private IEnumerator<IRecord> recordBufferEnumerator;

		private readonly IRecordImplDescriptor recordImplDescriptor;

		private IEnumerable<CustomRefiner> customRefiners;

		private IList<IUpdateableRecord> cachedRecords;

		private IList<IRecord> cachedOriginalRecords;

		private static int maxRecordsInMemory;

		private IRecordBufferFactory refinerRecordBufferFactory;

		public RefinerRecordSet(IList<IRecordSet> inputs, RefinementIntervalMergeOperator op, IRecordBufferFactory recordBufferFactory)
		{
			this.inputs = inputs;
			maxRecordsInMemory = op.MaxNumberOfRecords;
			refinerRecordBufferFactory = recordBufferFactory;
			recordBufferEnumerator = null;
			metadataInput = inputs[((OperatorBase)(object)op).GetInputPositionForUpstream(op.MetadataInputName)];
			customRefiners = null;
			customRefinersPosition = metadataInput.Properties.RecordSetType.RecordType.Position(op.CustomRefinersField);
			refinerInput = inputs[((OperatorBase)(object)op).GetInputPositionForUpstream(op.RefinerInputName)];
			refinerNamePosition = refinerInput.Properties.RecordSetType.RecordType.Position(op.RefinerNameField);
			refinementNamePosition = refinerInput.Properties.RecordSetType.RecordType.Position(op.RefinementNameField);
			refinementTokenPosition = refinerInput.Properties.RecordSetType.RecordType.Position(op.RefinementTokenField);
			refinementValuePosition = refinerInput.Properties.RecordSetType.RecordType.Position(op.RefinementValueField);
			refinementCountPosition = refinerInput.Properties.RecordSetType.RecordType.Position(op.RefinementCountField);
			cachedRecords = new List<IUpdateableRecord>();
			cachedOriginalRecords = new List<IRecord>();
			safeRecordMaker = SafeRecordMaker.Full(refinerInput.Properties, (SafeRecordMode)1);
			((RecordSet)this).Properties = safeRecordMaker.OutputProperties;
			savedRecordHolder = null;
			recordImplDescriptor = ((RecordSet)this).Properties.RecordImplementation;
			recordBuffer = refinerRecordBufferFactory.CreateFifo(((RecordSet)this).Properties, op.MaxMemoryInBytes);
			sequenceId = 0;
			metadataIsHandled = false;
		}

		private void EnsureMetadataIsHandled()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			if (!metadataIsHandled)
			{
				metadataInput.MoveNext();
				IRecord current = metadataInput.Current;
				IListField<CustomRefiner> val = (IListField<CustomRefiner>)(object)((IFieldTuple)current)[customRefinersPosition];
				customRefiners = val.FieldEnumerable;
				if (metadataInput.MoveNext() && !metadataInput.Current.Metadata.FlushRecord)
				{
					throw new EvaluationException("Metadata record should be a flush record");
				}
				metadataIsHandled = true;
			}
		}

		protected override bool DoMoveNext()
		{
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			EnsureMetadataIsHandled();
			if (cachedRecords.Count > 0)
			{
				((RecordSet)this).Current = safeRecordMaker.Backup((IRecord)(object)cachedRecords[0]);
				((RecordSet)this).Current.Metadata.SequenceId = sequenceId++;
				cachedRecords.RemoveAt(0);
				return true;
			}
			if (cachedOriginalRecords.Count > 0)
			{
				((RecordSet)this).Current = safeRecordMaker.Backup(cachedOriginalRecords[0]);
				((RecordSet)this).Current.Metadata.SequenceId = sequenceId++;
				cachedOriginalRecords.RemoveAt(0);
				return true;
			}
			if (recordBufferEnumerator != null && recordBufferEnumerator.MoveNext())
			{
				((RecordSet)this).Current = recordBufferEnumerator.Current;
				((RecordSet)this).Current.Metadata.SequenceId = sequenceId++;
				return true;
			}
			IRecord val;
			if (savedRecordHolder != null)
			{
				val = savedRecordHolder;
				savedRecordHolder = null;
			}
			else
			{
				if (!refinerInput.MoveNext())
				{
					sequenceId = 0;
					metadataIsHandled = false;
					return false;
				}
				val = safeRecordMaker.Backup(refinerInput.Current);
			}
			if (val.Metadata.FlushRecord)
			{
				((RecordSet)this).Current = val;
				((RecordSet)this).Current.Metadata.SequenceId = sequenceId;
				sequenceId = 0;
				metadataIsHandled = false;
				return true;
			}
			string currentRefinerName = ((IStringField)((IFieldTuple)val)[refinerNamePosition]).StringValue;
			CustomRefiner val2 = null;
			if (customRefiners != null)
			{
				val2 = customRefiners.FirstOrDefault((CustomRefiner customRefiner) => customRefiner.RefinerName.Equals(currentRefinerName));
				if (val2 != null && !val2.Validate())
				{
					ULS.SendTraceTag(2199647u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)15, componentName + " : Custom refiner is invalid and will be disregarded");
					val2 = null;
				}
			}
			if (val2 == null)
			{
				((RecordSet)this).Current = val;
			}
			else
			{
				PopulateRecordCache(val, currentRefinerName, val2);
				if (cachedRecords.Count > 0)
				{
					((RecordSet)this).Current = safeRecordMaker.Backup((IRecord)(object)cachedRecords[0]);
					cachedRecords.RemoveAt(0);
				}
				if (cachedOriginalRecords.Count > 0)
				{
					((RecordSet)this).Current = safeRecordMaker.Backup(cachedOriginalRecords[0]);
					cachedOriginalRecords.RemoveAt(0);
				}
			}
			((RecordSet)this).Current.Metadata.SequenceId = sequenceId++;
			return true;
		}

		protected override void DoClose()
		{
			foreach (IRecordSet input in inputs)
			{
				input.Close();
			}
		}

		private void PopulateRecordCache(IRecord currentRefinerInputRecord, string currentRefinerName, CustomRefiner correspondingCustomRefiner)
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Expected O, but got Unknown
			List<IRecord> list = new List<IRecord>();
			list.Add(currentRefinerInputRecord);
			IList<IRecord> list2 = list;
			while (refinerInput.MoveNext())
			{
				IRecord val = safeRecordMaker.Backup(refinerInput.Current);
				if (refinerInput.Current.Metadata.FlushRecord)
				{
					savedRecordHolder = val;
					break;
				}
				IStringField val2 = (IStringField)((IFieldTuple)val)[refinerNamePosition];
				string stringValue = val2.StringValue;
				if (stringValue.Equals(currentRefinerName))
				{
					if (list2.Count < maxRecordsInMemory)
					{
						list2.Add(val);
					}
					else
					{
						((IRecordBuffer)recordBuffer).AddRecord(val);
					}
					continue;
				}
				savedRecordHolder = val;
				break;
			}
			SortedList<IComparable, CustomRefinerIntervalBoundaryInfo> sortedList = MatchRecordIntervalsWithCustomIntervals(correspondingCustomRefiner);
			long readCount = ((IRecordBuffer)recordBuffer).ReadCount;
			if (sortedList.Count + 1 != list2.Count + readCount)
			{
				ULS.SendTraceTag(2199648u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, componentName + " : Unable to create custom refiner records. The number of records returned ({0}) does not match the expected number of records({1}). Returning original refiner records instead.", new object[2]
				{
					list2.Count + readCount,
					sortedList.Count + 1
				});
				cachedOriginalRecords = list2;
				if (((IRecordBuffer)recordBuffer).ReadCount > 0)
				{
					if (recordBufferEnumerator != null)
					{
						recordBufferEnumerator.Dispose();
					}
					recordBufferEnumerator = ((IRecordBuffer)recordBuffer).Read();
				}
				return;
			}
			int i;
			for (i = 0; i < list2.Count - 1; i++)
			{
				IRecord val3 = list2[i + 1];
				sortedList.Values[i].RefinementToken = (string)((IFieldTuple)val3)[refinementTokenPosition].Value;
				sortedList.Values[i].RefinementCount = (long)((IFieldTuple)val3)[refinementCountPosition].Value;
			}
			if (readCount > 0)
			{
				if (recordBufferEnumerator != null)
				{
					recordBufferEnumerator.Dispose();
				}
				recordBufferEnumerator = ((IRecordBuffer)recordBuffer).Read();
				for (long num = i + readCount; i < num; i++)
				{
					recordBufferEnumerator.MoveNext();
					IRecord val3 = recordBufferEnumerator.Current;
					sortedList.Values[i].RefinementToken = (string)((IFieldTuple)val3)[refinementTokenPosition].Value;
					sortedList.Values[i].RefinementCount = (long)((IFieldTuple)val3)[refinementCountPosition].Value;
				}
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2199649u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)100, componentName + " : Creating new custom refiner records.");
			}
			cachedRecords = ComputeRefinerRecords(sortedList, correspondingCustomRefiner);
		}

		private static SortedList<IComparable, CustomRefinerIntervalBoundaryInfo> MatchRecordIntervalsWithCustomIntervals(CustomRefiner customRefiner)
		{
			SortedList<IComparable, CustomRefinerIntervalBoundaryInfo> sortedList = new SortedList<IComparable, CustomRefinerIntervalBoundaryInfo>();
			List<RefinementInterval> refinementIntervals = customRefiner.RefinementIntervals;
			int num = 0;
			foreach (RefinementInterval item in refinementIntervals)
			{
				if (!sortedList.TryGetValue(item.Lower, out var value))
				{
					value = new CustomRefinerIntervalBoundaryInfo();
					value.AddStartingIntervalsIndex(num);
					sortedList.Add(item.Lower, value);
				}
				else
				{
					value.AddStartingIntervalsIndex(num);
					sortedList[item.Lower] = value;
				}
				if (!sortedList.TryGetValue(item.Upper, out value))
				{
					value = new CustomRefinerIntervalBoundaryInfo();
					value.AddEndingIntervalsIndex(num);
					sortedList.Add(item.Upper, value);
				}
				else
				{
					value.AddEndingIntervalsIndex(num);
					sortedList[item.Upper] = value;
				}
				num++;
			}
			return sortedList;
		}

		private IList<IUpdateableRecord> ComputeRefinerRecords(SortedList<IComparable, CustomRefinerIntervalBoundaryInfo> enrichedRecordIntervals, CustomRefiner customRefiner)
		{
			IList<IUpdateableRecord> list = new List<IUpdateableRecord>();
			int count = customRefiner.RefinementIntervals.Count;
			UpdateableOutputRecordData[] array = new UpdateableOutputRecordData[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = new UpdateableOutputRecordData();
			}
			SortedSet<int> sortedSet = new SortedSet<int>();
			foreach (KeyValuePair<IComparable, CustomRefinerIntervalBoundaryInfo> enrichedRecordInterval in enrichedRecordIntervals)
			{
				CustomRefinerIntervalBoundaryInfo value = enrichedRecordInterval.Value;
				long refinementCount = value.RefinementCount;
				string refinementToken = value.RefinementToken;
				List<int> startingIntervalsIndexes = value.StartingIntervalsIndexes;
				foreach (int item in startingIntervalsIndexes)
				{
					array[item].AddRecordEntryValues(refinementToken, refinementCount);
				}
				List<int> endingIntervalsIndexes = value.EndingIntervalsIndexes;
				foreach (int item2 in endingIntervalsIndexes)
				{
					sortedSet.Remove(item2);
				}
				foreach (int item3 in sortedSet)
				{
					array[item3].AddRecordEntryValues(refinementToken, refinementCount);
				}
				foreach (int item4 in startingIntervalsIndexes)
				{
					sortedSet.Add(item4);
				}
			}
			for (int j = 0; j < count; j++)
			{
				RefinementInterval val = customRefiner.RefinementIntervals[j];
				IUpdateableRecord val2 = recordImplDescriptor.CreateUpdatableRecord();
				val2[refinerNamePosition].Value = customRefiner.RefinerName;
				val2[refinementNamePosition].Value = val.RefinementName;
				val2[refinementValuePosition].Value = val.RefinementName;
				val2[refinementTokenPosition].Value = array[j].RefinementToken;
				val2[refinementCountPosition].Value = array[j].RefinementCount;
				list.Add(val2);
			}
			return list;
		}
	}

	private static string componentName = typeof(RefinementIntervalMergeEvaluator).FullName;

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		IRecordBufferFactory recordBufferFactory = ((Evaluator)this).Context.GetRecordBufferFactory(((Evaluator)this).Op);
		return (IRecordSet)(object)new RefinerRecordSet(inputs, (RefinementIntervalMergeOperator)((Evaluator)this).Op, recordBufferFactory);
	}
}
