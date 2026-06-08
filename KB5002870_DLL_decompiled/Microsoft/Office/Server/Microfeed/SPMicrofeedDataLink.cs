using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialPostDefinitionDataItem instead", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMicrofeedDataLink
{
	public string AccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPMicrofeedDataLinkTypes DataLinkType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public DateTime DateTimeValue
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string PlaceHolderName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string StringValue
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Guid UniqueId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public Uri UriValue
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPMicrofeedDataLink()
	{
	}

	public SPMicrofeedDataLink(string name, Uri value, SPMicrofeedDataLinkTypes dataLinkType)
	{
	}

	public SPMicrofeedDataLink(string placeHolderName, string value, SPMicrofeedDataLinkTypes dataLinkType)
	{
	}

	public SPMicrofeedDataLink(string placeHolderName, string name, string value, SPMicrofeedDataLinkTypes dataLinkType)
	{
	}

	public SPMicrofeedDataLink(string placeHolderName, string name, DateTime dateValue)
	{
	}

	internal SPMicrofeedDataLink(string placeHolderName, Guid uniqueId, string name, string value, SPMicrofeedDataLinkTypes dataLinkType = SPMicrofeedDataLinkTypes.String)
	{
	}

	internal static SPMicrofeedDataLink ToServer(MicrofeedDataLink clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static MicrofeedDataLink ToClient(SPMicrofeedDataLink clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool Equals(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool Equals(SPMicrofeedDataLink p)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override int GetHashCode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator ==(SPMicrofeedDataLink a, SPMicrofeedDataLink b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator !=(SPMicrofeedDataLink a, SPMicrofeedDataLink b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
