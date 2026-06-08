using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.ConversionServices.Service.Messages;
using Microsoft.Office.Word.Server.Conversions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.ConversionServices.Conversions;

public abstract class ConversionJobStatus
{
	private Ucid m_ucid;

	private Guid? m_subscriptionId;

	private ConversionServiceApplicationProxy m_serviceAppProxy;

	private int m_count;

	private int m_notSubmitted;

	private int m_notStarted;

	private int m_inProgress;

	private int m_succeeded;

	private int m_failed;

	private int m_canceled;

	private string m_name;

	internal int Count => m_count;

	internal int NotStarted => m_notStarted;

	internal int InProgress => m_inProgress;

	internal int Succeeded => m_succeeded;

	internal int Canceled => m_canceled;

	internal int Failed => m_failed;

	internal string Name => m_name;

	internal ConversionJobStatus(ConversionServiceApplicationProxy serviceApplicationProxy, Guid jobId, Guid? subscriptionId)
	{
		if ((SPPersistedObject)(object)serviceApplicationProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplicationProxy");
		}
		m_serviceAppProxy = serviceApplicationProxy;
		m_ucid = (Ucid)jobId;
		m_subscriptionId = subscriptionId;
		Refresh();
	}

	internal ReadOnlyCollection<Microsoft.Office.Word.Server.Conversions.ConversionItemInfo> GetItems(ItemTypes types)
	{
		using (new Correlator(m_ucid))
		{
			List<Microsoft.Office.Word.Server.Conversions.ConversionItemInfo> list = new List<Microsoft.Office.Word.Server.Conversions.ConversionItemInfo>();
			DateTime createTime;
			DateTime? cancelTime;
			bool notSubmitted;
			ConversionJobSettings settings;
			ICollection<GetGroupsGroup> groups = m_serviceAppProxy.GetGroups(m_ucid, m_subscriptionId, out createTime, out cancelTime, out notSubmitted, out settings);
			foreach (GetGroupsGroup item in groups)
			{
				Ucid ucid = new Ucid(m_ucid.JobId, item.Id);
				using (new Correlator(ucid))
				{
					ICollection<GetItemsItem> items = m_serviceAppProxy.GetItems(ucid, m_subscriptionId, notSubmitted: false, (types & ItemTypes.NotStarted) == ItemTypes.NotStarted, (types & ItemTypes.InProgress) == ItemTypes.InProgress, (types & ItemTypes.Succeeded) == ItemTypes.Succeeded, (types & ItemTypes.Failed) == ItemTypes.Failed, (types & ItemTypes.Canceled) == ItemTypes.Canceled);
					list.Capacity += items.Count;
					foreach (GetItemsItem item2 in items)
					{
						Microsoft.Office.Word.Server.Conversions.ConversionItemInfo conversionItemInfo = new Microsoft.Office.Word.Server.Conversions.ConversionItemInfo(new Ucid(ucid.JobId, ucid.GroupId, item2.Id));
						if (!string.IsNullOrEmpty(item.InputRoot))
						{
							conversionItemInfo.InputFile = SPUrlUtility.CombineUrl(item.InputRoot, item2.InputFile);
							conversionItemInfo.OutputFile = SPUrlUtility.CombineUrl(item.OutputRoot, FolderIterator.GetOutputFilename(settings, item2.InputFile));
						}
						else
						{
							conversionItemInfo.InputFile = item2.InputFile;
							conversionItemInfo.OutputFile = item2.OutputFile;
						}
						if (item2.ErrorCode.HasValue)
						{
							conversionItemInfo.ErrorCode = item2.ErrorCode.Value;
						}
						conversionItemInfo.Canceled = cancelTime.HasValue;
						conversionItemInfo.StartTime = item2.StartTime;
						conversionItemInfo.CompleteTime = item2.StopTime;
						list.Add(conversionItemInfo);
					}
				}
			}
			return new ReadOnlyCollection<Microsoft.Office.Word.Server.Conversions.ConversionItemInfo>(list);
		}
	}

	internal static Microsoft.Office.Word.Server.Conversions.ConversionJobInfo[] GetJobs(ConversionServiceApplicationProxy serviceAppProxy, SPUserToken userToken, Guid? subscriptionId, bool activeOnly, bool submittedOnly)
	{
		ICollection<GetJobsJob> jobs = serviceAppProxy.GetJobs(subscriptionId, userToken, activeOnly, submittedOnly);
		Microsoft.Office.Word.Server.Conversions.ConversionJobInfo[] array = new Microsoft.Office.Word.Server.Conversions.ConversionJobInfo[jobs.Count];
		int num = 0;
		foreach (GetJobsJob item in jobs)
		{
			Ucid ucid = new Ucid(item.JobId);
			array[num++] = new Microsoft.Office.Word.Server.Conversions.ConversionJobInfo(ucid, item.CreateTime, item.CancelTime, !item.NotSubmitted, item.Name);
		}
		return array;
	}

	internal void Refresh()
	{
		using (new Correlator(m_ucid))
		{
			m_count = m_serviceAppProxy.GetJobStatus(m_ucid, m_subscriptionId, out m_notSubmitted, out m_notStarted, out m_inProgress, out m_canceled, out m_succeeded, out m_failed, out m_name);
		}
	}
}
