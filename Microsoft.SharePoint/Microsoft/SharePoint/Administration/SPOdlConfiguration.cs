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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006C4 RID: 1732
	[Guid("66D0C161-43AA-4148-96C8-8FDF9AC66264")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPOdlConfiguration : SPPersistedObject
	{
		// Token: 0x170012AF RID: 4783
		// (get) Token: 0x060043E6 RID: 17382 RVA: 0x00219D58 File Offset: 0x00217F58
		// (set) Token: 0x060043E7 RID: 17383 RVA: 0x00219D60 File Offset: 0x00217F60
		public string UploaderXml
		{
			get
			{
				return this.m_uploaderXml;
			}
			set
			{
				this.m_uploaderXml = value;
			}
		}

		// Token: 0x170012B0 RID: 4784
		// (get) Token: 0x060043E8 RID: 17384 RVA: 0x00219D69 File Offset: 0x00217F69
		// (set) Token: 0x060043E9 RID: 17385 RVA: 0x00219D71 File Offset: 0x00217F71
		public string OdlExeConfig
		{
			get
			{
				return this.m_odlExeConfig;
			}
			set
			{
				this.m_odlExeConfig = value;
			}
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x00219D7A File Offset: 0x00217F7A
		public SPOdlConfiguration()
		{
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x00219D82 File Offset: 0x00217F82
		private SPOdlConfiguration(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x00219D90 File Offset: 0x00217F90
		internal static SPOdlConfiguration GetInstance()
		{
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			SPOdlConfiguration spodlConfiguration = localOrThrow.GetChild<SPOdlConfiguration>();
			if (spodlConfiguration == null)
			{
				spodlConfiguration = new SPOdlConfiguration(SPConstants.DefaultLocalObjectName, localOrThrow, Guid.NewGuid());
				spodlConfiguration.Update(true);
			}
			return spodlConfiguration;
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x00219DCC File Offset: 0x00217FCC
		internal void GenerateAndSaveConfigFile(string serviceName)
		{
			this.m_odlExeDirectory = this.GetOdlExeDirectory(serviceName);
			string text = Path.Combine(this.m_odlExeDirectory, "uploader.xml");
			string text2 = Path.Combine(this.m_odlExeDirectory, "Microsoft.Office.BigData.DataLoader.exe.config");
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				xmlDocument.LoadXml(this.m_uploaderXml);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(9310481U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): UploaderXml isn't a valid XML document. Should not save it to uploader.xml");
				throw new SPException(SPResource.GetString("UploaderXmlInValid", new object[0]));
			}
			XmlDocument xmlDocument2 = new XmlDocument();
			try
			{
				xmlDocument2.LoadXml(this.m_odlExeConfig);
			}
			catch (Exception)
			{
				ULS.SendTraceTag(9310482U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): OdlExeConfig isn't a valid XML document. Should not save it to Microsoft.Office.BigData.DataLoader.exe.config");
				throw new SPException(SPResource.GetString("OdlExeConfigInValid", new object[0]));
			}
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					xmlDocument.Save(text);
				}
				catch (Exception)
				{
					ULS.SendTraceTag(8785999U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): Cannot save uploader.xml at '{0}'.", new object[] { text });
					throw;
				}
				try
				{
					xmlDocument2.Save(text2);
					return;
				}
				catch (Exception)
				{
					ULS.SendTraceTag(9310483U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GenerateAndSaveConfigFile(): Cannot save Microsoft.Office.BigData.DataLoader.exe.config at '{0}'.", new object[] { text2 });
					throw;
				}
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoSaveXmlDocument(xmlDocument.InnerXml, text))
				{
					throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", new object[] { text }));
				}
				if (!administrationOperation.DoSaveXmlDocument(xmlDocument2.InnerXml, text2))
				{
					throw new InvalidOperationException(SPResource.GetString("FailedToSaveXmlDocument", new object[] { text2 }));
				}
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted", new object[0]));
			}
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x00219FB4 File Offset: 0x002181B4
		internal void DeleteCopiedCertificate()
		{
			SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
			X509Certificate2 signingCertificate = local.LocalLoginProvider.SigningCertificate;
			X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				try
				{
					try
					{
						x509Store.Open(OpenFlags.ReadWrite);
						if (x509Store.Certificates.Contains(signingCertificate))
						{
							x509Store.Remove(signingCertificate);
						}
					}
					catch (Exception)
					{
					}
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

		// Token: 0x060043EF RID: 17391 RVA: 0x0021A04C File Offset: 0x0021824C
		private string GetOdlExeDirectory(string serviceName)
		{
			if (this.m_odlExeDirectory != null)
			{
				return this.m_odlExeDirectory;
			}
			string text = "SYSTEM\\CurrentControlSet\\Services\\" + serviceName;
			string text2 = string.Empty;
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
				{
					text2 = registryKey.GetValue("ImagePath").ToString().Replace("\"", string.Empty);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8786007U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GetOdlExeDirectory(): Cannot get the insightsServiceRegistryPath. Exception is {0}. StackTrace is: {1}", new object[] { ex.Message, ex.StackTrace });
			}
			if (string.IsNullOrEmpty(text2))
			{
				ULS.SendTraceTag(8786008U, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.Unexpected, "SPOdlConfiguration.GetOdlExeDirectory(): Cannot find the path of Odl.exe");
				throw new SPException(SPResource.GetString("ImagePathIsEmpty", new object[] { serviceName }));
			}
			this.m_odlExeDirectory = Path.GetDirectoryName(text2);
			return this.m_odlExeDirectory;
		}

		// Token: 0x04002B45 RID: 11077
		private const string UploaderConfigFileName = "uploader.xml";

		// Token: 0x04002B46 RID: 11078
		private const string OdlExeConfigFileName = "Microsoft.Office.BigData.DataLoader.exe.config";

		// Token: 0x04002B47 RID: 11079
		private string m_odlExeDirectory;

		// Token: 0x04002B48 RID: 11080
		[Persisted]
		private string m_uploaderXml;

		// Token: 0x04002B49 RID: 11081
		[Persisted]
		private string m_odlExeConfig;
	}
}
