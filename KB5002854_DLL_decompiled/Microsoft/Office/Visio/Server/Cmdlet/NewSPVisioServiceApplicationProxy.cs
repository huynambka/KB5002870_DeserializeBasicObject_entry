using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("New", "SPVisioServiceApplicationProxy", SupportsShouldProcess = true)]
internal sealed class NewSPVisioServiceApplicationProxy : SPNewCmdletBase<VisioGraphicsServiceApplicationProxy>
{
	private string name;

	private string application;

	[Parameter(ValueFromPipeline = true)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public string ServiceApplication
	{
		get
		{
			return application;
		}
		set
		{
			application = value;
		}
	}

	private static Exception InvalidServiceApplication => new ArgumentException(StringResourceManager.GetString("VisioServiceApplication_ApplicationName_Error"));

	private Exception ServiceApplicationProxyAlreadyExists => new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("VisioServiceApplicationProxyAlreadyExists"), new object[1] { Name }));

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		if (string.IsNullOrEmpty(Name))
		{
			Name = string.Format(CultureInfo.CurrentCulture, "{0}_{1}", new object[2]
			{
				StringResourceManager.GetString("VisioGraphicsServiceApplicationProxyName"),
				Guid.NewGuid().ToString("N")
			});
		}
		if (string.IsNullOrEmpty(ServiceApplication))
		{
			((SPCmdlet)this).ThrowTerminatingError(InvalidServiceApplication, (ErrorCategory)5, (object)ServiceApplication);
		}
	}

	protected override VisioGraphicsServiceApplicationProxy CreateDataObject()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("FarmNotFound"));
		}
		VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("VisioServiceNotFound"));
		}
		VisioGraphicsServiceApplication value2 = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications).GetValue<VisioGraphicsServiceApplication>(ServiceApplication);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("VisioServiceApplicationNotFound"), new object[1] { ServiceApplication }));
		}
		VisioGraphicsServiceProxy value3 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsServiceProxy>();
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value3).ApplicationProxies)[Name] != (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(ServiceApplicationProxyAlreadyExists, (ErrorCategory)5, (object)Name);
		}
		VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(Name, value3, ((SPIisWebServiceApplication)value2).Uri);
		((SPPersistedObject)visioGraphicsServiceApplicationProxy).Update(true);
		SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
		val.Add((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy);
		((SPPersistedObject)val).Update();
		((SPPersistedObject)visioGraphicsServiceApplicationProxy).Provision();
		return visioGraphicsServiceApplicationProxy;
	}
}
