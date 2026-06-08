using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet("New", "SPMetadataServiceApplicationProxy", SupportsShouldProcess = true)]
internal class SPCmdletNewMetadataServiceProxy : SPNewCmdletBase<MetadataWebServiceApplicationProxy>
{
	private SwitchParameter contentTypePushdownEnabled;

	private SwitchParameter contentTypeSyndicationEnabled;

	private SwitchParameter defaultProxyGroup;

	private SwitchParameter defaultKeywordTaxonomy;

	private SwitchParameter defaultSiteCollectionTaxonomy;

	private string name;

	private SwitchParameter partitionMode;

	private SPMetadataServiceCmdletPipeBind serviceApplication;

	private string uri;

	[Parameter(Mandatory = false)]
	public SwitchParameter ContentTypePushdownEnabled
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return contentTypePushdownEnabled;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			contentTypePushdownEnabled = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter ContentTypeSyndicationEnabled
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return contentTypeSyndicationEnabled;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			contentTypeSyndicationEnabled = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultProxyGroup
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return defaultProxyGroup;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			defaultProxyGroup = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultKeywordTaxonomy
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return defaultKeywordTaxonomy;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			defaultKeywordTaxonomy = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DefaultSiteCollectionTaxonomy
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return defaultSiteCollectionTaxonomy;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			defaultSiteCollectionTaxonomy = value;
		}
	}

	[Parameter(Mandatory = true)]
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

	[Parameter(Mandatory = false)]
	public SwitchParameter PartitionMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return partitionMode;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			partitionMode = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SPMetadataServiceCmdletPipeBind ServiceApplication
	{
		get
		{
			return serviceApplication;
		}
		set
		{
			serviceApplication = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Uri
	{
		get
		{
			return uri;
		}
		set
		{
			uri = value;
		}
	}

	protected override void InternalValidate()
	{
		if (!string.IsNullOrEmpty(Name))
		{
			InvalidOperationException ex = SPCmdletSetMetadataService.ValidateName(Name);
			if (ex != null)
			{
				((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override MetadataWebServiceApplicationProxy CreateDataObject()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Uri uri = null;
		MetadataWebServiceApplication metadataWebServiceApplication = null;
		if (ServiceApplication != null)
		{
			metadataWebServiceApplication = ((SPCmdletPipeBind<MetadataWebServiceApplication>)ServiceApplication).Read();
			if ((SPPersistedObject)(object)metadataWebServiceApplication == (SPPersistedObject)null)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceApplication")), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			else
			{
				uri = ((SPIisWebServiceApplication)metadataWebServiceApplication).Uri;
			}
		}
		else if (!string.IsNullOrEmpty(Uri))
		{
			uri = new Uri(Uri);
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorCmdletMissingSharedApp")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
		if (uri != null)
		{
			SwitchParameter val = PartitionMode;
			if (((SwitchParameter)(ref val)).ToBool())
			{
				SwitchParameter val2 = ContentTypeSyndicationEnabled;
				if (!((SwitchParameter)(ref val2)).ToBool())
				{
					((Cmdlet)this).WriteWarning(Resources.GetString("WarningSyndicationEnabledInPartitionMode"));
				}
			}
			Uri metadataAppUri = uri;
			string proxyName = Name;
			SwitchParameter val3 = DefaultKeywordTaxonomy;
			bool isDefaultKeywordTaxonomy = ((SwitchParameter)(ref val3)).ToBool();
			SwitchParameter val4 = DefaultSiteCollectionTaxonomy;
			bool isDefaultSiteCollectionTaxonomy = ((SwitchParameter)(ref val4)).ToBool();
			SwitchParameter val5 = ContentTypePushdownEnabled;
			bool isContentTypePushdownEnabled = ((SwitchParameter)(ref val5)).ToBool();
			SwitchParameter val6 = DefaultProxyGroup;
			bool isInDefaultAssociationGroup = ((SwitchParameter)(ref val6)).ToBool();
			SwitchParameter val7 = PartitionMode;
			metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.CreateProxy(metadataAppUri, proxyName, isDefaultKeywordTaxonomy, isDefaultSiteCollectionTaxonomy, isContentTypeSyndicationEnabled: false, null, isContentTypePushdownEnabled, isInDefaultAssociationGroup, ((SwitchParameter)(ref val7)).ToBool());
			SwitchParameter val8 = ContentTypeSyndicationEnabled;
			bool flag = ((SwitchParameter)(ref val8)).ToBool();
			if (flag && !metadataWebServiceApplicationProxy.IsPartitioned)
			{
				Uri hubUrl = null;
				SPCmdletSetMetadataServiceProxy.VerifySyndicationSetting(metadataWebServiceApplicationProxy, flag, out hubUrl);
				if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)metadataWebServiceApplicationProxy).Name, Resources.GetFormattedString("HubUrlConfirmation", hubUrl.ToString())))
				{
					metadataWebServiceApplicationProxy.Update(doSetDefaultKeyword: false, isDefaultKeywordTaxonomy: false, doSetDefaultSiteCollection: false, isDefaultSiteCollectionTaxonomy: false, doSetContentTypeSyndication: true, flag, hubUrl, doSetContentTypePushdown: false, isContentTypePushdownEnabled: false);
				}
			}
		}
		return metadataWebServiceApplicationProxy;
	}
}
