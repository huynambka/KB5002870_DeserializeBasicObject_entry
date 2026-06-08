using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing.RecordSets;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression.SecondaryKey;
using Microsoft.Ceres.NlpBase.Dictionaries.Util;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;
using Microsoft.Ceres.NlpBase.Transformers;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class DictionaryCompiler
{
	internal class KeyComparer : IComparer<string>
	{
		public int Compare(string x, string y)
		{
			return string.CompareOrdinal(x, y);
		}
	}

	public sealed class CompileRecordSet : RecordSet
	{
		private readonly DictionaryCompiler compiler;

		private readonly IList<IRecordSet> input;

		private readonly IRecordImplDescriptor recordImplDescriptor;

		private readonly int primaryKeyPosition;

		private readonly IUpdateableRecord outputRecordHolder;

		private readonly DictionaryAssemblyPackager dictionaryAssemblyPackager;

		private bool didDoMoveNextRunAlready;

		private Dictionary<string, string> properties;

		private List<NamedBlob> resources;

		private readonly long secureSizeLimit;

		private long warningSizeLimit;

		private bool warningEmitted;

		private long sizeLimit;

		internal CompileRecordSet(DictionaryCompiler compiler, IList<IRecordSet> input)
		{
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Expected O, but got Unknown
			this.compiler = compiler;
			this.input = input;
			if (compiler.DictionarySizeLimit.HasValue)
			{
				sizeLimit = compiler.DictionarySizeLimit.Value;
				secureSizeLimit = Math.Max(sizeLimit - 1048576, sizeLimit / 10 * 9);
				warningSizeLimit = secureSizeLimit / 10 * 8;
			}
			if (string.IsNullOrEmpty(compiler.OwnerName))
			{
				compiler.OwnerName = compiler.DictionaryName;
			}
			if (compiler.MaxMemoryInBytes < 1048576)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15))
				{
					ULS.SendTraceTag(4048344u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, "DictionaryCompiler: " + compiler.OwnerName + ": Memory Limit of {0} bytes too low, increasing the limit to 1 MB.", new object[1] { compiler.MaxMemoryInBytes });
				}
				compiler.MaxMemoryInBytes = 1048576L;
			}
			primaryKeyPosition = input[0].Properties.RecordSetType.RecordType.Position(compiler.KeyField);
			IRecordTypeDescriptor recordType = compiler.CreateDictionaryOutputRecordSetType().RecordType;
			recordImplDescriptor = RecordImplDescriptors.StandardImplementation(recordType);
			outputRecordHolder = RecordImplDescriptors.StandardImplementation(recordType).CreateUpdatableRecord();
			((RecordSet)this).Properties = new RecordSetProperties(compiler.CreateDictionaryOutputRecordSetType(), (IRecord)(object)outputRecordHolder, recordImplDescriptor);
			if (!string.IsNullOrEmpty(compiler.FileName) && !compiler.FileName.EndsWith(".dza", ignoreCase: true, CultureInfo.InvariantCulture))
			{
				dictionaryAssemblyPackager = new DictionaryAssemblyPackager(Path.GetFileNameWithoutExtension(compiler.FileName), compiler.MajorVersion, compiler.MinorVersion, compiler.BuildVersion ?? (-1), compiler.RevisionVersion ?? (-1), compiler.SigningKeyFile, compiler.DelaySign);
			}
		}

		internal IDictionary<string, string> GetProperties()
		{
			return properties;
		}

		protected override bool DoMoveNext()
		{
			if (didDoMoveNextRunAlready)
			{
				return false;
			}
			didDoMoveNextRunAlready = true;
			bool flag = false;
			if (!string.IsNullOrEmpty(compiler.CorrelationId) && Guid.TryParse(compiler.CorrelationId, out var result))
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
					Name = compiler.OutputFieldPrecompilationPipeline,
					Blob = SerializeManipulationPipeline()
				});
				if (!string.IsNullOrEmpty(compiler.FileName) && !compiler.FileName.EndsWith(".dza", ignoreCase: true, CultureInfo.InvariantCulture))
				{
					WriteDictionaryAsFile();
				}
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
			if (!string.IsNullOrEmpty(compiler.OutputField))
			{
				foreach (NamedBlob resource in resources)
				{
					outputRecordHolder[resource.Name].Value = resource.Blob;
				}
				outputRecordHolder[compiler.OutputFieldProperties].UpdateFrom((IField)(object)TransformPropertiesIntoBucketField(properties));
				((RecordSet)this).Current = (IRecord)(object)outputRecordHolder;
				return true;
			}
			return false;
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
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Expected O, but got Unknown
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(4048345u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "DictionaryCompiler: " + compiler.OwnerName + ": Using Memory Limit of {0} bytes.", new object[1] { compiler.MaxMemoryInBytes });
			}
			AutomatonGenerator val = new AutomatonGenerator(compiler.StoreFastTraversableInformation, compiler.MaxMemoryInBytes);
			try
			{
				int num = 1000;
				int num2 = 0;
				DateTime utcNow = DateTime.UtcNow;
				IRecordSet val2 = input[0];
				long memoryUsage;
				try
				{
					foreach (KeyValuePair<string, string> item in UniqueAndCollapseEqualKeys(CompileRecordSet.ProcessDictionaryEntries<IRecordSet>(primaryKeyPosition, val2)))
					{
						val.Add(item.Key, item.Value);
						num2++;
						if (--num != 0)
						{
							continue;
						}
						if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
						{
							ULS.SendTraceTag(4048346u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "DictionaryCompiler: " + compiler.OwnerName + ": Added 1000 entries.");
						}
						num = 1000;
						if (secureSizeLimit > 0)
						{
							long length = val.Length;
							if (length > secureSizeLimit)
							{
								ULSEvent.eventLinguisticsDictionaryExceedsSizeLimit.Send(ULS.LogSourceName, compiler.CorrelationId, compiler.DictionaryName, compiler.OwnerName, sizeLimit);
								throw new MemoryLimitExceededException(string.Format(CultureInfo.InvariantCulture, "Size of dictionary exceeds the DictionarySizeLimit of {0} bytes.", new object[1] { secureSizeLimit }));
							}
							if (length > warningSizeLimit && !warningEmitted)
							{
								warningEmitted = true;
								ULSEvent.eventLinguisticsDictionaryCloseToSizeLimit.Send(ULS.LogSourceName, compiler.CorrelationId, compiler.DictionaryName, compiler.OwnerName, sizeLimit);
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
					ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, compiler.CorrelationId, Guid.Empty, compiler.DictionaryName, ((object)(Components)1).ToString(), ex.Message);
					ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, compiler.CorrelationId, Guid.Empty, compiler.DictionaryName, ((object)(Components)1).ToString(), ex.Message);
					throw;
				}
				finally
				{
					val.CloseFeeding();
				}
				double totalMilliseconds = (DateTime.UtcNow - utcNow).TotalMilliseconds;
				ULSEvent.eventLinguisticsDictionaryCompilationCompleted.Send(ULS.LogSourceName, compiler.CorrelationId, compiler.DictionaryName, num2, (long)totalMilliseconds, memoryUsage / 1048576, val.Length / 1048576);
				ULSEvent.eventLinguisticsDictionaryCompilationCompletedMonitoring.Send(ULS.LogSourceName, compiler.CorrelationId, compiler.DictionaryName, num2, (long)totalMilliseconds, memoryUsage / 1048576, val.Length / 1048576);
				if (secureSizeLimit > 0 && !warningEmitted)
				{
					ULSEvent.eventLinguisticsDictionaryFitsSizeLimit.Send(ULS.LogSourceName, compiler.CorrelationId, compiler.DictionaryName, compiler.OwnerName, sizeLimit);
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(4048347u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "DictionaryCompiler: " + compiler.OwnerName + ": Finished compilation, total time: {0}", new object[1] { totalMilliseconds });
				}
				if (!string.IsNullOrWhiteSpace(compiler.PerformanceCounterEntries))
				{
					PerformanceCounters.PerfmonInstanceSet(compiler.PerformanceCounterEntries, (long)num2);
				}
				resources.Add(new NamedBlob
				{
					Name = compiler.OutputField,
					Blob = val.GetAutomatonBuffer()
				});
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		private void WriteDictionaryAsFile()
		{
			dictionaryAssemblyPackager.BuildAssembly(compiler.FileName, properties, resources);
		}

		private byte[] SerializeManipulationPipeline()
		{
			if (compiler.SecondaryKeyFields != null)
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
			properties["DictionaryResource"] = compiler.OutputField;
			properties["DictionaryPackageVersion"] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}", new object[3] { 15, 0, 0 });
			properties["Transformation"] = ((object)compiler.Transformation).ToString();
			if (compiler.BuildVersion.HasValue && compiler.RevisionVersion.HasValue)
			{
				DateTime dateTimeFromDictionaryVersion = DictionaryVersion.GetDateTimeFromDictionaryVersion(compiler.BuildVersion.Value, compiler.RevisionVersion.Value);
				properties["CreationTime"] = dateTimeFromDictionaryVersion.ToString(CultureInfo.InvariantCulture);
			}
			if (!string.IsNullOrWhiteSpace(compiler.PerformanceCounterMatches))
			{
				properties["PerformanceCounterMatches"] = compiler.PerformanceCounterMatches;
			}
			if (compiler.SecondaryKeyFields != null)
			{
				properties["SecondaryKeys"] = string.Join(",", compiler.SecondaryKeyFields);
			}
			properties["PipelineStages"] = compiler.OutputFieldPrecompilationPipeline;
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
				ULS.SendTraceTag(41473043u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "The term frequency reader finds 0 results in the index.");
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

	private const string ComponentName = "DictionaryCompiler";

	private const long DefaultMaxMemoryUsageinBytes = 2147483648L;

	private Transformation transformation;

	private ITransformer transformer;

	public long? DictionarySizeLimit { get; set; }

	public long MaxMemoryInBytes { get; set; }

	public string KeyField { get; set; }

	public IEnumerable<string> SecondaryKeyFields { get; set; }

	public Transformation Transformation
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return transformation;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			transformation = value;
			transformer = TransformerFactory.Instance.Get(value);
		}
	}

	public bool ApplyCompletionAlternationExpansion { get; set; }

	public bool StoreFastTraversableInformation { get; set; }

	internal string OutputFieldPrecompilationPipeline { get; set; }

	internal string OutputField { get; set; }

	internal string OutputFieldProperties { get; set; }

	public string FileName { get; set; }

	public int MajorVersion { get; set; }

	public int MinorVersion { get; set; }

	public int? BuildVersion { get; set; }

	public int? RevisionVersion { get; set; }

	public string SigningKeyFile { get; set; }

	public bool DelaySign { get; set; }

	public string DictionaryName { get; set; }

	public string OwnerName { get; set; }

	public string CorrelationId { get; set; }

	public string PerformanceCounterEntries { get; set; }

	public string PerformanceCounterMatches { get; set; }

	public DictionaryCompiler()
	{
		MaxMemoryInBytes = 2147483648L;
		Transformation = (Transformation)0;
		OutputField = "Dictionary";
		OutputFieldPrecompilationPipeline = "ManipulationPipeline";
		OutputFieldProperties = "Properties";
	}

	internal CompileRecordSet Compile(IRecordSet input)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		IRecordTypeDescriptor recordType = input.Properties.RecordSetType.RecordType;
		IList<IUpdateableRecord> list = GenerateExpandedReusedRecordList(input);
		IUpdateableRecord complilationProperties = null;
		if (SecondaryKeyFields != null)
		{
			complilationProperties = EncodeSubkeys(list);
		}
		if ((int)Transformation != 0)
		{
			Transform(list, recordType);
		}
		IList<IUpdateableRecord> source = Sort(list);
		return CreateRecordSet((IRecordSet)new RecordListRecordSet((IRecord[])(object)source.ToArray()), (IRecord)(object)complilationProperties);
	}

	public void Compile(IRecordSet input, Stream outputDzaStream)
	{
		CompileRecordSet compileRecordSet = Compile(input);
		((RecordSet)compileRecordSet).MoveNext();
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		dictionary.Add(OutputField, ((RecordSet)compileRecordSet).Current[OutputField].Value as byte[]);
		dictionary.Add(OutputFieldPrecompilationPipeline, ((RecordSet)compileRecordSet).Current[OutputFieldPrecompilationPipeline].Value as byte[]);
		Dictionary<string, byte[]> dictionary2 = dictionary;
		if (SecondaryKeyFields != null)
		{
			dictionary2[SecondaryKeyPrefixConverter.ResourceName] = ((RecordSet)compileRecordSet).Current[SecondaryKeyPrefixConverter.ResourceName].Value as byte[];
		}
		Version version = DictionaryVersion.GenerateDictionaryVersion(MajorVersion, MinorVersion, BuildVersion ?? (-1), RevisionVersion ?? (-1));
		ZipFileResourceCreator.BuildZipResource(DictionaryName, version.ToString(), outputDzaStream, compileRecordSet.GetProperties(), (IReadOnlyDictionary<string, byte[]>)dictionary2);
	}

	internal IRecordSetTypeDescriptor CreateDictionaryOutputRecordSetType()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		List<FieldOccurrence> list = new List<FieldOccurrence>();
		list.Add(new FieldOccurrence(OutputFieldProperties, (ITypeDescriptor)(object)BuiltInTypes.BucketType, 0, false));
		list.Add(new FieldOccurrence(OutputField, (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, false));
		list.Add(new FieldOccurrence(OutputFieldPrecompilationPipeline, (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, false));
		List<FieldOccurrence> list2 = list;
		if (SecondaryKeyFields != null)
		{
			list2.Add(new FieldOccurrence(SecondaryKeyPrefixConverter.ResourceName, (ITypeDescriptor)(object)BuiltInTypes.BlobType, 0, true));
		}
		return RecordSetTypeDescriptors.Create(RecordTypeDescriptors.Create((IEnumerable<FieldOccurrence>)list2), 1);
	}

	internal IRecordSetTypeDescriptor CreateDictionaryPropsAndResourceRecordSetType()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		IRecordTypeDescriptor val = RecordTypeDescriptors.Create((FieldOccurrence[])(object)new FieldOccurrence[2]
		{
			new FieldOccurrence("CompilationProperties", (ITypeDescriptor)(object)BuiltInTypes.BucketType, 0, false),
			new FieldOccurrence("CompilationResource", (ITypeDescriptor)(object)BuiltInTypes.BlobType, 1, false)
		});
		return RecordSetTypeDescriptors.Create(val, 1);
	}

	internal IList<IUpdateableRecord> GenerateExpandedReusedRecordList(IRecordSet recordSet)
	{
		List<IUpdateableRecord> list = new List<IUpdateableRecord>();
		foreach (IRecord item in (IEnumerable<IRecord>)recordSet)
		{
			foreach (IRecord item2 in ExpandByCompletionAlternation(item))
			{
				IUpdateableRecord val = RecordImplDescriptors.StandardImplementation(item.Descriptor.Type).CreateUpdatableRecord();
				val.UpdateFrom(item2);
				list.Add(val);
			}
		}
		return list;
	}

	internal IEnumerable<IRecord> ExpandByCompletionAlternation(IRecord rawRecord)
	{
		IField obj = rawRecord[KeyField];
		IStringField rawSuggestion = (IStringField)(object)((obj is IStringField) ? obj : null);
		if (!ApplyCompletionAlternationExpansion || rawSuggestion == null)
		{
			yield return rawRecord;
			yield break;
		}
		string[] parts = rawSuggestion.StringValue.Split(' ');
		if (parts.Length == 1)
		{
			yield return rawRecord;
			yield break;
		}
		IUpdateableRecord holder = RecordImplDescriptors.StandardImplementation(rawRecord.Descriptor.Type).CreateUpdatableRecord();
		IUpdateableField obj2 = holder[KeyField];
		IUpdateableStringField suggestion = (IUpdateableStringField)(object)((obj2 is IUpdateableStringField) ? obj2 : null);
		if (suggestion == null)
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Internal error: The key field (\"{0}\") has to be an IUpdateableStringField.", new object[1] { KeyField }));
		}
		holder.UpdateFrom(rawRecord);
		try
		{
			string[] array = parts;
			foreach (string part in array)
			{
				suggestion.StringValue = part + " " + ((IField)rawSuggestion).Value;
				yield return (IRecord)(object)holder;
			}
		}
		finally
		{
		}
	}

	internal IUpdateableRecord EncodeSubkeys(IList<IUpdateableRecord> records)
	{
		Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression.Encoder encoder = PipelineStagesFactory.DeserializeStage(1).GetEncoder(KeyField, SecondaryKeyFields);
		foreach (IUpdateableRecord record in records)
		{
			encoder.RewriteRecord(record);
		}
		return CreatePropertiesRecord(encoder.GetCompilationProperties(), encoder.GetCompilationResource());
	}

	internal void Transform(IList<IUpdateableRecord> recordSet, IRecordTypeDescriptor type)
	{
		int num = type.Position(KeyField);
		foreach (IUpdateableRecord item in recordSet)
		{
			item[num].Value = transformer.Normalize(item[num].Value as string);
		}
	}

	internal List<IUpdateableRecord> Sort(IList<IUpdateableRecord> input)
	{
		return input.OrderBy((IUpdateableRecord r) => (string)r[KeyField].Value, new KeyComparer()).ToList();
	}

	internal IUpdateableRecord CreatePropertiesRecord(IDictionary<string, string> converterProperties, byte[] compilationResource)
	{
		IUpdateableBucketField standardBucketField = StandardFields.GetStandardBucketField((IList<KeyValuePair<FieldOccurrence, IField>>)new List<KeyValuePair<FieldOccurrence, IField>>());
		if (converterProperties != null)
		{
			foreach (KeyValuePair<string, string> converterProperty in converterProperties)
			{
				standardBucketField.AddField(converterProperty.Key, (IField)(object)StandardFields.GetStandardStringField(converterProperty.Value), (ITypeDescriptor)(object)BuiltInTypes.StringType);
			}
		}
		if (!string.IsNullOrWhiteSpace(CorrelationId))
		{
			standardBucketField.AddField("CorrelationId", (IField)(object)StandardFields.GetStandardStringField(CorrelationId), (ITypeDescriptor)(object)BuiltInTypes.StringType);
		}
		IUpdateableRecord val = RecordImplDescriptors.StandardImplementation(CreateDictionaryPropsAndResourceRecordSetType().RecordType).CreateUpdatableRecord();
		val["CompilationProperties"] = (IUpdateableField)(object)standardBucketField;
		IUpdateableBlobField standardBlobField = StandardFields.GetStandardBlobField(compilationResource);
		val["CompilationResource"] = (IUpdateableField)(object)standardBlobField;
		return val;
	}

	internal CompileRecordSet CreateRecordSet(IRecordSet input, IRecord complilationProperties)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		List<IRecordSet> list = new List<IRecordSet>();
		list.Add(input);
		List<IRecordSet> list2 = list;
		if (complilationProperties != null)
		{
			list2.Add((IRecordSet)new RecordListRecordSet((IRecord[])(object)new IRecord[1] { complilationProperties }));
		}
		return new CompileRecordSet(this, list2);
	}
}
