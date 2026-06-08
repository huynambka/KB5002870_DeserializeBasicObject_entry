using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class ResourceUtils
{
	internal const string OffSrvRegistryKey = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string ResourceParentFolder = "Data\\VisioServer\\";

	private const string InstallPath = "InstallPath";

	public static void PrepareResources(RenderedPage outputPage, out string resFolder)
	{
		ULS.SendTraceTag(1647601969u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Entering ResourceUtils.PrepareResources");
		resFolder = GetResourceFolder();
		if (outputPage.HasResources)
		{
			Directory.CreateDirectory(resFolder);
			for (int i = 0; i < outputPage.Resources.Length; i = checked(i + 1))
			{
				WriteResourceToDisk(resFolder, outputPage.Resources[i]);
			}
		}
	}

	public static void DeleteResources(string resFolder, bool canThrow)
	{
		try
		{
			if (resFolder != null && Directory.Exists(resFolder))
			{
				Directory.Delete(resFolder, recursive: true);
			}
		}
		catch (Exception ex)
		{
			if (canThrow)
			{
				throw;
			}
			ULS.SendTraceTag(1664381537u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Failed to delete resources: {0}", ex.Message);
		}
	}

	public static string ProcessXaml(string xaml)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		XmlDocument xmlDocument = new XmlDocument();
		VwaUtility.SafeLoadXml(xaml, xmlDocument);
		RasterizerResourceUriProvider val = new RasterizerResourceUriProvider(GetCommonFontsFolder());
		VwaUtility.UpdateResourceUri(xmlDocument, (ResourceUriProvider)(object)val);
		return xmlDocument.OuterXml;
	}

	public static string GetRootResourceFolder()
	{
		string text;
		if (!Core.IsStandaloneMode)
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0"))
			{
				text = (string)registryKey.GetValue("InstallPath");
			}
			text += "Data\\VisioServer\\";
		}
		else
		{
			text = ConfigurationManager.AppSettings["RasterizerTemporaryFolder"];
			if (text == null)
			{
				text = Path.GetTempPath();
			}
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			ULS.SendTraceTag(1714959976u, ULSCat.msoulscat_VSRV_Refresh, ULSTraceLevel.High, "The root resource folder (Data/VisioServer) is missing. This indicates an installation problem.  Rendering may fail if the service does not have permissions to access this folder.");
			directoryInfo.Create();
		}
		return text;
	}

	private static string GetResourceFolder()
	{
		string rootResourceFolder = GetRootResourceFolder();
		string path = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			Guid.NewGuid().ToString("N"),
			Path.DirectorySeparatorChar
		});
		string text = Path.Combine(rootResourceFolder, path);
		if (Directory.Exists(text))
		{
			throw new InvalidOperationException();
		}
		return text;
	}

	private static void WriteResourceToDisk(string resFolder, DiagramResource resource)
	{
		string path = Path.Combine(resFolder, Path.GetFileName(resource.Name));
		using Stream stream = new FileStream(path, FileMode.Create);
		stream.Write(resource.ByteData, 0, resource.ByteData.Length);
	}

	private static string GetCommonFontsFolder()
	{
		string text = null;
		if (!Core.IsStandaloneMode)
		{
			return VwaUtility.CommonFontsFolder;
		}
		return ConfigurationManager.AppSettings["CommonFontsFolder"];
	}
}
