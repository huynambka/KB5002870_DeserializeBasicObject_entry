using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class WebImport
{
	public enum ImportStatus
	{
		Success,
		Pending,
		GenericError,
		InvalidArgument,
		InvalidImportUrl,
		ImportFileNoAccess,
		ImportWebNoAccess,
		ImportWebCantCreate,
		ImportWebNotEmpty,
		PrepareDataFolderError,
		DownloadDataError,
		LogFileNoAccess,
		ImportError,
		CleanupError
	}

	private Thread m_thread;

	private string m_webUrl;

	private string m_webName;

	private string m_webParent;

	private string[] m_dataFiles;

	private string m_jobName;

	private string m_dataFolder;

	private string m_dataName;

	private string m_logPath;

	private string m_reportFile;

	private string m_reportPath;

	private bool m_bOverWrite;

	private SPUserToken m_userToken;

	private ImportStatus m_status = ImportStatus.Pending;

	private string m_message;

	private DateTime m_dtStart;

	private DateTime m_dtEnd;

	private bool m_bIncludeUserSecurity;

	public WebImport(string jobName, string webUrl, string dataFile, string logPath, bool bIncludeUserSecurity, bool bOverWrite)
	{
		string[] dataFiles = new string[1] { dataFile };
		WebImportConstructor(jobName, webUrl, dataFiles, logPath, bIncludeUserSecurity, bOverWrite);
	}

	public WebImport(string jobName, string webUrl, string[] dataFiles, string logPath, bool bIncludeUserSecurity, bool bOverWrite)
	{
		WebImportConstructor(jobName, webUrl, dataFiles, logPath, bIncludeUserSecurity, bOverWrite);
	}

	private void WebImportConstructor(string jobName, string webUrl, string[] dataFiles, string logPath, bool bIncludeUserSecurity, bool bOverWrite)
	{
		m_webUrl = webUrl.TrimEnd('/');
		m_dataFiles = dataFiles;
		m_jobName = jobName;
		m_reportFile = jobName + ".snt";
		m_logPath = logPath;
		m_bOverWrite = bOverWrite;
		m_bIncludeUserSecurity = bIncludeUserSecurity;
	}

	public ImportStatus Run(bool backgroundThread)
	{
		if (!Validate())
		{
			SaveImportStatus(m_status);
			return m_status;
		}
		if (!PrepareDataFolders())
		{
			SaveImportStatus(m_status);
			return m_status;
		}
		if (backgroundThread)
		{
			m_thread = new Thread(RunImport);
			m_thread.Start();
		}
		else
		{
			RunImport();
		}
		return m_status;
	}

	private bool Validate()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		bool flag = true;
		if (string.IsNullOrEmpty(m_jobName) || string.IsNullOrEmpty(m_webUrl) || m_dataFiles == null || m_dataFiles.Length == 0)
		{
			m_status = ImportStatus.InvalidArgument;
			return false;
		}
		if (!WSSFile.ValidateName(m_jobName))
		{
			m_status = ImportStatus.InvalidArgument;
			return false;
		}
		try
		{
			SPSite val = new SPSite(m_webUrl);
			try
			{
				if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, m_webUrl))
				{
					m_status = ImportStatus.InvalidArgument;
					return false;
				}
				SPWeb val2 = val.OpenWeb();
				try
				{
					if (val2.Exists && val2.Url == m_webUrl)
					{
						if (val2.Configuration != -1 && val2.Configuration != 1)
						{
							m_status = ImportStatus.ImportWebNotEmpty;
							return false;
						}
						if (!((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)1073807360))
						{
							m_status = ImportStatus.ImportWebNoAccess;
							return false;
						}
					}
					else
					{
						if (!val2.Exists)
						{
							m_status = ImportStatus.InvalidImportUrl;
							return false;
						}
						Uri uri = new Uri(m_webUrl);
						int length = uri.AbsoluteUri.LastIndexOf('/');
						string text = uri.AbsoluteUri.Substring(0, length);
						if (!(val2.Url == text) || !((SPSecurableObject)val2).DoesUserHavePermissions((SPBasePermissions)8716288))
						{
							m_status = ImportStatus.ImportWebCantCreate;
							return false;
						}
					}
					m_userToken = val2.CurrentUser.UserToken;
					if (m_userToken == null)
					{
						m_status = ImportStatus.ImportWebNoAccess;
						return false;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			if (ex is FileNotFoundException)
			{
				m_status = ImportStatus.InvalidImportUrl;
			}
			else
			{
				m_status = ImportStatus.GenericError;
			}
			flag = false;
		}
		if (!flag)
		{
			return false;
		}
		if (m_dataFiles.Length > 0)
		{
			bool flag2 = true;
			string[] dataFiles = m_dataFiles;
			foreach (string text2 in dataFiles)
			{
				Uri uri2 = new Uri(text2);
				if (uri2.Scheme == Uri.UriSchemeHttp || uri2.Scheme == Uri.UriSchemeHttps)
				{
					if (!WSSFile.FromSameSite(m_webUrl, text2))
					{
						m_status = ImportStatus.ImportFileNoAccess;
						m_message = text2;
						return false;
					}
					if (!WSSFile.TryAccess(text2))
					{
						m_status = ImportStatus.ImportFileNoAccess;
						m_message = text2;
						return false;
					}
					if (flag2)
					{
						int num = uri2.LocalPath.LastIndexOf('/');
						m_dataName = uri2.LocalPath.Substring(num + 1);
						flag2 = false;
					}
					continue;
				}
				m_status = ImportStatus.ImportFileNoAccess;
				m_message = text2;
				return false;
			}
			if (m_logPath != null)
			{
				if (!SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, m_logPath))
				{
					m_status = ImportStatus.InvalidArgument;
					return false;
				}
				Uri uri3 = new Uri(m_logPath);
				if (!(uri3.Scheme == Uri.UriSchemeHttp) && !(uri3.Scheme == Uri.UriSchemeHttps))
				{
					m_status = ImportStatus.LogFileNoAccess;
					return false;
				}
				if (!WSSFile.FromSameSite(m_webUrl, m_logPath))
				{
					m_status = ImportStatus.LogFileNoAccess;
					return false;
				}
				if (!WSSFile.Create(m_logPath, m_reportFile, m_bOverWrite))
				{
					m_status = ImportStatus.LogFileNoAccess;
					return false;
				}
				m_reportPath = WSSFile.Combine(m_logPath, m_reportFile);
			}
			return true;
		}
		m_status = ImportStatus.InvalidArgument;
		return false;
	}

	private bool PrepareDataFolders()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		bool bSuccess = true;
		DirectoryInfo tempDir = null;
		SecurityIdentifier currentUser = WindowsIdentity.GetCurrent().User;
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			string tempPath = Path.GetTempPath();
			tempDir = new DirectoryInfo(Path.Combine(tempPath, Guid.NewGuid().ToString()));
			try
			{
				tempDir.Create();
				if (!WindowsIdentity.GetCurrent().User.Equals(currentUser))
				{
					DirectorySecurity accessControl = tempDir.GetAccessControl();
					accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
					accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					accessControl.SetAccessRule(new FileSystemAccessRule(currentUser, FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					tempDir.SetAccessControl(accessControl);
				}
				m_dataFolder = tempDir.ToString();
			}
			catch (IOException)
			{
				bSuccess = false;
			}
		});
		if (m_dataFolder == null)
		{
			m_status = ImportStatus.PrepareDataFolderError;
		}
		return bSuccess;
	}

	private bool CleanupDataFiles(string path)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		bool bSuccess = true;
		SecurityContext.RunAsProcess((CodeToRunElevated)delegate
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				directoryInfo.Delete(recursive: true);
			}
			catch (Exception)
			{
				bSuccess = false;
			}
		});
		return bSuccess;
	}

	private bool DownloadDataFiles(string path)
	{
		string[] dataFiles = m_dataFiles;
		foreach (string text in dataFiles)
		{
			Uri uri = new Uri(text);
			if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
			{
				if (!WSSFile.CopyFrom(text, path))
				{
					m_status = ImportStatus.DownloadDataError;
					m_message = text;
					return false;
				}
				continue;
			}
			m_status = ImportStatus.DownloadDataError;
			m_message = text;
			return false;
		}
		return true;
	}

	private void SaveImportStatus(ImportStatus status)
	{
		StringBuilder stringBuilder = new StringBuilder();
		switch (status)
		{
		case ImportStatus.Success:
		{
			int num3 = (int)status;
			stringBuilder.Append(num3.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapSuccess", new object[0]));
			stringBuilder.AppendLine(m_dtStart.ToString("u"));
			for (int i = 0; i < m_dataFiles.Length; i++)
			{
				stringBuilder.AppendLine(m_dataFiles[i]);
			}
			stringBuilder.AppendLine(m_dtEnd.ToString("u"));
			break;
		}
		case ImportStatus.ImportFileNoAccess:
		{
			int num13 = (int)status;
			stringBuilder.Append(num13.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapImportFileNoAccess", new object[1] { m_message }));
			break;
		}
		case ImportStatus.ImportWebNoAccess:
		{
			int num12 = (int)status;
			stringBuilder.Append(num12.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapImportWebNoAccess", new object[1] { m_webUrl }));
			break;
		}
		case ImportStatus.InvalidArgument:
		{
			int num11 = (int)status;
			stringBuilder.Append(num11.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapInvalidArgument", new object[0]));
			break;
		}
		case ImportStatus.InvalidImportUrl:
		{
			int num10 = (int)status;
			stringBuilder.Append(num10.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapInvalidImportUrl", new object[1] { m_webUrl }));
			break;
		}
		case ImportStatus.DownloadDataError:
		{
			int num9 = (int)status;
			stringBuilder.Append(num9.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapDownloadDataError", new object[1] { m_message }));
			break;
		}
		case ImportStatus.ImportWebCantCreate:
		{
			int num8 = (int)status;
			stringBuilder.Append(num8.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapImportWebCantCreate", new object[1] { m_webUrl }));
			break;
		}
		case ImportStatus.ImportWebNotEmpty:
		{
			int num7 = (int)status;
			stringBuilder.Append(num7.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapImportWebNotEmpty", new object[1] { m_webUrl }));
			break;
		}
		case ImportStatus.PrepareDataFolderError:
		{
			int num6 = (int)status;
			stringBuilder.Append(num6.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapPrepareDataFolderError", new object[0]));
			break;
		}
		case ImportStatus.CleanupError:
		{
			int num5 = (int)status;
			stringBuilder.Append(num5.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapCleanupError", new object[0]));
			break;
		}
		case ImportStatus.LogFileNoAccess:
		{
			int num4 = (int)status;
			stringBuilder.Append(num4.ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(SPResource.GetString("ImportWebSoapLogFileNoAccess", new object[1] { m_logPath }));
			break;
		}
		case ImportStatus.ImportError:
		{
			int num2 = (int)status;
			stringBuilder.Append(num2.ToString());
			stringBuilder.Append(",");
			stringBuilder.AppendLine(SPResource.GetString("ImportWebSoapImportError", new object[1] { m_webUrl }));
			if (m_message != null)
			{
				stringBuilder.AppendLine(m_message);
			}
			break;
		}
		default:
		{
			int num = (int)status;
			stringBuilder.AppendLine(num.ToString());
			break;
		}
		}
		SaveMessage(stringBuilder.ToString());
	}

	private void SaveMessage(string message)
	{
		if (m_reportPath != null)
		{
			WSSFile.AppendToFile(m_reportPath, message);
		}
	}

	private void RunImport()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		m_dtStart = DateTime.Now.ToUniversalTime();
		if (DownloadDataFiles(m_dataFolder))
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				SPSite val2 = new SPSite(m_webUrl);
				try
				{
					Uri uri = new Uri(m_webUrl);
					int num = uri.AbsolutePath.LastIndexOf('/');
					m_webName = uri.AbsolutePath.Substring(num + 1);
					m_webParent = uri.AbsolutePath.Substring(0, num);
					if (m_webParent == string.Empty)
					{
						m_webParent = "/";
					}
					SPImport val3 = new SPImport(new Uri(m_webUrl), m_dataFolder, m_dataName);
					if (m_bIncludeUserSecurity)
					{
						((SPDeploymentSettings)val3.Settings).IncludeSecurity = (SPIncludeSecurity)2;
						val3.Settings.UserInfoDateTime = (SPImportUserInfoDateTimeOption)2;
					}
					val3.Settings.RetainObjectIdentity = false;
					val3.Settings.WebUrl = m_webParent;
					EventHandler<SPDeploymentEventArgs> eventHandler = OnStarted;
					((SPDeployment)val3).Started += eventHandler;
					((SPDeployment)val3).Run();
					m_status = ImportStatus.Success;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				m_status = ImportStatus.ImportError;
				m_message = ex.Message;
				ULS.SendTraceTag(926247779u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "{0}", new object[1] { "WebImport SOAP Failed : " + ex.Message + " " + ex.StackTrace });
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		CleanupDataFiles(m_dataFolder);
		m_dtEnd = DateTime.Now.ToUniversalTime();
		SaveImportStatus(m_status);
	}

	private void OnStarted(object sender, SPDeploymentEventArgs args)
	{
		SPImportObjectCollection rootObjects = args.RootObjects;
		if (((SPBaseCollection)rootObjects).Count != 1)
		{
			throw new ArgumentOutOfRangeException();
		}
		rootObjects[0].TargetName = m_webName;
	}
}
