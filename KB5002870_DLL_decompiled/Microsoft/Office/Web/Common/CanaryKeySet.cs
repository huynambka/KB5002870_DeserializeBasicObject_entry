using System;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public class CanaryKeySet
{
	private readonly byte[] _currentKey;

	private readonly byte[] _previousKey;

	private readonly byte[] _futureKey;

	private static readonly string[] KeySetSeparators = new string[1] { ";;" };

	public CanaryKeySet(string keySetSettingName)
	{
		string clusterSpecificValue = Config.GetClusterSpecificValue<string>(keySetSettingName, null);
		if (clusterSpecificValue == null)
		{
			Log.TraceTag(4469584u, (LogCategory)686, Log.Level.Error, "Setting {0} is not configured", keySetSettingName);
			throw new BadCanaryConfigurationException();
		}
		string[] array = clusterSpecificValue.Split(KeySetSeparators, StringSplitOptions.None);
		if (array.Length != 3)
		{
			Log.TraceTag(4469585u, (LogCategory)686, Log.Level.Error, "{0} invalid: did not contain exactly 3 keys. Actual number of keys: {1}", keySetSettingName, array.Length);
			throw new BadCanaryConfigurationException();
		}
		try
		{
			_currentKey = Convert.FromBase64String(array[0]);
			_previousKey = Convert.FromBase64String(array[1]);
			_futureKey = Convert.FromBase64String(array[2]);
		}
		catch (FormatException exception)
		{
			ExceptionReporting.ReportExceptionTag(4469586u, (LogCategory)686, exception, "Exception while parsing {0}", keySetSettingName);
			throw new BadCanaryConfigurationException();
		}
		if (_currentKey == null || _previousKey == null || _futureKey == null)
		{
			Log.TraceTag(4469587u, (LogCategory)686, Log.Level.Error, "Could not read key set from setting {0}: one or more keys were null", keySetSettingName);
			throw new BadCanaryConfigurationException();
		}
	}

	public string Generate(IBaseUser user)
	{
		return Canary.Generate(user, DateTime.UtcNow, _currentKey);
	}

	public bool IsValid(string browserCanary, IBaseUser user)
	{
		bool renew;
		return Canary.IsValidWithTimeCheck(browserCanary, user, out renew, _currentKey, _previousKey, _futureKey);
	}

	public bool ValidateAndRenew(string browserCanary, IBaseUser user, out string newCanary)
	{
		newCanary = null;
		if (string.IsNullOrWhiteSpace(browserCanary))
		{
			return false;
		}
		if (!Canary.IsValidWithTimeCheck(browserCanary, user, out var renew, _currentKey, _previousKey, _futureKey))
		{
			return false;
		}
		if (renew)
		{
			newCanary = Generate(user);
		}
		return true;
	}
}
