using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal abstract class PagingKnowledgeBase : IPagingKnowledge
{
	private bool m_bIsFirstPage;

	protected int m_maxItemCount;

	public SPChangeToken ChangeToken { get; set; }

	public bool IsFirstPage
	{
		get
		{
			return m_bIsFirstPage;
		}
		protected set
		{
			m_bIsFirstPage = value;
		}
	}

	public int MaxItemCount
	{
		get
		{
			return ClampMaxItemCount(m_maxItemCount);
		}
		set
		{
			if (value <= 0)
			{
				ULS.SendTraceTag(4485342u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "PagingKnowledgeBase.MaxItemCount: Invalid MaxItemCount QueryString Parameter: [MaxItemCount:{0}]", value);
				throw new SyncBadRequestException("Invalid MaxItemCount QueryString Parameter");
			}
			m_maxItemCount = value;
		}
	}

	public abstract PagingKnowledgeType PageKnowledgeType { get; }

	public string PageKnowledge { get; protected set; }

	public int NumItemsReturned { get; protected set; }

	public virtual bool HasMoreData => !string.IsNullOrEmpty(PageKnowledge);

	protected int ClampMaxItemCount(int value, int minValue, int maxValue, int defaultValue)
	{
		if (value == 0)
		{
			value = defaultValue;
		}
		value = Math.Min(maxValue, Math.Max(minValue, value));
		return value;
	}

	protected virtual int ClampMaxItemCount(int value)
	{
		return ClampMaxItemCount(value, 0, 1000, 200);
	}

	public virtual void InitializePageKnowledge(SPList list)
	{
	}

	public virtual void AddPageKnowledgeToQuery(SPQuery query)
	{
		throw new NotSupportedException("Invalid PageKnowledge Operation");
	}

	public virtual void ExtractPageKnowledgeFromResults(SPListItemCollection listItemCollection)
	{
		throw new NotSupportedException("Invalid PageKnowledge Operation");
	}

	public virtual void AddPageKnowledgeToQuery(SPChangeQuery query)
	{
		throw new NotSupportedException("Invalid PageKnowledge Operation");
	}

	public virtual void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery)
	{
		throw new NotSupportedException("Invalid PageKnowledge Operation");
	}
}
