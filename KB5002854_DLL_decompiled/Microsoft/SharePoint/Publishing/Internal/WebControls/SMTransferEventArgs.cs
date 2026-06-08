using System;
using System.Collections;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SMTransferEventArgs : EventArgs
{
	private string targetWeb;

	private string targetList;

	private string sourceWeb;

	private string sourceList;

	private ArrayList itemIds;

	private ArrayList containercodes;

	public ArrayList Sources => containercodes;

	public string SourceList => sourceList;

	public string SourceWeb => sourceWeb;

	public string Type
	{
		get
		{
			if (containercodes != null)
			{
				return "Containers";
			}
			if (itemIds != null)
			{
				return "ListItems";
			}
			return string.Empty;
		}
	}

	public string Target
	{
		get
		{
			if (Type.Equals("Containers"))
			{
				return targetWeb;
			}
			if (Type.Equals("ListItems"))
			{
				return targetList;
			}
			return string.Empty;
		}
	}

	public ArrayList ItemIds => itemIds;

	private SMTransferEventArgs()
	{
	}

	public SMTransferEventArgs(string targetWeb, ArrayList sources)
	{
		this.targetWeb = targetWeb;
		containercodes = sources;
	}

	public SMTransferEventArgs(string targetWeb, string targetList, string sourceWeb, string sourceList, ArrayList ids)
	{
		this.targetWeb = targetWeb;
		this.targetList = targetList;
		this.sourceWeb = sourceWeb;
		this.sourceList = sourceList;
		itemIds = ids;
	}
}
