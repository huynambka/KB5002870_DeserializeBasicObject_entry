using System;
using System.Management.Automation;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.TranslationServices.Powershell;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal sealed class TranslationServiceApplicationProxyNew : SPNewCmdletBase<TranslationServiceApplicationProxy>
{
	private TranslationServiceApplication m_serviceApp;

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultProxyGroup { get; set; }

	[Parameter(Mandatory = true)]
	public string Name { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter PartitionMode { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "ConnectLocal")]
	public TranslationServiceApplicationPipeBind ServiceApplication { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "ConnectRemote")]
	public string Uri { get; set; }

	protected override void InternalValidate()
	{
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<TranslationServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, SPFarm.Local)), (ErrorCategory)21, (object)this);
		}
		TranslationServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<TranslationServiceApplicationProxy>(Name);
		if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(ResourceHelper.FormatString(LocStringId.ServiceAppProxyAlreadyExists_Name, Name)), (ErrorCategory)20, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (ServiceApplication != null)
		{
			m_serviceApp = ((SPCmdletPipeBind<TranslationServiceApplication>)ServiceApplication).Read();
			if ((SPPersistedObject)(object)m_serviceApp == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(ResourceHelper.GetString(LocStringId.CmdletServiceAppIdentityInvalid)), (ErrorCategory)5, (object)null);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override TranslationServiceApplicationProxy CreateDataObject()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (!((Cmdlet)this).ShouldProcess(Name))
		{
			return null;
		}
		Uri serviceApplicationUri = (((SPPersistedObject)(object)m_serviceApp != (SPPersistedObject)null) ? ((SPIisWebServiceApplication)m_serviceApp).Uri : new Uri(Uri));
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)SPFarm.Local.ServiceProxies).GetValue<TranslationServiceProxy>();
		TranslationServiceApplicationProxy translationServiceApplicationProxy = ConversionServiceApplicationProxy.Create(Name, value, serviceApplicationUri);
		SwitchParameter partitionMode = PartitionMode;
		if (((SwitchParameter)(ref partitionMode)).IsPresent)
		{
			translationServiceApplicationProxy.SetPartitionOptions(SPPartitionOptions.UniquePartitionPerSubscription);
		}
		((SPPersistedObject)translationServiceApplicationProxy).Update(true);
		((SPPersistedObject)translationServiceApplicationProxy).Provision();
		Log.TraceTag(1360004u, Log.Category.ServiceInit, Log.Level.Info, "Created {0:T}", translationServiceApplicationProxy);
		SwitchParameter defaultProxyGroup = DefaultProxyGroup;
		if (((SwitchParameter)(ref defaultProxyGroup)).IsPresent)
		{
			SPServiceApplicationProxyGroup val = SPServiceApplicationProxyGroup.Default;
			val.Add((SPServiceApplicationProxy)(object)translationServiceApplicationProxy);
			((SPPersistedObject)val).Update(true);
		}
		return translationServiceApplicationProxy;
	}
}
