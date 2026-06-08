using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal sealed class ChangeLogPageKnowledge : PagingKnowledgeBase
{
	private SPChangeToken ChangeTokenBeforeRead { get; set; }

	public SPChangeToken ChangeTokenStart { get; private set; }

	public SPChangeToken ChangeTokenEnd { get; private set; }

	public override PagingKnowledgeType PageKnowledgeType => PagingKnowledgeType.ChangeLogPaging;

	public ChangeLogPageKnowledge()
		: this(null, null, 200)
	{
		base.IsFirstPage = true;
	}

	public ChangeLogPageKnowledge(int maxItemCount)
		: this(null, null, maxItemCount)
	{
	}

	public ChangeLogPageKnowledge(SPChangeToken changeToken)
		: this(changeToken, null, 200)
	{
	}

	public ChangeLogPageKnowledge(SPChangeToken changeToken, int maxItemCount)
		: this(changeToken, null, maxItemCount)
	{
	}

	public ChangeLogPageKnowledge(SPChangeToken changeToken, string pageToken, int maxItemCount)
	{
		base.IsFirstPage = true;
		SPChangeToken changeTokenStart = changeToken;
		if (!string.IsNullOrEmpty(pageToken))
		{
			try
			{
				string[] separator = new string[1] { "Paged_CT=" };
				string[] array = pageToken.Split(separator, StringSplitOptions.None);
				if (array.Length != 2)
				{
					ULS.SendTraceTag(4485376u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge: Invalid PageToken");
					throw new SyncBadRequestException("Invalid PageToken");
				}
				base.IsFirstPage = false;
				ChangeTokenEnd = changeToken;
				changeTokenStart = new SPChangeToken(array[1]);
			}
			catch (Exception innerException)
			{
				ULS.SendTraceTag(4485377u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge: Invalid PageToken: [{0}]", pageToken);
				throw new SyncBadRequestException("Invalid PageToken", innerException);
			}
		}
		ChangeTokenStart = changeTokenStart;
		base.ChangeToken = changeToken;
		base.PageKnowledge = pageToken;
		base.MaxItemCount = maxItemCount;
		ULS.SendTraceTag(4215873u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ChangeLogPageKnowledge Input: PageToken - PageKnowledgeType:[{0}] ChangeTokenStart:[{1}] ChangeTokenEnd:[{2}] PageKnowledge:[{3}] MaxItemCount:[{4}]", PageKnowledgeType, ChangeTokenStart, ChangeTokenEnd, base.PageKnowledge, base.MaxItemCount);
	}

	public override void InitializePageKnowledge(SPList list)
	{
		base.InitializePageKnowledge(list);
		if (ChangeTokenEnd == null && !list.ParentWeb.Site.ContentDatabase.SupportsReturnActualChangeTokenForChanges)
		{
			ChangeTokenBeforeRead = list.CurrentChangeToken;
		}
	}

	public override void AddPageKnowledgeToQuery(SPChangeQuery query)
	{
		query.ChangeTokenStart = ChangeTokenStart;
		query.ChangeTokenEnd = ChangeTokenEnd;
		query.FetchLimit = base.MaxItemCount;
	}

	public override void ExtractPageKnowledgeFromResults(SPChangeToken lastChangeToken, int nItemsReturned, SPChangeToken actualChangeTokenFromQuery)
	{
		bool flag = false;
		if (base.ChangeToken == null)
		{
			ULS.SendTraceTag(4485380u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge.ExtractPageKnowledgeFromResults: ChangeToken is null.");
			throw new NotSupportedException("Invalid ChangeLogPaging Operation");
		}
		if (ChangeTokenEnd == null)
		{
			base.ChangeToken = actualChangeTokenFromQuery ?? ChangeTokenBeforeRead;
		}
		if (lastChangeToken != null && lastChangeToken != base.ChangeToken)
		{
			ChangeTokenStart = lastChangeToken;
		}
		else
		{
			ChangeTokenStart = null;
			ChangeTokenEnd = null;
			flag = true;
		}
		if (ChangeTokenStart != null)
		{
			string pageKnowledge = string.Format(CultureInfo.InvariantCulture, "Paged_CT={0}", new object[1] { ChangeTokenStart });
			base.PageKnowledge = pageKnowledge;
		}
		else
		{
			if (!flag)
			{
				ULS.SendTraceTag(4485381u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "ChangeLogPageKnowledge.ExtractPageKnowledgeFromResults: Still Paging: Encountered Partial ChangeToken Info");
				throw new InvalidOperationException("LastPage Expected but not found");
			}
			base.PageKnowledge = null;
		}
		base.NumItemsReturned = nItemsReturned;
	}
}
