using System;
using System.Management.Automation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
internal class SPCmdletSetMetadataServiceProxy : SPSetCmdletBase<MetadataWebServiceApplicationProxy>
{
	private SwitchParameter contentTypeSyndicationEnabled;

	private SwitchParameter contentTypeSyndicationEnabledIsPresent;

	private SwitchParameter contentTypePushdownEnabled;

	private bool contentTypePushdownEnabledIsPresent;

	private SwitchParameter defaultKeywordTaxonomy;

	private bool defaultKeywordTaxonomyIsPresent;

	private SwitchParameter defaultProxyGroup;

	private bool defaultProxyGroupIsPresent;

	private SwitchParameter defaultSiteCollectionTaxonomy;

	private bool defaultSiteCollectionTaxonomyIsPresent;

	private SPMetadataServiceProxyCmdletPipeBind identity;

	private string name;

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
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			contentTypeSyndicationEnabled = value;
			contentTypeSyndicationEnabledIsPresent = SwitchParameter.op_Implicit(true);
		}
	}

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
			contentTypePushdownEnabledIsPresent = true;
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
			defaultKeywordTaxonomyIsPresent = true;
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
			defaultProxyGroupIsPresent = true;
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
			defaultSiteCollectionTaxonomyIsPresent = true;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPMetadataServiceProxyCmdletPipeBind Identity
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

	[Parameter(Mandatory = false)]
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

	protected override void InternalValidate()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<MetadataWebServiceApplicationProxy>)Identity).Read();
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)base.DataObject)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(Resources.GetString("ErrorNonexistingServiceProxy")), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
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

	protected override void UpdateDataObject()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(Name))
		{
			((SPPersistedObject)base.DataObject).Name = Name;
		}
		int num;
		if (SwitchParameter.op_Implicit(contentTypeSyndicationEnabledIsPresent))
		{
			SwitchParameter val = ContentTypeSyndicationEnabled;
			num = (((SwitchParameter)(ref val)).ToBool() ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		Uri hubUrl = null;
		if (base.DataObject.IsPartitioned)
		{
			SwitchParameter val2 = ContentTypeSyndicationEnabled;
			if (!((SwitchParameter)(ref val2)).ToBool())
			{
				((Cmdlet)this).WriteWarning(Resources.GetString("WarningSyndicationEnabledInPartitionMode"));
			}
		}
		if (flag && !base.DataObject.IsPartitioned)
		{
			VerifySyndicationSetting(base.DataObject, flag, out hubUrl);
			string text = string.Empty;
			if (hubUrl != null)
			{
				text = hubUrl.ToString();
			}
			if (!((Cmdlet)this).ShouldProcess(((SPPersistedObject)base.DataObject).Name, Resources.GetFormattedString("HubUrlConfirmation", text)))
			{
				return;
			}
		}
		MetadataWebServiceApplicationProxy dataObject = base.DataObject;
		bool doSetDefaultKeyword = defaultKeywordTaxonomyIsPresent;
		SwitchParameter val3 = DefaultKeywordTaxonomy;
		bool isDefaultKeywordTaxonomy = ((SwitchParameter)(ref val3)).ToBool();
		bool doSetDefaultSiteCollection = defaultSiteCollectionTaxonomyIsPresent;
		SwitchParameter val4 = DefaultSiteCollectionTaxonomy;
		bool isDefaultSiteCollectionTaxonomy = ((SwitchParameter)(ref val4)).ToBool();
		bool doSetContentTypeSyndication = SwitchParameter.op_Implicit(contentTypeSyndicationEnabledIsPresent);
		SwitchParameter val5 = ContentTypeSyndicationEnabled;
		bool isContentTypeSyndicationEnabled = ((SwitchParameter)(ref val5)).ToBool();
		Uri hubUrl2 = hubUrl;
		bool doSetContentTypePushdown = contentTypePushdownEnabledIsPresent;
		SwitchParameter val6 = ContentTypePushdownEnabled;
		bool isContentTypePushdownEnabled = ((SwitchParameter)(ref val6)).ToBool();
		bool doSetInDefaultProxyGroup = defaultProxyGroupIsPresent;
		SwitchParameter val7 = DefaultProxyGroup;
		dataObject.Update(doSetDefaultKeyword, isDefaultKeywordTaxonomy, doSetDefaultSiteCollection, isDefaultSiteCollectionTaxonomy, doSetContentTypeSyndication, isContentTypeSyndicationEnabled, hubUrl2, doSetContentTypePushdown, isContentTypePushdownEnabled, doSetInDefaultProxyGroup, ((SwitchParameter)(ref val7)).ToBool());
	}

	internal static void VerifySyndicationSetting(MetadataWebServiceApplicationProxy metadataProxy, bool isSyndicationEnabled, out Uri hubUrl)
	{
		hubUrl = null;
		if (isSyndicationEnabled && !metadataProxy.IsPartitioned)
		{
			hubUrl = metadataProxy.GetContentTypeSyndicationHub(MetadataWebServiceApplicationProxy.DefaultRawPartitionId);
			if (hubUrl == null)
			{
				throw new InvalidOperationException(Resources.GetString("ErrorSyndicationEnabledWithoutHub"));
			}
		}
	}
}
