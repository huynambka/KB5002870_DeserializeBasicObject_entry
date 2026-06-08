using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeCachedAssemblyGroup : ISerializable, IValidatable
{
	internal class DependentAssembly
	{
		internal Version OldVersionLowerBound;

		internal Version OldVersionUpperBound;

		internal string AssemblyFileLookupKey;
	}

	internal const string ConfigurationFileName = "web.config";

	private Dictionary<string, SPUserCodeCachedAssemblyGroupFile> filesByFileName = new Dictionary<string, SPUserCodeCachedAssemblyGroupFile>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, SPUserCodeCachedAssemblyGroupFile> assembliesByStrongName = new Dictionary<string, SPUserCodeCachedAssemblyGroupFile>(StringComparer.OrdinalIgnoreCase);

	private bool m_builtDependentAssemblyList;

	private Dictionary<string, List<DependentAssembly>> m_AssemblyBindings;

	private object lockObject = new object();

	private SPUserCodeAssemblyGroupId userCodeAssemblyGroupId;

	private string rootDirectoryPath;

	private DateTime lastAccessedTime;

	private static readonly string SerializedUserCodeAssemblyGroupIdKey = "UserCodeAssemblyGroupId";

	private static readonly string SerializedRootDirectoryPathKey = "RootDirectoryPath";

	private static readonly string SerializedFilesByFileNameKey = "FilesByFileName";

	private static readonly string SerializedAssembliesByStrongNameKey = "AssembliesByStrongName";

	public SPUserCodeAssemblyGroupId UserCodeAssemblyGroupId => userCodeAssemblyGroupId;

	public string RootDirectoryPath => rootDirectoryPath;

	public DateTime LastAccessedTime => lastAccessedTime;

	public SPUserCodeCachedAssemblyGroup(SPUserCodeAssemblyGroupId userCodeAssemblyGroupId, string rootDirectoryPath)
	{
		this.userCodeAssemblyGroupId = userCodeAssemblyGroupId;
		this.rootDirectoryPath = rootDirectoryPath;
	}

	private SPUserCodeCachedAssemblyGroup(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		userCodeAssemblyGroupId = (SPUserCodeAssemblyGroupId)info.GetValue(SerializedUserCodeAssemblyGroupIdKey, typeof(SPUserCodeAssemblyGroupId));
		rootDirectoryPath = info.GetString(SerializedRootDirectoryPathKey);
		filesByFileName = (Dictionary<string, SPUserCodeCachedAssemblyGroupFile>)info.GetValue(SerializedFilesByFileNameKey, typeof(Dictionary<string, SPUserCodeCachedAssemblyGroupFile>));
		assembliesByStrongName = (Dictionary<string, SPUserCodeCachedAssemblyGroupFile>)info.GetValue(SerializedAssembliesByStrongNameKey, typeof(Dictionary<string, SPUserCodeCachedAssemblyGroupFile>));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue(SerializedUserCodeAssemblyGroupIdKey, UserCodeAssemblyGroupId);
		info.AddValue(SerializedRootDirectoryPathKey, RootDirectoryPath);
		info.AddValue(SerializedFilesByFileNameKey, filesByFileName);
		info.AddValue(SerializedAssembliesByStrongNameKey, assembliesByStrongName);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ".UserCodeAssemblyGroupId = \"{0}\"", new object[1] { UserCodeAssemblyGroupId }));
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", .RootDirectoryPath = \"{0}\"", new object[1] { RootDirectoryPath }));
		return stringBuilder.ToString();
	}

	public void Validate()
	{
		lastAccessedTime = DateTime.Now;
		if (!Directory.Exists(RootDirectoryPath))
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909093u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("RootDirectoryDoesNotExistsException", "SPUserCodeCachedAssemblyGroup")), "Root directory path: \"{0}\"", RootDirectoryPath);
		}
		foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> item in filesByFileName)
		{
			if (!File.Exists(item.Value.FullFileName))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909094u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDoesNotExistException", "SPUserCodeCachedAssemblyGroup")), "Full file name: \"{0}\"", item.Value.FullFileName);
			}
		}
		foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> item2 in assembliesByStrongName)
		{
			if (!File.Exists(item2.Value.FullFileName))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909095u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDoesNotExistException", "SPUserCodeCachedAssemblyGroup")), "Full file name: \"{0}\"", item2.Value.FullFileName);
			}
			if (!filesByFileName.ContainsKey(item2.Value.FileName))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909096u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorInStrongNameButNotFileNameException", "SPUserCodeCachedAssemblyGroup")), "Full file name: \"{0}\"", item2.Value.FullFileName);
			}
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(RootDirectoryPath);
		FileInfo[] files = directoryInfo.GetFiles();
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			bool flag = false;
			foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> item3 in filesByFileName)
			{
				if (string.Compare(item3.Value.FullFileName, fileInfo.FullName, StringComparison.OrdinalIgnoreCase) != 0 || fileInfo.Length != item3.Value.FileSize)
				{
					continue;
				}
				if (fileInfo.Extension.ToUpperInvariant() == ".DLL")
				{
					string strB = SPShimOutOfProcUtility.AssemblyCacheManager_GetStrongName(fileInfo.FullName);
					if (string.Compare(item3.Value.StrongName, strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						flag = true;
						break;
					}
				}
				else if (string.IsNullOrEmpty(item3.Value.StrongName))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909097u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorFileNotInMemoryException", "SPUserCodeCachedAssemblyGroup")), "Full file name: \"{0}\"", fileInfo.Name);
			}
		}
	}

	public void Add(SPUserCodeAssemblyFileDefinition[] fileDefinitions)
	{
		using (new ScopedValidator(this))
		{
			lock (lockObject)
			{
				foreach (SPUserCodeAssemblyFileDefinition assemblyGroupFileDefinition in fileDefinitions)
				{
					Add(assemblyGroupFileDefinition);
				}
			}
		}
	}

	public void Add(SPUserCodeAssemblyFileDefinition assemblyGroupFileDefinition)
	{
		using (new ScopedValidator(this))
		{
			lock (lockObject)
			{
				Verify.ArgumentNotNullTag(1717909098u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition, "assemblyGroupFileDefinition");
				Verify.ArgumentNotEmptyTag(1717909099u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition.FileName, "assemblyGroupFileDefinition.FileName");
				if ((assemblyGroupFileDefinition.FileContents == null || assemblyGroupFileDefinition.FileContents.Length == 0) && (assemblyGroupFileDefinition.FileStream == null || assemblyGroupFileDefinition.FileStream.Length == 0))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909100u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("assemblyGroupFileDefinition", SPResource.GetString("AssemblyGroupNeedsContentException")), "assemblyGroupFileDefinition.FileContents.Length = \"{0}\", assemblyGroupFileDefinition.FileStream.Length = \"{0}\"", (assemblyGroupFileDefinition.FileContents == null) ? "<null>" : assemblyGroupFileDefinition.FileContents.Length.ToString(CultureInfo.InvariantCulture), (assemblyGroupFileDefinition.FileStream == null) ? "<null>" : assemblyGroupFileDefinition.FileStream.Length.ToString(CultureInfo.InvariantCulture));
				}
				if (assemblyGroupFileDefinition.FileContents != null && assemblyGroupFileDefinition.FileContents.Length > 0 && assemblyGroupFileDefinition.FileStream != null && assemblyGroupFileDefinition.FileStream.Length > 0)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909101u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("assemblyGroupFileDefinition", SPResource.GetString("AssemblyGroupNeedsContentException")), "assemblyGroupFileDefinition.FileContents.Length = \"{0}\", assemblyGroupFileDefinition.FileStream.Length = \"{0}\"", (assemblyGroupFileDefinition.FileContents == null) ? "<null>" : assemblyGroupFileDefinition.FileContents.Length.ToString(CultureInfo.InvariantCulture), (assemblyGroupFileDefinition.FileStream == null) ? "<null>" : assemblyGroupFileDefinition.FileStream.Length.ToString(CultureInfo.InvariantCulture));
				}
				int num = 0;
				if (assemblyGroupFileDefinition.FileContents != null && assemblyGroupFileDefinition.FileContents.Length > 0)
				{
					num = assemblyGroupFileDefinition.FileContents.Length;
				}
				else if (assemblyGroupFileDefinition.FileStream != null && assemblyGroupFileDefinition.FileStream.Length > 0)
				{
					Verify.ArgumentWithinRangeTag(0u, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition.FileStream.Length, "assemblyGroupFileDefinition", 0L, 2147483647L);
					num = (int)assemblyGroupFileDefinition.FileStream.Length;
				}
				string text = Path.Combine(RootDirectoryPath, assemblyGroupFileDefinition.FileName);
				if (File.Exists(text))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909102u, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException(SPResource.GetString("FileAlreadyExistsException")), "cachedAssemblyGroupFileFullPath = {0}", text);
				}
				string directoryName = Path.GetDirectoryName(text);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
					SPUserCodeTracing.SendTraceTag(1714775398u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Created directory for user assembly. assembly Directory = \"{0}\"", directoryName);
				}
				try
				{
					using FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					if (assemblyGroupFileDefinition.FileContents != null)
					{
						fileStream.Write(assemblyGroupFileDefinition.FileContents, 0, assemblyGroupFileDefinition.FileContents.Length);
					}
					else if (assemblyGroupFileDefinition.FileStream != null)
					{
						byte[] array = new byte[262144];
						for (int i = 0; i < num; i += array.Length)
						{
							int val = num - i;
							int count = Math.Min(val, array.Length);
							int count2 = assemblyGroupFileDefinition.FileStream.Read(array, 0, count);
							fileStream.Write(array, 0, count2);
						}
					}
					if (assemblyGroupFileDefinition.FileStream != null)
					{
						assemblyGroupFileDefinition.FileStream.Dispose();
						assemblyGroupFileDefinition.FileStream = null;
					}
					fileStream.Flush();
					fileStream.Close();
					SPUserCodeTracing.SendTraceTag(1701392490u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Successfully created assembly cache file. this.UserCodeAssemblyGroupId = \"{0}\", cachedAssemblyGroupFileFullPath = \"{1}\", length = {2}", UserCodeAssemblyGroupId, text, num);
				}
				catch (Exception innerException)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909103u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCachingFileException"), innerException), "this.UserCodeAssemblyGroupId = \"{0}\", cachedAssemblyGroupFileFullPath = \"{1}\", length = {2}", UserCodeAssemblyGroupId, text, num);
				}
				string text2 = null;
				if (Path.GetExtension(text).ToUpperInvariant() == ".DLL")
				{
					text2 = SPShimOutOfProcUtility.AssemblyCacheManager_GetStrongName(text);
					if (string.IsNullOrEmpty(text2))
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909104u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NullOrEmptyStrongNameException")), null);
					}
				}
				SPUserCodeCachedAssemblyGroupFile value = new SPUserCodeCachedAssemblyGroupFile(RootDirectoryPath, assemblyGroupFileDefinition.FileName, text2, num);
				filesByFileName.Add(assemblyGroupFileDefinition.FileName, value);
				if (!string.IsNullOrEmpty(text2))
				{
					AssemblyName assemblyName = new AssemblyName(text2);
					assembliesByStrongName.Add(assemblyName.ToString(), value);
				}
			}
		}
	}

	internal SPUserCodeCachedAssemblyGroupFile GetFile(string fileName)
	{
		if (fileName == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909105u, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("fileName"), null);
		}
		return filesByFileName[fileName];
	}

	private bool TryGetFile(string fileName, out SPUserCodeCachedAssemblyGroupFile file)
	{
		if (fileName == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909106u, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("fileName"), null);
		}
		filesByFileName.TryGetValue(fileName, out file);
		return null != file;
	}

	public bool ContainsAssembly(string strongName)
	{
		if (strongName == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909107u, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("strongName"), null);
		}
		return assembliesByStrongName.ContainsKey(strongName);
	}

	private string GetAssemblyFileLookupKey(string strongName)
	{
		string result = null;
		try
		{
			result = new AssemblyName(strongName).ToString();
		}
		catch (ArgumentException)
		{
		}
		return result;
	}

	internal bool TryGetAssemblyFile(string strongName, bool useBindingRedirects, out SPUserCodeCachedAssemblyGroupFile file)
	{
		file = null;
		if (strongName == null)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909108u, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("strongName"), null);
		}
		string text = null;
		if (useBindingRedirects)
		{
			Dictionary<string, List<DependentAssembly>> assemblyBindings = GetAssemblyBindings();
			if (assemblyBindings != null)
			{
				string key = BuildDependentAssemblyKey(strongName);
				if (assemblyBindings.TryGetValue(key, out var value))
				{
					AssemblyName assemblyName = new AssemblyName(strongName);
					Version version = assemblyName.Version;
					foreach (DependentAssembly item in value)
					{
						if (version >= item.OldVersionLowerBound && version <= item.OldVersionUpperBound)
						{
							text = item.AssemblyFileLookupKey;
							break;
						}
					}
				}
			}
		}
		if (text == null)
		{
			text = GetAssemblyFileLookupKey(strongName);
		}
		if (text != null)
		{
			assembliesByStrongName.TryGetValue(text, out file);
		}
		return null != file;
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery))]
	private Assembly LoadAssembly(string assemblyName, bool throwOnError)
	{
		Verify.ArgumentNotEmptyTag(1717909109u, ULSCat.msoulscat_WSS_UserCode, assemblyName, "assemblyName");
		SPUserCodeCachedAssemblyGroupFile file = null;
		Assembly result = null;
		Exception ex = null;
		if (!TryGetAssemblyFile(assemblyName, useBindingRedirects: true, out file))
		{
			ex = SPUserCodeTracing.TraceExceptionTag(1717909110u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCachedAssemblyNotFoundException")), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\"", UserCodeAssemblyGroupId, assemblyName);
		}
		else
		{
			try
			{
				result = Assembly.LoadFrom(file.FullFileName);
			}
			catch (Exception innerException)
			{
				ex = SPUserCodeTracing.TraceExceptionTag(1717909111u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorLoadingAssemblyException"), innerException), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", cachedUserAssembly.AssemblyFullFileName = \"{2}\"", UserCodeAssemblyGroupId, assemblyName, file.FullFileName);
			}
		}
		if (ex != null && throwOnError)
		{
			throw ex;
		}
		return result;
	}

	public object Activate(string assemblyName, string typeName)
	{
		Verify.ArgumentNotEmptyTag(1717909112u, ULSCat.msoulscat_WSS_UserCode, assemblyName, "assemblyName");
		Assembly assembly = LoadAssembly(assemblyName, throwOnError: true);
		object obj = null;
		try
		{
			obj = assembly.CreateInstance(typeName);
			if (obj == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909113u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorActivationReturnedNullException")), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", typeName = \"{2}\"", UserCodeAssemblyGroupId, assemblyName, typeName);
			}
			return obj;
		}
		catch (Exception innerException)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909114u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorTypeCouldNotBeActivatedException"), innerException), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", typeName = \"{2}\"", UserCodeAssemblyGroupId, assemblyName, typeName);
		}
	}

	public byte[] GetFileContents(string fileName)
	{
		byte[] array = null;
		using FileStream fileStream = GetFileStream(fileName);
		if (fileStream.Length >= int.MaxValue)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717909296u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("FileTooLargeException")), null);
		}
		array = new byte[fileStream.Length];
		fileStream.Read(array, 0, (int)fileStream.Length);
		return array;
	}

	public FileStream GetFileStream(string fileName)
	{
		SPUserCodeCachedAssemblyGroupFile file = GetFile(fileName);
		if (file == null)
		{
			throw new ArgumentOutOfRangeException("fileName", SPResource.GetString("FileNotFoundInAssemblyGroupException"));
		}
		return new FileStream(file.FullFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	[SecurityPermission(SecurityAction.Assert, ControlAppDomain = true)]
	public Assembly AssemblyResolveHandler(object sender, ResolveEventArgs e)
	{
		return LoadAssembly(e.Name, throwOnError: false);
	}

	internal XmlDocument GetConfigurationFile()
	{
		XmlDocument xmlDocument = null;
		if (TryGetFile("web.config", out var file))
		{
			xmlDocument = new XmlDocument();
			using XmlTextReader xmlTextReader = new XmlTextReader(file.FullFileName);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument;
	}

	internal Dictionary<string, List<DependentAssembly>> GetAssemblyBindings()
	{
		if (m_builtDependentAssemblyList)
		{
			return m_AssemblyBindings;
		}
		XmlDocument configurationFile = GetConfigurationFile();
		if (configurationFile != null)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(configurationFile.NameTable);
			xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
			XmlNodeList xmlNodeList = configurationFile.SelectNodes("configuration/runtime/msasm:assemblyBinding/msasm:dependentAssembly", xmlNamespaceManager);
			if (xmlNodeList != null)
			{
				foreach (XmlNode item in xmlNodeList)
				{
					XmlNode xmlNode2 = item.SelectSingleNode("msasm:assemblyIdentity", xmlNamespaceManager);
					XmlNodeList xmlNodeList2 = item.SelectNodes("msasm:bindingRedirect", xmlNamespaceManager);
					if (xmlNode2 == null || xmlNodeList2 == null)
					{
						continue;
					}
					string attributeValue = GetAttributeValue(xmlNode2, "name");
					string attributeValue2 = GetAttributeValue(xmlNode2, "publicKeyToken");
					string attributeValue3 = GetAttributeValue(xmlNode2, "culture");
					foreach (XmlNode item2 in xmlNodeList2)
					{
						string attributeValue4 = GetAttributeValue(item2, "oldVersion");
						string attributeValue5 = GetAttributeValue(item2, "newVersion");
						AddAssemblyBinding(attributeValue, attributeValue2, attributeValue3, attributeValue5, attributeValue4);
					}
				}
			}
		}
		m_builtDependentAssemblyList = true;
		return m_AssemblyBindings;
	}

	private string GetAttributeValue(XmlNode node, string attributeName)
	{
		XmlAttribute xmlAttribute = node.Attributes[attributeName];
		if (xmlAttribute != null && xmlAttribute.Value != null)
		{
			return xmlAttribute.Value;
		}
		return null;
	}

	private void AddAssemblyBinding(string name, string publicKeyTokenValue, string culture, string newVersion, string oldVersion)
	{
		if (m_AssemblyBindings == null)
		{
			m_AssemblyBindings = new Dictionary<string, List<DependentAssembly>>(StringComparer.OrdinalIgnoreCase);
		}
		string key = BuildDependentAssemblyKey(name, publicKeyTokenValue, culture);
		if (!m_AssemblyBindings.TryGetValue(key, out var value))
		{
			value = new List<DependentAssembly>();
			m_AssemblyBindings.Add(key, value);
		}
		string strongName = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}, version= {3}", name, publicKeyTokenValue, culture, newVersion);
		DependentAssembly dependentAssembly = new DependentAssembly();
		dependentAssembly.AssemblyFileLookupKey = GetAssemblyFileLookupKey(strongName);
		string[] array = oldVersion.Split('-');
		if (array.Length <= 2)
		{
			try
			{
				dependentAssembly.OldVersionLowerBound = new Version(array[0]);
				dependentAssembly.OldVersionUpperBound = ((array.Length == 2) ? new Version(array[0]) : dependentAssembly.OldVersionLowerBound);
			}
			catch (ArgumentException)
			{
			}
			value.Add(dependentAssembly);
		}
	}

	private string BuildDependentAssemblyKey(string name, string publicKeyTokenValue, string culture)
	{
		string assemblyName = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}", new object[3] { name, publicKeyTokenValue, culture });
		return new AssemblyName(assemblyName).ToString();
	}

	private string BuildDependentAssemblyKey(string strongName)
	{
		AssemblyName assemblyName = new AssemblyName(strongName);
		assemblyName.Version = null;
		return assemblyName.ToString();
	}
}
