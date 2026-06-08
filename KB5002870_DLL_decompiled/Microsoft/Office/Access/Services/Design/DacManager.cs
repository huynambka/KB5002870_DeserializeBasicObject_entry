using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Web;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Access.Services.Design;

internal class DacManager : IDacManager
{
	private enum DacOperationType
	{
		Extract,
		Install,
		Upgrade,
		ImportBacpac,
		ExportBacpac
	}

	private delegate void DacOperation(string connectionString);

	public const string DataFolderName = "Data";

	public const string UserTablePrefix = "/Data/Access.";

	private const string s_dacAsmName = "Microsoft.SqlServer.Dac";

	private static Lazy<IDacManagerPeer> s_dacManagerPeer = new Lazy<IDacManagerPeer>(() => LoadDacManagerPeer());

	private static ResolveEventHandler s_assemblyResolverEventhandler = DacResolveEventHandler;

	private List<Tuple<string, string>> m_includedData;

	private readonly IDatabaseConfiguration m_databaseConfiguration;

	private static readonly string s_pfilesPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

	private static readonly string s_pfilesPathx64 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);

	private static readonly string[] s_dacAssemblyPaths = new string[6]
	{
		Path.Combine(s_pfilesPathx64, "Microsoft SQL Server", "150", "DAC", "Bin"),
		Path.Combine(s_pfilesPathx64, "Microsoft SQL Server", "140", "DAC", "Bin"),
		Path.Combine(s_pfilesPathx64, "Microsoft SQL Server", "130", "DAC", "Bin"),
		Path.Combine(s_pfilesPath, "Microsoft SQL Server", "150", "DAC", "Bin"),
		Path.Combine(s_pfilesPath, "Microsoft SQL Server", "140", "DAC", "Bin"),
		Path.Combine(s_pfilesPath, "Microsoft SQL Server", "130", "DAC", "Bin")
	};

	private string DatabaseName => m_databaseConfiguration.DatabaseName;

	public IEnumerable<string> ReadOnlyTables { get; set; }

	public DacManager(IDatabaseConfiguration databaseConfiguration)
	{
		if (s_dacManagerPeer.Value == null)
		{
			ULS.SendTraceTag(2102747u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "DacManager.DacManager: Failed to load SQL assembly.");
			throw new InvalidOperationException();
		}
		m_includedData = new List<Tuple<string, string>>();
		m_databaseConfiguration = databaseConfiguration;
		ReadOnlyTables = null;
	}

	public void Install(Stream stream)
	{
		ExecuteDacOperation(delegate(string connectionString)
		{
			Install(connectionString, stream);
		}, DacOperationType.Install);
		ULS.SendTraceTag(2102748u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.Install: DAC installed successfully using DACv3 DACPAC API");
	}

	public void Extract(Stream stream)
	{
		ExecuteDacOperation(delegate(string connectionString)
		{
			Extract(connectionString, stream);
		}, DacOperationType.Extract);
	}

	public void Upgrade(Stream stream)
	{
		ExecuteDacOperation(delegate(string connectionString)
		{
			Upgrade(connectionString, stream);
		}, DacOperationType.Upgrade);
	}

	public void ImportBacpac(Stream stream)
	{
		ExecuteDacOperation(delegate(string connectionString)
		{
			ImportBacpac(connectionString, stream);
		}, DacOperationType.ImportBacpac);
	}

	public void ExportBacpac(Stream stream)
	{
		ExecuteDacOperation(delegate(string connectionString)
		{
			ExportBacpac(connectionString, stream);
		}, DacOperationType.ExportBacpac);
	}

	public void IncludeData(string schemaName, string tableName)
	{
		m_includedData.Add(new Tuple<string, string>(schemaName, tableName));
	}

	private static Assembly DacResolveEventHandler(object sender, ResolveEventArgs args)
	{
		ULS.SendTraceTag(2102752u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: Resolving {0}.", args.Name);
		Assembly assembly = null;
		AssemblyName assemblyName = new AssemblyName(args.Name);
		if (string.Equals(assemblyName.Name, "Microsoft.SqlServer.Dac", StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				bool flag = false;
				string[] array = s_dacAssemblyPaths;
				foreach (string path in array)
				{
					string text = Path.Combine(path, assemblyName.Name + ".dll");
					if (File.Exists(text))
					{
						ULS.SendTraceTag(2102753u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: {0} was found at {1}.", args.Name, text);
						assembly = Assembly.LoadFrom(text);
						AssemblyName assemblyName2 = new AssemblyName(assembly.FullName);
						ULS.SendTraceTag(2102754u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: Removing assembly resolve event.");
						AppDomain.CurrentDomain.AssemblyResolve -= s_assemblyResolverEventhandler;
						flag = true;
						ULS.SendTraceTag(2102784u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: {0} was loaded for {1}.", assemblyName2.FullName, assemblyName.FullName);
						break;
					}
					ULS.SendTraceTag(2102785u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: The DAC assembly {0} was not found at path {1}.", args.Name, text);
				}
				if (!flag)
				{
					ULS.SendMappedEventTag(2155800u, ULSEvent.eventAccSrvPackageManagerOperationException_s, string.Format(CultureInfo.InvariantCulture, "The DAC component {0} was not found in the dac assembly path.", new object[1] { args.Name }));
				}
			}
			catch (Exception ex)
			{
				ULS.SendMappedEventTag(4986970u, ULSEvent.eventAccSrvPackageManagerOperationException_s, string.Format(CultureInfo.InvariantCulture, "Error thrown while loading the DAC component {0}: {1}", new object[2] { args.Name, ex.Message }));
				throw;
			}
		}
		else
		{
			ULS.SendTraceTag(4986971u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.DacResolveEventHandler: Requested assembly {0} not in Dac Resolver info.", assemblyName.FullName);
		}
		return assembly;
	}

	private static IDacManagerPeer LoadDacManagerPeer()
	{
		AppDomain.CurrentDomain.AssemblyResolve += s_assemblyResolverEventhandler;
		AssemblyName assemblyRef = new AssemblyName(string.Concat("Microsoft.Office.Access.Services.SQL, Version=", ServerVersion.CoreAssemblyAssemblyVersion, ", Culture=neutral, PublicKeyToken=", ServerPublicKey.CorePublicKey));
		Assembly assembly = Assembly.Load(assemblyRef);
		return (IDacManagerPeer)assembly.CreateInstance("Microsoft.Office.Access.Services.Design.DacManagerPeer", ignoreCase: true, BindingFlags.Default, null, null, null, null);
	}

	private void Install(string connectionString, Stream dacStream)
	{
		ULS.SendTraceTag(791446u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.Install: Installing dac contents for database {0}.", DatabaseName);
		long ticks = DateTime.Now.Ticks;
		try
		{
			dacStream.Seek(0L, SeekOrigin.Begin);
			s_dacManagerPeer.Value.Install(connectionString, dacStream, DatabaseName);
			PerfmonUtilities.SetDurationTicks(PCID.AsDalDacInstallationAverageDuration, PCID.AsDalDacInstallationAverageDurationBase, ticks);
		}
		catch (SqlException)
		{
			throw;
		}
	}

	private void Extract(string connectionString, Stream dacStream)
	{
		ULS.SendTraceTag(791447u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "DacManager.Extract: Extracting dac component");
		long ticks = DateTime.Now.Ticks;
		try
		{
			ULS.SendTraceTag(1320993u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.Extract: Total count of tables with data included in package: {0}.", m_includedData.Count);
			string tempFileName = Path.GetTempFileName();
			ULS.SendTraceTag(1849281u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.Extract: Extracting temporary DAC to file: {0}.", tempFileName);
			try
			{
				using FileStream fileStream = File.Open(tempFileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
				s_dacManagerPeer.Value.Extract(connectionString, fileStream, m_includedData, DatabaseName);
				if (ReadOnlyTables != null)
				{
					RemoveReadWriteTables(fileStream);
				}
				fileStream.Seek(0L, SeekOrigin.Begin);
				fileStream.CopyTo(dacStream);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4735946u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "DacManager.Extract: Fail to extract the data to dacpac.", ex);
				throw;
			}
			finally
			{
				File.Delete(tempFileName);
				ULS.SendTraceTag(2159371u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.Extract: Deleted temporary DAC file: {0}.", tempFileName);
			}
			PerfmonUtilities.SetDurationTicks(PCID.AsDalDacExtractionAverageDuration, PCID.AsDalDacExtractionAverageDurationBase, ticks);
		}
		catch (Exception)
		{
			throw new TemplateException(AccessServerMessageId.TemplateFailedToExtractApp);
		}
	}

	public void RemoveReadWriteTables(FileStream tempStream)
	{
		ULS.SendTraceTag(4735948u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.RemoveReadWriteTables: Loop through parts to identify parts for ReadWrite tables. Total count of system tables and user tables included: {0}; Total count of ReadOnly user tables: {1}.", m_includedData.Count, ReadOnlyTables.Count());
		Package package = Package.Open(tempStream, FileMode.Open, FileAccess.ReadWrite);
		List<Uri> list = new List<Uri>();
		foreach (PackagePart item in from p in package.GetParts()
			where p.Uri.ToString().StartsWith("/Data/Access.", StringComparison.OrdinalIgnoreCase)
			select p)
		{
			Uri uri = item.Uri;
			string userTableNameFromUri = GetUserTableNameFromUri(uri);
			if (!ReadOnlyTables.Contains(userTableNameFromUri, SqlIdentifierComparer.Comparer))
			{
				list.Add(uri);
			}
		}
		ULS.SendTraceTag(4735949u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.RemoveReadWriteTables: Total count of parts in the dacpac: {0}; Count of parts to be removed from the dacpac: {1}.", package.GetParts().Count(), list.Count);
		foreach (Uri item2 in list)
		{
			ULS.SendTraceTag(4735950u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "DacManager.RemoveReadWriteTables: Deleting part '{0}' from the dacpac, since it belongs to a ReadWrite user table.", item2.ToString());
			package.DeletePart(item2);
		}
		ULS.SendTraceTag(4735952u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.RemoveReadWriteTables: Total count of parts in the dacpac after removing ReadWrite user tables: {0}.", package.GetParts().Count());
	}

	public static string GetUserTableNameFromUri(Uri uri)
	{
		string text = uri.ToString().Remove(0, "/Data/Access.".Length);
		int num = text.LastIndexOf("/", StringComparison.Ordinal);
		if (num > 0)
		{
			text = text.Remove(num);
		}
		num = text.LastIndexOf("%3FImages", StringComparison.Ordinal);
		if (num > 0)
		{
			text = text.Remove(num);
		}
		return HttpUtility.UrlDecode(text);
	}

	private void Upgrade(string connectionString, Stream dacStream)
	{
		ULS.SendTraceTag(1632335u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "DacManager.Upgrade: Upgrading database: {0}", DatabaseName);
		dacStream.Seek(0L, SeekOrigin.Begin);
		s_dacManagerPeer.Value.Upgrade(connectionString, dacStream, DatabaseName);
	}

	private void ImportBacpac(string connectionString, Stream dacStream)
	{
		ULS.SendTraceTag(4212771u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ImportBacpac: Import Bacpac contents for database {0}.", DatabaseName);
		dacStream.Seek(0L, SeekOrigin.Begin);
		s_dacManagerPeer.Value.ImportBacpac(connectionString, dacStream, DatabaseName);
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseProvisioning(m_databaseConfiguration);
		FtsCatalogManager.CreateFulltextCatalogIfSupported(elevatedSqlConnectionScope.Connection, m_databaseConfiguration.LocaleId, null, addIndexes: true);
	}

	private void ExportBacpac(string connectionString, Stream dacStream)
	{
		ULS.SendTraceTag(4212800u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ExportBacpac: Export Bacpac contents for database {0}.", DatabaseName);
		using ElevatedSqlConnectionScope elevatedSqlConnectionScope = DataHost.OpenConnectionForDatabaseProvisioning(m_databaseConfiguration);
		if (ServerApplication.IsSPO && !SPKillSwitch.IsActivated(new Guid("1BDFD27D-BEFD-412E-AA61-E7CF7EE061B2"), "2/23/2018", "Access_CreatePackage_SterlingSupportsFulltextCatalog"))
		{
			dacStream.Seek(0L, SeekOrigin.Begin);
			s_dacManagerPeer.Value.ExportBacpac(connectionString, dacStream, DatabaseName);
			return;
		}
		ULS.SendTraceTag(36975891u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ExportBacpac: Running on-premises. Will drop full-text catalog.");
		try
		{
			FtsCatalogManager.DropFulltextCatalogIfPresent(elevatedSqlConnectionScope.Connection);
			dacStream.Seek(0L, SeekOrigin.Begin);
			s_dacManagerPeer.Value.ExportBacpac(connectionString, dacStream, DatabaseName);
		}
		finally
		{
			FtsCatalogManager.CreateFulltextCatalogIfSupported(elevatedSqlConnectionScope.Connection, m_databaseConfiguration.LocaleId, null, addIndexes: true);
		}
	}

	private bool SupportsDacLPU()
	{
		return m_databaseConfiguration.ServerCredential != null;
	}

	private void ExecuteDacOperation(DacOperation operation, DacOperationType type)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ADS, type.ToString());
		try
		{
			monitoredScopeToLogResponseData.AppendNote("ServerId", m_databaseConfiguration.ServerReferenceId.ToString());
			monitoredScopeToLogResponseData.UsageData.DatabaseName = DatabaseName;
			if (SupportsDacLPU() && type != DacOperationType.ImportBacpac)
			{
				ULS.SendTraceTag(1376899u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ExecuteDacOperation: Triggering DAC operation '{0}' using low privileges.", type);
				using DacOperationConnection dacOperationConnection = DacOperationConnection.Create(m_databaseConfiguration);
				operation(dacOperationConnection.ConnectionString);
			}
			else
			{
				ULS.SendTraceTag(1376900u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ExecuteDacOperation: Triggering DAC operation '{0}' using Elevated Connection.", type);
				using (DataHost.OpenConnectionForDatabaseManagement(m_databaseConfiguration))
				{
					string connectionStringForServerManagement = DataHost.GetConnectionStringForServerManagement(m_databaseConfiguration);
					operation(connectionStringForServerManagement);
				}
			}
			ULS.SendTraceTag(2102787u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DacManager.ExecuteDacOperation: DAC operation completed successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2102788u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Unexpected, "DacManager.ExecuteDacOperation: DAC operation failed with exception {{{0}}}.", ex);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			throw;
		}
	}
}
