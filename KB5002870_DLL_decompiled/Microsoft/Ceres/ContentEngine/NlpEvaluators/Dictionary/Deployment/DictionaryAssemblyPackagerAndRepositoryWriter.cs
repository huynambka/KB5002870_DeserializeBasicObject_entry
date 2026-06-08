using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.CoreServices.Utils.Assemblies.AssemblyCreator;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.Dictionary.Deployment;

internal class DictionaryAssemblyPackagerAndRepositoryWriter
{
	private static readonly string ComponentName = typeof(DictionaryAssemblyPackagerAndRepositoryWriter).FullName;

	private static readonly DateTime Jan1St2000 = new DateTime(2000, 1, 1);

	private readonly IPackageManagerHolder packageManagerHolder;

	private readonly string assemblyName;

	private readonly int assemblyMajorVersion;

	private readonly int assemblyMinorVersion;

	private readonly int assemblyBuildVersion;

	private readonly int assemblyRevisionVersion;

	private readonly string signingKeyFile;

	private readonly bool delaySign;

	private static readonly Assembly ThisAssembly = Assembly.GetExecutingAssembly();

	private IPackageManager PackageManager => packageManagerHolder.PackageManager;

	public DictionaryAssemblyPackagerAndRepositoryWriter(IPackageManagerHolder packageManagerHolder, string assemblyName, int assemblyMajorVersion, int assemblyMinorVersion, string signingKeyFile, bool delaySign)
		: this(packageManagerHolder, assemblyName, assemblyMajorVersion, assemblyMinorVersion, -1, -1, signingKeyFile, delaySign)
	{
	}

	public DictionaryAssemblyPackagerAndRepositoryWriter(IPackageManagerHolder packageManagerHolder, string assemblyName, int assemblyMajorVersion, int assemblyMinorVersion, int assemblyBuildVersion, int assemblyRevisionVersion, string signingKeyFile, bool delaySign)
	{
		this.packageManagerHolder = packageManagerHolder;
		this.assemblyName = assemblyName;
		this.assemblyMajorVersion = assemblyMajorVersion;
		this.assemblyMinorVersion = assemblyMinorVersion;
		this.assemblyBuildVersion = assemblyBuildVersion;
		this.assemblyRevisionVersion = assemblyRevisionVersion;
		this.signingKeyFile = signingKeyFile;
		this.delaySign = delaySign;
	}

	public void CreateAssemblyAndDeployAssembly(string assemblyFullPathFileName, IDictionary<string, string> assemblyProperties, IList<NamedBlob> blobsInRecord, string performanceCounterDictionarySize)
	{
		AssemblyName assemblyName = BuildAssembly(assemblyFullPathFileName, assemblyProperties, blobsInRecord);
		if (assemblyName == null)
		{
			return;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2218204u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Deploying dictionary {0} to the repository", new object[1] { assemblyName });
		}
		using Stream stream = File.OpenRead(assemblyFullPathFileName);
		AddDllExtensionToAssemblySimpleName(assemblyName);
		PackageManager.Deploy(assemblyName, stream);
		if (!assemblyProperties.TryGetValue("CorrelationId", out var value))
		{
			value = string.Empty;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assemblyName.Name);
		if (!string.IsNullOrWhiteSpace(performanceCounterDictionarySize))
		{
			PerformanceCounters.PerfmonInstanceSet(performanceCounterDictionarySize, stream.Length);
		}
		ULSEvent.eventLinguisticsDictionaryProvisioningStarted.Send(ULS.LogSourceName, value, fileNameWithoutExtension, stream.Length, assemblyName.Version.ToString());
		ULSEvent.eventLinguisticsDictionaryProvisioningStartedMonitoring.Send(ULS.LogSourceName, value, fileNameWithoutExtension, stream.Length, assemblyName.Version.ToString());
	}

	internal void DeleteAllButTheLastTwoVersionsFromPackageManager(string assemblySimpleName, int majorVersion, int minorVersion)
	{
		PackageManagerExtensions.RemoveOldVersions(PackageManager, assemblySimpleName, majorVersion, minorVersion);
	}

	private static void AddDllExtensionToAssemblySimpleName(AssemblyName nameOfAssembly)
	{
		if (".dll" != Path.GetExtension(nameOfAssembly.Name))
		{
			nameOfAssembly.Name += ".dll";
		}
	}

	public AssemblyName BuildAssembly(string assemblyFileName, IDictionary<string, string> assemblyProperties, IList<NamedBlob> blobsInRecord)
	{
		string[] array = SaveBlobsToTempFiles(blobsInRecord);
		try
		{
			if (array == null)
			{
				return null;
			}
			AssemblyCreatorParameters val = SetUpAssemblyCreatorParameters(assemblyFileName, assemblyProperties);
			AssemblyName assemblyName = val.AssemblyName;
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
			{
				ULS.SendTraceTag(2218205u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Creating Dictionary assembly '{0}' in file '{1}' containing {2} blobs", new object[3] { assemblyName, assemblyFileName, array.Length });
			}
			AssemblyFactory.CreateAssembly(val, false, false, array);
			return assemblyName;
		}
		finally
		{
			DeleteBlobFieldTempFilesAndTheDirectoryTheyResideIn(array);
		}
	}

	private AssemblyCreatorParameters SetUpAssemblyCreatorParameters(string assemblyFileName, IEnumerable<KeyValuePair<string, string>> assemblyProperties)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		AssemblyName assemblyName = CreateDictionaryAssemblyName();
		Version assemblyFileVersion = GetAssemblyFileVersion();
		AssemblyCreatorParameters val = new AssemblyCreatorParameters();
		val.AssemblyName = assemblyName;
		val.OutputFile = assemblyFileName;
		val.KeyFileName = signingKeyFile;
		val.Company = GetAttributeFromAssembly<AssemblyCompanyAttribute>("Company");
		val.Product = GetAttributeFromAssembly<AssemblyProductAttribute>("Product");
		val.Copyright = GetAttributeFromAssembly<AssemblyCopyrightAttribute>("Copyright");
		val.Trademark = GetAttributeFromAssembly<AssemblyTrademarkAttribute>("Trademark");
		val.DelaySign = delaySign;
		val.FileVersion = assemblyFileVersion.ToString();
		val.ProductVersion = assemblyFileVersion.ToString();
		val.Title = GetAttributeFromAssembly<AssemblyTitleAttribute>("Title");
		val.Description = GetAttributeFromAssembly<AssemblyDescriptionAttribute>("Description");
		AssemblyCreatorParameters val2 = val;
		if (assemblyProperties != null)
		{
			foreach (KeyValuePair<string, string> assemblyProperty in assemblyProperties)
			{
				val2.AssemblyProperties.Add(assemblyProperty.Key, assemblyProperty.Value);
			}
		}
		return val2;
	}

	private static string GetAttributeFromAssembly<T>(string propertyName)
	{
		object[] customAttributes = ThisAssembly.GetCustomAttributes(typeof(T), inherit: false);
		if (customAttributes.Length > 0)
		{
			PropertyInfo property = typeof(T).GetProperty(propertyName);
			return (string)property.GetValue(customAttributes[0], null);
		}
		return null;
	}

	private AssemblyName CreateDictionaryAssemblyName()
	{
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = this.assemblyName;
		assemblyName.Version = ((assemblyBuildVersion != -1 && assemblyRevisionVersion != -1) ? ThisAssembly.GetName().Version : GetAssemblyFileVersion());
		return assemblyName;
	}

	private Version GetAssemblyFileVersion()
	{
		if (assemblyBuildVersion != -1 && assemblyRevisionVersion != -1)
		{
			return new Version(assemblyMajorVersion, assemblyMinorVersion, assemblyBuildVersion, assemblyRevisionVersion);
		}
		int days = (DateTime.UtcNow - Jan1St2000).Days;
		int num = (int)DateTime.UtcNow.TimeOfDay.TotalSeconds;
		return new Version(assemblyMajorVersion, assemblyMinorVersion, days, num / 2);
	}

	private static string[] SaveBlobsToTempFiles(IList<NamedBlob> blobs)
	{
		List<string> list = new List<string>();
		if (blobs == null || blobs.Count == 0)
		{
			return list.ToArray();
		}
		string text = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
		Directory.CreateDirectory(text);
		foreach (NamedBlob blob in blobs)
		{
			string text2 = Path.Combine(text, blob.Name);
			File.WriteAllBytes(text2, blob.Blob);
			list.Add(text2);
		}
		return list.ToArray();
	}

	private static void DeleteBlobFieldTempFilesAndTheDirectoryTheyResideIn(string[] blobFieldsTempFiles)
	{
		if (blobFieldsTempFiles != null && blobFieldsTempFiles.Length != 0)
		{
			foreach (string path in blobFieldsTempFiles)
			{
				File.Delete(path);
			}
			string directoryName = Path.GetDirectoryName(blobFieldsTempFiles[0]);
			if (directoryName != null)
			{
				Directory.Delete(directoryName);
			}
		}
	}
}
