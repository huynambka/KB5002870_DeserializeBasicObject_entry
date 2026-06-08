using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("New", "SPVisioServiceApplication", SupportsShouldProcess = true)]
internal sealed class NewSPVisioServiceApplication : SPNewCmdletBase<VisioGraphicsServiceApplication>
{
	private SPIisWebServiceApplicationPool resolvedApplicationPool;

	private string name;

	private SPIisWebServiceApplicationPoolPipeBind applicationPool;

	private SwitchParameter addToDefaultGroup;

	[Parameter(Mandatory = false, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	public SwitchParameter AddToDefaultGroup
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return addToDefaultGroup;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			addToDefaultGroup = value;
		}
	}

	[Parameter(ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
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
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return applicationPool;
		}
		set
		{
			applicationPool = value;
		}
	}

	private static Exception ApplicationPoolNotFound => new ArgumentException(StringResourceManager.GetString("ApplicationPoolNotFound"));

	private Exception ServiceApplicationAlreadyExists => new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("VisioServiceApplicationAlreadyExists"), new object[1] { Name }));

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
				StringResourceManager.GetString("VisioGraphicsServiceWebApplicationName"),
				Guid.NewGuid().ToString("N")
			});
		}
		resolvedApplicationPool = applicationPool.Read();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)resolvedApplicationPool)
		{
			((SPCmdlet)this).ThrowTerminatingError(ApplicationPoolNotFound, (ErrorCategory)5, (object)resolvedApplicationPool);
		}
	}

	protected override VisioGraphicsServiceApplication CreateDataObject()
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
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
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)[Name] != (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(ServiceApplicationAlreadyExists, (ErrorCategory)5, (object)Name);
		}
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = VisioGraphicsServiceApplication.Create(Name, value, resolvedApplicationPool);
		((SPPersistedObject)visioGraphicsServiceApplication).Update(true);
		IAsyncResult asyncResult = ((SPServiceApplication)visioGraphicsServiceApplication).BeginProvision((AsyncCallback)null, (object)null);
		((SPServiceApplication)visioGraphicsServiceApplication).EndProvision(asyncResult);
		ConfigurationManagerContainer.Instance.ReInitialize();
		if (SwitchParameter.op_Implicit(addToDefaultGroup))
		{
			VisioGraphicsServiceProxy value2 = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<VisioGraphicsServiceProxy>();
			VisioGraphicsServiceApplicationProxy visioGraphicsServiceApplicationProxy = new VisioGraphicsServiceApplicationProxy(string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				StringResourceManager.GetString("ProxyNameBaseString"),
				Name
			}), value2, ((SPIisWebServiceApplication)visioGraphicsServiceApplication).Uri);
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Update(true);
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)visioGraphicsServiceApplicationProxy);
			((SPPersistedObject)val).Update();
			((SPPersistedObject)visioGraphicsServiceApplicationProxy).Provision();
		}
		return visioGraphicsServiceApplication;
	}
}
