using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

internal class StsVersioningRequestProcessor : RequestExecutor
{
	private SPFile m_spFile;

	private Dictionary<string, UserInfo> m_users = new Dictionary<string, UserInfo>();

	public SPFile SpFile
	{
		get
		{
			return m_spFile;
		}
		set
		{
			m_spFile = value;
		}
	}

	public override bool HandlesRequest(Request request)
	{
		return request.RequestCategory == RequestCategory.Versioning;
	}

	protected override void OnExecuteRequest(Request request)
	{
		if (request.Completed)
		{
			return;
		}
		if (m_spFile == null)
		{
			request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason));
			return;
		}
		try
		{
			if (request is GetVersionListRequest getVersionListRequest)
			{
				HandleGetVersionList(getVersionListRequest);
			}
			else if (request is RestoreVersionRequest restoreRequest)
			{
				HandleRestoreVersion(restoreRequest);
			}
			else
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported));
			}
		}
		catch (FileNotFoundException)
		{
			request.SetCompletedWithError(new Error(ErrorValue.FileNotFound));
		}
		catch (CommunicationException ex2)
		{
			uint num = SPWin32ErrorHelper.HresultFromWin32(87u);
			if (ex2.InnerException == null || (ex2.InnerException.GetType() == typeof(HttpException) && ((HttpException)ex2.InnerException).ErrorCode != num))
			{
				ULS.SendTraceTag(17364491u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, ex2.Message);
			}
			request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, ex2.Message));
		}
		catch (Exception e)
		{
			HostServices.Instance.CompleteRequestWithError(request, e);
		}
	}

	private void HandleGetVersionList(GetVersionListRequest getVersionListRequest)
	{
		getVersionListRequest.Output = new GetVersionListRequest.OutputType();
		string loginName = (string)m_spFile.Properties["vti_modifiedby"];
		string userName = null;
		string email = null;
		if (!m_users.TryGetValue(loginName, out var value))
		{
			userName = GetDisplayNameFromFile(m_spFile);
			email = GetEmailFromFile(m_spFile);
			UserInfo userInfo = new UserInfo();
			userInfo.LoginName = loginName;
			userInfo.UserName = userName;
			userInfo.EmailAddress = email;
			value = userInfo;
		}
		m_users.Add(loginName, value);
		Dictionary<int, List<SPFileVersionEvent>> dictionary = new Dictionary<int, List<SPFileVersionEvent>>();
		uint maximumResultSet = m_spFile.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet;
		foreach (SPFileVersionEvent versionEvent in m_spFile.VersionEvents)
		{
			if (maximumResultSet-- == 0)
			{
				ULS.SendTraceTag(17364492u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "GetVersionList: hit LargeListThrottleSettings.MaximumResultSet trying to fetch version events");
				break;
			}
			if (!dictionary.ContainsKey(versionEvent.VersionId))
			{
				dictionary[versionEvent.VersionId] = new List<SPFileVersionEvent>();
			}
			dictionary[versionEvent.VersionId].Add(versionEvent);
		}
		FileVersion fileVersion = new FileVersion();
		fileVersion.VersionToken = new MajorMinorVersionToken((uint)m_spFile.MajorVersion, (uint)m_spFile.MinorVersion);
		fileVersion.IsCurrentVersion = true;
		fileVersion.LastModified = m_spFile.TimeLastModified;
		fileVersion.LastModifiedBy = value;
		fileVersion.Events = new List<FileVersionEvent>();
		FileVersion fileVersion2 = fileVersion;
		if (dictionary.ContainsKey(m_spFile.UIVersion))
		{
			fileVersion2.Events.AddRange(dictionary[m_spFile.UIVersion].ConvertAll(delegate(SPFileVersionEvent spVersionEvent)
			{
				loginName = GetLoginNameFromVersionEvent(spVersionEvent);
				if (!m_users.TryGetValue(loginName, out var value2))
				{
					userName = GetDisplayNameFromVersionEvent(spVersionEvent);
					email = GetEmailFromVersionEvent(spVersionEvent);
					value2 = new UserInfo
					{
						LoginName = loginName,
						UserName = userName,
						EmailAddress = email
					};
					m_users.Add(loginName, value2);
				}
				return new FileVersionEvent
				{
					Id = spVersionEvent.ID,
					Type = MapFromStsVersionEventType(spVersionEvent.Type),
					Time = spVersionEvent.Time,
					User = value2
				};
			}));
		}
		getVersionListRequest.Output.Versions = new List<FileVersion>();
		getVersionListRequest.Output.Versions.Add(fileVersion2);
		List<SPFileVersion> list = new List<SPFileVersion>();
		uint maximumResultSet2 = m_spFile.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet;
		foreach (SPFileVersion version in m_spFile.Versions)
		{
			if (maximumResultSet2-- == 0)
			{
				ULS.SendTraceTag(17364493u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "GetVersionList: hit LargeListThrottleSettings.MaximumResultSet trying to fetch historical versions");
				throw new ErrorException(ErrorValue.QuotaExceeded);
			}
			list.Add(version);
		}
		int num = Math.Min(list.Count, m_spFile.Web.Site.WebApplication.MaxVersionsToReturnToClient);
		int num2 = list.Count - 1;
		int num3 = list.Count - num;
		for (int num4 = num2; num4 >= num3; num4--)
		{
			SPFileVersion sPFileVersion = list[num4];
			loginName = (string)sPFileVersion.Properties["vti_modifiedby"];
			if (!m_users.TryGetValue(loginName, out var user))
			{
				userName = GetDisplayNameFromVersion(sPFileVersion);
				email = GetEmailFromVersion(sPFileVersion);
				user = new UserInfo
				{
					LoginName = loginName,
					UserName = userName,
					EmailAddress = email
				};
				m_users.Add(loginName, user);
			}
			FileVersion fileVersion3 = new FileVersion();
			fileVersion3.VersionToken = new MajorMinorVersionToken((uint)sPFileVersion.MajorVersionNumber, (uint)sPFileVersion.MinorVersionNumber);
			fileVersion3.LastModified = sPFileVersion.Created;
			fileVersion3.LastModifiedBy = user;
			fileVersion3.Events = new List<FileVersionEvent>();
			FileVersion fileVersion4 = fileVersion3;
			if (dictionary.ContainsKey(sPFileVersion.ID))
			{
				fileVersion4.Events.AddRange(dictionary[sPFileVersion.ID].ConvertAll(delegate(SPFileVersionEvent spVersionEvent)
				{
					loginName = GetLoginNameFromVersionEvent(spVersionEvent);
					if (!m_users.TryGetValue(loginName, out user))
					{
						userName = GetDisplayNameFromVersionEvent(spVersionEvent);
						email = GetEmailFromVersionEvent(spVersionEvent);
						user = new UserInfo
						{
							LoginName = loginName,
							UserName = userName,
							EmailAddress = email
						};
						m_users.Add(loginName, user);
					}
					return new FileVersionEvent
					{
						Id = spVersionEvent.ID,
						Type = MapFromStsVersionEventType(spVersionEvent.Type),
						Time = spVersionEvent.Time,
						User = user
					};
				}));
			}
			getVersionListRequest.Output.Versions.Add(fileVersion4);
		}
		getVersionListRequest.SetCompletedSuccessfully();
		if (m_spFile.DocumentLibrary != null)
		{
			ULS.PerfmonIncrement(PCID.CobaltGetVersionListOverall, 1L);
			if (m_spFile.DocumentLibrary.EnableVersioning)
			{
				ULS.PerfmonIncrement(PCID.CobaltGetVersionListDisabled, 1L);
			}
		}
	}

	private void HandleRestoreVersion(RestoreVersionRequest restoreRequest)
	{
		restoreRequest.Output = new RestoreVersionRequest.OutputType();
		SPFileVersionCollection versions = m_spFile.Versions;
		try
		{
			SPFileVersion sPFileVersionFromVersionToken = CobaltUtils.GetSPFileVersionFromVersionToken(restoreRequest.Input.VersionNumber, versions);
			if (sPFileVersionFromVersionToken == null)
			{
				restoreRequest.SetCompletedWithError(new Error(ErrorValue.VersionNotFound, string.Format(CultureInfo.InvariantCulture, "Version doesn't exist for this file on the server. {0} : {1}", new object[2]
				{
					restoreRequest.Input.VersionNumber.GetType(),
					restoreRequest.Input.VersionNumber.ToString()
				})));
				return;
			}
			versions.RestoreByID(sPFileVersionFromVersionToken.ID);
		}
		catch (DirectoryNotFoundException)
		{
			restoreRequest.SetCompletedWithError(new Error(ErrorValue.VersionNotFound, string.Format(CultureInfo.InvariantCulture, "Version {0} doesn't exist for this file on the server", new object[1] { restoreRequest.Input.VersionNumber.ToString() })));
			return;
		}
		restoreRequest.SetCompletedSuccessfully();
	}

	private VersionEventType MapFromStsVersionEventType(SPFileVersionEventType spEventType)
	{
		return spEventType switch
		{
			SPFileVersionEventType.Share => VersionEventType.Share, 
			SPFileVersionEventType.Rename => VersionEventType.Rename, 
			SPFileVersionEventType.Restore => VersionEventType.Restore, 
			_ => VersionEventType.None, 
		};
	}

	private string GetDisplayNameFromFile(SPFile file)
	{
		try
		{
			return file.ModifiedBy.Name;
		}
		catch
		{
			return null;
		}
	}

	private string GetEmailFromFile(SPFile file)
	{
		try
		{
			return file.ModifiedBy.Email;
		}
		catch
		{
			return null;
		}
	}

	private string GetDisplayNameFromVersion(SPFileVersion version)
	{
		try
		{
			return version.CreatedBy.Name;
		}
		catch
		{
			return null;
		}
	}

	private string GetEmailFromVersion(SPFileVersion version)
	{
		try
		{
			return version.CreatedBy.Email;
		}
		catch
		{
			return null;
		}
	}

	private string GetLoginNameFromVersionEvent(SPFileVersionEvent versionEvent)
	{
		try
		{
			return versionEvent.User.LoginName;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private string GetDisplayNameFromVersionEvent(SPFileVersionEvent version)
	{
		try
		{
			return version.User.Name;
		}
		catch
		{
			return null;
		}
	}

	private string GetEmailFromVersionEvent(SPFileVersionEvent versionEvent)
	{
		try
		{
			return versionEvent.User.Email;
		}
		catch
		{
			return null;
		}
	}
}
