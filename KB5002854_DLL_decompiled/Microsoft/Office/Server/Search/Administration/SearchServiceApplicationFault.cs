using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SearchServiceApplicationFault
{
	private SearchServiceApplicationFaultType _FaultType;

	private string _Message = string.Empty;

	private int _ErrorCode;

	[DataMember]
	public SearchServiceApplicationFaultType FaultType
	{
		get
		{
			return _FaultType;
		}
		set
		{
			_FaultType = value;
		}
	}

	[DataMember]
	public string Message
	{
		get
		{
			return _Message;
		}
		set
		{
			_Message = value;
		}
	}

	[DataMember]
	public int ErrorCode
	{
		get
		{
			return _ErrorCode;
		}
		set
		{
			_ErrorCode = value;
		}
	}

	public SearchServiceApplicationFault(SearchServiceApplicationFaultType type, string msg)
		: this(type, msg, 0)
	{
	}

	public SearchServiceApplicationFault(SearchServiceApplicationFaultType type, string msg, int errorCode)
	{
		FaultType = type;
		Message = msg;
		ErrorCode = errorCode;
	}
}
