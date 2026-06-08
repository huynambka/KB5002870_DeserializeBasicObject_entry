using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class FormsServiceWrapper
{
	private static readonly FormsServiceWrapper _localInstance = new FormsServiceWrapper();

	private int _defaultDataConnectionTimeout;

	private int _maxDataConnectionTimeout;

	private int _maxDataConnectionResponseSize;

	private bool _dataRequireSsl;

	private bool _dataAllowEmbeddedSql;

	private bool _dataAllowUdcAuth;

	private bool _dataAllowIWCrossDomain;

	private int _sessionStateSize;

	private int _postbacksPerSessionThreshold;

	private int _actionsPerPostback;

	private int _activeSessionsTimeout;

	private bool _allowViewState;

	private int _maxViewStateSize;

	private int _cachedBrowserStreams;

	private long _maxDataConnectionRoundTrip;

	private long _maxDataFormLoadTime;

	private Dictionary<string, string> _digitalSignatureActiveXVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	internal int DefaultDataConnectionTimeout => _defaultDataConnectionTimeout;

	internal int MaxDataConnectionTimeout => _maxDataConnectionTimeout;

	internal int MaxDataConnectionResponseSize => _maxDataConnectionResponseSize;

	internal long MaxDataConnectionRoundTrip => _maxDataConnectionRoundTrip;

	internal long MaxFormLoadTime => _maxDataFormLoadTime;

	internal bool RequireSslForDataConnections => _dataRequireSsl;

	internal bool AllowEmbeddedSqlForDataConnections => _dataAllowEmbeddedSql;

	internal bool AllowUdcAuthenticationForDataConnections => _dataAllowUdcAuth;

	internal bool AllowUserFormCrossDomainDataConnections => _dataAllowIWCrossDomain;

	internal FormsServiceHelper.PreferredBrowser CachedBrowserStreams => (FormsServiceHelper.PreferredBrowser)_cachedBrowserStreams;

	internal int MaxSizeOfUserFormState => _sessionStateSize;

	internal int MaxPostbacksPerSession => _postbacksPerSessionThreshold;

	internal int MaxUserActionsPerPostback => _actionsPerPostback;

	internal int ActiveSessionsTimeout => _activeSessionsTimeout;

	internal bool AllowViewState => _allowViewState;

	internal int ViewStateThreshold => _maxViewStateSize;

	internal Dictionary<string, string> DigitalSignatureActiveXVersions => _digitalSignatureActiveXVersions;

	private FormsServiceWrapper()
	{
	}

	internal static FormsServiceWrapper GetLocal()
	{
		return _localInstance;
	}

	internal void DeserializeFromBinaryReader(EnhancedBinaryReader reader)
	{
		_defaultDataConnectionTimeout = reader.ReadInt32();
		_maxDataConnectionTimeout = reader.ReadInt32();
		_maxDataConnectionResponseSize = reader.ReadInt32();
		_dataRequireSsl = reader.ReadBoolean();
		_dataAllowEmbeddedSql = reader.ReadBoolean();
		_dataAllowUdcAuth = reader.ReadBoolean();
		_dataAllowIWCrossDomain = reader.ReadBoolean();
		_sessionStateSize = reader.ReadInt32();
		_postbacksPerSessionThreshold = reader.ReadInt32();
		_actionsPerPostback = reader.ReadInt32();
		_activeSessionsTimeout = reader.ReadInt32();
		_allowViewState = reader.ReadBoolean();
		_maxViewStateSize = reader.ReadInt32();
		_cachedBrowserStreams = reader.ReadInt32();
		_maxDataConnectionRoundTrip = reader.ReadInt64();
		_maxDataFormLoadTime = reader.ReadInt64();
		_digitalSignatureActiveXVersions.Clear();
		reader.ReadMap(_digitalSignatureActiveXVersions);
	}

	internal static void Serialize(EnhancedBinaryWriter writer)
	{
		FormsService local = FormsService.GetLocal();
		local.SerializeForPTCWrapper(writer);
	}
}
