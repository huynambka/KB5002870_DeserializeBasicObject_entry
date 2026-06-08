using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Build.Tasks.Deployment.ManifestUtilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class Mage
{
	private const string StoreName = "BusinessConnectivityServices";

	private SPFolder pubFolder;

	private SPFolder pubVersionSubFolder;

	private Version clientVersion;

	private Version version;

	private string applicationName = string.Empty;

	private string applicationId = string.Empty;

	private bool useSelfCertificate = true;

	private VstaApplicationManifest vstaManifest;

	public VstaApplicationManifest VstaManifest
	{
		get
		{
			if (vstaManifest == null)
			{
				vstaManifest = new VstaApplicationManifest();
			}
			return vstaManifest;
		}
		set
		{
			vstaManifest = value;
		}
	}

	public string ApplicationName
	{
		get
		{
			return applicationName;
		}
		set
		{
			applicationName = value;
		}
	}

	public string ApplicationId
	{
		get
		{
			return applicationId;
		}
		set
		{
			applicationId = value;
		}
	}

	public Version Version
	{
		get
		{
			if (version == null)
			{
				return new Version("1.0.0.0");
			}
			return version;
		}
		set
		{
			version = value;
		}
	}

	internal bool UseSelfCertificate => useSelfCertificate;

	public Mage(SPFolder pubFolder, SPFolder pubVersionSubFolder, Version clientVersion)
	{
		if (pubFolder == null)
		{
			throw new ArgumentNullException("pubFolder");
		}
		if (pubVersionSubFolder == null)
		{
			throw new ArgumentNullException("pubVersionSubFolder");
		}
		this.pubFolder = pubFolder;
		this.pubVersionSubFolder = pubVersionSubFolder;
		this.clientVersion = clientVersion;
	}

	public string GenerateManifests(X509Certificate2 certificate)
	{
		bool isDeploymentManifestFileSaved;
		SPFile val = GenerateManifests(certificate, null, out isDeploymentManifestFileSaved);
		return SPUrlUtility.CombineUrl(val.Web.Url, val.Url);
	}

	private SPFile GenerateManifests(X509Certificate2 certificate, string eTag, out bool isDeploymentManifestFileSaved)
	{
		string text = string.Empty;
		string appName = ApplicationName;
		string text2 = ((!string.IsNullOrEmpty(applicationId)) ? ApplicationId : applicationName);
		try
		{
			text = MageUtil.CreateTempDirectory().FullName;
			string text3 = Path.Combine(text, text2 + ".manifest");
			string text4 = Path.Combine(text, text2 + ".vsto");
			MageUtil.GetReferences(pubVersionSubFolder, text);
			ApplicationManifest manifest = MageUtil.GenerateApplicationManifest(new List<string>(), text2, Version, Processors.msil, text);
			XmlDocument xmlDocument = new XmlDocument();
			MemoryStream memoryStream = null;
			try
			{
				memoryStream = new MemoryStream();
				ManifestWriter.WriteManifest(manifest, memoryStream);
				memoryStream.Position = 0L;
				using XmlReader reader = XmlReader.Create(memoryStream);
				memoryStream = null;
				xmlDocument.Load(reader);
			}
			finally
			{
				memoryStream?.Dispose();
			}
			AddCustomSection(xmlDocument);
			AddExtensionSection(xmlDocument);
			xmlDocument.Save(text3);
			if (certificate != null)
			{
				MageUtil.SignManifest(text3, certificate);
			}
			manifest = ManifestReader.ReadManifest(text3, preserveStream: true) as ApplicationManifest;
			DeployManifest manifest2 = MageUtil.GenerateDeploymentManifest(text4, appName, text2, Version, Processors.msil, manifest, text3, pubVersionSubFolder.Name + "\\" + Path.GetFileName(text3), null, null, clientVersion);
			ManifestWriter.WriteManifest(manifest2, text4);
			if (certificate != null)
			{
				MageUtil.SignManifest(text4, certificate);
			}
			SPFile val = MageUtil.PutFile(text3, pubVersionSubFolder, null, out isDeploymentManifestFileSaved);
			if (val != null)
			{
				MageUtil.SetDontSaveInTemplateFlag(val);
			}
			SPFile val2 = MageUtil.PutFile(text4, pubFolder, eTag, out isDeploymentManifestFileSaved);
			if (val2 != null && isDeploymentManifestFileSaved)
			{
				MageUtil.SetDontSaveInTemplateFlag(val2);
			}
			return val2;
		}
		finally
		{
			if (Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
		}
	}

	private static X509Certificate2 GetX509Certificate()
	{
		X509Store x509Store = null;
		X509Certificate2 x509Certificate = null;
		try
		{
			x509Store = new X509Store("BusinessConnectivityServices", StoreLocation.LocalMachine);
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection certificates = x509Store.Certificates;
			if (certificates == null || certificates.Count == 0)
			{
				return null;
			}
			if (x509Store.Certificates.Count == 1)
			{
				return new X509Certificate2(x509Store.Certificates[0]);
			}
			throw new PublishException(Resources.ResourceManager.GetString("PublishingFailedToObtainSigningCertificate"));
		}
		catch (CryptographicException)
		{
			return null;
		}
		finally
		{
			x509Store?.Close();
		}
	}

	public SPFile GenerateManifests(string etagMatch, out bool isDeploymentManifestFileSaved)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Microsoft.Office.SharePoint.ClientExtensions.Publishing.GenerateManifests");
		try
		{
			X509Certificate2 x509Certificate = GetX509Certificate();
			if (x509Certificate == null)
			{
				x509Certificate = CertHelper.CreateCertificate();
			}
			return GenerateManifests(x509Certificate, etagMatch, out isDeploymentManifestFileSaved);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void AddExtensionSection(XmlDocument appManifestDoc)
	{
		if (vstaManifest != null)
		{
			XmlNode documentElement = appManifestDoc.DocumentElement;
			XmlElement newChild = appManifestDoc.CreateElement("vstav3", "addIn", "urn:schemas-microsoft-com:vsta.v3");
			XmlNode xmlNode = documentElement.InsertAfter(newChild, documentElement.LastChild);
			xmlNode.InnerXml = vstaManifest.ToXml();
		}
	}

	public static void AddCustomSection(XmlDocument appManifestDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(appManifestDoc.NameTable);
		xmlNamespaceManager.AddNamespace("asmv2", "urn:schemas-microsoft-com:asm.v2");
		xmlNamespaceManager.AddNamespace("asmv1", "urn:schemas-microsoft-com:asm.v1");
		XmlNode documentElement = appManifestDoc.DocumentElement;
		XmlNode xmlNode = appManifestDoc.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//{0}:{1}/{2}:{3}", "asmv1", "assembly", "asmv2", "entryPoint"), xmlNamespaceManager);
		if (xmlNode == null)
		{
			XmlNode refChild = appManifestDoc.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//{0}:{1}/{2}:{3}", "asmv1", "assembly", "asmv2", "application"), xmlNamespaceManager);
			xmlNode = appManifestDoc.CreateElement("entryPoint", "urn:schemas-microsoft-com:asm.v2");
			xmlNode.InnerXml = "<co.v1:customHostSpecified xmlns:co.v1=\"urn:schemas-microsoft-com:clickonce.v1\" />";
			documentElement.InsertAfter(xmlNode, refChild);
		}
		XmlNode xmlNode2 = appManifestDoc.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//{0}:{1}/{2}:{3}/{4}:{5}", "asmv1", "assembly", "asmv2", "trustInfo", "asmv2", "security"), xmlNamespaceManager);
		if (xmlNode2 == null)
		{
			xmlNode2 = appManifestDoc.CreateElement("trustInfo", "urn:schemas-microsoft-com:asm.v2");
			xmlNode2.InnerXml = "<security xmlns=\"urn:schemas-microsoft-com:asm.v2\">\r\n                                                <applicationRequestMinimum>\r\n                                                    <PermissionSet Unrestricted=\"true\" ID=\"Custom\" SameSite=\"site\" />\r\n                                                    <defaultAssemblyRequest permissionSetReference=\"Custom\" />\r\n                                                </applicationRequestMinimum>\r\n                                                <requestedPrivileges xmlns=\"urn:schemas-microsoft-com:asm.v3\">\r\n                                                    <requestedExecutionLevel level=\"asInvoker\" />\r\n                                                </requestedPrivileges>\r\n                                          </security>";
			documentElement.InsertAfter(xmlNode2, xmlNode);
		}
	}
}
