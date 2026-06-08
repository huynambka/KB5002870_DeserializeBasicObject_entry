using System;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

[Obsolete("The Record Series is deprecated - use the routing rules list.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RecordSeriesCollection : IDisposable
{
	private SPWeb m_web;

	private SPListItemCollection m_items;

	public int Count => ((SPBaseCollection)m_items).Count;

	public RecordSeries this[int index] => new RecordSeries(m_web, m_items[index][RecordSeries.s_guidRecordSeriesColumnName].ToString(), fDefaultOnFail: false);

	public RecordSeriesCollection(SPWeb web)
	{
		m_items = GetRecordSeriesCollection(web);
		m_web = web;
	}

	public void Dispose()
	{
		if (m_web != null)
		{
			m_web.Close();
			m_web = null;
		}
	}

	public bool Contains(string strRecordSeries)
	{
		bool result = false;
		SPListItem recordSeriesListItem = RecordSeries.GetRecordSeriesListItem(m_items, strRecordSeries, fDefaultOnFail: false);
		if (recordSeriesListItem != null)
		{
			result = true;
		}
		return result;
	}

	internal static SPListItemCollection GetRecordSeriesCollection(SPWeb web)
	{
		SPListItemCollection result = null;
		try
		{
			SPList recordSeriesList = GetRecordSeriesList(web);
			if (RecordSeries.FValidRecordSeriesList(recordSeriesList))
			{
				result = recordSeriesList.Items;
			}
		}
		catch
		{
		}
		return result;
	}

	internal static SPList GetRecordSeriesList(SPWeb web)
	{
		return Utility.UniqueListManager.GetList("RecordSeriesID", web, PolicyResourceManager.Ids.RecordSeriesErrorWebDoesHaveRecordSeries);
	}

	public RecordSeries Add(string strName, string strLocation, string strDescription, string[] rgstrMappings, string strRouter, bool fDefault)
	{
		throw new InvalidOperationException();
	}

	public void AddRouter(string strName, string strAssembly, string strClass)
	{
		throw new InvalidOperationException();
	}

	public void RemoveRouter(string strName)
	{
		throw new InvalidOperationException();
	}
}
