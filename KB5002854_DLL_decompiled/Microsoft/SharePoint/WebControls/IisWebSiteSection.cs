using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class IisWebSiteSection : UserControl
{
	protected HtmlInputHidden HiddenOldDescription;

	protected HtmlInputHidden HiddenDefaultDescription;

	protected HtmlInputHidden HiddenDefaultHostHeader;

	protected HtmlInputHidden HiddenDefaultPathSuffix;

	protected internal InputFormRadioButton RadCreateNewIisWebSite;

	protected internal InputFormRadioButton RadUseExistingIisWebSite;

	protected TextBox TxtIisWebSiteDescription;

	protected TextBox TxtIisWebSitePort;

	protected TextBox TxtIisWebSiteHostHeader;

	protected TextBox TxtIisWebSitePath;

	protected TextBox TxtZoneUrl;

	protected InputFormControl LabelAllowAnonymous;

	protected InputFormRadioButton RadIisWebSiteAllowAnonymous;

	protected InputFormRadioButton RadIisWebSiteDoNotAllowAnonymous;

	protected InputFormRadioButton RadIisWebSiteUseSsl;

	protected InputFormRadioButton RadIisWebSiteDoNotUseSsl;

	protected DropDownList DdlExistingIisWebSites;

	protected DropDownList DdlZone;

	protected RequiredFieldValidator ReqValIisWebSiteDescription;

	protected RequiredFieldValidator ReqValIisWebSitePort;

	protected RequiredFieldValidator ReqValExistingIisWebSiteDescription;

	protected RangeValidator RangeValidatorPort;

	protected InputFormCustomValidator CusValIisWebSiteHostHeader;

	protected InputFormControl LabelSecurityConfiguration;

	protected EncodedLiteral SecurityConfigurationDescription;

	protected InputFormRadioButton rdo_ProvidersNTLM;

	protected InputFormRadioButton rdo_ProvidersKerberos;

	protected bool m_ExistingSiteUsesKerberos;

	protected CustomValidator CusValOfKerberosOn;

	protected IdentityProviderSettingSection IdentityProviderSettingSection;

	private bool isClaimMode;

	public bool CreateNewIisWebSite => ((CheckBox)(object)RadCreateNewIisWebSite).Checked;

	public string IisWebSiteDescription
	{
		get
		{
			if (CreateNewIisWebSite)
			{
				return TxtIisWebSiteDescription.Text.Trim();
			}
			return DdlExistingIisWebSites.SelectedItem.Value;
		}
	}

	public int IisWebSitePort => int.Parse(TxtIisWebSitePort.Text.Trim(), NumberFormatInfo.InvariantInfo);

	public string IisWebSiteHostHeader
	{
		get
		{
			string text = TxtIisWebSiteHostHeader.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			return text;
		}
	}

	public DirectoryInfo IisWebSitePath => new DirectoryInfo(TxtIisWebSitePath.Text.Trim());

	public bool IisWebSiteAllowAnonymous => ((CheckBox)(object)RadIisWebSiteAllowAnonymous).Checked;

	public bool IisWebSiteDisableKerberos
	{
		get
		{
			if (IsClaimMode)
			{
				return true;
			}
			return ((CheckBox)(object)rdo_ProvidersNTLM).Checked;
		}
	}

	public bool IisWebSiteSecureSocketsLayer => ((CheckBox)(object)RadIisWebSiteUseSsl).Checked;

	public SPUrlZone Zone => (SPUrlZone)int.Parse(DdlZone.SelectedValue, NumberFormatInfo.InvariantInfo);

	public Uri Uri => new Uri(TxtZoneUrl.Text);

	public bool IsClaimMode
	{
		get
		{
			return isClaimMode;
		}
		set
		{
			isClaimMode = value;
			SetControlVisibilityBasedOnMode(isClaimMode);
		}
	}

	public bool ShowAnonymousAccessOption
	{
		get
		{
			if (ViewState["ShowAnonymousAccessOption"] == null)
			{
				return true;
			}
			return (bool)ViewState["ShowAnonymousAccessOption"];
		}
		set
		{
			EnsureChildControls();
			((Control)(object)LabelAllowAnonymous).Visible = value;
			((Control)(object)RadIisWebSiteAllowAnonymous).Visible = value;
			((Control)(object)RadIisWebSiteDoNotAllowAnonymous).Visible = value;
			ViewState["ShowAnonymousAccessOption"] = value;
		}
	}

	internal event EventHandler UseExistingSiteChanged;

	protected override void OnLoad(EventArgs e)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			PopulateIisWebSiteDropDownList();
			PopulateZoneDropDownList(new Collection<SPUrlZone>());
			SetCreateNewValues();
		}
		SetValidatorsState();
		string text = null;
		SPWebServiceInstance localContent = SPWebServiceInstance.LocalContent;
		if ((SPPersistedObject)(object)localContent != (SPPersistedObject)null && (int)((SPPersistedObject)localContent).Status == 0)
		{
			text = ((SPPersistedObject)((SPServiceInstance)localContent).Server).Name;
		}
		else
		{
			SPWebService contentService = SPWebService.ContentService;
			if ((SPPersistedObject)(object)contentService != (SPPersistedObject)null)
			{
				foreach (SPWebServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)contentService).Instances)
				{
					SPWebServiceInstance val = item;
					text = ((SPPersistedObject)((SPServiceInstance)val).Server).Name;
					if ((int)((SPPersistedObject)val).Status == 0)
					{
						break;
					}
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = Environment.MachineName;
		}
		HiddenDefaultHostHeader.Value = SPHttpUtility.NoEncode(text);
		HiddenDefaultDescription.Value = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2]
		{
			string.Empty,
			string.Empty
		}));
		HiddenDefaultPathSuffix.Value = SPHttpUtility.NoEncode(SPAdministrationServiceUtilities.VdirPath);
	}

	protected void UseExisting_Click(object sender, EventArgs e)
	{
		SetUseExistingValues();
	}

	protected void CreateNew_Click(object sender, EventArgs e)
	{
		SetCreateNewValues();
	}

	protected void SetValidatorsState()
	{
		bool flag = ((CheckBox)(object)RadUseExistingIisWebSite).Checked;
		ReqValExistingIisWebSiteDescription.Enabled = flag;
		ReqValIisWebSiteDescription.Enabled = !flag;
		ReqValIisWebSitePort.Enabled = !flag;
	}

	private void SetControlVisibilityBasedOnMode(bool isInClaimMode)
	{
		((Control)(object)IdentityProviderSettingSection).Visible = isInClaimMode;
		((Control)(object)rdo_ProvidersNTLM).Visible = !isInClaimMode;
		((Control)(object)rdo_ProvidersKerberos).Visible = !isInClaimMode;
		((Control)(object)LabelSecurityConfiguration).Visible = !isInClaimMode;
		((Control)(object)SecurityConfigurationDescription).Visible = !isInClaimMode;
		CusValOfKerberosOn.Enabled = !isInClaimMode;
	}

	private void SetUseExistingValues()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		DdlExistingIisWebSites.Enabled = true;
		((Control)(object)RadUseExistingIisWebSite).Focus();
		((CheckBox)(object)RadIisWebSiteAllowAnonymous).Checked = false;
		((CheckBox)(object)RadIisWebSiteDoNotAllowAnonymous).Checked = !((CheckBox)(object)RadIisWebSiteAllowAnonymous).Checked;
		int num = default(int);
		if (!SPIisWebSite.LookupByServerComment(IisWebSiteDescription, ref num))
		{
			PopulateIisWebSiteDropDownList();
			SetCreateNewValues();
		}
		SPIisWebSite val = new SPIisWebSite(num);
		try
		{
			string text;
			bool flag;
			if (val.SecureBindings.Length != 0)
			{
				text = val.SecureBindings[0];
				flag = true;
			}
			else
			{
				text = val.ServerBindings[0];
				flag = false;
			}
			Uri uriFromBinding = val.GetUriFromBinding(text, flag);
			TxtIisWebSitePort.Text = SPHttpUtility.NoEncode(uriFromBinding.Port.ToString(NumberFormatInfo.InvariantInfo));
			TxtIisWebSiteDescription.Text = SPHttpUtility.NoEncode(val.ServerComment);
			TxtIisWebSiteDescription.Enabled = false;
			((CheckBox)(object)RadIisWebSiteUseSsl).Checked = flag;
			((CheckBox)(object)RadIisWebSiteDoNotUseSsl).Checked = !((CheckBox)(object)RadIisWebSiteUseSsl).Checked;
			if (((CheckBox)(object)RadIisWebSiteUseSsl).Checked)
			{
				TxtIisWebSiteHostHeader.Text = string.Empty;
				TxtIisWebSiteHostHeader.Enabled = false;
			}
			else
			{
				TxtIisWebSiteHostHeader.Enabled = true;
				string text2 = default(string);
				int num2 = default(int);
				string text3 = default(string);
				if (!SPServerBinding.TryParseBinding(text, ref text2, ref num2, ref text3))
				{
					ULS.SendTraceTag(24499105u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "The IIS server binding can't be parsed, binding: {0}.", new object[1] { text });
					throw new FormatException(SPResource.GetString("ParseIISBindingStringFailed", new object[0]));
				}
				TxtIisWebSiteHostHeader.Text = SPHttpUtility.NoEncode(text3);
			}
			SPIisVirtualDirectory rootVirtualDirectory = val.RootVirtualDirectory;
			try
			{
				if (rootVirtualDirectory == null)
				{
					TxtIisWebSitePath.Text = SPHttpUtility.NoEncode(BuildDefaultVirtualDirectoryRoot() + TxtIisWebSitePort.Text);
				}
				else
				{
					TxtIisWebSitePath.Text = SPHttpUtility.NoEncode((object)rootVirtualDirectory.Path);
				}
				PopulateZoneUri();
				if (!IsClaimMode)
				{
					((CheckBox)(object)rdo_ProvidersKerberos).Checked = rootVirtualDirectory.UsesKerberos;
					m_ExistingSiteUsesKerberos = ((CheckBox)(object)rdo_ProvidersKerberos).Checked;
					((CheckBox)(object)rdo_ProvidersNTLM).Checked = !((CheckBox)(object)rdo_ProvidersKerberos).Checked;
				}
			}
			finally
			{
				((IDisposable)rootVirtualDirectory)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (this.UseExistingSiteChanged != null)
		{
			this.UseExistingSiteChanged(this, null);
		}
		SetValidatorsState();
	}

	private string BuildDefaultVirtualDirectoryRoot()
	{
		return SPAdministrationServiceUtilities.VdirPath;
	}

	private void SetCreateNewValues()
	{
		DdlExistingIisWebSites.Enabled = false;
		((Control)(object)RadCreateNewIisWebSite).Focus();
		((CheckBox)(object)RadIisWebSiteAllowAnonymous).Checked = false;
		((CheckBox)(object)RadIisWebSiteDoNotAllowAnonymous).Checked = !((CheckBox)(object)RadIisWebSiteAllowAnonymous).Checked;
		int num = ((((SPPersistedObjectCollection<SPWebApplication>)(object)SPWebService.ContentService.WebApplications).Count != 0) ? SPGlobalAdmin.GenerateRandomPort() : 80);
		TxtIisWebSitePort.Text = SPHttpUtility.NoEncode(num.ToString(NumberFormatInfo.InvariantInfo));
		TxtIisWebSiteDescription.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2]
		{
			string.IsNullOrEmpty(HiddenDefaultHostHeader.Value) ? string.Empty : HiddenDefaultHostHeader.Value,
			num
		}));
		TxtIisWebSiteDescription.Enabled = true;
		HiddenOldDescription.Value = SPHttpUtility.NoEncode(TxtIisWebSiteDescription.Text);
		TxtIisWebSitePath.Text = SPHttpUtility.NoEncode(BuildDefaultVirtualDirectoryRoot() + TxtIisWebSitePort.Text);
		PopulateZoneUri();
		if (!IsClaimMode)
		{
			((CheckBox)(object)rdo_ProvidersKerberos).Checked = false;
			((CheckBox)(object)rdo_ProvidersNTLM).Checked = !((CheckBox)(object)rdo_ProvidersKerberos).Checked;
		}
		((CheckBox)(object)RadIisWebSiteUseSsl).Checked = false;
		((CheckBox)(object)RadIisWebSiteDoNotUseSsl).Checked = !((CheckBox)(object)RadIisWebSiteUseSsl).Checked;
		if (((CheckBox)(object)RadIisWebSiteUseSsl).Checked)
		{
			TxtIisWebSiteHostHeader.Text = string.Empty;
			TxtIisWebSiteHostHeader.Enabled = false;
		}
		else
		{
			TxtIisWebSiteHostHeader.Enabled = true;
		}
		if (this.UseExistingSiteChanged != null)
		{
			this.UseExistingSiteChanged(this, null);
		}
		SetValidatorsState();
	}

	private void PopulateZoneUri()
	{
		UriBuilder uriBuilder = new UriBuilder(IisWebSiteSecureSocketsLayer ? Uri.UriSchemeHttps : Uri.UriSchemeHttp, string.IsNullOrEmpty(IisWebSiteHostHeader) ? Environment.MachineName : IisWebSiteHostHeader, IisWebSitePort);
		TxtZoneUrl.Text = SPHttpUtility.NoEncode((object)uriBuilder);
	}

	private void PopulateIisWebSiteDropDownList()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		SPGlobalAdmin val = new SPGlobalAdmin();
		try
		{
			SPVirtualServerCollection virtualServers = val.VirtualServers;
			DdlExistingIisWebSites.Items.Clear();
			foreach (SPVirtualServer item in (SPBaseCollection)virtualServers)
			{
				SPVirtualServer val2 = item;
				if ((int)val2.State == 2)
				{
					SPIisWebSite val3 = new SPIisWebSite(val2.IISInstanceId);
					try
					{
						DdlExistingIisWebSites.Items.Add(new ListItem(SPHttpUtility.NoEncode(val3.ServerComment)));
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (DdlExistingIisWebSites.Items.Count == 0)
		{
			((WebControl)(object)RadUseExistingIisWebSite).Enabled = false;
		}
	}

	internal void ZoneDdlEnabled(bool enabled)
	{
		DdlZone.Enabled = enabled;
	}

	internal void PopulateZoneDropDownList(Collection<SPUrlZone> excludedZones)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected I4, but got Unknown
		DdlZone.Items.Clear();
		foreach (SPUrlZone value in Enum.GetValues(typeof(SPUrlZone)))
		{
			if (!excludedZones.Contains(value))
			{
				DdlZone.Items.Add(new ListItem(SPHttpUtility.NoEncode(SPAlternateUrl.GetZoneName(value)), SPHttpUtility.NoEncode(((int)value).ToString(NumberFormatInfo.InvariantInfo))));
			}
		}
		if (DdlZone.Items.Count == 0)
		{
			throw new ArgumentException(SPResource.GetString("CannotFindUnusedUrlZone", new object[0]));
		}
		if (DdlExistingIisWebSites.Items.Count > 0)
		{
			DdlExistingIisWebSites.SelectedIndex = 0;
		}
	}

	protected void IisWebSiteHostHeader_ServerValidate(object sender, ServerValidateEventArgs e)
	{
		//IL_001a: Expected O, but got Unknown
		try
		{
			SPUtility.ValidateHostName(TxtIisWebSiteHostHeader.Text);
			e.IsValid = true;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			e.IsValid = false;
			((BaseValidator)(object)CusValIisWebSiteHostHeader).ErrorMessage = ((Exception)(object)ex2).Message;
		}
	}

	internal void ApplyIdentityProviderSettings(SPIisSettings iisSettings)
	{
		if (iisSettings == null)
		{
			throw new ArgumentNullException("iisSettings");
		}
		IdentityProviderSettingSection.ApplySettings(iisSettings);
	}
}
