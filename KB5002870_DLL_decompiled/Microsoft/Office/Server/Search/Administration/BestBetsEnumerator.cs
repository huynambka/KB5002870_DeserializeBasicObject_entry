using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BestBetsEnumerator : IEnumerator
{
	private BestBetCollection bestBets;

	private Dictionary<System.Uri, BestBet>.Enumerator enumerator;

	object IEnumerator.Current => enumerator.Current.Value;

	public BestBet Current => enumerator.Current.Value;

	public BestBetsEnumerator(BestBetCollection bestBets)
	{
		this.bestBets = bestBets;
		enumerator = this.bestBets.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = bestBets.GetEnumeratorInternal();
	}
}
