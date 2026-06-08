using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.NlpOperators;
using Microsoft.Ceres.ContentEngine.NlpOperators.OperatorProperties;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal class DictionaryCompilerEvaluator : AbstractPullEvaluator
{
	private sealed class CompileRecordSet : RecordSet
	{
		private readonly DictionaryCompilerOperator dco;

		private readonly IList<IRecordSet> input;

		private readonly IRecordImplDescriptor recordImplDescriptor;

		private readonly int primaryKeyPosition;

		private readonly IUpdateableRecord outputRecordHolder;

		private readonly DictionaryAssemblyPackagerAndRepositoryWriter dllCreator;

		private bool run;

		private Dictionary<string, string> properties;

		private List<NamedBlob> resources;

		private readonly long secureSizeLimit;

		private long warningSizeLimit;

		private bool warningEmitted;

		private long sizeLimit;

		public CompileRecordSet(DictionaryCompilerOperator dco, IList<IRecordSet> input)
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Expected O, but got Unknown
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			this.dco = dco;
			this.input = input;
			if (dco.DictionarySizeLimit.HasValue)
			{
				sizeLimit = dco.DictionarySizeLimit.Value;
				secureSizeLimit = Math.Max(sizeLimit - 1048576, sizeLimit / 10 * 9);
				warningSizeLimit = secureSizeLimit / 10 * 8;
			}
			primaryKeyPosition = input[0].Properties.RecordSetType.RecordType.Position(dco.KeyField);
			IRecordTypeDescriptor recordType = ((OperatorBase)(object)dco).SingleOutput.RecordSetType.RecordType;
			recordImplDescriptor = RecordImplDescriptors.StandardImplementation(recordType);
			outputRecordHolder = RecordImplDescriptors.StandardImplementation(recordType).CreateUpdatableRecord();
			((RecordSet)this).Properties = new RecordSetProperties(((OperatorBase)(object)dco).SingleOutput.RecordSetType, (IRecord)(object)outputRecordHolder, recordImplDescriptor);
			if (!string.IsNullOrEmpty(dco.FileName) && !dco.FileName.EndsWith(".dza"))
			{
				if (!OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyMajorVersion, out var result) || !OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyMinorVersion, out var result2))
				{
					throw new EvaluationException("Unexpected error: failed to parse Major and Minor version.");
				}
				if (!OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyBuildVersion, out var result3))
				{
					result3 = -1;
				}
				if (!OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyRevisionVersion, out var result4))
				{
					result4 = -1;
				}
				dllCreator = new DictionaryAssemblyPackagerAndRepositoryWriter(null, Path.GetFileNameWithoutExtension(dco.FileName), result, result2, result3, result4, dco.SigningKeyFile, dco.DelaySign);
			}
		}

		protected override bool DoMoveNext()
		{
			if (run)
			{
				return false;
			}
			run = true;
			bool flag = false;
			if (!string.IsNullOrEmpty(dco.CorrelationId) && Guid.TryParse(dco.CorrelationId, out var result))
			{
				flag = true;
				ULS.CorrelationStart(result);
			}
			try
			{
				resources = new List<NamedBlob>();
				properties = new Dictionary<string, string>();
				CompileAutomaton();
				ProcessOtherInputs();
				resources.Add(new NamedBlob
				{
					Name = dco.OutputFieldManipulationPipeline,
					Blob = GetManipulationPipeline()
				});
				if (!string.IsNullOrEmpty(dco.FileName))
				{
					if (dco.FileName.EndsWith(".dza"))
					{
						GenerateZipFile(resources);
					}
					else
					{
						dllCreator.BuildAssembly(dco.FileName, properties, resources);
					}
				}
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
			if (!string.IsNullOrEmpty(dco.OutputField))
			{
				foreach (NamedBlob resource in resources)
				{
					outputRecordHolder[resource.Name].Value = resource.Blob;
				}
				outputRecordHolder[dco.OutputFieldProperties].UpdateFrom((IField)(object)TransformPropertiesIntoBucketField(properties));
				((RecordSet)this).Current = (IRecord)(object)outputRecordHolder;
				return true;
			}
			return false;
		}

		private void GenerateZipFile(IEnumerable<NamedBlob> blobs)
		{
			Dictionary<string, byte[]> dictionary = blobs.ToDictionary((NamedBlob x) => x.Name, (NamedBlob x) => x.Blob);
			string text = string.Join(".", dco.AssemblyMajorVersion, dco.AssemblyMinorVersion, string.IsNullOrEmpty(dco.AssemblyBuildVersion) ? "0" : dco.AssemblyBuildVersion, string.IsNullOrEmpty(dco.AssemblyRevisionVersion) ? "0" : dco.AssemblyRevisionVersion);
			using FileStream fileStream = new FileStream(dco.FileName, FileMode.Create);
			ZipFileResourceCreator.BuildZipResource(dco.FileName, text, (Stream)fileStream, (IDictionary<string, string>)properties, (IReadOnlyDictionary<string, byte[]>)dictionary);
		}

		protected override void DoClose()
		{
			foreach (IRecordSet item in input)
			{
				item.Close();
			}
		}

		private void CompileAutomaton()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Expected O, but got Unknown
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			long num = dco.MaxMemoryInBytes;
			if (num < 1048576)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15))
				{
					ULS.SendTraceTag(2218132u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": " + ((OperatorBase)(object)dco).Owner.Name + ": Memory Limit of {0} bytes too low, increasing the limit to 1 MB.", new object[1] { num });
				}
				num = 1048576L;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2218133u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": " + ((OperatorBase)(object)dco).Owner.Name + ": Using Memory Limit of {0} bytes. Fast traversable: {1}", new object[2] { num, dco.FastTraversable });
			}
			AutomatonGenerator val = new AutomatonGenerator(dco.FastTraversable, num);
			try
			{
				int num2 = 1000;
				int num3 = 0;
				DateTime utcNow = DateTime.UtcNow;
				IRecordSet val2 = input[0];
				long memoryUsage;
				try
				{
					foreach (KeyValuePair<string, string> item in UniqueAndCollapseEqualKeys(CompileRecordSet.ProcessDictionaryEntries<IRecordSet>(primaryKeyPosition, val2)))
					{
						val.Add(item.Key, item.Value);
						num3++;
						if (--num2 != 0)
						{
							continue;
						}
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(2218134u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": " + ((OperatorBase)(object)dco).Owner.Name + ": Added 1000 entries.");
						}
						num2 = 1000;
						if (secureSizeLimit > 0)
						{
							long length = val.Length;
							if (length > secureSizeLimit)
							{
								ULSEvent.eventLinguisticsDictionaryExceedsSizeLimit.Send(ULS.LogSourceName, dco.CorrelationId, dco.DictionaryName, ((OperatorBase)(object)dco).Owner.Name, sizeLimit);
								throw new EvaluationException("Size Limit exceeded for dictionary compilation.");
							}
							if (length > warningSizeLimit && !warningEmitted)
							{
								warningEmitted = true;
								ULSEvent.eventLinguisticsDictionaryCloseToSizeLimit.Send(ULS.LogSourceName, dco.CorrelationId, dco.DictionaryName, ((OperatorBase)(object)dco).Owner.Name, sizeLimit);
							}
						}
					}
					memoryUsage = val.MemoryUsage;
					val2.Close();
					if (val2 is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				catch (OutOfMemoryException ex)
				{
					ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, dco.CorrelationId, Guid.Empty, dco.DictionaryName, ((object)(Components)1).ToString(), ex.Message);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, dco.CorrelationId, Guid.Empty, dco.DictionaryName, ((object)(Components)1).ToString(), ex.Message);
					throw;
				}
				finally
				{
					val.CloseFeeding();
				}
				double totalMilliseconds = (DateTime.UtcNow - utcNow).TotalMilliseconds;
				ULSEvent.eventLinguisticsDictionaryCompilationCompleted.Send(ULS.LogSourceName, dco.CorrelationId, dco.DictionaryName, num3, (long)totalMilliseconds, memoryUsage / 1048576, val.Length / 1048576);
				ULSEvent.eventLinguisticsDictionaryCompilationCompletedMonitoring.Send(ULS.LogSourceName, dco.CorrelationId, dco.DictionaryName, num3, (long)totalMilliseconds, memoryUsage / 1048576, val.Length / 1048576);
				if (secureSizeLimit > 0 && !warningEmitted)
				{
					ULSEvent.eventLinguisticsDictionaryFitsSizeLimit.Send(ULS.LogSourceName, dco.CorrelationId, dco.DictionaryName, ((OperatorBase)(object)dco).Owner.Name, sizeLimit);
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2218135u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": " + ((OperatorBase)(object)dco).Owner.Name + ": Finished compilation, total time: {0}", new object[1] { totalMilliseconds });
				}
				if (!string.IsNullOrWhiteSpace(dco.PerformanceCounterEntries))
				{
					PerformanceCounters.PerfmonInstanceSet(dco.PerformanceCounterEntries, (long)num3);
				}
				resources.Add(new NamedBlob
				{
					Name = dco.OutputField,
					Blob = val.GetAutomatonBuffer()
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private byte[] GetManipulationPipeline()
		{
			if (dco.SecondaryKeyFields != null)
			{
				return new byte[1] { PipelineStagesFactory.SerializeStage(PipelineStages.SecondaryKeysAsPrefix) };
			}
			return new byte[0];
		}

		private static IBucketField TransformPropertiesIntoBucketField(IEnumerable<KeyValuePair<string, string>> properties)
		{
			IUpdateableBucketField standardBucketField = StandardFields.GetStandardBucketField((IList<KeyValuePair<FieldOccurrence, IField>>)new List<KeyValuePair<FieldOccurrence, IField>>());
			foreach (KeyValuePair<string, string> property in properties)
			{
				standardBucketField.AddField(property.Key, (IField)(object)StandardFields.GetStandardStringField(property.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			}
			return (IBucketField)(object)standardBucketField;
		}

		private void ProcessOtherInputs()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			properties["DictionaryResource"] = dco.OutputField;
			properties["DictionaryPackageVersion"] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", new object[3] { 15, 0, 0 });
			properties["Transformation"] = ((object)dco.Transformation).ToString();
			if (OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyBuildVersion, out var result) && OperatorPropertyParseUtils.TryParseProperty<int>(dco.AssemblyRevisionVersion, out var result2))
			{
				DateTime dateTimeFromDictionaryVersion = DictionaryVersion.GetDateTimeFromDictionaryVersion(result, result2);
				properties["CreationTime"] = dateTimeFromDictionaryVersion.ToString(CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrWhiteSpace(dco.PerformanceCounterMatches))
			{
				properties["PerformanceCounterMatches"] = dco.PerformanceCounterMatches;
			}
			if (dco.SecondaryKeyFields != null)
			{
				properties["SecondaryKeys"] = string.Join(",", dco.SecondaryKeyFields);
			}
			properties["PipelineStages"] = dco.OutputFieldManipulationPipeline;
			for (int i = 1; i < input.Count; i++)
			{
				foreach (IRecord item in (IEnumerable<IRecord>)input[i])
				{
					if (item.Metadata.FlushRecord)
					{
						break;
					}
					IField obj = ((IFieldTuple)item)[0];
					IBucketField val = (IBucketField)(object)((obj is IBucketField) ? obj : null);
					if (val != null)
					{
						for (int j = 0; j < val.FieldCount; j++)
						{
							if (val[j].Value is string value)
							{
								string key = val.Name(j);
								properties[key] = value;
							}
						}
					}
					IField obj2 = ((IFieldTuple)item)[1];
					IBlobField val2 = (IBlobField)(object)((obj2 is IBlobField) ? obj2 : null);
					if (val2 != null)
					{
						resources.Add(new NamedBlob
						{
							Name = "SecondaryKeysAsPrefixResource",
							Blob = val2.BlobValue
						});
					}
				}
			}
		}

		internal static IEnumerable<KeyValuePair<string, string>> ProcessDictionaryEntries<T>(int keyPosition, T dictionaryRecords) where T : IEnumerable<IRecord>
		{
			StringBuilder attributes = new StringBuilder();
			bool haveError = false;
			int i = 0;
			foreach (IRecord dictionaryRecord in dictionaryRecords)
			{
				if (dictionaryRecord == null || dictionaryRecord.Metadata.FlushRecord)
				{
					break;
				}
				if (i == 0 && ((IFieldTuple)dictionaryRecord)[keyPosition].Value != null && ((IFieldTuple)dictionaryRecord)[keyPosition].Value.ToString().EndsWith("termfrequencyreadererror"))
				{
					haveError = true;
				}
				if (((IFieldTuple)dictionaryRecord)[keyPosition].Value != null)
				{
					string key = ((IFieldTuple)dictionaryRecord)[keyPosition].Value.ToString();
					attributes.Length = 0;
					for (int j = 0; j < dictionaryRecord.Descriptor.Count; j++)
					{
						if (j != keyPosition && ((IFieldTuple)dictionaryRecord)[j].Value != null)
						{
							if (attributes.Length > 0)
							{
								attributes.Append(StringDictionaryEscape.AttributeSeparator);
							}
							attributes.Append(StringDictionaryEscape.Escape(dictionaryRecord.Descriptor.Type.Name(j)));
							attributes.Append(StringDictionaryEscape.AttributeSeparator);
							attributes.Append(StringDictionaryEscape.Escape(((IFieldTuple)dictionaryRecord)[j].Value.ToString()));
						}
					}
					yield return new KeyValuePair<string, string>(key, attributes.ToString());
				}
				i++;
			}
			if (i == 1 && haveError)
			{
				ULS.SendTraceTag(41473042u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "The term frequency reader finds 0 results in the index.");
			}
		}

		internal static IEnumerable<KeyValuePair<string, string>> UniqueAndCollapseEqualKeys(IEnumerable<KeyValuePair<string, string>> input)
		{
			using IEnumerator<KeyValuePair<string, string>> keyValues = input.GetEnumerator();
			if (!keyValues.MoveNext())
			{
				yield break;
			}
			KeyValuePair<string, string> previous = keyValues.Current;
			StringBuilder concatenatedValue = new StringBuilder();
			while (keyValues.MoveNext())
			{
				if (keyValues.Current.Key.Equals(previous.Key))
				{
					if (keyValues.Current.Value.Equals(previous.Value))
					{
						continue;
					}
					if (concatenatedValue.Length == 0)
					{
						concatenatedValue.Append(previous.Value);
					}
					concatenatedValue.Append(StringDictionaryEscape.ValueSeparator);
					concatenatedValue.Append(keyValues.Current.Value);
				}
				else if (concatenatedValue.Length == 0)
				{
					yield return previous;
				}
				else
				{
					yield return new KeyValuePair<string, string>(previous.Key, concatenatedValue.ToString());
					concatenatedValue.Clear();
				}
				previous = keyValues.Current;
			}
			if (concatenatedValue.Length == 0)
			{
				yield return previous;
				yield break;
			}
			yield return new KeyValuePair<string, string>(previous.Key, concatenatedValue.ToString());
			concatenatedValue.Clear();
		}
	}

	private static readonly string ComponentName = typeof(DictionaryCompilerEvaluator).FullName;

	protected override IRecordSet SetupOutput(Edge outputEdge, IList<IRecordSet> inputs)
	{
		DictionaryCompilerOperator dco = (DictionaryCompilerOperator)(object)((Evaluator)this).Op;
		return (IRecordSet)(object)new CompileRecordSet(dco, inputs);
	}
}
