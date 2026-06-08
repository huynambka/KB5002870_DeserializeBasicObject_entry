using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal class DiscoverySearchKQLQueryWriter : IDisposable
{
	private StringBuilder kqlQuery;

	private bool isOrRestrictionScope;

	private bool isFirstElementInOrRestrictionScope;

	private bool isAndRestrictionScope;

	private bool isFirstElementInAndRestrictionScope;

	public DiscoverySearchKQLQueryWriter()
	{
		kqlQuery = new StringBuilder(string.Empty);
		isOrRestrictionScope = false;
		isFirstElementInOrRestrictionScope = false;
		isAndRestrictionScope = false;
		isFirstElementInAndRestrictionScope = false;
	}

	public void WriteQueryElement(string queryElement)
	{
		if (!string.IsNullOrEmpty(queryElement))
		{
			AppendOperator();
			kqlQuery.Append(queryElement);
		}
	}

	public void WritePathRestriction(List<string> paths)
	{
		bool flag = true;
		foreach (string path in paths)
		{
			if (!string.IsNullOrEmpty(path))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		bool isParnNeeded = false;
		if (paths != null && paths.Count > 0)
		{
			AppendOperator();
			if (paths.Count > 1)
			{
				isParnNeeded = true;
			}
		}
		WriteStartOrScope(isParnNeeded);
		foreach (string path2 in paths)
		{
			if (!string.IsNullOrEmpty(path2))
			{
				AppendOperator();
				kqlQuery.Append("Path:\"");
				kqlQuery.Append(path2);
				kqlQuery.Append("\"");
			}
		}
		WriteEndOrScope(isParnNeeded);
	}

	public void WritePropertyRestriction(List<string> properties)
	{
		if (properties == null || properties.Count <= 0)
		{
			return;
		}
		foreach (string property in properties)
		{
			WriteQueryElement(property);
		}
	}

	public void WriteStartOrScope(bool isParnNeeded = false)
	{
		isOrRestrictionScope = true;
		isFirstElementInOrRestrictionScope = true;
		if (isParnNeeded)
		{
			kqlQuery.Append("(");
		}
	}

	public void WriteEndOrScope(bool isParnNeeded = false)
	{
		isOrRestrictionScope = false;
		isFirstElementInOrRestrictionScope = false;
		if (isParnNeeded)
		{
			kqlQuery.Append(")");
		}
		RemoveEmptyScope();
	}

	public void WriteStartAndScope(bool isParnNeeded = false)
	{
		isAndRestrictionScope = true;
		isFirstElementInAndRestrictionScope = true;
		if (isParnNeeded)
		{
			kqlQuery.Append("(");
		}
	}

	public void WriteEndAndScope(bool isParnNeeded = false)
	{
		isAndRestrictionScope = false;
		isFirstElementInAndRestrictionScope = false;
		if (isParnNeeded)
		{
			kqlQuery.Append(")");
		}
		RemoveEmptyScope();
	}

	public override string ToString()
	{
		return kqlQuery.ToString();
	}

	public void Dispose()
	{
		kqlQuery = null;
	}

	private void AppendOperator()
	{
		if (isOrRestrictionScope && !isFirstElementInOrRestrictionScope)
		{
			kqlQuery.Append(" OR ");
		}
		else if (isOrRestrictionScope && isFirstElementInOrRestrictionScope)
		{
			isFirstElementInOrRestrictionScope = false;
		}
		else if (isAndRestrictionScope && !isFirstElementInAndRestrictionScope)
		{
			kqlQuery.Append(" AND ");
		}
		else if (isAndRestrictionScope && isFirstElementInAndRestrictionScope)
		{
			isFirstElementInAndRestrictionScope = false;
		}
	}

	private void RemoveEmptyScope()
	{
		if (string.Equals(kqlQuery.ToString(), "()"))
		{
			kqlQuery = new StringBuilder(string.Empty);
		}
	}
}
