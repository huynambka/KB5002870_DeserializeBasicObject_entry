using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Ceres.ContentEngine.NlpOperators.Dictionary.Deployment;
using Microsoft.Ceres.ContentEngine.Processing;
using Microsoft.Ceres.ContentEngine.Processing.Writer;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.NlpBase.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Deployment;

internal sealed class DictionaryRepositoryWriterEvaluator : SinkProducerEvaluator<DictionaryRepositoryWriterOperator>
{
	internal sealed class DictionaryWriterProducer : AbstractWriterProducer<DictionaryRepositoryWriterOperator>
	{
		private readonly IPackageManagerHolder dynamicComponentThatGetServicesInjected;

		private readonly DictionaryAssemblyPackagerAndRepositoryWriter dictionaryAssemblyPackagerAndRepositoryWriter;

		private readonly string signingKeyFileName;

		private IPackageManager PackageManager => dynamicComponentThatGetServicesInjected.PackageManager;

		public DictionaryWriterProducer(DictionaryRepositoryWriterOperator op, IEvaluationContext context, bool forward, IPackageManagerHolder dynamicComponentThatGetServicesInjected)
			: base(context, forward)
		{
			signingKeyFileName = CreateSiginingKeyFileForEmbeddedResource();
			this.dynamicComponentThatGetServicesInjected = dynamicComponentThatGetServicesInjected;
			dictionaryAssemblyPackagerAndRepositoryWriter = new DictionaryAssemblyPackagerAndRepositoryWriter(this.dynamicComponentThatGetServicesInjected, op.AssemblyName, op.AssemblyMajorVersion, op.AssemblyMinorVersion, signingKeyFileName, delaySign: false);
		}

		protected override void ReleaseManagedResources()
		{
			base.ReleaseManagedResources();
			if (!string.IsNullOrEmpty(signingKeyFileName))
			{
				File.Delete(signingKeyFileName);
			}
		}

		private static string CreateSiginingKeyFileForEmbeddedResource()
		{
			string tempFileName = Path.GetTempFileName();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string resourceName = executingAssembly.GetName().Name + ".Dictionary.Deployment.pubkey.snk";
			ExtractResourceFromAssemblyAndWriteToFile(executingAssembly, resourceName, tempFileName);
			return tempFileName;
		}

		private static void ExtractResourceFromAssemblyAndWriteToFile(Assembly assembly, string resourceName, string resourceFileName)
		{
			using Stream stream = assembly.GetManifestResourceStream(resourceName);
			if (stream != null)
			{
				using (Stream destination = File.OpenWrite(resourceFileName))
				{
					stream.CopyTo(destination);
					return;
				}
			}
		}

		protected override void CloseWriter()
		{
		}

		protected override bool FlushWriter()
		{
			return false;
		}

		protected override void Initialize()
		{
		}

		protected override void Open()
		{
		}

		protected override void Write(IRecord record)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.CorrelationId) && Guid.TryParse(((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.CorrelationId, out var result))
			{
				flag = true;
				ULS.CorrelationStart(result);
			}
			try
			{
				WriteInternal(record);
			}
			finally
			{
				if (flag)
				{
					ULS.CorrelationEnd();
				}
			}
		}

		private void WriteInternal(IRecord record)
		{
			DateTime utcNow = DateTime.UtcNow;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(2218206u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, ComponentName + ": RepositoryWriter: Started creating assembly ({0})", new object[1] { utcNow });
			}
			if (PackageManager != null)
			{
				string assemblyTempFileName = GetAssemblyTempFileName(((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyName);
				try
				{
					IDictionary<string, string> assemblyProperties = FindAssemblyProperties(record);
					IList<NamedBlob> blobsInRecord = FindBlobsInRecord(record);
					dictionaryAssemblyPackagerAndRepositoryWriter.CreateAssemblyAndDeployAssembly(assemblyTempFileName, assemblyProperties, blobsInRecord, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.PerformanceCounterDictionarySize);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
					{
						double totalMilliseconds = (DateTime.UtcNow - utcNow).TotalMilliseconds;
						ULS.SendTraceTag(2218207u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": RepositoryWriter: Finished deploying, deployment total time: {0}", new object[1] { totalMilliseconds });
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.CorrelationId, Guid.Empty, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyName, ((object)(Components)2).ToString(), ex.Message);
					throw;
				}
				finally
				{
					DeleteAssemblyFile(assemblyTempFileName);
				}
				try
				{
					dictionaryAssemblyPackagerAndRepositoryWriter.DeleteAllButTheLastTwoVersionsFromPackageManager(((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyName, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyMajorVersion, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyMinorVersion);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
					{
						ULS.SendTraceTag(2218208u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": RepositoryWriter: Deleted old versions.");
					}
					return;
				}
				catch (Exception ex2)
				{
					ULSEvent.eventLinguisticsDictionaryDeploymentFailedToDeleteOldVersions.Send(ULS.LogSourceName, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.CorrelationId, Guid.Empty, ((RecordProducerBase<DictionaryRepositoryWriterOperator>)(object)this).Operator.AssemblyName, ((object)(Components)2).ToString(), ex2.Message);
					throw;
				}
			}
			ULS.SendTraceTag(2218209u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)10, ComponentName + ": RepositoryWriter: PackageManager not available.");
		}

		private IList<NamedBlob> FindBlobsInRecord(IRecord record)
		{
			IList<NamedBlob> list = new List<NamedBlob>();
			bool flag = false;
			bool flag2 = true;
			string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
			Directory.CreateDirectory(path);
			for (int i = 0; i < ((IFieldTuple)record).Count; i++)
			{
				IField val = ((IFieldTuple)record)[i];
				IBlobField val2 = (IBlobField)(object)((val is IBlobField) ? val : null);
				if (val2 != null)
				{
					flag = true;
					if (((IField)val2).Value != null)
					{
						flag2 = false;
						NamedBlob namedBlob = new NamedBlob();
						namedBlob.Name = GetFieldName(record, i);
						namedBlob.Blob = (byte[])((IField)val2).Value;
						NamedBlob item = namedBlob;
						list.Add(item);
					}
				}
			}
			if (flag && flag2)
			{
				Directory.Delete(path);
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2218210u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": RepositoryWriter: All encountered blob fields were empty.");
				}
			}
			return list;
		}

		private static string GetFieldName(IRecord record, int position)
		{
			return record.Descriptor.Type.Name(position);
		}

		private static string GetAssemblyTempFileName(string assemblyName)
		{
			string text = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, assemblyName);
			return text2 + ".dll";
		}

		private void DeleteAssemblyFile(string assemblyFileName)
		{
			string directoryName = Path.GetDirectoryName(assemblyFileName);
			if (directoryName == null)
			{
				return;
			}
			IEnumerable<string> enumerable = Directory.EnumerateFiles(directoryName);
			foreach (string item in enumerable)
			{
				File.Delete(item);
			}
			try
			{
				Directory.Delete(directoryName);
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(2218211u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)15, ComponentName + ": Failed to delete temporary directory: {0}", new object[1] { ex });
			}
		}

		internal IDictionary<string, string> FindAssemblyProperties(IRecord record)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = FindFirstBucketField(record);
			if (num >= 0)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2220032u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": " + $"RepositoryWriter: Using bucket field in position {num} for dictionary assembly properties");
				}
				IBucketField val = (IBucketField)((IFieldTuple)record)[num];
				for (int i = 0; i < val.FieldCount; i++)
				{
					object value = val[i].Value;
					if (value != null)
					{
						string key = val.Name(i);
						string value2 = value.ToString();
						dictionary.Add(key, value2);
					}
				}
			}
			else if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220033u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, ComponentName + ": RepositoryWriter: Found no bucket field in record: no assembly properties set on Dictionary assembly");
			}
			return dictionary;
		}

		internal static int FindFirstBucketField(IRecord record)
		{
			int num = 0;
			foreach (IField item in (IEnumerable<IField>)record)
			{
				if (item is IBucketField)
				{
					return num;
				}
				num++;
			}
			return -1;
		}
	}

	private static readonly string ComponentName = typeof(DictionaryRepositoryWriterEvaluator).FullName;

	private readonly IPackageManagerHolder dynamicComponentThatGetServicesInjected;

	public DictionaryRepositoryWriterEvaluator(IPackageManagerHolder dynamicComponentThatGetServicesInjected)
	{
		this.dynamicComponentThatGetServicesInjected = dynamicComponentThatGetServicesInjected;
	}

	protected override IRecordProducer GetProducer(DictionaryRepositoryWriterOperator op, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new DictionaryWriterProducer(op, context, forward: false, dynamicComponentThatGetServicesInjected);
	}
}
