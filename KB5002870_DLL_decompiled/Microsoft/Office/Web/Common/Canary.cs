using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.ServiceInfrastructure.Runtime.Util;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common;

public static class Canary
{
	private static TimeSpan _validCanaryTimeSpan = new TimeSpan(0, 22, 0);

	private static TimeSpan _validCanaryLongTimeSpan = new TimeSpan(8, 0, 0);

	private static TimeSpan _renewalPeriod = new TimeSpan(0, 4, 0);

	private static DateTime _canaryLastLoaded = DateTime.MinValue;

	private static int _canaryReloadTimeInMinutes = 5;

	private static readonly object _lockObject = new object();

	private static string _canarySiteKey = string.Empty;

	private static string _sharedClusterCertificateSettingName = "SharedClusterCertificate";

	public static readonly string HeaderName = "X-Key";

	public static readonly string NewValueHeaderName = "X-NewKey";

	public static readonly string QueryParamName = "ckey";

	public static readonly string SiteKeySettingName = "CANARYSITEKEY";

	internal static DateTime RetrieveDateTime(string browserCanary)
	{
		if (string.IsNullOrEmpty(browserCanary))
		{
			throw new InvalidCanaryException();
		}
		int num = browserCanary.LastIndexOf(',');
		checked
		{
			if (num < 0 || num >= browserCanary.Length - 1)
			{
				throw new InvalidCanaryException();
			}
			if (!long.TryParse(browserCanary.Substring(num + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				throw new InvalidCanaryException();
			}
			try
			{
				return new DateTime(result);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new InvalidCanaryException();
			}
		}
	}

	private static byte[] RetrieveSiteKey()
	{
		if (!TryGetSiteKeyString(out var siteKeyAsString))
		{
			Log.TraceTag(4466572u, (LogCategory)686, Log.Level.Error, "Null siteKey; canaries are invalid");
			throw new BadCanaryConfigurationException();
		}
		Log.ShipAssertTag(4466573u, (LogCategory)686, siteKeyAsString != "Value calculated later", "Insecure canary siteKey: there's no secret being used and it's just the placeholder value!");
		return Encoding.UTF8.GetBytes(siteKeyAsString);
	}

	internal static string Generate(IBaseUser user, DateTime time, byte[] siteKey)
	{
		string text = time.Ticks.ToString(CultureInfo.InvariantCulture);
		string text2 = ((user == null || string.IsNullOrEmpty(user.UserString)) ? "anonymous" : user.UserString);
		byte[] bytes = Encoding.UTF8.GetBytes(text2 + "|" + text);
		using HMACSHA256 hMACSHA = new HMACSHA256(siteKey);
		byte[] inArray = hMACSHA.ComputeHash(bytes);
		string text3 = Convert.ToBase64String(inArray) + "," + text;
		Log.TraceTag(4466577u, (LogCategory)686, Log.Level.Verbose, "Generating canary '{0}' for user '{1}'", text3, (user == null || string.IsNullOrEmpty(user.UserString)) ? "[null]" : user.LogString);
		return text3;
	}

	private static bool IsValidNoTimeCheck(string browserCanary, DateTime canaryTime, IBaseUser browserUser, out bool renew, byte[] currentKey, byte[] previousKey, byte[] futureKey)
	{
		renew = false;
		if (OsiHttpUtility.CryptSafeEquals(browserCanary, Generate(browserUser, canaryTime, currentKey)))
		{
			return true;
		}
		if (futureKey != null && OsiHttpUtility.CryptSafeEquals(browserCanary, Generate(browserUser, canaryTime, futureKey)))
		{
			return true;
		}
		if (previousKey != null && OsiHttpUtility.CryptSafeEquals(browserCanary, Generate(browserUser, canaryTime, previousKey)))
		{
			renew = true;
			return true;
		}
		return false;
	}

	internal static bool IsValidWithTimeCheck(string browserCanary, IBaseUser browserUser, out bool renew, byte[] currentKey, byte[] previousKey = null, byte[] futureKey = null, bool useLongTimeSpan = false)
	{
		renew = false;
		DateTime canaryTime;
		try
		{
			canaryTime = RetrieveDateTime(browserCanary);
		}
		catch (InvalidCanaryException)
		{
			return false;
		}
		bool result = IsValidNoTimeCheck(browserCanary, canaryTime, browserUser, out renew, currentKey, previousKey, futureKey) && DateTime.UtcNow < canaryTime.Add(useLongTimeSpan ? _validCanaryLongTimeSpan : _validCanaryTimeSpan);
		renew = renew || DateTime.UtcNow > canaryTime.Add(_validCanaryTimeSpan).Subtract(_renewalPeriod);
		return result;
	}

	public static string Generate(IBaseUser user)
	{
		return Generate(user, DateTime.UtcNow, RetrieveSiteKey());
	}

	public static string Generate()
	{
		return Generate(IdentityEnvironment.UserAdapter.GetBaseUser());
	}

	public static bool TryGetSiteKeyString(out string siteKeyAsString)
	{
		_canarySiteKey = Config.GetClusterSpecificValue<string>(SiteKeySettingName, null) ?? Config.GetValue<string>(SiteKeySettingName, null) ?? _canarySiteKey;
		Log.TraceTag(6419793u, (LogCategory)389, Log.Level.Verbose, "Retrieved CanarySiteKey from Config Store is found NullOrEmpty:{0}", string.IsNullOrEmpty(_canarySiteKey));
		if (_canaryLastLoaded.AddMinutes(_canaryReloadTimeInMinutes).CompareTo(DateTime.Now) < 0 && string.IsNullOrEmpty(_canarySiteKey))
		{
			lock (_lockObject)
			{
				if (_canaryLastLoaded.AddMinutes(_canaryReloadTimeInMinutes).CompareTo(DateTime.Now) < 0)
				{
					try
					{
						Log.TraceTag(6419794u, (LogCategory)389, Log.Level.Verbose, "Fetching setting from cert store");
						X509Certificate2 certificate = CertificateManager.GetCertificate(_sharedClusterCertificateSettingName);
						if (certificate != null)
						{
							string publicKeyString = certificate.GetPublicKeyString();
							using SHA256 sHA = new SHA256CryptoServiceProvider();
							byte[] bytes = Encoding.UTF8.GetBytes(publicKeyString);
							byte[] inArray = sHA.ComputeHash(bytes);
							_canarySiteKey = Convert.ToBase64String(inArray);
						}
						else
						{
							Log.TraceTag(6412352u, (LogCategory)389, Log.Level.Warning, "Couldn't retrive X509Certificate for Certificate Setting: {0}", _sharedClusterCertificateSettingName);
						}
					}
					catch (CryptographicException ex)
					{
						Log.TraceTag(6412353u, (LogCategory)389, Log.Level.Error, "Couldn't create an X509Certificate for canary sitekey: {0}", ex);
					}
					_canaryLastLoaded = DateTime.Now;
				}
			}
		}
		siteKeyAsString = _canarySiteKey;
		return !string.IsNullOrEmpty(_canarySiteKey);
	}

	public static bool IsValid(string browserCanary, IBaseUser browserUser)
	{
		bool renew;
		return IsValidWithTimeCheck(browserCanary, browserUser, out renew, RetrieveSiteKey());
	}

	public static bool IsValidWithLongTimeSpan(string browserCanary, IBaseUser browserUser)
	{
		bool renew;
		return IsValidWithTimeCheck(browserCanary, browserUser, out renew, RetrieveSiteKey(), null, null, useLongTimeSpan: true);
	}

	public static void ValidateAndRenew(HttpContext context, IBaseUser browserUser)
	{
		string newCanary = null;
		if (context != null)
		{
			string text = context.Request.Headers[HeaderName];
			if (string.IsNullOrEmpty(text))
			{
				text = context.Request.QueryString[QueryParamName];
			}
			ValidateAndRenew(text, browserUser, out newCanary);
			if (!string.IsNullOrEmpty(newCanary))
			{
				context.Response.Headers[NewValueHeaderName] = newCanary;
			}
		}
	}

	public static void ValidateAndRenew(string browserCanary, IBaseUser browserUser, out string newCanary)
	{
		if (string.IsNullOrEmpty(browserCanary))
		{
			throw new InvalidCanaryException();
		}
		if (!IsValidWithTimeCheck(browserCanary, browserUser, out var renew, RetrieveSiteKey()))
		{
			throw new InvalidCanaryException();
		}
		newCanary = null;
		if (renew)
		{
			newCanary = Generate(browserUser);
		}
	}
}
