using System;
using System.Globalization;
using System.Management.Automation;
using System.Net;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Xml;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("New", "SPContentDeploymentPath", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletNewContentDeploymentPath : SPNewCmdletBase<ContentDeploymentPath>
{
	internal const string AuthenticationTypeWindows = "NTLM";

	internal const string AuthenticationTypeBasic = "Basic";

	internal const string RootSiteUrl = "/";

	private Uri sourceWebApplicationUri;

	private string sourceSiteUrl;

	private string authenticationType;

	private string pathUserId;

	private string pathPassWord;

	private string destinationSiteUrl;

	[Parameter(Mandatory = true)]
	public string Name
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Name");
		}
		set
		{
			((SPCmdlet)this).SetProp("Name", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Description");
		}
		set
		{
			((SPCmdlet)this).SetProp("Description", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public SPWebApplicationPipeBind SourceSPWebApplication
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPWebApplicationPipeBind>("SourceSPWebApplication");
		}
		set
		{
			((SPCmdlet)this).SetProp("SourceSPWebApplication", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public SPSitePipeBind SourceSPSite
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPSitePipeBind>("SourceSPSite");
		}
		set
		{
			((SPCmdlet)this).SetProp("SourceSPSite", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public Uri DestinationCentralAdministrationURL
	{
		get
		{
			return ((SPCmdlet)this).GetProp<Uri>("DestinationCentralAdministrationURL");
		}
		set
		{
			((SPCmdlet)this).SetProp("DestinationCentralAdministrationURL", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public Uri DestinationSPWebApplication
	{
		get
		{
			return ((SPCmdlet)this).GetProp<Uri>("DestinationSPWebApplication");
		}
		set
		{
			((SPCmdlet)this).SetProp("DestinationSPWebApplication", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public string DestinationSPSite
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("DestinationSPSite");
		}
		set
		{
			((SPCmdlet)this).SetProp("DestinationSPSite", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public PathAuthenticationOption Authentication
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<PathAuthenticationOption>("Authentication");
		}
		set
		{
			((SPCmdlet)this).SetProp("Authentication", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public PSCredential PathAccount
	{
		get
		{
			return ((SPCmdlet)this).GetProp<PSCredential>("PathAccount");
		}
		set
		{
			((SPCmdlet)this).SetProp("PathAccount", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter DeployUserNamesEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("DeployUserNamesEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("DeployUserNamesEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SPIncludeSecurity DeploySecurityInformation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetPropV<SPIncludeSecurity>("DeploySecurityInformation");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("DeploySecurityInformation", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter EventReceiversEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("EventReceiversEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("EventReceiversEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter CompressionEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("CompressionEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("CompressionEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter PathEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("PathEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("PathEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public TemporaryFilesOption KeepTemporaryFilesOptions
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<TemporaryFilesOption>("KeepTemporaryFilesOptions");
		}
		set
		{
			((SPCmdlet)this).SetProp("KeepTemporaryFilesOptions", (object)value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		validateSource();
		validateAuthentication();
		validateDestination();
	}

	private void validateSource()
	{
		CommonUtilities.ConfirmNotNull(SourceSPWebApplication, "SourceSPWebApplication");
		SPWebApplication val = null;
		string empty = string.Empty;
		val = ((SPCmdletPipeBind<SPWebApplication>)(object)SourceSPWebApplication).Read();
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterSourceSPWebApplicationErrorMessage"), new object[1] { string.Empty }));
		}
		sourceWebApplicationUri = val.GetResponseUri((SPUrlZone)0);
		empty = sourceWebApplicationUri.ToString();
		CommonUtilities.ConfirmNotNull(SourceSPSite, "SourceSPSite");
		SPSite val2 = null;
		val2 = ((SPCmdletPipeBind<SPSite>)(object)SourceSPSite).Read();
		if (val2 == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterSourceSPSiteErrorMessage"), new object[2]
			{
				string.Empty,
				empty
			}));
		}
		if (val2.HostHeaderIsSiteName)
		{
			sourceSiteUrl = val2.Url;
		}
		else
		{
			sourceSiteUrl = val2.ServerRelativeUrl;
		}
		if ((SPPersistedObject)(object)val2.WebApplication == (SPPersistedObject)null || !((SPPersistedObject)val2.WebApplication).Id.Equals(((SPPersistedObject)val).Id))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterSourceSPSiteErrorMessage"), new object[2] { sourceSiteUrl, empty }));
		}
	}

	private void validateAuthentication()
	{
		authenticationType = "NTLM";
		pathUserId = null;
		pathPassWord = null;
		if (((SPCmdlet)this).Fields.Contains("Authentication"))
		{
			if (Authentication != PathAuthenticationOption.Basic && Authentication != PathAuthenticationOption.Windows)
			{
				throw new ArgumentException(Resources.GetString("CmdletParameterAuthenticationErrorMessage"));
			}
			if (Authentication == PathAuthenticationOption.Basic)
			{
				authenticationType = "Basic";
			}
		}
		CommonUtilities.ConfirmNotNull(PathAccount, "PathAccount");
		pathUserId = PathAccount.UserName;
		pathPassWord = SPSecureString.ToString(PathAccount.Password);
	}

	private void validateDestination()
	{
		CommonUtilities.ConfirmNotNull(DestinationCentralAdministrationURL, "DestinationCentralAdministrationURL");
		string text = DestinationCentralAdministrationURL.ToString();
		ICredentials credentialCache = ContentDeploymentPath.GetCredentialCache(text, pathUserId, pathPassWord, authenticationType);
		try
		{
			VirtualServerInformation[] virtualServersInformation = ContentDeploymentPath.GetVirtualServersInformation(text, credentialCache);
			CommonUtilities.ConfirmNotNull(DestinationSPWebApplication, "DestinationSPWebApplication");
			bool flag = false;
			string text2 = CommonUtilities.EnsureEndsWithPathSeparator(DestinationSPWebApplication.ToString());
			VirtualServerInformation[] array = virtualServersInformation;
			foreach (VirtualServerInformation virtualServerInformation in array)
			{
				if (string.Compare(text2, CommonUtilities.EnsureEndsWithPathSeparator(virtualServerInformation.VirtualServerUrl), StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterDestinationSPWebApplicationErrorMessage"), new object[1] { text2 }));
			}
			string[] siteCollectionNames = ContentDeploymentPath.GetSiteCollectionNames(text2, text, credentialCache);
			CommonUtilities.ConfirmNotNull(DestinationSPSite, "DestinationSPSite");
			bool flag2 = false;
			destinationSiteUrl = CommonUtilities.EnsureEndsWithPathSeparator(DestinationSPSite);
			if (destinationSiteUrl.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
			{
				destinationSiteUrl = destinationSiteUrl.Substring(checked(text2.Length - 1));
			}
			destinationSiteUrl = CommonUtilities.EnsureUrlStartsAndEndsWithSlash(destinationSiteUrl);
			string[] array2 = siteCollectionNames;
			foreach (string text3 in array2)
			{
				if (string.Compare(destinationSiteUrl, CommonUtilities.EnsureUrlStartsAndEndsWithSlash(text3), StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag2 = true;
					destinationSiteUrl = (string.IsNullOrEmpty(text3) ? "/" : text3);
					break;
				}
			}
			if (!flag2)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterDestinationSPSiteErrorMessage"), new object[2] { DestinationSPSite, text2 }));
			}
		}
		catch (WebException ex)
		{
			throw new ArgumentException(ex.Message);
		}
		catch (SoapException ex2)
		{
			throw new ArgumentException(ex2.Message);
		}
	}

	protected override ContentDeploymentPath CreateDataObject()
	{
		ContentDeploymentPath contentDeploymentPath = null;
		ContentDeploymentPathCollection allPaths = ContentDeploymentPath.GetAllPaths();
		contentDeploymentPath = allPaths.Add();
		updateDataObject(contentDeploymentPath);
		return contentDeploymentPath;
	}

	private void updateDataObject(ContentDeploymentPath path)
	{
		//IL_0097: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (Name != null)
		{
			path.Name = Name;
		}
		if (Description != null)
		{
			path.Description = Description;
		}
		path.IncludeSecurity = (SPIncludeSecurity)2;
		if (((SPCmdlet)this).Fields.Contains("DeploySecurityInformation"))
		{
			path.IncludeSecurity = DeploySecurityInformation;
		}
		path.KeepTemporaryFiles = TemporaryFilesOption.Never;
		if (((SPCmdlet)this).Fields.Contains("KeepTemporaryFilesOptions"))
		{
			path.KeepTemporaryFiles = KeepTemporaryFilesOptions;
		}
		updateBooleanParameter(path);
		updateAuthentication(path);
		updateSource(path);
		updateDestination(path);
		try
		{
			path.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)path);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private void updateBooleanParameter(ContentDeploymentPath path)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		path.IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)2;
		if (((SPCmdlet)this).Fields.Contains("DeployUserNamesEnabled"))
		{
			SwitchParameter deployUserNamesEnabled = DeployUserNamesEnabled;
			if (!((SwitchParameter)(ref deployUserNamesEnabled)).IsPresent)
			{
				path.IncludeUserInfoDateTime = (SPImportUserInfoDateTimeOption)1;
			}
		}
		path.EnableEventReceivers = true;
		if (((SPCmdlet)this).Fields.Contains("EventReceiversEnabled"))
		{
			SwitchParameter eventReceiversEnabled = EventReceiversEnabled;
			path.EnableEventReceivers = ((SwitchParameter)(ref eventReceiversEnabled)).IsPresent;
		}
		path.EnableCompression = true;
		if (((SPCmdlet)this).Fields.Contains("CompressionEnabled"))
		{
			SwitchParameter compressionEnabled = CompressionEnabled;
			path.EnableCompression = ((SwitchParameter)(ref compressionEnabled)).IsPresent;
		}
		path.IsPathEnabled = true;
		if (((SPCmdlet)this).Fields.Contains("PathEnabled"))
		{
			SwitchParameter pathEnabled = PathEnabled;
			path.IsPathEnabled = ((SwitchParameter)(ref pathEnabled)).IsPresent;
		}
	}

	private void updateAuthentication(ContentDeploymentPath path)
	{
		path.AuthenticationType = authenticationType;
		path.UserId = pathUserId;
		path.Password = pathPassWord;
	}

	private void updateSource(ContentDeploymentPath path)
	{
		path.SourceServerUri = sourceWebApplicationUri;
		path.SourceSiteCollection = sourceSiteUrl;
	}

	private void updateDestination(ContentDeploymentPath path)
	{
		path.DestinationAdminServerUri = DestinationCentralAdministrationURL;
		path.DestinationServerUri = DestinationSPWebApplication;
		path.DestinationSiteCollection = destinationSiteUrl;
	}
}
