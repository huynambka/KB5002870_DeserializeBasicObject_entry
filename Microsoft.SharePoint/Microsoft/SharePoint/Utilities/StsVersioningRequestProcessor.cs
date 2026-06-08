using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200114E RID: 4430
	internal class StsVersioningRequestProcessor : RequestExecutor
	{
		// Token: 0x17003552 RID: 13650
		// (get) Token: 0x0600B1A9 RID: 45481 RVA: 0x0047A76C File Offset: 0x0047896C
		// (set) Token: 0x0600B1AA RID: 45482 RVA: 0x0047A774 File Offset: 0x00478974
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x0600B1AB RID: 45483 RVA: 0x0047A77D File Offset: 0x0047897D
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.Versioning;
		}

		// Token: 0x0600B1AC RID: 45484 RVA: 0x0047A788 File Offset: 0x00478988
		protected override void OnExecuteRequest(Request request)
		{
			if (request.Completed)
			{
				return;
			}
			if (this.m_spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason, 0U));
				return;
			}
			try
			{
				GetVersionListRequest getVersionListRequest = request as GetVersionListRequest;
				if (getVersionListRequest != null)
				{
					this.HandleGetVersionList(getVersionListRequest);
				}
				else
				{
					RestoreVersionRequest restoreVersionRequest = request as RestoreVersionRequest;
					if (restoreVersionRequest != null)
					{
						this.HandleRestoreVersion(restoreVersionRequest);
					}
					else
					{
						request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported, 0U));
					}
				}
			}
			catch (FileNotFoundException)
			{
				request.SetCompletedWithError(new Error(ErrorValue.FileNotFound, 0U));
			}
			catch (CommunicationException ex)
			{
				uint num = SPWin32ErrorHelper.HresultFromWin32(87U);
				if (ex.InnerException == null || (ex.InnerException.GetType() == typeof(HttpException) && (long)((HttpException)ex.InnerException).ErrorCode != (long)((ulong)num)))
				{
					ULS.SendTraceTag(17364491U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, ex.Message);
				}
				request.SetCompletedWithError(new Error(ErrorValue.InvalidArgument, ex.Message, 0U));
			}
			catch (Exception ex2)
			{
				HostServices.Instance.CompleteRequestWithError(request, ex2);
			}
		}

		// Token: 0x0600B1AD RID: 45485 RVA: 0x0047AAE4 File Offset: 0x00478CE4
		private void HandleGetVersionList(GetVersionListRequest getVersionListRequest)
		{
			getVersionListRequest.Output = new GetVersionListRequest.OutputType();
			string loginName = (string)this.m_spFile.Properties["vti_modifiedby"];
			string userName = null;
			string email = null;
			UserInfo userInfo;
			if (!this.m_users.TryGetValue(loginName, out userInfo))
			{
				userName = this.GetDisplayNameFromFile(this.m_spFile);
				email = this.GetEmailFromFile(this.m_spFile);
				userInfo = new UserInfo
				{
					LoginName = loginName,
					UserName = userName,
					EmailAddress = email
				};
			}
			this.m_users.Add(loginName, userInfo);
			Dictionary<int, List<SPFileVersionEvent>> dictionary = new Dictionary<int, List<SPFileVersionEvent>>();
			uint maximumResultSet = this.m_spFile.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet;
			foreach (object obj in this.m_spFile.VersionEvents)
			{
				SPFileVersionEvent spfileVersionEvent = (SPFileVersionEvent)obj;
				if (maximumResultSet-- == 0U)
				{
					ULS.SendTraceTag(17364492U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "GetVersionList: hit LargeListThrottleSettings.MaximumResultSet trying to fetch version events");
					break;
				}
				if (!dictionary.ContainsKey(spfileVersionEvent.VersionId))
				{
					dictionary[spfileVersionEvent.VersionId] = new List<SPFileVersionEvent>();
				}
				dictionary[spfileVersionEvent.VersionId].Add(spfileVersionEvent);
			}
			FileVersion fileVersion = new FileVersion
			{
				VersionToken = new MajorMinorVersionToken((uint)this.m_spFile.MajorVersion, (uint)this.m_spFile.MinorVersion),
				IsCurrentVersion = true,
				LastModified = this.m_spFile.TimeLastModified,
				LastModifiedBy = userInfo,
				Events = new List<FileVersionEvent>()
			};
			if (dictionary.ContainsKey(this.m_spFile.UIVersion))
			{
				fileVersion.Events.AddRange(dictionary[this.m_spFile.UIVersion].ConvertAll<FileVersionEvent>(delegate(SPFileVersionEvent spVersionEvent)
				{
					loginName = this.GetLoginNameFromVersionEvent(spVersionEvent);
					UserInfo userInfo2;
					if (!this.m_users.TryGetValue(loginName, out userInfo2))
					{
						userName = this.GetDisplayNameFromVersionEvent(spVersionEvent);
						email = this.GetEmailFromVersionEvent(spVersionEvent);
						userInfo2 = new UserInfo
						{
							LoginName = loginName,
							UserName = userName,
							EmailAddress = email
						};
						this.m_users.Add(loginName, userInfo2);
					}
					return new FileVersionEvent
					{
						Id = spVersionEvent.ID,
						Type = this.MapFromStsVersionEventType(spVersionEvent.Type),
						Time = spVersionEvent.Time,
						User = userInfo2
					};
				}));
			}
			getVersionListRequest.Output.Versions = new List<FileVersion>();
			getVersionListRequest.Output.Versions.Add(fileVersion);
			List<SPFileVersion> list = new List<SPFileVersion>();
			uint maximumResultSet2 = this.m_spFile.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet;
			foreach (object obj2 in this.m_spFile.Versions)
			{
				SPFileVersion spfileVersion = (SPFileVersion)obj2;
				if (maximumResultSet2-- == 0U)
				{
					ULS.SendTraceTag(17364493U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "GetVersionList: hit LargeListThrottleSettings.MaximumResultSet trying to fetch historical versions");
					throw new ErrorException(ErrorValue.QuotaExceeded, 0U);
				}
				list.Add(spfileVersion);
			}
			int num = Math.Min(list.Count, this.m_spFile.Web.Site.WebApplication.MaxVersionsToReturnToClient);
			int num2 = list.Count - 1;
			int num3 = list.Count - num;
			for (int i = num2; i >= num3; i--)
			{
				SPFileVersion spfileVersion2 = list[i];
				loginName = (string)spfileVersion2.Properties["vti_modifiedby"];
				UserInfo user;
				if (!this.m_users.TryGetValue(loginName, out user))
				{
					userName = this.GetDisplayNameFromVersion(spfileVersion2);
					email = this.GetEmailFromVersion(spfileVersion2);
					user = new UserInfo
					{
						LoginName = loginName,
						UserName = userName,
						EmailAddress = email
					};
					this.m_users.Add(loginName, user);
				}
				FileVersion fileVersion2 = new FileVersion
				{
					VersionToken = new MajorMinorVersionToken((uint)spfileVersion2.MajorVersionNumber, (uint)spfileVersion2.MinorVersionNumber),
					LastModified = spfileVersion2.Created,
					LastModifiedBy = user,
					Events = new List<FileVersionEvent>()
				};
				if (dictionary.ContainsKey(spfileVersion2.ID))
				{
					fileVersion2.Events.AddRange(dictionary[spfileVersion2.ID].ConvertAll<FileVersionEvent>(delegate(SPFileVersionEvent spVersionEvent)
					{
						loginName = this.GetLoginNameFromVersionEvent(spVersionEvent);
						if (!this.m_users.TryGetValue(loginName, out user))
						{
							userName = this.GetDisplayNameFromVersionEvent(spVersionEvent);
							email = this.GetEmailFromVersionEvent(spVersionEvent);
							user = new UserInfo
							{
								LoginName = loginName,
								UserName = userName,
								EmailAddress = email
							};
							this.m_users.Add(loginName, user);
						}
						return new FileVersionEvent
						{
							Id = spVersionEvent.ID,
							Type = this.MapFromStsVersionEventType(spVersionEvent.Type),
							Time = spVersionEvent.Time,
							User = user
						};
					}));
				}
				getVersionListRequest.Output.Versions.Add(fileVersion2);
			}
			getVersionListRequest.SetCompletedSuccessfully();
			if (this.m_spFile.DocumentLibrary != null)
			{
				ULS.PerfmonIncrement(PCID.CobaltGetVersionListOverall, 1L);
				if (this.m_spFile.DocumentLibrary.EnableVersioning)
				{
					ULS.PerfmonIncrement(PCID.CobaltGetVersionListDisabled, 1L);
				}
			}
		}

		// Token: 0x0600B1AE RID: 45486 RVA: 0x0047AFF4 File Offset: 0x004791F4
		private void HandleRestoreVersion(RestoreVersionRequest restoreRequest)
		{
			restoreRequest.Output = new RestoreVersionRequest.OutputType();
			SPFileVersionCollection versions = this.m_spFile.Versions;
			try
			{
				SPFileVersion spfileVersionFromVersionToken = CobaltUtils.GetSPFileVersionFromVersionToken(restoreRequest.Input.VersionNumber, versions);
				if (spfileVersionFromVersionToken == null)
				{
					restoreRequest.SetCompletedWithError(new Error(ErrorValue.VersionNotFound, string.Format(CultureInfo.InvariantCulture, "Version doesn't exist for this file on the server. {0} : {1}", new object[]
					{
						restoreRequest.Input.VersionNumber.GetType(),
						restoreRequest.Input.VersionNumber.ToString()
					}), 0U));
					return;
				}
				versions.RestoreByID(spfileVersionFromVersionToken.ID);
			}
			catch (DirectoryNotFoundException)
			{
				restoreRequest.SetCompletedWithError(new Error(ErrorValue.VersionNotFound, string.Format(CultureInfo.InvariantCulture, "Version {0} doesn't exist for this file on the server", new object[] { restoreRequest.Input.VersionNumber.ToString() }), 0U));
				return;
			}
			restoreRequest.SetCompletedSuccessfully();
		}

		// Token: 0x0600B1AF RID: 45487 RVA: 0x0047B0E4 File Offset: 0x004792E4
		private VersionEventType MapFromStsVersionEventType(SPFileVersionEventType spEventType)
		{
			switch (spEventType)
			{
			case SPFileVersionEventType.Share:
				return VersionEventType.Share;
			case SPFileVersionEventType.Rename:
				return VersionEventType.Rename;
			case SPFileVersionEventType.Restore:
				return VersionEventType.Restore;
			default:
				return VersionEventType.None;
			}
		}

		// Token: 0x0600B1B0 RID: 45488 RVA: 0x0047B110 File Offset: 0x00479310
		private string GetDisplayNameFromFile(SPFile file)
		{
			string text;
			try
			{
				text = file.ModifiedBy.Name;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B1 RID: 45489 RVA: 0x0047B144 File Offset: 0x00479344
		private string GetEmailFromFile(SPFile file)
		{
			string text;
			try
			{
				text = file.ModifiedBy.Email;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B2 RID: 45490 RVA: 0x0047B178 File Offset: 0x00479378
		private string GetDisplayNameFromVersion(SPFileVersion version)
		{
			string text;
			try
			{
				text = version.CreatedBy.Name;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B3 RID: 45491 RVA: 0x0047B1AC File Offset: 0x004793AC
		private string GetEmailFromVersion(SPFileVersion version)
		{
			string text;
			try
			{
				text = version.CreatedBy.Email;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B4 RID: 45492 RVA: 0x0047B1E0 File Offset: 0x004793E0
		private string GetLoginNameFromVersionEvent(SPFileVersionEvent versionEvent)
		{
			string text;
			try
			{
				text = versionEvent.User.LoginName;
			}
			catch (Exception)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B5 RID: 45493 RVA: 0x0047B214 File Offset: 0x00479414
		private string GetDisplayNameFromVersionEvent(SPFileVersionEvent version)
		{
			string text;
			try
			{
				text = version.User.Name;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0600B1B6 RID: 45494 RVA: 0x0047B248 File Offset: 0x00479448
		private string GetEmailFromVersionEvent(SPFileVersionEvent versionEvent)
		{
			string text;
			try
			{
				text = versionEvent.User.Email;
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x040065B6 RID: 26038
		private SPFile m_spFile;

		// Token: 0x040065B7 RID: 26039
		private Dictionary<string, UserInfo> m_users = new Dictionary<string, UserInfo>();
	}
}
