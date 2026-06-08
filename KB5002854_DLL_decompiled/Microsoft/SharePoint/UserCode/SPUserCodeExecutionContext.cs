using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
public class SPUserCodeExecutionContext
{
	private Guid solutionId = Guid.Empty;

	private string solutionHash;

	private string solutionValidatorsHash;

	private string solutionValidationErrorUrl;

	private string solutionValidationErrorMessage;

	private string proxyAssemblyName;

	private string proxyTypeName;

	private double? resourceValue = null;

	private bool? resourceQuotaExceeded = null;

	private string currentCulture;

	private string currentUICulture;

	private Guid executingCorrelationId = Guid.Empty;

	private Guid siteSubscriptionId = Guid.Empty;

	private int executingRequestId;

	public Guid SolutionId
	{
		get
		{
			return solutionId;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			solutionId = value;
		}
	}

	public string SolutionHash
	{
		get
		{
			return solutionHash;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			solutionHash = value;
		}
	}

	public string SolutionValidatorsHash
	{
		get
		{
			return solutionValidatorsHash;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			solutionValidatorsHash = value;
		}
	}

	public string SolutionValidationErrorUrl
	{
		get
		{
			return solutionValidationErrorUrl;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			solutionValidationErrorUrl = value;
		}
	}

	public string SolutionValidationErrorMessage
	{
		get
		{
			return solutionValidationErrorMessage;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			solutionValidationErrorMessage = value;
		}
	}

	public string ProxyOperationAssemblyName
	{
		get
		{
			return proxyAssemblyName;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			proxyAssemblyName = value;
		}
	}

	public string ProxyOperationTypeName
	{
		get
		{
			return proxyTypeName;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			proxyTypeName = value;
		}
	}

	internal double? ResourceValue
	{
		get
		{
			return resourceValue;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			resourceValue = value;
		}
	}

	internal string HttpRequestMethod { get; set; }

	internal string HttpFormDigest { get; set; }

	internal uint HttpRequestFlags { get; set; }

	internal bool? ResourceQuotaExceeded
	{
		get
		{
			return resourceQuotaExceeded;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			resourceQuotaExceeded = value;
		}
	}

	internal string CurrentCulture
	{
		get
		{
			return currentCulture;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			currentCulture = value;
		}
	}

	internal string CurrentUICulture
	{
		get
		{
			return currentUICulture;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			currentUICulture = value;
		}
	}

	internal Guid CorrelationId
	{
		get
		{
			return executingCorrelationId;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			executingCorrelationId = value;
		}
	}

	internal Guid SiteSubscriptionId
	{
		get
		{
			return siteSubscriptionId;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			siteSubscriptionId = value;
		}
	}

	internal int RequestId
	{
		get
		{
			return executingRequestId;
		}
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		set
		{
			executingRequestId = value;
		}
	}
}
