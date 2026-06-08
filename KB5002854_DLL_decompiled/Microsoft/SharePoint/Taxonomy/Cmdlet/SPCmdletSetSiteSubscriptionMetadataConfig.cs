using System;
using System.Management.Automation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal class SPCmdletSetSiteSubscriptionMetadataConfig : SPSetCmdletBase<MetadataWebServiceApplicationProxy>
{
	private SPSiteSubscriptionPipeBind identity;

	private SPMetadataServiceProxyCmdletPipeBind serviceProxy;

	private bool doNotUnpublishAllPackages;

	private SwitchParameter errorReportEnabled;

	private bool errorReportEnabledIsPresent;

	private string hubUri;

	private bool forceContentHubUrlChange;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPSiteSubscriptionPipeBind Identity
	{
		get
		{
			return identity;
		}
		set
		{
			identity = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPMetadataServiceProxyCmdletPipeBind ServiceProxy
	{
		get
		{
			return serviceProxy;
		}
		set
		{
			serviceProxy = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
	public string HubUri
	{
		get
		{
			return hubUri;
		}
		set
		{
			hubUri = value;
		}
	}

	public bool ForceContentHubUrlChange
	{
		get
		{
			return forceContentHubUrlChange;
		}
		set
		{
			forceContentHubUrlChange = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DoNotUnpublishAllPackages
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return SwitchParameter.op_Implicit(doNotUnpublishAllPackages);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			doNotUnpublishAllPackages = SwitchParameter.op_Implicit(value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter SyndicationErrorReportEnabled
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return errorReportEnabled;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			errorReportEnabled = value;
			errorReportEnabledIsPresent = true;
		}
	}

	protected override void InternalValidate()
	{
		if (!Validate())
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private bool Validate()
	{
		if (ServiceProxy != null)
		{
			base.DataObject = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)ServiceProxy).Read();
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
		{
			ULS.SendTraceTag(8250709u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "SPCmdletSetSiteSubscriptionMetadataConfig: SPMetadataServiceProxy is null.");
			return false;
		}
		if (!string.IsNullOrEmpty(HubUri))
		{
			if (!CommonValidator.IsValidHubUrl(HubUri))
			{
				ULS.SendTraceTag(8250710u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "SPCmdletSetSiteSubscriptionMetadataConfig: [{0}] is not a valid Hub Url.", HubUri);
				if (((PSCmdlet)this).Host != null)
				{
					((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetFormattedString("ErrorInvalidHubUrl", HubUri)), (ErrorCategory)5, (object)this);
				}
				return false;
			}
			if (!ShouldProcessHubUrlChange())
			{
				ULS.SendTraceTag(8250711u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "SPCmdletSetSiteSubscriptionMetadataConfig: ShouldProcessHubUrlChange is false.");
				return false;
			}
		}
		return true;
	}

	protected override void UpdateDataObject()
	{
		if (!ProvisionSiteSubscriptionMetadataConfigInternal())
		{
			((Cmdlet)this).WriteWarning(Resources.GetString("ErrorFailedToProvisionHub"));
		}
	}

	private bool ProvisionSiteSubscriptionMetadataConfigInternal()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		Guid rawPartitionId = base.DataObject.GetRawPartitionId(Identity.Read());
		if (errorReportEnabledIsPresent || !string.IsNullOrEmpty(HubUri))
		{
			bool flag = false;
			if (errorReportEnabledIsPresent)
			{
				SwitchParameter syndicationErrorReportEnabled = SyndicationErrorReportEnabled;
				flag = ((SwitchParameter)(ref syndicationErrorReportEnabled)).ToBool();
			}
			else
			{
				flag = base.DataObject.GetIsSyndicationErrorReportEnabled(rawPartitionId);
			}
			PartitionSettings partitionSettings = base.DataObject.ReadApplicationSettings(rawPartitionId);
			string settingsXml = PartitionSettings.GenerateServiceSettingsXml(isSearchNotified: VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning) && (partitionSettings?.isSearchNotified ?? false), taxonomyReplicationParameters: PartitionSettings.IsTaxonomyReplicationParametersKillSwitchActivated ? null : partitionSettings?.taxonomyReplicationParameters, hubUri: HubUri, isSyndicationErrorReportEnabled: flag);
			base.DataObject.SetServiceSettings(rawPartitionId, settingsXml, !SwitchParameter.op_Implicit(DoNotUnpublishAllPackages));
		}
		if (!string.IsNullOrEmpty(HubUri))
		{
			result = TaxonomyDatabaseMapper.ProvisionContentTypeSyndicationHub(new Uri(HubUri));
		}
		return result;
	}

	private bool ShouldProcessHubUrlChange()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		if (ForceContentHubUrlChange)
		{
			return true;
		}
		bool flag = true;
		Guid rawPartitionId = base.DataObject.GetRawPartitionId(Identity.Read());
		PartitionSettings partitionSettings = base.DataObject.ReadApplicationSettings(rawPartitionId);
		Uri uri = null;
		if (partitionSettings != null)
		{
			uri = partitionSettings.hubUri;
		}
		ULS.SendTraceTag(8250712u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "SPCmdletSetSiteSubscriptionMetadataConfig: ExistingHubUri: [{0}], new Hub Uri: [{1}].", (uri != null) ? uri.ToString() : string.Empty, HubUri);
		return SPCmdletSetMetadataService.ShouldProcessHubUriChange((SPCmdlet)(object)this, ((SPPersistedObject)base.DataObject).Name, uri, new Uri(HubUri), SwitchParameter.op_Implicit(DoNotUnpublishAllPackages));
	}

	internal bool ProvisionSiteSubscriptionMetadataConfig()
	{
		if (!Validate())
		{
			return false;
		}
		return ProvisionSiteSubscriptionMetadataConfigInternal();
	}
}
