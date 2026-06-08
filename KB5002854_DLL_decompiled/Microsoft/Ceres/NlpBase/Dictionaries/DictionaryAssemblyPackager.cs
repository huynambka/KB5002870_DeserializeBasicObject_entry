using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Ceres.CoreServices.Utils.Assemblies.AssemblyCreator;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

internal class DictionaryAssemblyPackager
{
	private static readonly string ComponentName = typeof(DictionaryAssemblyPackager).FullName;

	private readonly string assemblyName;

	private readonly int assemblyMajorVersion;

	private readonly int assemblyMinorVersion;

	private readonly int assemblyBuildVersion;

	private readonly int assemblyRevisionVersion;

	private readonly string signingKeyFile;

	private readonly bool delaySign;

	private static readonly Assembly ThisAssembly = Assembly.GetExecutingAssembly();

	public DictionaryAssemblyPackager(string assemblyName, int assemblyMajorVersion, int assemblyMinorVersion, string signingKeyFile, bool delaySign)
		: this(assemblyName, assemblyMajorVersion, assemblyMinorVersion, -1, -1, signingKeyFile, delaySign)
	{
	}

	public DictionaryAssemblyPackager(string assemblyName, int assemblyMajorVersion, int assemblyMinorVersion, int assemblyBuildVersion, int assemblyRevisionVersion, string signingKeyFile, bool delaySign)
	{
		this.assemblyName = assemblyName;
		this.assemblyMajorVersion = assemblyMajorVersion;
		this.assemblyMinorVersion = assemblyMinorVersion;
		this.assemblyBuildVersion = assemblyBuildVersion;
		this.assemblyRevisionVersion = assemblyRevisionVersion;
		this.signingKeyFile = signingKeyFile;
		this.delaySign = delaySign;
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
				ULS.SendTraceTag(4048343u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, ComponentName + ": Creating Dictionary assembly '{0}' in file '{1}' containing {2} blobs", new object[3] { assemblyName, assemblyFileName, array.Length });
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
		return DictionaryVersion.GenerateDictionaryVersion(assemblyMajorVersion, assemblyMinorVersion, assemblyBuildVersion, assemblyRevisionVersion);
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
