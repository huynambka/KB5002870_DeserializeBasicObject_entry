using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class PredSuccStringCalculator<LinkType>
{
	public delegate LinkType GuidToLinkData(Guid projUid, Guid linkUid);

	public delegate Guid LinkDataToOtherTaskGuid(LinkType link);

	public delegate int TaskGuidToId(Guid projUid, Guid taskUid);

	private readonly char listSeparator;

	private readonly GuidToLinkData getDataForLink;

	private readonly TaskGuidToId getTaskId;

	public PredSuccStringCalculator(char listSeparator, GuidToLinkData getDataForLink, TaskGuidToId getTaskId)
	{
		this.listSeparator = listSeparator;
		this.getDataForLink = getDataForLink;
		this.getTaskId = getTaskId;
	}

	public string GetPredSuccString(Guid projUid, IEnumerable<Guid> linkGuids, Func<LinkType, Guid> getOtherTaskGuid)
	{
		if (linkGuids == null)
		{
			return "";
		}
		return (from g in (from g in linkGuids
				select getDataForLink(projUid, g) into l
				where l != null
				select l).Select(getOtherTaskGuid)
			select getTaskId(projUid, g) into i
			orderby i
			select i).Aggregate(new StringBuilder(), (StringBuilder sb, int i) => (sb.Length == 0) ? sb.Append(i) : sb.Append(listSeparator).Append(i)).ToString();
	}
}
