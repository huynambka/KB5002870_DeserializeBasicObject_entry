using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("66D0C161-43AA-4148-96C8-8FDF9AC66264")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPOdlConfiguration : SPPersistedObject
{
	private const string UploaderConfigFileName = "uploader.xml";

	private const string OdlExeConfigFileName = "Microsoft.Office.BigData.DataLoader.exe.config";

	private string m_odlExeDirectory;

	[Persisted]
	private string m_uploaderXml;

	[Persisted]
	private string m_odlExeConfig;

	public string UploaderXml
	{
		get
		{
			return m_uploaderXml;
		}
		set
		{
			m_uploaderXml = value;
		}
	}

	public string OdlExeConfig
	{
		get
		{
			return m_odlExeConfig;
		}
		set
		{
			m_odlExeConfig = value;
		}
	}

	public SPOdlConfiguration()
	{
	}

	private SPOdlConfiguration(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}

	internal static SPOdlConfiguration GetInstance()
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPOdlConfiguration sPOdlConfiguration = localOrThrow.GetChild<SPOdlConfiguration>();
		if (sPOdlConfiguration == null)
		{
			sPOdlConfiguration = new SPOdlConfiguration(SPConstants.DefaultLocalObjectName, localOrThrow, Guid.NewGuid());
			sPOdlConfiguration.Update(ensure: true);
		}
		return sPOdlConfiguration;
	}

	internal void GenerateAndSaveConfigFile(string serviceName)
	{
		m_odlExeDirectory = GetOdlExeDirectory(serviceName);
		string text = Path.Combine(m_odlExeDirectory, "uploader.xml");
		string text2 = Path.Combine(m_odlExeDirectory, "Microsoft.Office.BigData.DataLoader.exe.config");
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(m_uploaderXml);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(9310481u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): UploaderXml isn't a valid XML document. Should not save it to uploader.xml");
			throw new SPException(SPResource.GetString("UploaderXmlInValid"));
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		try
		{
			xmlDocument2.LoadXml(m_odlExeConfig);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(9310482u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): OdlExeConfig isn't a valid XML document. Should not save it to Microsoft.Office.BigData.DataLoader.exe.config");
			throw new SPException(SPResource.GetString("OdlExeConfigInValid"));
		}
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				xmlDocument.Save(text);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(8785999u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): Cannot save uploader.xml at '{0}'.", text);
				throw;
			}
			try
			{
				xmlDocument2.Save(text2);
				return;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(9310483u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): Cannot save Microsoft.Office.BigData.DataLoader.exe.config at '{0}'.", text2);
				throw;
			}
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoSaveXmlDocument(xmlDocument.InnerXml, text))
			{
				throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", text));
			}
			if (!administrationOperation.DoSaveXmlDocument(xmlDocument2.InnerXml, text2))
			{
				throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", text2));
			}
		}
		catch (RemotingException)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
		}
	}

	internal void DeleteCopiedCertificate()
	{
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		X509Certificate2 signingCertificate = local.LocalLoginProvider.SigningCertificate;
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			try
			{
				x509Store.Open(OpenFlags.ReadWrite);
				if (x509Store.Certificates.Contains(signingCertificate))
				{
					x509Store.Remove(signingCertificate);
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
			finally
			{
				x509Store.Close();
			}
		}
		try
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DeleteCertificate(StoreName.My, StoreLocation.LocalMachine, signingCertificate);
		}
		catch (Exception)
		{
		}
	}

	private string GetOdlExeDirectory(string serviceName)
	{
		if (m_odlExeDirectory != null)
		{
			return m_odlExeDirectory;
		}
		string name = "SYSTEM\\CurrentControlSet\\Services\\" + serviceName;
		string text = string.Empty;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			text = registryKey.GetValue("ImagePath").ToString().Replace("\"", string.Empty);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8786007u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GetOdlExeDirectory(): Cannot get the insightsServiceRegistryPath. Exception is {0}. StackTrace is: {1}", ex.Message, ex.StackTrace);
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(8786008u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GetOdlExeDirectory(): Cannot find the path of Odl.exe");
			throw new SPException(SPResource.GetString("ImagePathIsEmpty", serviceName));
		}
		m_odlExeDirectory = Path.GetDirectoryName(text);
		return m_odlExeDirectory;
	}
}
