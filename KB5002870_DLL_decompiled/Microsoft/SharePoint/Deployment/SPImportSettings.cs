using System;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlType("ImportSettings")]
public sealed class SPImportSettings : SPDeploymentSettings
{
	private string m_webUrl;

	private bool m_retainObjectIdentity;

	private bool m_ignoreWebParts;

	private SPUpdateVersions m_updateVersions = SPUpdateVersions.Append;

	private SPImportUserInfoDateTimeOption m_userOption;

	private SPIncludeUserCustomAction m_includeUserCustomAction = SPIncludeUserCustomAction.All;

	private bool m_suppressAfterEvents;

	private bool m_activateSolutions;

	private bool m_skipContentTypeMetaDataNameUpdate;

	private bool m_isTrusted;

	private bool m_useConstrainedXSDValidation;

	private bool m_useSecurityMappingDirectly;

	private bool m_preserveVersionHistory = true;

	[XmlAttribute(AttributeName = "WebId")]
	public new Guid WebId
	{
		get
		{
			return base.WebId;
		}
		set
		{
			base.WebId = value;
		}
	}

	[XmlAttribute(AttributeName = "WebUrl", DataType = "string")]
	public string WebUrl
	{
		get
		{
			return m_webUrl;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				if (value.StartsWith("http"))
				{
					value = SPUtilityInternal.GetServerRelUrlFromFullUrl(value);
				}
				if (!value.EndsWith("/"))
				{
					value += "/";
				}
				if (!SPUtility.StsStartsWith(value, "/"))
				{
					value = "/" + value;
				}
			}
			m_webUrl = value;
		}
	}

	[XmlAttribute(AttributeName = "RetainObjectIdentity")]
	public bool RetainObjectIdentity
	{
		get
		{
			return m_retainObjectIdentity;
		}
		set
		{
			m_retainObjectIdentity = value;
		}
	}

	public SPIncludeUserCustomAction IncludeUserCustomAction
	{
		get
		{
			return m_includeUserCustomAction;
		}
		set
		{
			m_includeUserCustomAction = value;
		}
	}

	[XmlAttribute(AttributeName = "IgnoreWebParts")]
	public bool IgnoreWebParts
	{
		get
		{
			return m_ignoreWebParts;
		}
		set
		{
			m_ignoreWebParts = value;
		}
	}

	[XmlAttribute(AttributeName = "UpdateVersions")]
	public SPUpdateVersions UpdateVersions
	{
		get
		{
			return m_updateVersions;
		}
		set
		{
			m_updateVersions = value;
		}
	}

	[XmlAttribute(AttributeName = "UserInfoDateTime")]
	public SPImportUserInfoDateTimeOption UserInfoDateTime
	{
		get
		{
			return m_userOption;
		}
		set
		{
			m_userOption = value;
		}
	}

	[XmlAttribute(AttributeName = "SuppressAfterEvents")]
	public bool SuppressAfterEvents
	{
		get
		{
			return m_suppressAfterEvents;
		}
		set
		{
			m_suppressAfterEvents = value;
		}
	}

	[XmlAttribute(AttributeName = "ActivateSolutions")]
	public bool ActivateSolutions
	{
		get
		{
			return m_activateSolutions;
		}
		set
		{
			m_activateSolutions = value;
		}
	}

	[XmlAttribute(AttributeName = "SkipContentTypeMetaDataNameUpdate")]
	public bool SkipContentTypeMetaDataNameUpdate
	{
		get
		{
			return m_skipContentTypeMetaDataNameUpdate;
		}
		set
		{
			m_skipContentTypeMetaDataNameUpdate = value;
		}
	}

	internal bool PreserveVersionHistory
	{
		get
		{
			return m_preserveVersionHistory;
		}
		set
		{
			m_preserveVersionHistory = value;
		}
	}

	internal bool IsTrusted => m_isTrusted;

	internal bool UseConstrainedXSDValidation
	{
		get
		{
			return m_useConstrainedXSDValidation;
		}
		set
		{
			m_useConstrainedXSDValidation = value;
		}
	}

	internal bool UseSecurityMappingDirectly
	{
		get
		{
			return m_useSecurityMappingDirectly;
		}
		set
		{
			m_useSecurityMappingDirectly = value;
		}
	}

	[XmlAttribute(AttributeName = "PreserveDeletedUserMetadataReferences")]
	public bool PreserveDeletedUserMetadataReferences { get; set; }

	internal Uri DestinationUri { get; set; }

	internal SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }

	public SPImportSettings()
	{
		InitTrusted();
	}

	public SPImportSettings(Uri sourceSiteUrl, string dataFileLocation, string baseDataFileName)
		: base(sourceSiteUrl, dataFileLocation, fileCompression: true, baseDataFileName)
	{
		InitTrusted();
	}

	public SPImportSettings(Uri sourceSiteUrl, string dataFileLocation)
		: base(sourceSiteUrl, dataFileLocation, fileCompression: false, null)
	{
		InitTrusted();
	}

	private void InitTrusted()
	{
		m_isTrusted = SPFarm.Local.CurrentUserIsAdministrator(allowContentApplicationAccess: true);
	}

	internal bool Validate(SPExportSettings exportSettings)
	{
		bool flag = false;
		string text = null;
		if (base.WarnOnUsingLastMajor && exportSettings.IncludeVersions == SPIncludeVersions.LastMajor)
		{
			flag = true;
			text = SPResource.GetString("ExportingOnlyLastMajor");
			base.Logger.Log(DeploymentLogSeverity.Warning, text);
		}
		if (exportSettings.IncludeSecurity < base.IncludeSecurity)
		{
			flag = true;
			text = SPResource.GetString("SecuritySettingDifferentOnImport", base.IncludeSecurity.ToString(), exportSettings.IncludeSecurity.ToString());
			base.Logger.Log(DeploymentLogSeverity.Warning, text);
			base.IncludeSecurity = exportSettings.IncludeSecurity;
		}
		if (base.IncludeSecurity == SPIncludeSecurity.All && UserInfoDateTime != SPImportUserInfoDateTimeOption.ImportAll)
		{
			flag = true;
			text = SPResource.GetString("UserSettingDifferentOnImport");
			base.Logger.Log(DeploymentLogSeverity.Warning, text);
		}
		if (flag && base.HaltOnWarning)
		{
			throw new SPException(text);
		}
		return true;
	}
}
