using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(ItemVersion), CollectionIndexerMethodClientName = "GetById", RequiredRight = ResourceRight.None, ServerTypeId = "B6CCE59C-CB1B-495B-973A-5206A8BF5052", ClientLibraryTargets = ClientLibraryTargets.RESTful, RESTfulQueryResultMethodName = "GetRESTfulQueryResult")]
internal sealed class ItemVersionEntitySet : IEnumerable<ItemVersion>, IEnumerable
{
	private static readonly Regex m_versionRegex = new Regex("^(?<major>[0-9]+)\\.(?<minor>[0-9]+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex m_versionRegexKilled = new Regex("^(?<major>[0-9]+)\\.(?<minor>[0-9]+)", RegexOptions.Compiled);

	public static readonly Guid VersionsKillSwitch = new Guid("DAB58E70-C68D-42AE-83DF-D5CB1BA77E53");

	private readonly Drive m_drive;

	private readonly SPFile m_file;

	private readonly string m_fileId;

	private readonly string m_hostUrl;

	private IEnumerable<ItemVersion> Versions
	{
		get
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Expected O, but got Unknown
			if (FeatureHelper.Instance.IsKilled(VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions"))
			{
				if (RESTfulOperationContext.Current != null)
				{
					IRestRequestProcessor restRequestProcessor = RESTfulOperationContext.Current.RequestProcessor as IRestRequestProcessor;
					if (restRequestProcessor.HttpMethod == "GET")
					{
						List<ItemVersion> list = new List<ItemVersion>();
						list.Add(new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, m_file.Level));
						return list;
					}
					List<ItemVersion> list2 = new List<ItemVersion>();
					list2.Add(new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, (SPFileLevel)1));
					list2.Add(new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, (SPFileLevel)255));
					list2.Add(new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, (SPFileLevel)2));
					return list2;
				}
				return new List<ItemVersion>();
			}
			List<ItemVersion> list3 = new List<ItemVersion>();
			list3.Add(new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl));
			List<ItemVersion> list4 = list3;
			foreach (SPFileVersion item in (SPBaseCollection)m_file.Versions)
			{
				SPFileVersion fileVersion = item;
				list4.Add(new ItemVersion(m_drive, fileVersion, m_fileId, m_hostUrl));
			}
			list4.Sort(delegate(ItemVersion v1, ItemVersion v2)
			{
				int num = v2.MajorVersion.CompareTo(v1.MajorVersion);
				return (num != 0) ? num : v2.MinorVersion.CompareTo(v1.MinorVersion);
			});
			return list4;
		}
	}

	internal ItemVersionEntitySet(Drive drive, SPFile file, string fileId, string hostUrl)
	{
		m_drive = drive;
		m_file = file;
		m_fileId = fileId;
		m_hostUrl = hostUrl;
	}

	public IEnumerator<ItemVersion> GetEnumerator()
	{
		return Enumerable.Empty<ItemVersion>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Enumerable.Empty<ItemVersion>().GetEnumerator();
	}

	internal RESTfulQueryResult<ItemVersion> GetRESTfulQueryResult(RESTfulQuery query)
	{
		ManualSkipToken manualSkipToken = ManualSkipToken.FromQuery(query);
		return manualSkipToken.ApplyToList(Versions);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, OperationType = OperationType.Read, RequiredRight = ResourceRight.None)]
	public ItemVersion GetById(string id)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Invalid comparison between Unknown and I4
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		if (FeatureHelper.Instance.IsKilled(VersionsKillSwitch, "2017/04/27", "FileServiceV2Versions"))
		{
			if (Enum.TryParse<SPFileLevel>(id, ignoreCase: true, out SPFileLevel fileLevel))
			{
				ItemVersion itemVersion = Versions.FirstOrDefault((ItemVersion x) => (((_003F?)x.FileLevelOverride) ?? x.Level) == fileLevel);
				if (itemVersion == null)
				{
					throw new ItemNotFoundFileServiceException(MonitoringDataProvider.ItemVersionEntitySetMonitoringData);
				}
				return itemVersion;
			}
			MonitoringData itemVersionEntitySetMonitoringData = MonitoringDataProvider.ItemVersionEntitySetMonitoringData;
			string message = "The id for versions is not valid";
			throw new BadArgumentFileServiceException(itemVersionEntitySetMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		if (id.Equals("Current", StringComparison.OrdinalIgnoreCase))
		{
			return new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, m_file.Level);
		}
		if (FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureInvariantRegexKillSwitch", m_versionRegex, m_versionRegexKilled).IsMatch(id))
		{
			if (id.Equals(m_file.UIVersionLabel))
			{
				return new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl);
			}
			foreach (SPFileVersion item in (SPBaseCollection)m_file.Versions)
			{
				SPFileVersion val = item;
				if (id.Equals(val.VersionLabel, StringComparison.Ordinal))
				{
					return new ItemVersion(m_drive, val, m_fileId, m_hostUrl);
				}
			}
			throw new ItemNotFoundFileServiceException(MonitoringDataProvider.ItemVersionEntitySetMonitoringData);
		}
		if (Enum.TryParse<SPFileLevel>(id, ignoreCase: true, out SPFileLevel result))
		{
			if (m_file.Level == result)
			{
				return new ItemVersion(m_drive, m_file, m_fileId, m_hostUrl, m_file.Level);
			}
			int num = int.Parse(m_file.UIVersionLabel.Split('.')[0]);
			ItemVersion itemVersion2 = null;
			for (int num2 = ((SPBaseCollection)m_file.Versions).Count - 1; num2 > -1; num2--)
			{
				SPFileVersion val2 = m_file.Versions[num2];
				if ((int)result == 2)
				{
					int num3 = int.Parse(val2.VersionLabel.Split('.')[0]);
					if (num3 == num)
					{
						itemVersion2 = new ItemVersion(m_drive, val2, m_fileId, m_hostUrl);
						break;
					}
				}
				else if (val2.Level == result)
				{
					itemVersion2 = new ItemVersion(m_drive, val2, m_fileId, m_hostUrl);
					break;
				}
			}
			if (itemVersion2 != null)
			{
				itemVersion2.UseVersionForFileAccess = true;
				itemVersion2.FileLevelOverride = result;
				return itemVersion2;
			}
		}
		throw new ItemNotFoundFileServiceException(MonitoringDataProvider.ItemVersionEntitySetMonitoringData);
	}
}
