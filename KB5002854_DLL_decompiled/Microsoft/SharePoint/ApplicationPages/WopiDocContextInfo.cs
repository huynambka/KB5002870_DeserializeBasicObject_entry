using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public class WopiDocContextInfo
{
	private static Guid WopiDocFixDiagnosticsJsonKillSwitch = new Guid("7EEF1938-3CB2-418A-94A3-2C817CB23A7E");

	private string _hostName;

	private string _sessionId;

	private string _userId;

	private string _webAppUrl;

	private string _fileName;

	private string _fileGetUrl;

	private long _fileSize;

	private bool _readOnly;

	private bool _irmEnabled;

	private int _bundleInfoMajorVersion;

	private string _bundleInfoUrl;

	private double _lastModified;

	private double _serverStartTime;

	private double _serverCompleteTime;

	private string _docUniqueId;

	private string _cTag;

	private string _eTag;

	private string _origin;

	private double _clickTime;

	private string _slrid;

	private bool _openWacInPlace;

	private string _hostGeo;

	private string _predictedOfficeAppEndPoint;

	private string _preseededSessionKey;

	private bool _fixDiagnosticsJson;

	private bool _RumOneUpdate;

	private bool _viewOnly;

	private bool _delayLoadResources;

	private bool _docAspxSingleFlush;

	private bool _unifiedAppEnabled;

	private string _unifiedAppExperiment;

	private bool _unifiedAppAAExperiment;

	private static Guid RumOneUpdateKillSwitch = new Guid("5CE4D9E6-505F-4B5A-A563-2843C9A65670");

	private static Guid DelayLoadResourcesKillSwitch = new Guid("6D79CA6A-932E-4679-9B93-C7BD14B2C055");

	private static readonly Guid CheckViewOnlyKillSwitch = new Guid("4e70a1f7-45ee-47b5-b9b8-58d0bb2e9567");

	private static readonly Guid CheckViewOnlyKillSwitch2 = new Guid("f0772748-a7c8-48dd-8cd5-933d96bcf7ee");

	public string HostName => _hostName;

	public string SessionId => _sessionId;

	public string UserId => _userId;

	public string WebAppUrl => _webAppUrl;

	public string FileName => _fileName;

	public long FileSize => _fileSize;

	public string FileGetUrl
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null && !local.ServerDebugFlags.Contains(53010))
			{
				return string.Empty;
			}
			return _fileGetUrl;
		}
	}

	public int BundleMajorVersion => _bundleInfoMajorVersion;

	public string BundleUrl => _bundleInfoUrl;

	public bool ReadOnly => _readOnly;

	public bool IrmEnabled => _irmEnabled;

	public double LastModified => _lastModified;

	public double ServerStartTime => _serverStartTime;

	public double ServerCompleteTime
	{
		get
		{
			return _serverCompleteTime;
		}
		set
		{
			_serverCompleteTime = value;
		}
	}

	public string DocUniqueId => _docUniqueId;

	public string CTag => _cTag;

	public string ETag => _eTag;

	public bool RumOneUpdate => _RumOneUpdate;

	public bool OpenWacInPlace => _openWacInPlace;

	public bool ViewOnly => _viewOnly;

	public bool IsUnifiedAppEnabled => _unifiedAppEnabled;

	public bool DelayLoadResources => _delayLoadResources;

	public bool DocAspxSingleFlush => _docAspxSingleFlush;

	public bool FixDiagnosticsJson => _fixDiagnosticsJson;

	public string Origin => _origin;

	public string Slrid => _slrid;

	public string UnifiedAppExperiment => _unifiedAppExperiment;

	public bool UnifiedAppAAExperiment => _unifiedAppAAExperiment;

	public double ClickTime => _clickTime;

	public string HostGeo => _hostGeo;

	public string PredictedOfficeAppEndPoint => _predictedOfficeAppEndPoint;

	public string PreseededSessionKey
	{
		get
		{
			return _preseededSessionKey;
		}
		set
		{
			_preseededSessionKey = value;
		}
	}

	public static double ToClientTime(DateTime utcTime)
	{
		DateTime dateTime = new DateTime(1970, 1, 1);
		if (!(utcTime > dateTime))
		{
			return 0.0;
		}
		return utcTime.Subtract(dateTime).TotalMilliseconds;
	}

	internal void InitWopiDocContextInfo(SPFile spFile, WopiDocHelper docHelper)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I8
		if (docHelper == null)
		{
			ULS.SendTraceTag(22688669u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)15, "WopiDocContextInfo: InitSessionInfo either helper object.");
			return;
		}
		_hostName = "SharePoint Online";
		_sessionId = removeCurlyBrace(docHelper.HtmlEncodedWOPICorrelationId);
		_webAppUrl = docHelper.WOPITarget;
		_fileGetUrl = docHelper.FileGetUrl;
		_bundleInfoUrl = docHelper.BundleGetFileFramgmentUrl;
		_clickTime = docHelper.UserClickTime;
		_origin = docHelper.Origin;
		_slrid = docHelper.SharingLinkRid;
		_bundleInfoMajorVersion = 1;
		_hostGeo = docHelper.HostGeo;
		_predictedOfficeAppEndPoint = docHelper.PredictedOfficeAppEndPoint;
		_delayLoadResources = !SPKillSwitch.IsActivated(DelayLoadResourcesKillSwitch, "11/6/2017", "Delay load script resources switch.");
		_docAspxSingleFlush = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocAspxSingleFlush);
		_openWacInPlace = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OpenWacInPlace);
		if (!SPKillSwitch.IsActivated(WopiDocFixDiagnosticsJsonKillSwitch, "10/16/2017", "Disable FixDiagnosticsJson switch."))
		{
			_fixDiagnosticsJson = true;
		}
		if (spFile != null)
		{
			_readOnly = (long)(spFile.EffectiveRawPermissions & 4) == 0;
			_userId = ((spFile.Web != null && spFile.Web.CurrentUser != null && spFile.Web.CurrentUser.UserId != null) ? spFile.Web.CurrentUser.UserId.NameId : "");
			_fileName = spFile.Name;
			_fileSize = spFile.Length;
			_irmEnabled = spFile.IsIRMed;
			_unifiedAppExperiment = SPWOPIHost.UnifiedAppTreatment((string)null, (string)null, docHelper.appName, spFile);
			string unifiedAppAAExperiment = SPWOPIHost.GetUnifiedAppAAExperiment((string)null, (string)null, docHelper.appName);
			_unifiedAppAAExperiment = unifiedAppAAExperiment == "WordMode_AA";
			_unifiedAppEnabled = SPWOPIHost.IsUnifiedAppUpsell((string)null, (string)null, docHelper.appName, false);
			if (!string.IsNullOrEmpty(_unifiedAppExperiment))
			{
				bool flag = _unifiedAppExperiment == "Treatment";
				SPUserEngagement.WriteLog("ExperimentAssignment", new Dictionary<string, object> { 
				{
					"Experiment",
					unifiedAppAAExperiment + ":" + flag
				} });
			}
			if (!SPKillSwitch.IsActivated(RumOneUpdateKillSwitch, "10/17/2017", "killswitch for Servertime to client Jscript time."))
			{
				_lastModified = ToClientTime(spFile.TimeLastModified);
				_serverStartTime = ToClientTime(SPUtility.GetRequestStartTimeUtc());
				_RumOneUpdate = true;
			}
			else
			{
				DateTime dateTime = new DateTime(1970, 1, 1);
				_lastModified = ((spFile.TimeLastModified > dateTime) ? spFile.TimeLastModified.Subtract(dateTime).TotalMilliseconds : 0.0);
			}
			_eTag = spFile.ETag;
			_cTag = spFile.ContentTag;
			_docUniqueId = ((HttpContext.Current != null && HttpContext.Current.Request != null) ? (HttpContext.Current.Request.Url.Host + "_" + spFile.SiteId.ToString() + "_" + spFile.UniqueId.ToString()) : "");
			_viewOnly = !IsCurrentUserAllowedToDownloadFile(spFile);
		}
		else
		{
			_userId = docHelper.CurrentUserId;
		}
	}

	private string removeCurlyBrace(string sessionGuid)
	{
		int num = sessionGuid.IndexOf("{");
		if (num != -1)
		{
			int num2 = sessionGuid.IndexOf("}");
			return sessionGuid.Substring(num + 1, num2 - num - 1);
		}
		return sessionGuid;
	}

	private static bool IsCurrentUserAllowedToDownloadFile(SPFile file)
	{
		return true;
	}
}
