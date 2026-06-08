using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GuidListParser
{
	private string guidList;

	private int maximumGuidsToReturn;

	private int nextStartingIndex;

	private int guidsReturned;

	private Guid extractedGuid;

	public bool MoreGuidsThanExtracted => nextStartingIndex < guidList.Length;

	public Guid Current => extractedGuid;

	public GuidListParser(string guidList, int maximumGuidsToReturn)
	{
		this.guidList = guidList;
		this.maximumGuidsToReturn = maximumGuidsToReturn;
		Reset();
	}

	public void Reset()
	{
		nextStartingIndex = 0;
		guidsReturned = 0;
	}

	public bool MoveNext()
	{
		if (nextStartingIndex >= guidList.Length || guidsReturned >= maximumGuidsToReturn)
		{
			return false;
		}
		int num = guidList.IndexOf(',', nextStartingIndex);
		if (num == -1)
		{
			num = guidList.Length;
		}
		try
		{
			extractedGuid = new Guid(guidList.Substring(nextStartingIndex, num - nextStartingIndex));
		}
		catch (FormatException)
		{
			return false;
		}
		nextStartingIndex = num + 1;
		guidsReturned++;
		return true;
	}
}
