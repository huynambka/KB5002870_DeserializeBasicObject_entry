using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "driveItemVersion", RequiredRight = ResourceRight.None, ServerTypeId = "DB2569E3-624F-43F9-9490-84D6CD6680C9", ClientLibraryTargets = ClientLibraryTargets.RESTful, EntityKeyPropertyNames = "Id", DeleteMethodClientName = "DeleteVersion")]
internal sealed class ItemVersion : BaseVersion
{
	public const string Current = "Current";

	private Drive m_drive;

	private SPFile m_file;

	private string m_fileId;

	private SPFileLevel? m_fileLevelOverride;

	private SPFileVersion m_fileVersion;

	private bool m_isCurrent;

	private DateTime m_lastModified;

	private long m_size;

	private string m_versionLabel;

	private int m_versionInt = int.MinValue;

	private string m_hostUrl;

	[ClientCallableProperty(Name = "size", RequiredRight = ResourceRight.None)]
	[DataMember]
	public long Size => m_size;

	public SPFileLevel Level
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (m_file != null)
			{
				return m_file.Level;
			}
			return m_fileVersion.Level;
		}
	}

	public bool UseVersionForFileAccess { get; set; }

	public int MajorVersion { get; internal set; }

	public int MinorVersion { get; internal set; }

	public SPFileLevel? FileLevelOverride
	{
		get
		{
			return m_fileLevelOverride;
		}
		set
		{
			m_fileLevelOverride = value;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "content", RequiredRight = ResourceRight.None)]
	public Stream Content
	{
		get
		{
			if (m_isCurrent)
			{
				MonitoringData itemVersionMonitoringData = MonitoringDataProvider.ItemVersionMonitoringData;
				string message = "You cannot get the content of the current version.";
				throw new BadArgumentFileServiceException(itemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
			}
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			if (current != null)
			{
				Uri location = ProofTokenUtility.AddHashedProofTokenToUri(m_drive.Web, new Uri(UrlHelper.GenerateItemVersionUrl(m_hostUrl, m_drive, m_fileId, m_versionLabel)), DateTime.UtcNow.AddDays(1.0), false, false);
				current.Location = location;
				current.StatusCode = HttpStatusCode.Found;
			}
			return Stream.Null;
		}
	}

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, Name = "streamContent", Internal = true, RequiredRight = ResourceRight.None)]
	public Stream StreamContent
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			SPReliabilityMonitor val = new SPReliabilityMonitor(MonitoringDataProvider.ItemVersionMonitoringData.APIName, TaggingUtilities.ReserveTag(24687449u), TaggingUtilities.ReserveTag(24687450u), TaggingUtilities.ReserveTag(24687451u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				if (m_isCurrent)
				{
					MonitoringData itemVersionMonitoringData = MonitoringDataProvider.ItemVersionMonitoringData;
					string message = "You cannot get the content of the current version.";
					throw new BadArgumentFileServiceException(itemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
				}
				return m_fileVersion.OpenBinaryStream();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[ClientCallableProperty(Name = "streams", RequiredRight = ResourceRight.None)]
	public ItemStreamEntitySet Streams
	{
		get
		{
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			if (RESTfulOperationContext.Current != null)
			{
				if (m_file != null)
				{
					ULS.SendTraceTag(18614487u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "Getting streams for [{0}]: {1}", new object[2] { m_file.ServerRelativeUrl, Id });
				}
				else
				{
					ULS.SendTraceTag(22848903u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "Getting streams for version [{0}]: {1}", new object[2] { m_fileVersion.VersionLabel, Id });
				}
				IRestRequestProcessor restRequestProcessor = RESTfulOperationContext.Current.RequestProcessor as IRestRequestProcessor;
				switch (restRequestProcessor.HttpMethod)
				{
				case "GET":
					if (m_file != null || UseVersionForFileAccess)
					{
						if (!FeatureHelper.Instance.IsKilled(ItemVersionEntitySet.VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions"))
						{
							return new ItemStreamEntitySet(m_drive, m_file ?? m_fileVersion.File, m_fileId, m_versionLabel, m_hostUrl, m_fileVersion, m_fileLevelOverride);
						}
						if (m_file != null && (SPFileLevel?)m_file.Level == m_fileLevelOverride)
						{
							return new ItemStreamEntitySet(m_drive, m_file ?? m_fileVersion.File, m_fileId, m_versionLabel, m_hostUrl, m_fileVersion, m_fileLevelOverride);
						}
					}
					else if (m_file == null)
					{
						return new ItemStreamEntitySet(m_drive, m_fileVersion, m_fileId, m_versionLabel, m_hostUrl);
					}
					break;
				case "PUT":
				case "POST":
				case "PATCH":
					return new ItemStreamEntitySet(m_drive, m_file ?? m_fileVersion.File, m_fileId, m_versionLabel, m_hostUrl, null, m_fileLevelOverride);
				}
			}
			return null;
		}
	}

	internal ItemVersion(Drive drive, SPFileVersion fileVersion, string fileId, string hostUrl, SPFileLevel? fileLevelOverride = null)
		: this(drive, null, fileVersion, fileId, hostUrl, fileVersion.VersionLabel, fileVersion.Created, fileVersion.Length, fileLevelOverride)
	{
		if (fileVersion == null)
		{
			throw new ArgumentNullException("fileVersion");
		}
	}

	internal ItemVersion(Drive drive, SPFile file, string fileId, string hostUrl, SPFileLevel? fileLevelOverride = null)
		: this(drive, file, null, fileId, hostUrl, null, file.TimeLastModified, file.Length, fileLevelOverride, isCurrent: true)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
	}

	private ItemVersion(Drive drive, SPFile file, SPFileVersion fileVersion, string fileId, string hostUrl, string versionLabel, DateTime lastModified, long size, SPFileLevel? fileLevelOverride = null, bool isCurrent = false)
	{
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		m_drive = drive;
		m_file = file;
		m_fileVersion = fileVersion;
		m_fileLevelOverride = fileLevelOverride;
		m_fileId = fileId;
		m_isCurrent = isCurrent;
		m_size = size;
		m_lastModified = lastModified;
		if (versionLabel == null && file != null)
		{
			try
			{
				versionLabel = file.UIVersionLabel;
			}
			catch (ArgumentException innerException)
			{
				throw new GeneralFileServiceException(MonitoringDataProvider.ItemVersionMonitoringData, exposeMessageToClient: false, isExpected: false, innerException, "This file does not contain a version.");
			}
		}
		m_versionLabel = versionLabel;
		string[] array = versionLabel.Split('.');
		if (array.Length != 2)
		{
			MonitoringData itemVersionMonitoringData = MonitoringDataProvider.ItemVersionMonitoringData;
			string message = "Version cannot have more than one major component and one minor component.";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		MajorVersion = int.Parse(array[0]);
		MinorVersion = int.Parse(array[1]);
		m_hostUrl = hostUrl;
		UseVersionForFileAccess = false;
		Id = m_versionLabel ?? Enum.GetName(typeof(SPFileLevel), Level);
		LastModifiedDateTime = m_lastModified;
		try
		{
			SPUserWrapper user = new SPUserWrapper((m_file != null) ? m_file.ModifiedBy : m_fileVersion.CreatedBy);
			LastModifiedBy = new IdentitySet(user);
		}
		catch (Exception ex)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(24000481u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve modifier (Exception = {0})\r\n{1}", ex.GetType().Name, ex.Message);
		}
		m_versionInt = ((m_file != null) ? m_file.UIVersion : m_fileVersion.ID);
		if (m_versionInt != int.MinValue)
		{
			PublicationFacet = new PublicationFacet(m_versionInt, Level);
		}
		else if (!string.IsNullOrEmpty(m_versionLabel))
		{
			PublicationFacet = new PublicationFacet(m_versionLabel, Level);
		}
	}

	public override void RestoreVersion()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		if (m_isCurrent)
		{
			MonitoringData itemVersionMonitoringData = MonitoringDataProvider.ItemVersionMonitoringData;
			string message = "You cannot restore the current version.";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if ((int)m_fileVersion.File.Level == 255)
		{
			MonitoringData itemVersionMonitoringData2 = MonitoringDataProvider.ItemVersionMonitoringData;
			string message2 = "You cannot restore a version while the current file is checked out";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		if (m_versionInt == int.MinValue)
		{
			MonitoringData itemVersionMonitoringData3 = MonitoringDataProvider.ItemVersionMonitoringData;
			string message3 = "This file version could not be restored.";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData3, exposeMessageToClient: true, isExpected: true, null, message3);
		}
		m_fileVersion.File.Versions.RestoreByID(m_versionInt);
	}

	public override void DeleteVersion()
	{
		if (m_isCurrent)
		{
			MonitoringData itemVersionMonitoringData = MonitoringDataProvider.ItemVersionMonitoringData;
			string message = "You cannot delete the current version.";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (m_versionInt == int.MinValue)
		{
			MonitoringData itemVersionMonitoringData2 = MonitoringDataProvider.ItemVersionMonitoringData;
			string message2 = "This file version could not be deleted.";
			throw new BadArgumentFileServiceException(itemVersionMonitoringData2, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		m_fileVersion.File.Versions.DeleteByID(m_versionInt);
	}
}
