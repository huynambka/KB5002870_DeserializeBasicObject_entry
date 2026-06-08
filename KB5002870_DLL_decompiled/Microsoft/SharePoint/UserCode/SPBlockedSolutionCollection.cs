using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBlockedSolutionCollection : ICollection<SPBlockedSolution>, IEnumerable<SPBlockedSolution>, IEnumerable
{
	private SPUserCodeService parent;

	private Dictionary<string, SPBlockedSolution> blockedSolutions;

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return blockedSolutions.Count;
		}
	}

	internal SPBlockedSolutionCollection(SPUserCodeService parent, Dictionary<string, SPBlockedSolution> blockedSolutions)
	{
		this.parent = parent;
		this.blockedSolutions = blockedSolutions;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPBlockedSolution> GetEnumerator()
	{
		foreach (KeyValuePair<string, SPBlockedSolution> kvp in blockedSolutions)
		{
			KeyValuePair<string, SPBlockedSolution> keyValuePair = kvp;
			yield return keyValuePair.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		foreach (KeyValuePair<string, SPBlockedSolution> kvp in blockedSolutions)
		{
			KeyValuePair<string, SPBlockedSolution> keyValuePair = kvp;
			yield return keyValuePair.Value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(SPBlockedSolution solution)
	{
		if (solution == null || string.IsNullOrEmpty(solution.Signature))
		{
			throw new ArgumentNullException();
		}
		blockedSolutions.Add(solution.Signature, solution);
		parent.Update();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
		blockedSolutions.Clear();
		parent.Update();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(SPBlockedSolution solution)
	{
		if (solution == null || string.IsNullOrEmpty(solution.Signature))
		{
			throw new ArgumentNullException();
		}
		return blockedSolutions.ContainsKey(solution.Signature);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(SPBlockedSolution[] array, int count)
	{
		int num = count;
		using IEnumerator<SPBlockedSolution> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPBlockedSolution current = enumerator.Current;
			array[num++] = current;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(SPBlockedSolution solution)
	{
		if (solution == null)
		{
			throw new ArgumentNullException("solution");
		}
		return Remove(solution.Signature);
	}

	internal bool Remove(string signature)
	{
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentNullException("signature");
		}
		bool result = blockedSolutions.Remove(signature);
		parent.Update();
		return result;
	}

	internal SPBlockedSolution TryGetSolution(string signature)
	{
		if (string.IsNullOrEmpty(signature))
		{
			throw new ArgumentNullException("signature");
		}
		blockedSolutions.TryGetValue(signature, out var value);
		return value;
	}
}
