using System;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchResultSource", SupportsShouldProcess = true)]
internal sealed class SetSearchResultSource : SPSetCmdletBase<Source>
{
	private bool nameIsSet;

	private string name;

	private bool descriptionIsSet;

	private string description;

	private bool queryTemplateIsSet;

	private string queryTemplate;

	private bool providerIdIsSet;

	private Guid providerId;

	private bool remoteUrlIsSet;

	private string remoteUrl;

	private bool authenticationTypeIsSet;

	private FederationAuthType? authenticationType;

	private bool autoDiscoverIsSet;

	private bool? autoDiscover;

	private bool userNameIsSet;

	private string userName;

	private bool passwordIsSet;

	private string password;

	private bool ssoIdIsSet;

	private string ssoId;

	private bool makeDefaultIsSet;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ResultSourcePipeBind Identity
	{
		get
		{
			return (ResultSourcePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = false)]
	public SearchObjectOwner Owner { get; set; }

	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
			nameIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Description"];
		}
		set
		{
			((SPCmdlet)this).Fields["Description"] = value;
			descriptionIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string QueryTemplate
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["QueryTemplate"];
		}
		set
		{
			((SPCmdlet)this).Fields["QueryTemplate"] = value;
			queryTemplateIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid ProviderId
	{
		get
		{
			return (Guid)((SPCmdlet)this).Fields["ProviderId"];
		}
		set
		{
			((SPCmdlet)this).Fields["ProviderId"] = value;
			providerIdIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string RemoteUrl
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["RemoteUrl"];
		}
		set
		{
			((SPCmdlet)this).Fields["RemoteUrl"] = value;
			remoteUrlIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? AutoDiscover
	{
		get
		{
			return (bool)((SPCmdlet)this).Fields["AutoDiscover"];
		}
		set
		{
			((SPCmdlet)this).Fields["AutoDiscover"] = value;
			autoDiscoverIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public FederationAuthType? AuthenticationType
	{
		get
		{
			return (FederationAuthType?)((SPCmdlet)this).Fields["AuthenticationType"];
		}
		set
		{
			((SPCmdlet)this).Fields["AuthenticationType"] = value;
			authenticationTypeIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string UserName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["UserName"];
		}
		set
		{
			((SPCmdlet)this).Fields["UserName"] = value;
			userNameIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string Password
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Password"];
		}
		set
		{
			((SPCmdlet)this).Fields["Password"] = value;
			passwordIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public string SsoId
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["SsoId"];
		}
		set
		{
			((SPCmdlet)this).Fields["SsoId"] = value;
			ssoIdIsSet = true;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? MakeDefault
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["MakeDefault"];
		}
		set
		{
			((SPCmdlet)this).Fields["MakeDefault"] = value;
			makeDefaultIsSet = true;
		}
	}

	protected override void InternalValidate()
	{
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected O, but got Unknown
		base.DataObject = Identity.Read(SearchApplication, Owner);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (base.DataObject.BuiltIn && (nameIsSet || descriptionIsSet || queryTemplateIsSet || providerIdIsSet || remoteUrlIsSet || authenticationTypeIsSet || autoDiscoverIsSet || userNameIsSet || passwordIsSet || ssoIdIsSet))
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2086));
			throw new InvalidOperationException(message);
		}
		if (!makeDefaultIsSet || !MakeDefault.HasValue)
		{
			if (SearchApplication != null)
			{
				SearchApplication.CheckIgnored((SPCmdlet)(object)this);
			}
			if (Owner != null)
			{
				Identity.CheckOwnerIgnored((SPCmdlet)(object)this);
			}
		}
		if (base.DataObject.BuiltIn)
		{
			return;
		}
		providerId = (providerIdIsSet ? ProviderId : base.DataObject.ProviderId);
		if (authenticationTypeIsSet)
		{
			authenticationType = AuthenticationType;
		}
		else if (base.DataObject.AuthInfo != null)
		{
			_ = base.DataObject.AuthInfo.AuthenticationType;
			authenticationType = base.DataObject.AuthInfo.AuthenticationType;
		}
		name = (nameIsSet ? Name : base.DataObject.Name);
		description = (descriptionIsSet ? Description : base.DataObject.Description);
		if (queryTemplateIsSet)
		{
			queryTemplate = Name;
		}
		else if (base.DataObject.QueryTransform != null)
		{
			queryTemplate = base.DataObject.QueryTransform.QueryTemplate;
		}
		remoteUrl = (remoteUrlIsSet ? RemoteUrl : base.DataObject.ConnectionUrlTemplate);
		if (autoDiscoverIsSet)
		{
			autoDiscover = AutoDiscover;
		}
		else if (base.DataObject.QueryTransform != null && base.DataObject.QueryTransform.QueryTemplate == "http://auto?autodiscover=true")
		{
			autoDiscover = true;
		}
		if (userNameIsSet)
		{
			userName = UserName;
		}
		if (passwordIsSet)
		{
			password = Password;
		}
		if ((!userNameIsSet || !passwordIsSet) && base.DataObject.AuthInfo != null && base.DataObject.AuthInfo.Data != null)
		{
			try
			{
				AccountAuthCredentials val = (AccountAuthCredentials)base.DataObject.AuthInfo.Data;
				if (!userNameIsSet)
				{
					userName = val.UserName;
				}
				if (!passwordIsSet)
				{
					password = (passwordIsSet ? Password : val.Password);
				}
			}
			catch (InvalidCastException)
			{
			}
		}
		if (ssoIdIsSet)
		{
			ssoId = SsoId;
		}
		else if (base.DataObject.AuthInfo != null && base.DataObject.AuthInfo.Data != null)
		{
			try
			{
				SsoAuthData val2 = (SsoAuthData)base.DataObject.AuthInfo.Data;
				ssoId = val2.SsoAppId;
			}
			catch (InvalidCastException)
			{
			}
		}
		ResultSourcePipeBind.VerifyParameters(providerId, authenticationType, name, description, queryTemplate, remoteUrl, autoDiscover, userName, password, ssoId, out var warningList);
		foreach (string item in warningList.Select((string warningProperty) => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { warningProperty })))
		{
			((Cmdlet)this).WriteWarning(item);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		if (!base.DataObject.BuiltIn)
		{
			ResultSourcePipeBind.UpdateResultSource(base.DataObject, providerId, authenticationType, name, description, queryTemplate, remoteUrl, autoDiscover, userName, password, ssoId);
		}
		if (makeDefaultIsSet && MakeDefault.HasValue)
		{
			SearchServiceApplication val = null;
			if (SearchApplication != null)
			{
				val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
			}
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
			}
			if (Owner == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2089));
			}
			FederationManager val2 = new FederationManager(val);
			Source defaultSource = val2.GetDefaultSource(Owner);
			if (MakeDefault.Value && defaultSource.Id != base.DataObject.Id)
			{
				val2.UpdateDefaultSource(base.DataObject.Id, Owner);
			}
			else if (!MakeDefault.Value && defaultSource.Id == base.DataObject.Id)
			{
				val2.UpdateDefaultSource(Source.LocalSharePointSourceId, Owner);
			}
		}
	}
}
