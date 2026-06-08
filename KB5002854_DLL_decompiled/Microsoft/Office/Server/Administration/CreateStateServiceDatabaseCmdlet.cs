using System;
using System.Management.Automation;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Administration;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal abstract class CreateStateServiceDatabaseCmdlet : SPNewCmdletBase<StateDatabase>
{
	private string _name;

	private string _server;

	private PSCredential _creds;

	private SPStateServiceApplicationPipeBind _app;

	private int? _weight;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string DatabaseServer
	{
		get
		{
			return _server;
		}
		set
		{
			_server = value;
		}
	}

	[Parameter(Mandatory = false)]
	public PSCredential DatabaseCredentials
	{
		get
		{
			return _creds;
		}
		set
		{
			_creds = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SPStateServiceApplicationPipeBind ServiceApplication
	{
		get
		{
			return _app;
		}
		set
		{
			_app = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 10)]
	public int? Weight
	{
		get
		{
			return _weight;
		}
		set
		{
			_weight = value;
		}
	}

	protected override bool RequireUserFarmAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		if (!Weight.HasValue)
		{
			Weight = 1;
		}
		if (DatabaseServer == null)
		{
			DatabaseServer = SPWebService.ContentService.DefaultDatabaseInstance.NormalizedDataSource;
		}
		((SPCmdlet)this).InternalValidate();
	}

	protected override StateDatabase CreateDataObject()
	{
		StateServiceApplication stateServiceApplication = null;
		if (_app != null)
		{
			stateServiceApplication = ((SPCmdletPipeBind<StateServiceApplication>)_app).Read();
			if ((SPPersistedObject)(object)stateServiceApplication == (SPPersistedObject)null)
			{
				((SPCmdlet)this).ThrowTerminatingError((Exception)new ArgumentException(StringResourceManager.GetString("ObjectNotFound"), "ServiceApplication"), (ErrorCategory)5, (object)this);
			}
		}
		GetCredentials(_creds, out var userName, out var password);
		SPDatabaseParameters val = SPDatabaseParameters.CreateParameters(Name, DatabaseServer, userName, password, (string)null, (SPDatabaseParameterOptions)0);
		if (this is NewStateServiceDatabaseCmdlet)
		{
			val.Validate((SPDatabaseValidation)1);
		}
		else if (this is MountStateServiceDatabaseCmdlet)
		{
			val.Validate((SPDatabaseValidation)2);
		}
		EnsureDatabaseServiceInstance();
		return new StateDatabase(stateServiceApplication, val, Weight.Value);
	}

	private void EnsureDatabaseServiceInstance()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		SplitServerAndInstance(DatabaseServer, out var server, out var instance);
		SPServer val = new SPServer(server, local);
		((SPPersistedChildCollection<SPServer>)(object)local.Servers).Ensure(val);
		SPDatabaseServiceInstance val2 = new SPDatabaseServiceInstance(instance, val, ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SPDatabaseService>());
		((SPPersistedChildCollection<SPServiceInstance>)(object)val.ServiceInstances).Ensure((SPServiceInstance)(object)val2);
	}

	private static void SplitServerAndInstance(string serverAndInstance, out string server, out string instance)
	{
		string[] array = serverAndInstance.Split('\\');
		server = array[0];
		if (array.Length > 1)
		{
			instance = array[1];
			if (instance.Length == 0)
			{
				instance = string.Empty;
			}
		}
		else
		{
			instance = string.Empty;
		}
	}

	internal static void GetCredentials(PSCredential creds, out string userName, out string password)
	{
		userName = (password = null);
		if (creds == null || creds == PSCredential.Empty)
		{
			return;
		}
		userName = (creds.UserName.Contains("@") ? creds.UserName : creds.GetNetworkCredential().UserName);
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			if (!string.IsNullOrEmpty(userName))
			{
				intPtr = Marshal.SecureStringToBSTR(creds.Password);
				password = Marshal.PtrToStringBSTR(intPtr);
			}
		}
		finally
		{
			if (IntPtr.Zero != intPtr)
			{
				Marshal.ZeroFreeBSTR(intPtr);
			}
		}
	}
}
