using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageMetadataProxyPage : GlobalAdminPageBase
{
	protected CheckBox keywordCheckBox;

	protected CheckBox siteCollectionCheckbox;

	protected InputFormCheckBox syndicationCheckbox;

	protected CheckBox pushdownCheckBox;

	protected EncodedLiteral keywordDefaultWarningLiteral;

	protected EncodedLiteral siteCollectionDefaultWarningLiteral;

	protected override bool AccessibleByDelegatedAdminGroup => false;

	private Uri HubUrl
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["SyndicationHubUri"];
			Uri result = null;
			if (obj != null)
			{
				result = new Uri((string)obj);
			}
			return result;
		}
		set
		{
			((Control)(object)this).ViewState["SyndicationHubUri"] = ((value == null) ? null : value.ToString());
		}
	}

	private Guid ProxyId
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			Guid guid = Guid.Empty;
			if (SPRequestParameterUtility.IsNotNull(((Page)this).Request))
			{
				try
				{
					guid = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "appid").Value;
				}
				catch (FormatException)
				{
					throw new SPException(Resources.GetString("ErrorInvalidProxyIdQueryString"));
				}
			}
			if (guid == Guid.Empty)
			{
				throw new SPException(Resources.GetString("ErrorInvalidProxyIdQueryString"));
			}
			return guid;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LoadValues();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Page)this).OnInit(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += OkButton_Click;
		keywordCheckBox.CheckedChanged += DefaultCheckbox_CheckedChanged;
		siteCollectionCheckbox.CheckedChanged += DefaultCheckbox_CheckedChanged;
	}

	protected void LoadValues()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Guid proxyId = ProxyId;
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.Get(proxyId);
		if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null)
		{
			InitializeForEdit(metadataWebServiceApplicationProxy);
			return;
		}
		throw new SPException(Resources.GetString("ErrorInvalidProxyIdQueryString"));
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		SPUtility.ValidateFormDigest();
		Guid proxyId = ProxyId;
		MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = MetadataWebServiceApplicationProxy.Get(proxyId);
		if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null)
		{
			metadataWebServiceApplicationProxy.Update(doSetDefaultKeyword: true, keywordCheckBox.Checked, doSetDefaultSiteCollection: true, siteCollectionCheckbox.Checked, doSetContentTypeSyndication: true, ((CheckBox)(object)syndicationCheckbox).Checked, HubUrl, doSetContentTypePushdown: true, pushdownCheckBox.Checked);
			ManageMetadataServicePage.CommitPopup((Page)(object)this);
			return;
		}
		throw new SPException(Resources.GetString("ErrorInvalidProxyIdQueryString"));
	}

	private void GetDefaultsConfiguredOnFarm(out bool isDefaultKeywordSet, out bool isDefaultSiteCollectionSet)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(1719087462u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to find a local farm for checking metadata default keyword and site collection settings.");
			isDefaultKeywordSet = true;
			isDefaultSiteCollectionSet = true;
			return;
		}
		isDefaultKeywordSet = false;
		isDefaultSiteCollectionSet = false;
		MetadataWebServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<MetadataWebServiceProxy>();
		if (!((SPPersistedObject)(object)value != (SPPersistedObject)null))
		{
			return;
		}
		SPServiceApplicationProxyCollection applicationProxies = ((SPServiceProxy)value).ApplicationProxies;
		foreach (SPServiceApplicationProxy item in (SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies)
		{
			MetadataWebServiceApplicationProxy metadataWebServiceApplicationProxy = null;
			if ((SPPersistedObject)(object)item != (SPPersistedObject)null)
			{
				metadataWebServiceApplicationProxy = item as MetadataWebServiceApplicationProxy;
			}
			if ((SPPersistedObject)(object)metadataWebServiceApplicationProxy != (SPPersistedObject)null && ((SPPersistedObject)metadataWebServiceApplicationProxy).Id != ProxyId)
			{
				if (metadataWebServiceApplicationProxy.IsDefaultKeywordTaxonomy)
				{
					isDefaultKeywordSet = true;
				}
				if (metadataWebServiceApplicationProxy.IsDefaultSiteCollectionTaxonomy)
				{
					isDefaultSiteCollectionSet = true;
				}
			}
		}
	}

	protected void DefaultCheckbox_CheckedChanged(object sender, EventArgs e)
	{
		InitializeDefaultWarnings();
	}

	private void InitializeDefaultWarnings()
	{
		bool isDefaultKeywordSet = false;
		bool isDefaultSiteCollectionSet = false;
		if (keywordCheckBox.Checked || siteCollectionCheckbox.Checked)
		{
			GetDefaultsConfiguredOnFarm(out isDefaultKeywordSet, out isDefaultSiteCollectionSet);
		}
		((Control)(object)keywordDefaultWarningLiteral).Visible = keywordCheckBox.Checked && isDefaultKeywordSet;
		((Control)(object)siteCollectionDefaultWarningLiteral).Visible = siteCollectionCheckbox.Checked && isDefaultSiteCollectionSet;
	}

	private void InitializeForEdit(MetadataWebServiceApplicationProxy metadataProxy)
	{
		keywordCheckBox.Checked = metadataProxy.IsDefaultKeywordTaxonomy;
		siteCollectionCheckbox.Checked = metadataProxy.IsDefaultSiteCollectionTaxonomy;
		pushdownCheckBox.Checked = metadataProxy.IsContentTypePushdownEnabled;
		InitializeDefaultWarnings();
		if (!metadataProxy.IsPartitioned)
		{
			bool isNPContentTypeSyndicationEnabled = metadataProxy.IsNPContentTypeSyndicationEnabled;
			HubUrl = metadataProxy.GetContentTypeSyndicationHub(MetadataWebServiceApplicationProxy.DefaultRawPartitionId);
			if (HubUrl == null)
			{
				((CheckBox)(object)syndicationCheckbox).Checked = false;
				((WebControl)(object)syndicationCheckbox).Enabled = false;
				syndicationCheckbox.LabelText = Resources.GetString("SyndicationCheckboxTextDisabled");
			}
			else
			{
				((CheckBox)(object)syndicationCheckbox).Checked = isNPContentTypeSyndicationEnabled;
				syndicationCheckbox.LabelText = Resources.GetFormattedString("SyndicationCheckboxTextEnabled", HubUrl.ToString());
			}
		}
		else
		{
			((Control)(object)syndicationCheckbox).Visible = false;
		}
	}
}
