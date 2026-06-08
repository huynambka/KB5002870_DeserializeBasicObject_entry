using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SolutionCabinet : MarshalByRefObject
{
	private const string CABHeaderSignature = "MSCF";

	private const int CABHeaderSize = 20;

	private const uint CABMaxSize = 2097152u;

	private Stream _solutionStream;

	private string _assemblyPath;

	private List<string> _assemblyFileNames;

	private List<string> _diskFileNames;

	private List<string> _manifestFiles;

	internal bool HasAssemblyPath => !string.IsNullOrEmpty(_assemblyPath);

	internal SolutionCabinet(string fullPath)
		: this(fullPath, null)
	{
	}

	internal SolutionCabinet(string fullPath, string assemblyPath)
	{
		SolutionCabinet solutionCabinet = this;
		if (string.IsNullOrEmpty(assemblyPath))
		{
			_assemblyPath = null;
		}
		else
		{
			if (!Directory.Exists(assemblyPath))
			{
				ULS.SendTraceTag(1831954040u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "SolutionCabinet.ctor called with non-existing Path: {0}", fullPath);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorCorruptXsn);
			}
			_assemblyPath = assemblyPath;
		}
		SecurityContext.RunAsProcess(delegate
		{
			using FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			solutionCabinet._solutionStream = new MemoryStream(array, writable: false);
		});
		VerifyPackageContent();
	}

	internal SolutionCabinet(Stream solutionStream)
	{
		byte[] array = new byte[solutionStream.Length];
		solutionStream.Read(array, 0, array.Length);
		_solutionStream = new MemoryStream(array, writable: false);
		VerifyPackageContent();
	}

	internal SolutionCabinet(byte[] data)
	{
		_solutionStream = new MemoryStream(data, writable: false);
		VerifyPackageContent();
	}

	internal SolutionCabinet(byte[] data, string rootAssemblyFolder)
	{
		_assemblyPath = rootAssemblyFolder;
		_solutionStream = new MemoryStream(data, writable: false);
		VerifyPackageContent();
	}

	private void VerifyPackageContent()
	{
		XmlDocument xmlDocument = null;
		try
		{
			xmlDocument = LoadManifest();
		}
		catch (FileNotFoundException)
		{
			ThrowCorruptXsnException();
		}
		List<string> list = null;
		try
		{
			using CabinetExtractor cabinetExtractor = new CabinetExtractor();
			list = new List<string>(cabinetExtractor.GetFiles(_solutionStream));
		}
		catch (CabinetException)
		{
			ThrowCorruptXsnException();
		}
		_manifestFiles = new List<string>();
		_diskFileNames = new List<string>();
		_assemblyFileNames = new List<string>();
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		XmlNamespaceManager builtInManifestNamespaceManager = XPathNamespaceManager.GetBuiltInManifestNamespaceManager();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file/@name", builtInManifestNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string value = item.Value;
			try
			{
				if (!string.IsNullOrEmpty(Path.GetDirectoryName(value)))
				{
					ThrowFileNotFound(value);
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1831954041u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Verify package content: ArgumentExcetption for file name = \"{0}\".", value);
				ThrowFileNotFound(value);
			}
			catch (IOException ex4)
			{
				ULS.SendTraceTag(1831954042u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Verify package content: Exception({0})  for file name = \"{1}\".", ex4.GetType().Name, value);
				ThrowFileNotFound(value);
			}
			if (!string.IsNullOrEmpty(list.Find(EqualsTo(value))))
			{
				_manifestFiles.Add(value);
			}
			else
			{
				ThrowFileNotFound(value);
			}
		}
		foreach (string item2 in list)
		{
			if (StringComparer.OrdinalIgnoreCase.Compare(item2, "manifest.xsf") != 0 && string.IsNullOrEmpty(_manifestFiles.Find(EqualsTo(item2))))
			{
				ThrowFileNotFound(item2);
			}
		}
		XPathNodeIterator xPathNodeIterator2 = xPathNavigator.Select("/xsf:xDocumentClass/xsf:package/xsf:files/xsf:file[xsf:fileProperties/xsf:property[@name='fileType'][@type='string'][@value='rootAssembly' or @value='refAssembly']]/@name", builtInManifestNamespaceManager);
		foreach (XPathNavigator item3 in xPathNodeIterator2)
		{
			string value2 = item3.Value;
			_diskFileNames.Add(value2);
			_assemblyFileNames.Add(value2);
			string text = Path.ChangeExtension(value2, ".pdb");
			if (!string.IsNullOrEmpty(_manifestFiles.Find(EqualsTo(text))))
			{
				_diskFileNames.Add(text);
			}
		}
	}

	private static void ThrowCorruptXsnException()
	{
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorCorruptXsn);
	}

	private static void ThrowFileNotFound(string fileName)
	{
		throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterPackageFileNotFound, InfoPathResourceManager.Conversion.ConvertToManaged, InfoPathResourceManager.UICulture.AllowSiteFallback), new object[1] { fileName }));
	}

	internal Stream GetFile(string fileName)
	{
		if (string.IsNullOrEmpty(_manifestFiles.Find(EqualsTo(fileName))))
		{
			ThrowFileNotFound(fileName);
		}
		Stream result = null;
		try
		{
			using CabinetExtractor cabinetExtractor = new CabinetExtractor();
			result = cabinetExtractor.Extract(_solutionStream, fileName);
		}
		catch (CabinetException)
		{
			ThrowCorruptXsnException();
		}
		return result;
	}

	internal Stream GetManifestStream()
	{
		Stream stream = null;
		try
		{
			using CabinetExtractor cabinetExtractor = new CabinetExtractor();
			stream = cabinetExtractor.Extract(_solutionStream, "manifest.xsf");
		}
		catch (CabinetException)
		{
			ThrowCorruptXsnException();
		}
		if (stream == null)
		{
			string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterPackageFileNotFound, InfoPathResourceManager.Conversion.ConvertToManaged);
			throw new FileNotFoundException(message, "manifest.xsf");
		}
		return stream;
	}

	internal string GetAssemblyRoot()
	{
		if (!HasAssemblyPath)
		{
			throw new InvalidOperationException();
		}
		return _assemblyPath;
	}

	internal string GetAssemblyPath(string fileName)
	{
		if (!HasAssemblyPath)
		{
			ULS.SendTraceTag(1831954226u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "GetAssemblyPath called for solution witout assemblies.");
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(_assemblyFileNames.Find(EqualsTo(fileName))))
		{
			ULS.SendTraceTag(1831954227u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "GetAssemblyPath called for unknown file: {0}.", fileName);
			ThrowFileNotFound(fileName);
		}
		return Path.Combine(_assemblyPath, fileName);
	}

	internal string[] GetAssemblyFileNames()
	{
		return _assemblyFileNames.ToArray();
	}

	internal void ExtractAssembliesTo(TemporaryFolder temporaryFolder)
	{
		if (!string.IsNullOrEmpty(_assemblyPath))
		{
			throw new InvalidOperationException();
		}
		string location = temporaryFolder.Location;
		if (!Directory.Exists(location))
		{
			throw new ArgumentException();
		}
		_assemblyPath = location;
		foreach (string diskFileName in _diskFileNames)
		{
			Stream input = null;
			try
			{
				using CabinetExtractor cabinetExtractor = new CabinetExtractor();
				input = cabinetExtractor.Extract(_solutionStream, diskFileName);
			}
			catch (CabinetException)
			{
				ThrowCorruptXsnException();
			}
			string path = Path.Combine(location, diskFileName);
			using FileStream output = File.Create(path);
			StreamUtils.CopyBinaryStream(input, output);
		}
	}

	internal string ComputeTemplateFingerprint()
	{
		string result = string.Empty;
		Stream solutionStream = _solutionStream;
		byte[] array = new byte[20];
		solutionStream.Position = 0L;
		solutionStream.Read(array, 0, 20);
		if (Encoding.ASCII.GetString(array, 0, 4) != "MSCF")
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.AdminOMErrorCorruptXsn);
		}
		uint num = BitConverter.ToUInt32(array, 16);
		solutionStream.Seek(num, SeekOrigin.Begin);
		int num2 = (int)(BitConverter.ToUInt32(array, 8) - num);
		if ((long)num2 < 2097152L)
		{
			byte[] buffer = new byte[num2];
			solutionStream.Read(buffer, 0, num2);
			byte[] array2;
			using (SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider())
			{
				array2 = sHA1CryptoServiceProvider.ComputeHash(buffer);
			}
			StringBuilder stringBuilder = new StringBuilder(array2.Length);
			for (int i = 0; i < array2.Length; i += 4)
			{
				string value = string.Format(CultureInfo.InvariantCulture, "{0:x4}", new object[1] { BitConverter.ToUInt32(array2, i) });
				stringBuilder.Append(value);
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	private XmlDocument LoadManifest()
	{
		SafeXmlDocument safeXmlDocument = null;
		try
		{
			using (Stream stream = GetManifestStream())
			{
				stream.Position = 0L;
				safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument.SafeLoad(stream);
			}
			if (!SolutionXsfValidator.IsXsfDocument(safeXmlDocument))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn);
			}
			return safeXmlDocument;
		}
		catch (XmlException innerException)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.GenericCorruptXsn, innerException);
		}
	}

	private static Predicate<string> EqualsTo(string searchString)
	{
		return (string y) => StringComparer.OrdinalIgnoreCase.Compare(searchString, y) == 0;
	}
}
