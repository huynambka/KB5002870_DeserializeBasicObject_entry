using System;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal sealed class StateKey
{
	internal const int GuidNFormatLength = 32;

	public const int StateKeyLength = 65;

	private Guid _id;

	private StateDatabase _database;

	public Guid Id => _id;

	public StateDatabase Database => _database;

	private StateKey(Guid id, StateDatabase database)
	{
		if ((SPPersistedObject)(object)database == (SPPersistedObject)null)
		{
			throw new ArgumentException("ParamNotNullOrEmpty", "database");
		}
		_id = id;
		_database = database;
	}

	public static StateKey GenerateKey()
	{
		StateServiceApplicationProxy defaultProxy = StateServiceApplicationProxy.GetDefaultProxy();
		if ((SPPersistedObject)(object)defaultProxy == (SPPersistedObject)null)
		{
			ULSEvent.eventStateServiceProxyNotFound_s.Send((HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(CommonUtility.CurrentUri.ToString())) ? CommonUtility.CurrentUri.ToString() : "<null>");
			throw new StateServiceLocalizedException();
		}
		if ((SPPersistedObject)(object)defaultProxy.GetServiceApplication() == (SPPersistedObject)null)
		{
			ULSEvent.eventStateServiceApplicationNotFound_ss.Send((((SPPersistedObject)defaultProxy).Name != null) ? ((SPPersistedObject)defaultProxy).Name : "<null>", (HttpContext.Current != null && HttpContext.Current.Request != null && !string.IsNullOrEmpty(CommonUtility.CurrentUri.ToString())) ? CommonUtility.CurrentUri.ToString() : "<null>");
			throw new StateServiceLocalizedException();
		}
		Guid id = Guid.NewGuid();
		StateDatabase loadBalancedDB = defaultProxy.GetLoadBalancedDB(id.ToString("N", CultureInfo.InvariantCulture));
		if ((SPPersistedObject)(object)loadBalancedDB == (SPPersistedObject)null)
		{
			ULSEvent.eventStateServiceDatabaseNotFound_s.Send((defaultProxy.ApplicationName != null) ? defaultProxy.ApplicationName : "<null>");
			throw new StateServiceLocalizedException();
		}
		return new StateKey(id, loadBalancedDB);
	}

	public static StateKey ParseKey(string key)
	{
		StateKey stateKey = TryParseKey(key);
		if (stateKey == null)
		{
			throw new ArgumentException("ParamNotNullOrEmpty", "key");
		}
		return stateKey;
	}

	public static StateKey TryParseKey(string key)
	{
		if (string.IsNullOrEmpty(key) || key.Length != 65 || key[32] != '_')
		{
			return null;
		}
		string g = key.Substring(0, 32);
		string g2 = key.Substring(33);
		Guid dbGuid;
		Guid id;
		try
		{
			dbGuid = new Guid(g);
			id = new Guid(g2);
		}
		catch (FormatException)
		{
			return null;
		}
		StateDatabase stateDatabase = null;
		foreach (StateServiceApplicationProxy allProxy in StateServiceApplicationProxy.GetAllProxies())
		{
			stateDatabase = allProxy.GetDatabaseForId(dbGuid);
			if ((SPPersistedObject)(object)stateDatabase != (SPPersistedObject)null)
			{
				break;
			}
		}
		if ((SPPersistedObject)(object)stateDatabase == (SPPersistedObject)null)
		{
			string text = string.Empty;
			if (HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				text = CommonUtility.CurrentUri.ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "<null>";
			}
			ULSEvent.eventStateServiceDataNotFound_ss.Send(text, dbGuid.ToString());
			return null;
		}
		return new StateKey(id, stateDatabase);
	}

	public static string SerializeKey(StateKey key)
	{
		return ((SPPersistedObject)key.Database).Id.ToString("N", CultureInfo.InvariantCulture) + "_" + key.Id.ToString("N", CultureInfo.InvariantCulture);
	}

	public override string ToString()
	{
		return SerializeKey(this);
	}

	public override bool Equals(object obj)
	{
		if (obj is StateKey)
		{
			return obj.ToString() == ToString();
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}
}
