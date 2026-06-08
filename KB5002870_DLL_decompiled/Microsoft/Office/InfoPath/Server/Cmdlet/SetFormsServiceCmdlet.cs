using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Set", "SPInfoPathFormsService", SupportsShouldProcess = true)]
internal sealed class SetFormsServiceCmdlet : SPSetCmdletBase<FormsService>
{
	private SPFormsServicePipeBind _identity;

	private string _allowUserFormBrowserEnabling;

	private string _allowUserFormBrowserRendering;

	private int? _defaultDataConnectionTimeout;

	private int? _memoryCacheSize;

	private int? _maxDataConnectionTimeout;

	private int? _maxDataConnectionResponseSize;

	private string _requireSslForDataConnections;

	private string _allowEmbeddedSqlForDataConnections;

	private string _allowUdcAuthenticationForDataConnections;

	private string _allowUserFormCrossDomainDataConnections;

	private int? _maxPostbacksPerSession;

	private int? _maxUserActionsPerPostback;

	private int? _activeSessionTimeout;

	private int? _maxSizeOfUserFormState;

	private string _allowViewState;

	private int? _viewStateThreshold;

	private int? _maxFormLoadTime;

	private int? _maxDataConnectionRoundTrip;

	[Parameter(Mandatory = false)]
	public SPFormsServicePipeBind Identity
	{
		get
		{
			if (_identity == null)
			{
				_identity = new SPFormsServicePipeBind(FormsService.GetLocal());
			}
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowUserFormBrowserEnabling
	{
		get
		{
			return _allowUserFormBrowserEnabling;
		}
		set
		{
			_allowUserFormBrowserEnabling = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowUserFormBrowserRendering
	{
		get
		{
			return _allowUserFormBrowserRendering;
		}
		set
		{
			_allowUserFormBrowserRendering = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, int.MaxValue)]
	public int? DefaultDataConnectionTimeout
	{
		get
		{
			return _defaultDataConnectionTimeout;
		}
		set
		{
			_defaultDataConnectionTimeout = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, int.MaxValue)]
	public int? MemoryCacheSize
	{
		get
		{
			return _memoryCacheSize;
		}
		set
		{
			_memoryCacheSize = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, int.MaxValue)]
	public int? MaxDataConnectionTimeout
	{
		get
		{
			return _maxDataConnectionTimeout;
		}
		set
		{
			_maxDataConnectionTimeout = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, int.MaxValue)]
	public int? MaxDataConnectionResponseSize
	{
		get
		{
			return _maxDataConnectionResponseSize;
		}
		set
		{
			_maxDataConnectionResponseSize = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string RequireSslForDataConnections
	{
		get
		{
			return _requireSslForDataConnections;
		}
		set
		{
			_requireSslForDataConnections = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowEmbeddedSqlForDataConnections
	{
		get
		{
			return _allowEmbeddedSqlForDataConnections;
		}
		set
		{
			_allowEmbeddedSqlForDataConnections = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowUdcAuthenticationForDataConnections
	{
		get
		{
			return _allowUdcAuthenticationForDataConnections;
		}
		set
		{
			_allowUdcAuthenticationForDataConnections = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowUserFormCrossDomainDataConnections
	{
		get
		{
			return _allowUserFormCrossDomainDataConnections;
		}
		set
		{
			_allowUserFormCrossDomainDataConnections = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 999999)]
	public int? MaxPostbacksPerSession
	{
		get
		{
			return _maxPostbacksPerSession;
		}
		set
		{
			_maxPostbacksPerSession = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 999999)]
	public int? MaxUserActionsPerPostback
	{
		get
		{
			return _maxUserActionsPerPostback;
		}
		set
		{
			_maxUserActionsPerPostback = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 999999)]
	public int? ActiveSessionTimeout
	{
		get
		{
			return _activeSessionTimeout;
		}
		set
		{
			_activeSessionTimeout = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 99999999)]
	public int? MaxSizeOfUserFormState
	{
		get
		{
			return _maxSizeOfUserFormState;
		}
		set
		{
			_maxSizeOfUserFormState = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string AllowViewState
	{
		get
		{
			return _allowViewState;
		}
		set
		{
			_allowViewState = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 99999999)]
	public int? ViewStateThreshold
	{
		get
		{
			return _viewStateThreshold;
		}
		set
		{
			_viewStateThreshold = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 99999999)]
	public int? MaxFormLoadTime
	{
		get
		{
			return _maxFormLoadTime;
		}
		set
		{
			_maxFormLoadTime = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 99999999)]
	public int? MaxDataConnectionRoundTrip
	{
		get
		{
			return _maxDataConnectionRoundTrip;
		}
		set
		{
			_maxDataConnectionRoundTrip = value;
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<FormsService>)Identity).Read();
		if (!((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null))
		{
			return;
		}
		if (AllowUserFormBrowserEnabling != null)
		{
			base.DataObject.AllowUserFormBrowserEnabling = Convert.ToBoolean(AllowUserFormBrowserEnabling, CultureInfo.InvariantCulture);
		}
		if (AllowUserFormBrowserRendering != null)
		{
			base.DataObject.AllowUserFormBrowserRendering = Convert.ToBoolean(AllowUserFormBrowserRendering, CultureInfo.InvariantCulture);
		}
		if (DefaultDataConnectionTimeout.HasValue)
		{
			base.DataObject.DefaultDataConnectionTimeout = DefaultDataConnectionTimeout.Value;
		}
		if (MemoryCacheSize.HasValue)
		{
			base.DataObject.MemoryCacheSize = MemoryCacheSize.Value;
		}
		if (MaxDataConnectionTimeout.HasValue)
		{
			base.DataObject.MaxDataConnectionTimeout = MaxDataConnectionTimeout.Value;
		}
		if (MaxDataConnectionResponseSize.HasValue)
		{
			base.DataObject.MaxDataConnectionResponseSize = MaxDataConnectionResponseSize.Value;
		}
		if (RequireSslForDataConnections != null)
		{
			base.DataObject.RequireSslForDataConnections = Convert.ToBoolean(RequireSslForDataConnections, CultureInfo.InvariantCulture);
		}
		if (AllowEmbeddedSqlForDataConnections != null)
		{
			base.DataObject.AllowEmbeddedSqlForDataConnections = Convert.ToBoolean(AllowEmbeddedSqlForDataConnections, CultureInfo.InvariantCulture);
		}
		if (AllowUdcAuthenticationForDataConnections != null)
		{
			base.DataObject.AllowUdcAuthenticationForDataConnections = Convert.ToBoolean(AllowUdcAuthenticationForDataConnections, CultureInfo.InvariantCulture);
		}
		if (AllowUserFormCrossDomainDataConnections != null)
		{
			base.DataObject.AllowUserFormCrossDomainDataConnections = Convert.ToBoolean(AllowUserFormCrossDomainDataConnections, CultureInfo.InvariantCulture);
		}
		if (MaxPostbacksPerSession.HasValue)
		{
			base.DataObject.MaxPostbacksPerSession = MaxPostbacksPerSession.Value;
		}
		if (MaxUserActionsPerPostback.HasValue)
		{
			base.DataObject.MaxUserActionsPerPostback = MaxUserActionsPerPostback.Value;
		}
		if (ActiveSessionTimeout.HasValue)
		{
			base.DataObject.ActiveSessionsTimeout = ActiveSessionTimeout.Value;
		}
		if (MaxSizeOfUserFormState.HasValue)
		{
			base.DataObject.MaxSizeOfUserFormState = MaxSizeOfUserFormState.Value;
		}
		if (AllowViewState != null)
		{
			base.DataObject.AllowViewState = Convert.ToBoolean(AllowViewState, CultureInfo.InvariantCulture);
		}
		if (ViewStateThreshold.HasValue)
		{
			if (!base.DataObject.AllowViewState)
			{
				throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ViewStateThresholdCannotBeSet));
			}
			base.DataObject.ViewStateThreshold = ViewStateThreshold.Value;
		}
		if (MaxDataConnectionRoundTrip.HasValue)
		{
			base.DataObject.MaxDataConnectionRoundTrip = MaxDataConnectionRoundTrip.Value;
		}
		if (MaxFormLoadTime.HasValue)
		{
			base.DataObject.MaxFormLoadTime = MaxFormLoadTime.Value;
		}
		((SPPersistedObject)base.DataObject).Update();
	}
}
