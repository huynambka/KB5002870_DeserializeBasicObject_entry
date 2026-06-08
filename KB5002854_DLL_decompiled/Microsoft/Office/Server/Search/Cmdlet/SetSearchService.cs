using System;
using System.Management.Automation;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchService", SupportsShouldProcess = true)]
internal sealed class SetSearchService : SPSetCmdletBase<SearchService>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public SearchServicePipeBind Identity
	{
		get
		{
			return (SearchServicePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ServiceAccount { get; set; }

	[Parameter(Mandatory = false)]
	public SecureString ServicePassword { get; set; }

	[Parameter(Mandatory = false)]
	public string ContactEmail
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ContactEmail"];
		}
		set
		{
			((SPCmdlet)this).Fields["ContactEmail"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ConnectionTimeout
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ConnectionTimeout"];
		}
		set
		{
			((SPCmdlet)this).Fields["ConnectionTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string AcknowledgementTimeout
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["AcknowledgementTimeout"];
		}
		set
		{
			((SPCmdlet)this).Fields["AcknowledgementTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string ProxyType
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["ProxyType"];
		}
		set
		{
			((SPCmdlet)this).Fields["ProxyType"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string IgnoreSSLWarnings
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["IgnoreSSLWarnings"];
		}
		set
		{
			((SPCmdlet)this).Fields["IgnoreSSLWarnings"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string InternetIdentity
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["InternetIdentity"];
		}
		set
		{
			((SPCmdlet)this).Fields["InternetIdentity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string PerformanceLevel
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["PerformanceLevel"];
		}
		set
		{
			((SPCmdlet)this).Fields["PerformanceLevel"] = value;
		}
	}

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<SearchService>)Identity).Read();
		}
		else
		{
			SPFarm val = DataUtility.ResolveFarm();
			base.DataObject = SearchService.GetService(val);
		}
		if ((ServiceAccount != null && ServicePassword == null) || (ServiceAccount == null && ServicePassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2130));
		}
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Invalid comparison between Unknown and I4
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Invalid comparison between Unknown and I4
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between Unknown and I4
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Invalid comparison between Unknown and I4
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Invalid comparison between Unknown and I4
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Invalid comparison between Unknown and I4
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Invalid comparison between Unknown and I4
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		if (ContactEmail != null)
		{
			base.DataObject.ContactEmail = ContactEmail;
		}
		if (ConnectionTimeout != null)
		{
			base.DataObject.ConnectionTimeout = Convert.ToInt32(ConnectionTimeout);
		}
		if (AcknowledgementTimeout != null)
		{
			base.DataObject.AcknowledgementTimeout = Convert.ToInt32(AcknowledgementTimeout);
		}
		if (ProxyType != null)
		{
			base.DataObject.ProxyType = (ProxyType)Enum.Parse(typeof(ProxyType), ProxyType, ignoreCase: true);
		}
		if (IgnoreSSLWarnings != null)
		{
			base.DataObject.IgnoreSSLWarnings = Convert.ToBoolean(IgnoreSSLWarnings);
		}
		if (InternetIdentity != null)
		{
			base.DataObject.InternetIdentity = InternetIdentity;
		}
		if (PerformanceLevel != null)
		{
			base.DataObject.PerformanceLevel = (SearchPerformanceLevel)Enum.Parse(typeof(SearchPerformanceLevel), PerformanceLevel, ignoreCase: true);
		}
		((SPPersistedObject)base.DataObject).Update();
		if (ServiceAccount == null)
		{
			return;
		}
		IdentityType identityType = SearchAdminUtils.GetIdentityType(ServiceAccount);
		if ((int)identityType == 3)
		{
			WindowsSecurity.ValidateCredentials(ServiceAccount, SearchAdminUtils.SecureStringToString(ServicePassword), throwIfInvalid: true);
		}
		bool flag = false;
		SPProcessIdentity processIdentity = ((SPWindowsService)base.DataObject).ProcessIdentity;
		if (processIdentity.CurrentIdentityType != identityType || ((int)processIdentity.CurrentIdentityType == 3 && !string.Equals(processIdentity.Username, ServiceAccount, StringComparison.OrdinalIgnoreCase)))
		{
			flag = true;
		}
		processIdentity.CurrentIdentityType = identityType;
		processIdentity.Username = (((int)identityType == 3) ? ServiceAccount : null);
		if (ServicePassword != null && (int)identityType == 3)
		{
			flag |= processIdentity.SetPassword(ServicePassword);
		}
		((SPPersistedObject)processIdentity).Update();
		((SPPersistedObject)base.DataObject).Update();
		SearchRuntimeService service = SearchRuntimeService.GetService(DataUtility.ResolveFarm());
		SPProcessIdentity processIdentity2 = ((SPWindowsService)service).ProcessIdentity;
		if (processIdentity2.CurrentIdentityType != identityType || ((int)processIdentity2.CurrentIdentityType == 3 && !string.Equals(processIdentity2.Username, ServiceAccount, StringComparison.OrdinalIgnoreCase)))
		{
			flag = true;
		}
		processIdentity2.CurrentIdentityType = identityType;
		processIdentity2.Username = (((int)identityType == 3) ? ServiceAccount : null);
		if (ServicePassword != null && (int)identityType == 3)
		{
			flag |= processIdentity2.SetPassword(ServicePassword);
		}
		((SPPersistedObject)processIdentity2).Update();
		((SPPersistedObject)processIdentity2).Update();
		if (flag)
		{
			SearchServiceInstance local = SearchServiceInstance.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && (int)((SPPersistedObject)local).Status == 0)
			{
				SearchAdminUtils.DeployLocalServiceInstance<SearchServiceInstance>(local);
			}
			SearchAdminUtils.DeployServiceInstances<SearchService>(base.DataObject, false);
		}
		if ((int)SPServer.LocalServerRole != 3)
		{
			return;
		}
		ULS.SendTraceTag(7905478u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
		if (flag)
		{
			SearchRuntimeServiceInstance local2 = SearchRuntimeServiceInstance.Local;
			if ((SPPersistedObject)(object)local2 != (SPPersistedObject)null && (int)((SPPersistedObject)local2).Status == 0)
			{
				SearchAdminUtils.DeployLocalServiceInstance<SearchRuntimeServiceInstance>(local2);
			}
		}
	}
}
