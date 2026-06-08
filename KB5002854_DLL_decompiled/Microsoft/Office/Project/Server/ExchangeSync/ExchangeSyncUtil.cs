using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.ExchangeSync;

internal sealed class ExchangeSyncUtil : IDisposable
{
	internal static string ExchangeAssignmentUidColumnName = "ASSN_UID";

	internal static string ExchangeEwsIdColumnName = "EWS_ID";

	internal static string ExchangeLastModifiedColumnName = "ExchangeMOD_DATE";

	internal static string ExchangeCachedRowsTableName = "CachedRows";

	private ExchangeServiceBinding service;

	private IPlatformContext _context;

	private bool _disposed;

	public ExchangeSyncUtil(ICredentials credentials, string url, IPlatformContext context, Guid teamMemberUid)
	{
		service = new ExchangeServiceBinding();
		service.Credentials = credentials;
		service.Url = url;
		service.Timeout = 120000;
		TimeZoneDefinitionType timeZoneDefinition = new TimeZoneDefinitionType
		{
			Id = TimeZoneInfo.Local.Id
		};
		service.TimeZoneContext = new TimeZoneContextType
		{
			TimeZoneDefinition = timeZoneDefinition
		};
		RequestServerVersion requestServerVersionValue = new RequestServerVersion
		{
			Version = ExchangeVersionType.Exchange2007_SP1
		};
		service.RequestServerVersionValue = requestServerVersionValue;
		SecurityIdentifier userSid = GetUserSid(teamMemberUid, context);
		if (null == userSid)
		{
			throw new InvalidOperationException("Could not resolve SID for team member");
		}
		ExchangeImpersonationType exchangeImpersonation = new ExchangeImpersonationType
		{
			ConnectingSID = new ConnectingSIDType
			{
				Item = userSid.ToString(),
				ItemElementName = ItemChoiceType.SID
			}
		};
		service.ExchangeImpersonation = exchangeImpersonation;
		_context = context;
		_context.Error.SendTraceTag(830106228u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "ExchangeSync() - Created Exchange proxy to url: {0}, team member: {1}", url, teamMemberUid);
	}

	private static SecurityIdentifier GetUserSid(Guid resourceUid, IPlatformContext context)
	{
		if (Guid.Empty == resourceUid)
		{
			throw new ArgumentNullException("resourceUid");
		}
		string text = context.Dal.Operational.Statusing.ReadResourceAccount(resourceUid);
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("Could not retrieve resource account");
		}
		NTAccount nTAccount = new NTAccount(text);
		return nTAccount.Translate(typeof(SecurityIdentifier)) as SecurityIdentifier;
	}

	public static string GetExchangeUrl(string email)
	{
		string result = null;
		int maxHops = 10;
		Autodiscover.AutodiscoverResponseXml autodiscoverResponseXml = Autodiscover.Discover(email, CredentialCache.DefaultNetworkCredentials, ref maxHops, allowSelfSignedCerts: false);
		if (autodiscoverResponseXml != null && ((autodiscoverResponseXml.OutlookData != null) & (autodiscoverResponseXml.OutlookData.Account != null)))
		{
			Autodiscover.ProtocolXml[] protocol = autodiscoverResponseXml.OutlookData.Account.Protocol;
			foreach (Autodiscover.ProtocolXml protocolXml in protocol)
			{
				if (protocolXml.Type == "EXCH")
				{
					result = protocolXml.ASUrl;
				}
			}
		}
		return result;
	}

	internal static string GetLoggableUserNameFromThread()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		if (current != null)
		{
			return current.Name;
		}
		return Environment.UserName;
	}

	internal DateTime ConvertTimeZone(DateTime sourceDateTime)
	{
		switch (sourceDateTime.Kind)
		{
		case DateTimeKind.Unspecified:
		case DateTimeKind.Local:
			return PlatformContextUtility.LocalTimeToUTC(sourceDateTime, _context);
		default:
			return sourceDateTime;
		}
	}

	internal ResponseMessageType[] GetExchangeChanges(ExchangePullTasksDataSet ds, List<TaskItemAndParentFolderId> movedOrDeletedIds)
	{
		if (ds == null)
		{
			throw new ArgumentNullException("ds");
		}
		bool flag = false;
		if (ds.Tables.Contains(ExchangeCachedRowsTableName) && 0 < ds.Tables[ExchangeCachedRowsTableName].Rows.Count)
		{
			flag = true;
		}
		if (ds.PullTasks.Rows.Count == 0 && !flag)
		{
			_context.Error.SendTraceTag(926185324u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "GetExchangeChanges() was called with an empty dataset.  No changes to process.");
			return null;
		}
		int capacity = ds.PullTasks.Rows.Count + ds.Tables[ExchangeCachedRowsTableName].Rows.Count;
		List<ItemIdType> list = new List<ItemIdType>(capacity);
		Dictionary<string, ExchangePullTasksDataSet.PullTasksRow> dictionary = null;
		Dictionary<string, DataRow> dictionary2 = null;
		if (0 < ds.PullTasks.Rows.Count)
		{
			dictionary = new Dictionary<string, ExchangePullTasksDataSet.PullTasksRow>(ds.PullTasks.Rows.Count);
			foreach (ExchangePullTasksDataSet.PullTasksRow row3 in ds.PullTasks.Rows)
			{
				ItemIdType itemIdType = new ItemIdType();
				itemIdType.Id = row3.EWS_ID;
				if (!dictionary.ContainsKey(itemIdType.Id))
				{
					dictionary.Add(itemIdType.Id, row3);
					list.Add(itemIdType);
					continue;
				}
				_context.Error.SendTraceTag(963865705u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Duplicate item id {0}", itemIdType.Id);
				throw new InvalidOperationException("Duplicate item id added");
			}
		}
		if (ds.Tables.Contains(ExchangeCachedRowsTableName))
		{
			dictionary2 = new Dictionary<string, DataRow>();
			foreach (DataRow row4 in ds.Tables[ExchangeCachedRowsTableName].Rows)
			{
				ItemIdType itemIdType2 = new ItemIdType();
				itemIdType2.Id = (string)row4[ExchangeEwsIdColumnName];
				if (!dictionary2.ContainsKey(itemIdType2.Id))
				{
					dictionary2.Add(itemIdType2.Id, row4);
					list.Add(itemIdType2);
					continue;
				}
				_context.Error.SendTraceTag(963865706u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Duplicate cached item id {0}", itemIdType2.Id);
				throw new InvalidOperationException("Duplicate cached item id added");
			}
		}
		GetItemType getItemType = new GetItemType();
		getItemType.ItemIds = list.ToArray();
		ItemResponseShapeType itemResponseShapeType = new ItemResponseShapeType();
		List<BasePathToElementType> list2 = new List<BasePathToElementType>(TaskProperties.AllPropertyPaths);
		BasePathToElementType basePathToElementType = new PathToUnindexedFieldType();
		((PathToUnindexedFieldType)basePathToElementType).FieldURI = UnindexedFieldURIType.itemLastModifiedTime;
		list2.Add(basePathToElementType);
		itemResponseShapeType.AdditionalProperties = list2.ToArray();
		getItemType.ItemShape = itemResponseShapeType;
		_context.Error.SendTraceTag(926185325u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Calling service.GetItem().");
		GetItemResponseType item = service.GetItem(getItemType);
		_context.Error.SendTraceTag(926185326u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "GetItem returned {0} items", item.ResponseMessages.Items.Length);
		ds.PullTasks.Columns.Add(ExchangeLastModifiedColumnName, typeof(DateTime));
		int num = 0;
		ResponseMessageType[] items = item.ResponseMessages.Items;
		foreach (ResponseMessageType responseMessageType in items)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Success)
			{
				if (((ItemInfoResponseMessageType)responseMessageType).Items.Items[0] is TaskType taskType)
				{
					if (dictionary != null && dictionary.ContainsKey(taskType.ItemId.Id))
					{
						ExchangePullTasksDataSet.PullTasksRow pullTasksRow2 = dictionary[taskType.ItemId.Id];
						pullTasksRow2[ExchangeLastModifiedColumnName] = PlatformContextUtility.UTCToLocalTime(taskType.LastModifiedTime, _context);
					}
					if (dictionary2 != null && dictionary2.ContainsKey(taskType.ItemId.Id))
					{
						DataRow dataRow2 = dictionary2[taskType.ItemId.Id];
						dataRow2[ExchangeLastModifiedColumnName] = PlatformContextUtility.UTCToLocalTime(taskType.LastModifiedTime, _context);
					}
				}
			}
			else if ((ResponseClassType.Error == responseMessageType.ResponseClass || ResponseClassType.Warning == responseMessageType.ResponseClass) && ResponseCodeType.ErrorItemNotFound == responseMessageType.ResponseCode)
			{
				ItemIdType itemIdType3 = list[num];
				bool flag2 = false;
				if (dictionary != null && dictionary.ContainsKey(itemIdType3.Id))
				{
					ExchangePullTasksDataSet.PullTasksRow row = dictionary[itemIdType3.Id];
					IEnumerable<bool> source = from ExchangePullTasksDataSet.PullTasksRow locator in ds.PullTasks.Rows.OfType<ExchangePullTasksDataSet.PullTasksRow>()
						where locator.ASSN_UID == row.ASSN_UID
						select true;
					if (1 == source.Count())
					{
						TaskItemAndParentFolderId taskItemAndParentFolderId = new TaskItemAndParentFolderId();
						taskItemAndParentFolderId.SyncDirection = SyncDirection.ToProjectServer;
						taskItemAndParentFolderId.TaskItemId = itemIdType3.Id;
						taskItemAndParentFolderId.OldTaskItemId = string.Empty;
						taskItemAndParentFolderId.FolderId = string.Empty;
						taskItemAndParentFolderId.OldFolderId = string.Empty;
						taskItemAndParentFolderId.ItemUpdate = ItemUpdate.Deleted;
						taskItemAndParentFolderId.Watermark = string.Empty;
						taskItemAndParentFolderId.SubscriptionId = string.Empty;
						TaskItemAndParentFolderId item2 = taskItemAndParentFolderId;
						if (!movedOrDeletedIds.Contains(item2))
						{
							movedOrDeletedIds.Add(item2);
						}
						flag2 = true;
					}
				}
				if (dictionary2 != null && dictionary2.ContainsKey(itemIdType3.Id) && !flag2)
				{
					DataRow row2 = dictionary2[itemIdType3.Id];
					ds.Tables[ExchangeCachedRowsTableName].Rows.Remove(row2);
					dictionary2.Remove(itemIdType3.Id);
				}
			}
			num++;
		}
		return item.ResponseMessages.Items;
	}

	internal static int GetEffectiveProjectTrackingMode(ExchangePullTasksDataSet.PullTasksRow assignmentRow)
	{
		if (assignmentRow == null)
		{
			return 0;
		}
		if (assignmentRow.WPROJ_TRACKING_METHOD == 0)
		{
			return assignmentRow.WADMIN_DEFAULT_TRACKING_METHOD;
		}
		return assignmentRow.WPROJ_TRACKING_METHOD;
	}

	internal string GenerateXmlFromExchangeResponse(ExchangePullTasksDataSet ds, ResponseMessageType[] responses, Guid resGuid)
	{
		if (ds.PullTasks.Rows.Count == 0)
		{
			return null;
		}
		int num = 0;
		_context.Error.SendTraceTag(926185327u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Examining Exchange response for resource {0}", resGuid);
		Dictionary<string, ExchangePullTasksDataSet.PullTasksRow> dictionary = new Dictionary<string, ExchangePullTasksDataSet.PullTasksRow>(ds.Tables[0].Rows.Count);
		foreach (ExchangePullTasksDataSet.PullTasksRow row in ds.Tables[0].Rows)
		{
			ItemIdType itemIdType = new ItemIdType();
			itemIdType.Id = row.EWS_ID;
			dictionary.Add(itemIdType.Id, row);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Changes>");
		foreach (ResponseMessageType responseMessageType in responses)
		{
			if (responseMessageType.ResponseClass == ResponseClassType.Error || !(((ItemInfoResponseMessageType)responseMessageType).Items.Items[0] is TaskType taskType) || !dictionary.ContainsKey(taskType.ItemId.Id))
			{
				continue;
			}
			ExchangePullTasksDataSet.PullTasksRow pullTasksRow2 = dictionary[taskType.ItemId.Id];
			if (!(pullTasksRow2.MOD_DATE < PlatformContextUtility.UTCToLocalTime(taskType.LastModifiedTime, _context)))
			{
				continue;
			}
			Dictionary<ITaskProperty, object> dictionary2 = new Dictionary<ITaskProperty, object>();
			ITaskProperty[] allProperties = TaskProperties.AllProperties;
			foreach (ITaskProperty taskProperty in allProperties)
			{
				if (taskProperty.IsDifferent(taskType, pullTasksRow2, this))
				{
					dictionary2.Add(taskProperty, taskProperty.GetValue(pullTasksRow2, taskType, this));
					num++;
				}
			}
			PruneChanges(dictionary2);
			if (dictionary2.Count <= 0)
			{
				continue;
			}
			_context.Error.SendTraceTag(926185328u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Generating Xml for {0} changes", num);
			stringBuilder.AppendFormat("<Proj ID=\"{0}\"><Assn ID=\"{1}\" ResID=\"{2}\">", pullTasksRow2.PROJ_UID.ToString("B", CultureInfo.InvariantCulture), pullTasksRow2.ASSN_UID.ToString("B", CultureInfo.InvariantCulture), resGuid.ToString("B", CultureInfo.InvariantCulture));
			IOrderedEnumerable<ITaskProperty> orderedEnumerable = dictionary2.Keys.OrderBy((ITaskProperty taskProperty2) => taskProperty2.Mask);
			foreach (ITaskProperty item in orderedEnumerable)
			{
				stringBuilder.AppendFormat("<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", item.pid, dictionary2[item].ToString());
			}
			stringBuilder.Append("</Assn></Proj>");
		}
		stringBuilder.Append("</Changes>");
		_context.Error.SendTraceTag(926185329u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Done generating change xml.");
		if (num > 0)
		{
			return stringBuilder.ToString();
		}
		return null;
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && service != null)
			{
				service.Dispose();
				service = null;
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private static void PruneChanges(Dictionary<ITaskProperty, object> changes)
	{
		if (changes == null || changes.Count == 0)
		{
			return;
		}
		int givenProperties = 0;
		foreach (ITaskProperty key in changes.Keys)
		{
			givenProperties += key.Mask;
		}
		Dictionary<ITaskProperty, object> dictionary = new Dictionary<ITaskProperty, object>(changes);
		IEnumerable<ITaskProperty> enumerable = from taskProperty in dictionary.Keys.OfType<ITaskProperty>()
			where taskProperty.IsConflictingProperty(givenProperties)
			select taskProperty;
		if (0 >= enumerable.Count())
		{
			return;
		}
		foreach (ITaskProperty item in enumerable)
		{
			changes.Remove(item);
		}
	}
}
