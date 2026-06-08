using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint.Client.Taxonomy;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class RemoteDataPack
{
	public List<TermGroup> GroupCollection { get; set; }

	public List<TermSet> TermSetCollection { get; set; }

	public List<Term> TermCollection { get; set; }

	public Hashtable TermDescriptions { get; set; }

	public List<Guid> DeletedGroupIds { get; set; }

	public List<Guid> DeletedTermSetIds { get; set; }

	public List<Tuple<Guid, Guid>> DeletedTermIds { get; set; }

	public DateTime LastChangedItemTime { get; set; }

	private RemoteDataPack()
	{
	}

	public RemoteDataPack(List<TermGroup> groupCollection, List<TermSet> termSetCollection, List<Term> termCollection, Hashtable termDescriptions, List<Guid> deletedGroupIds, List<Guid> deletedTermSetIds, List<Tuple<Guid, Guid>> deletedTermIds, DateTime lastChangedItemTime)
	{
		GroupCollection = groupCollection;
		TermSetCollection = termSetCollection;
		TermCollection = termCollection;
		TermDescriptions = termDescriptions;
		DeletedGroupIds = deletedGroupIds;
		DeletedTermSetIds = deletedTermSetIds;
		DeletedTermIds = deletedTermIds;
		LastChangedItemTime = lastChangedItemTime;
	}
}
