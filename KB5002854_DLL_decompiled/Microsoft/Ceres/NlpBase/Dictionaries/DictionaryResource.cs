using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.Automata;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.Dictionaries.MultiTenancyAndCompression;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class DictionaryResource : IDictionaryResourceInternal, IDictionaryResource
{
	internal const string InvalidDictionaryResourcePackageFormat = "Invalid Dictionary Resource Package Format ({0}), expected version: {1}.{2}.{3}.x";

	private DictionaryHandle handle;

	public Automaton Automaton => handle.Automaton;

	IEnumerable<string> IDictionaryResource.SecondaryKeys => handle.SecondaryKeys;

	public Transformation Transformation => handle.Transformation;

	public string PerformanceCounterMatches => handle.PerformanceCounterMatches;

	public Version Version => handle.Version;

	public DateTime CreationTime => handle.CreationTime;

	public DictionaryHandle DictionaryHandle
	{
		get
		{
			return handle;
		}
		protected set
		{
			handle = value;
		}
	}

	public DictionaryResource(INlpResource dictionaryResource)
	{
		handle = Reload(dictionaryResource);
	}

	internal static void CheckPackageVersion(string version)
	{
		try
		{
			Version version2 = new Version(version);
			if (!version2.Major.Equals(15) || !version2.Minor.Equals(0) || !version2.Build.Equals(0))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid Dictionary Resource Package Format ({0}), expected version: {1}.{2}.{3}.x", version, 15, 0, 0));
			}
		}
		catch (ArgumentException innerException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid Dictionary Resource Package Format ({0}), expected version: {1}.{2}.{3}.x", version, 15, 0, 0), innerException);
		}
	}

	protected static DictionaryHandle Reload(INlpResource dictionaryResource)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (dictionaryResource == null)
		{
			throw new ArgumentException("Resource can not be null.");
		}
		DictionaryHandle updatedDictionary = default(DictionaryHandle);
		if (dictionaryResource is EmptyNlpResource)
		{
			updatedDictionary.LazyAutomaton = new Lazy<Automaton>();
			updatedDictionary.Decoders = null;
			updatedDictionary.Transformation = (Transformation)0;
			updatedDictionary.Version = new Version(0, 0, 0, 0);
			updatedDictionary.CreationTime = DateTime.MinValue;
			return updatedDictionary;
		}
		Guid result = Guid.Empty;
		if (!dictionaryResource.Properties.TryGetValue("CorrelationId", out var correlationId))
		{
			correlationId = string.Empty;
		}
		else if (Guid.TryParse(correlationId, out result))
		{
			ULS.CorrelationStart(result);
		}
		try
		{
			CheckPackageVersion(dictionaryResource["DictionaryPackageVersion"]);
			updatedDictionary.Name = dictionaryResource.Name.Name;
			updatedDictionary.Version = dictionaryResource.Name.Version;
			if (dictionaryResource.Properties.TryGetValue("Transformation", out var value) && !Enum.TryParse<Transformation>(value, out updatedDictionary.Transformation))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unknown Transformation: {0}.", new object[1] { value }));
			}
			updatedDictionary.CreationTime = DateTime.MinValue;
			if (dictionaryResource.Properties.TryGetValue("CreationTime", out var value2) && !DateTime.TryParse(value2, CultureInfo.InvariantCulture, DateTimeStyles.None, out updatedDictionary.CreationTime))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Could not parse DateTime: {0}.", new object[1] { value2 }));
			}
			updatedDictionary.PerformanceCounterMatches = (dictionaryResource.Properties.TryGetValue("PerformanceCounterMatches", out var value3) ? value3 : null);
			if (dictionaryResource.Properties.TryGetValue("SecondaryKeys", out var value4))
			{
				updatedDictionary.SecondaryKeys = value4.Split(',').ToList();
			}
			updatedDictionary.Decoders = null;
			if (dictionaryResource.Properties.ContainsKey("PipelineStages"))
			{
				InitializeManipulationPipeline(dictionaryResource, ref updatedDictionary);
			}
			if (dictionaryResource is IDisposable)
			{
				using Stream stream = dictionaryResource.OpenResource(dictionaryResource["DictionaryResource"]);
				Automaton automaton = Automaton.Load(stream);
				updatedDictionary.LazyAutomaton = new Lazy<Automaton>(() => automaton, isThreadSafe: true);
			}
			else
			{
				updatedDictionary.LazyAutomaton = new Lazy<Automaton>(delegate
				{
					try
					{
						using Stream stream2 = dictionaryResource.OpenResource(dictionaryResource["DictionaryResource"]);
						return Automaton.Load(stream2);
					}
					catch (Exception ex)
					{
						ULSEvent.eventLinguisticsDictionaryDeploymentFailed.Send(ULS.LogSourceName, correlationId, Guid.Empty, dictionaryResource.Name.Name, ((object)(Components)4).ToString(), ex.Message);
						ULSEvent.eventLinguisticsDictionaryDeploymentFailedMonitoring.Send(ULS.LogSourceName, correlationId, Guid.Empty, dictionaryResource.Name.Name, ((object)(Components)4).ToString(), ex.Message);
						throw;
					}
				}, isThreadSafe: true);
			}
			ULSEvent.eventLinguisticsDictionaryDeploymentProvisioningCompleted.Send(ULS.LogSourceName, correlationId, dictionaryResource.Name.Name, dictionaryResource.Name.Version.ToString());
			ULSEvent.eventLinguisticsDictionaryDeploymentProvisioningCompletedMonitoring.Send(ULS.LogSourceName, correlationId, dictionaryResource.Name.Name, dictionaryResource.Name.Version.ToString());
			return updatedDictionary;
		}
		finally
		{
			if (result != Guid.Empty)
			{
				ULS.CorrelationEnd();
			}
			if (dictionaryResource is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private static void InitializeManipulationPipeline(INlpResource dictionaryResource, ref DictionaryHandle updatedDictionary)
	{
		using Stream stream = dictionaryResource.OpenResource(dictionaryResource["PipelineStages"]);
		if (stream == null)
		{
			return;
		}
		updatedDictionary.Decoders = new List<Decoder>();
		int stage;
		while ((stage = stream.ReadByte()) != -1)
		{
			PipelineStage pipelineStage = PipelineStagesFactory.DeserializeStage(stage);
			if (pipelineStage != null)
			{
				updatedDictionary.Decoders.Add(pipelineStage.GetDecoder(dictionaryResource));
			}
		}
	}
}
