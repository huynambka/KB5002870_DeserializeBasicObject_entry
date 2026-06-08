using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Xml;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Cabinet;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Template;

internal class SolutionPackager
{
	private class TemporaryDirectory : IDisposable
	{
		private string m_pathName;

		private bool m_disposed;

		internal string PathName => m_pathName;

		internal TemporaryDirectory(string directoryName)
		{
			try
			{
				m_pathName = Path.Combine(Path.GetTempPath(), directoryName);
				SecurityContext.RunAsProcess(delegate
				{
					Directory.CreateDirectory(m_pathName);
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1647654760u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionPackager.TemporaryDirectory.ctor: Exception creating directory: {0}", ex);
				throw;
			}
		}

		~TemporaryDirectory()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (m_disposed)
			{
				return;
			}
			try
			{
				SecurityContext.RunAsProcess(delegate
				{
					Directory.Delete(m_pathName, recursive: true);
				});
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1647654761u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionPackager.TemporaryDirectory.Dispose: IOException while deleting directory: {0}", ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1647654762u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionPackager.TemporaryDirectory.Dispose: Exception while deleting directory: {0}", ex2);
				throw;
			}
			m_disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	private static class FileTemplates
	{
		internal const string ManifestXml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<Solution SolutionId=\"{0}\" xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <FeatureManifests>\r\n    <FeatureManifest Location=\"{1}\" />\r\n  </FeatureManifests>\r\n</Solution>";

		internal const string FeatureXml = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n<Feature Id=\"{0}\" Title=\"{4}\" Description=\"{5}\" Version=\"1.0.0.0\" Scope=\"Site\" RequireResources=\"TRUE\"\r\n         xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <ElementManifests>\r\n    <ElementManifest Location=\"webtemplate.xml\" />\r\n    <ElementFile Location=\"{1}\\onet.xml\" />\r\n    <ElementFile Location=\"{2}\\{3}\" />\r\n    <ElementFile Location=\"template.accdt\" />\r\n  </ElementManifests>\r\n</Feature>";

		internal const string WebTemplateXml = "<?xml version=\"1.0\" encoding=\"utf-8\" ?> \r\n<Elements xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <WebTemplate Name=\"{0}\" Title=\"{1}\" Description=\"{2}\" BaseTemplateName=\"GLOBAL\"\r\n               BaseTemplateID=\"0\" BaseConfigurationID=\"0\"\r\n               ImageUrl=\"/{3}/images/stsprev.png\" DisplayCategory=\"{4}\" /> \r\n</Elements>\r\n";

		internal static string OnetXml
		{
			get
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				using Stream stream = executingAssembly.GetManifestResourceStream("onetForUploadedTemplates.xml");
				ULS.ShipAssertTag(1680893557u, ULSCat.msoulscat_ACCSRV14_Publish, stream != null, "SolutionPackager.FileTemplates.OnetXml: Resource '{0}' was not found in the assembly.", "onetForUploadedTemplates.xml");
				using StreamReader streamReader = new StreamReader(stream);
				return streamReader.ReadToEnd();
			}
		}
	}

	internal const string TemplateFileName = "template.accdt";

	private const string TemplateFeatureId = "1A8251A0-47AB-453D-95D4-07D7CA4F8166";

	private const string TemplateInternalName = "ACCDT";

	private const string OnetXmlResourceName = "onetForUploadedTemplates.xml";

	private const string ManifestXmlFileName = "manifest.xml";

	private const string FeatureXmlFileName = "feature.xml";

	private const string WebTemplateXmlFileName = "webtemplate.xml";

	private const string OnetXmlFileName = "onet.xml";

	private const string ResourcesFileNameTemplate = "Resources.{0}.resx";

	private const string SolutionFileName = "template.wsp";

	private const string SolutionFileExtension = ".wsp";

	private const string WebTemplateDirectory = "WebTemplate";

	private const string ResourcesDirectory = "Resources";

	private const string ManifestXmlPathInSolution = "manifest.xml";

	private const string FeatureXmlPathInSolution = "WebTemplate\\feature.xml";

	private const string WebTemplateXmlPathInSolution = "WebTemplate\\webtemplate.xml";

	private const string AccessTemplatePathInSolution = "WebTemplate\\template.accdt";

	private const string OnetXmlPathInSolution = "WebTemplate\\ACCDT\\onet.xml";

	private const string ResourcesDirectoryInSolution = "WebTemplate\\Resources";

	private const string TitleXmlElement = "title";

	private const string DescriptionXmlElement = "description";

	private const string UILocaleElement = "UILocale";

	private const string DocumentPropertiesXmlNamespace = "http://purl.org/dc/elements/1.1/";

	private const string DocumentPropertiesMetroRelationship = "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";

	private SPFile m_file;

	private string m_featureId;

	private string m_applicationTitle;

	private string m_applicationDescription;

	private int m_languageLcid;

	private SolutionPackager(SPFile file)
	{
		m_file = file;
		m_featureId = Guid.NewGuid().ToString("D");
	}

	internal static bool CreatePackage(SPFile file)
	{
		SolutionPackager solutionPackager = new SolutionPackager(file);
		return solutionPackager.CreatePackage();
	}

	private bool CreatePackage()
	{
		using (TemporaryDirectory temporaryDirectory = new TemporaryDirectory(m_featureId))
		{
			string fileName = CreateCabinetFile(temporaryDirectory.PathName);
			SPSite site = m_file.Web.Site;
			SPList catalog = site.GetCatalog((SPListTemplateType)121);
			SPFolder rootFolder = catalog.RootFolder;
			string text = Path.GetFileNameWithoutExtension(m_file.Name) + ".wsp";
			string text2 = SPUrlUtility.CombineUrl(rootFolder.Url, text);
			FileStream stream = null;
			SecurityContext.RunAsProcess(delegate
			{
				stream = File.OpenRead(fileName);
			});
			using (stream)
			{
				try
				{
					rootFolder.Files.Add(text2, (Stream)stream);
					return true;
				}
				catch (SPException)
				{
					ULS.SendTraceTag(1668429673u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Unexpected, "SolutionPackager.Package: Failed to add template to Solution Gallery. File URL = '{0}'", text2);
				}
			}
		}
		return false;
	}

	private string CreateCabinetFile(string directory)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		string templatePath = Path.Combine(directory, "template.accdt");
		FileStream fileStream = null;
		SecurityContext.RunAsProcess(delegate
		{
			fileStream = File.Create(templatePath);
		});
		using (fileStream)
		{
			using Stream stream = m_file.OpenBinaryStream();
			byte[] buffer = new byte[4096];
			int count;
			while ((count = stream.Read(buffer, 0, 4096)) > 0)
			{
				fileStream.Write(buffer, 0, count);
			}
		}
		ExtractMetaDataFromTemplate(templatePath);
		string manifestPath = Path.Combine(directory, "manifest.xml");
		StreamWriter streamWriter;
		SecurityContext.RunAsProcess(delegate
		{
			using (streamWriter = File.CreateText(manifestPath))
			{
				string value = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<Solution SolutionId=\"{0}\" xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <FeatureManifests>\r\n    <FeatureManifest Location=\"{1}\" />\r\n  </FeatureManifests>\r\n</Solution>", new object[2]
				{
					Guid.NewGuid().ToString("D"),
					"WebTemplate\\feature.xml"
				});
				streamWriter.Write(value);
			}
		});
		string onetPath = Path.Combine(directory, "onet.xml");
		SecurityContext.RunAsProcess(delegate
		{
			using (streamWriter = File.CreateText(onetPath))
			{
				string value = string.Format(CultureInfo.InvariantCulture, FileTemplates.OnetXml, "AccSrvTemplateFeatureId", m_featureId, "AccSrvTemplateFileName", SPHttpUtility.HtmlEncode(m_file.Name));
				streamWriter.Write(value);
			}
		});
		CultureInfo templateUICulture = null;
		foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(m_file.Web.Site.CompatibilityLevel))
		{
			SPLanguage val = item;
			if (val.LCID == m_languageLcid)
			{
				templateUICulture = new CultureInfo(m_languageLcid);
				break;
			}
		}
		if (templateUICulture == null)
		{
			templateUICulture = m_file.Web.UICulture;
		}
		string resourcesFileName = string.Format(CultureInfo.InvariantCulture, "Resources.{0}.resx", new object[1] { templateUICulture.Name });
		string featurePath = Path.Combine(directory, "feature.xml");
		SecurityContext.RunAsProcess(delegate
		{
			using (streamWriter = File.CreateText(featurePath))
			{
				string value = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n<Feature Id=\"{0}\" Title=\"{4}\" Description=\"{5}\" Version=\"1.0.0.0\" Scope=\"Site\" RequireResources=\"TRUE\"\r\n         xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <ElementManifests>\r\n    <ElementManifest Location=\"webtemplate.xml\" />\r\n    <ElementFile Location=\"{1}\\onet.xml\" />\r\n    <ElementFile Location=\"{2}\\{3}\" />\r\n    <ElementFile Location=\"template.accdt\" />\r\n  </ElementManifests>\r\n</Feature>", m_featureId, "ACCDT", "Resources", resourcesFileName, m_applicationTitle, m_applicationDescription);
				streamWriter.Write(value);
			}
		});
		string webTemplateFile = Path.Combine(directory, "webtemplate.xml");
		SecurityContext.RunAsProcess(delegate
		{
			using (streamWriter = File.CreateText(webTemplateFile))
			{
				string value = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-8\" ?> \r\n<Elements xmlns=\"http://schemas.microsoft.com/sharepoint/\">\r\n  <WebTemplate Name=\"{0}\" Title=\"{1}\" Description=\"{2}\" BaseTemplateName=\"GLOBAL\"\r\n               BaseTemplateID=\"0\" BaseConfigurationID=\"0\"\r\n               ImageUrl=\"/{3}/images/stsprev.png\" DisplayCategory=\"{4}\" /> \r\n</Elements>\r\n", "ACCDT", m_applicationTitle, m_applicationDescription, SPUtility.GetLayoutsFolder(m_file.Web.Site), GetTemplatePickerCategory(templateUICulture));
				streamWriter.Write(value);
			}
		});
		string resourcesFile = Path.Combine(directory, resourcesFileName);
		SecurityContext.RunAsProcess(delegate
		{
			using (streamWriter = File.CreateText(resourcesFile))
			{
				streamWriter.Write(' ');
			}
		});
		string key = Path.Combine("WebTemplate\\Resources", resourcesFileName);
		Dictionary<string, string> fileMap = new Dictionary<string, string>
		{
			{ "manifest.xml", "manifest.xml" },
			{ "WebTemplate\\feature.xml", "feature.xml" },
			{ "WebTemplate\\webtemplate.xml", "webtemplate.xml" },
			{ "WebTemplate\\template.accdt", "template.accdt" },
			{ "WebTemplate\\ACCDT\\onet.xml", "onet.xml" },
			{ key, resourcesFileName }
		};
		CabinetInfo cabinetInfo = new CabinetInfo(Path.Combine(directory, "template.wsp"));
		SecurityContext.RunAsProcess(delegate
		{
			cabinetInfo.CompressFileSet(directory, fileMap);
		});
		return cabinetInfo.FullName;
	}

	private static string GetTemplatePickerCategory(CultureInfo templateUICulture)
	{
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		Thread.CurrentThread.CurrentUICulture = templateUICulture;
		try
		{
			return StringManager.GetString(StringManager.StringId.TemplatePickerCategory, false, StringManager.EncodingType.NoEncoding);
		}
		finally
		{
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
		}
	}

	private void ExtractMetaDataFromTemplate(string path)
	{
		Package package = null;
		SecurityContext.RunAsProcess(delegate
		{
			package = Package.Open(path, FileMode.Open, FileAccess.Read);
		});
		using (package)
		{
			PackageRelationshipCollection relationshipsByType = package.GetRelationshipsByType("http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties");
			PackageRelationship packageRel = relationshipsByType.ElementAt(0);
			PackagePart rootPackagePart = package.GetRootPackagePart(packageRel);
			int totalBytesRead = 0;
			int maxBytesToRead;
			try
			{
				maxBytesToRead = 1048576 * ServerSettings.GetApplication(m_file.Web.Site).TemplateSizeMax;
			}
			catch (InvalidOperationException)
			{
				throw new TemplateInstantiationException(AccessServerMessageId.FailedToRetrieveAccessServiceApplication);
			}
			string markup = rootPackagePart.ReadAsText(maxBytesToRead, ref totalBytesRead);
			XmlReader xmlReader = XmlUtilities.CreateXmlReader(markup, null, validate: false);
			try
			{
				xmlReader.ReadToFollowingOrFail("title", "http://purl.org/dc/elements/1.1/");
				m_applicationTitle = SPHttpUtility.HtmlEncode(xmlReader.ReadElementContentAsString());
				if (!xmlReader.IsStartElement("description", "http://purl.org/dc/elements/1.1/"))
				{
					xmlReader.ReadToFollowingOrFail("description", "http://purl.org/dc/elements/1.1/");
				}
				m_applicationDescription = SPHttpUtility.HtmlEncode(xmlReader.ReadElementContentAsString());
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(1647654759u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "SolutionPackager.ExtractMetaDataFromTemplate: Could not read title or description from template file.");
				throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, Path.GetFileName(m_file.Name));
			}
			relationshipsByType = package.GetRelationshipsByType("http://schemas.microsoft.com/office/access/2005/04/template/start");
			packageRel = relationshipsByType.ElementAt(0);
			rootPackagePart = package.GetRootPackagePart(packageRel);
			markup = rootPackagePart.ReadAsText(maxBytesToRead, ref totalBytesRead);
			xmlReader = XmlUtilities.CreateXmlReader(markup, null, validate: false);
			try
			{
				xmlReader.ReadToDescendantOrFail("UILocale");
				m_languageLcid = xmlReader.ReadElementContentAsInt();
			}
			catch (XmlException)
			{
				ULS.SendTraceTag(1731290730u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "SolutionPackager.ExtractMetaDataFromTemplate: Could not read locale information from template file.");
				throw new TemplateInstantiationException(AccessServerMessageId.InvalidMetroFile, Path.GetFileName(m_file.Name));
			}
		}
	}
}
