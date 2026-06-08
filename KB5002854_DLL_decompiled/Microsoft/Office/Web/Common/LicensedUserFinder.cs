using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class LicensedUserFinder : ILicensedUserFinder
{
	private readonly HttpContextBase _context;

	private readonly BaseDocument _baseDoc;

	private readonly IMainStorage _mainStorage;

	private readonly IEnumerable<AuthenticatorInfo> _authenticators;

	private readonly AuthenticatorInfo _fallbackAuthenticator;

	public LicensedUserFinder(HttpContextBase context, BaseDocument baseDoc, IMainStorage mainStorage)
		: this(context, baseDoc, mainStorage, GetDefaultAuthenticators(), GetDefaultFallbackAuthenticator())
	{
	}

	public LicensedUserFinder(HttpContextBase context, BaseDocument baseDoc, IMainStorage mainStorage, IEnumerable<AuthenticatorInfo> authenticators, AuthenticatorInfo fallbackAuthenticator)
	{
		_context = context;
		_baseDoc = baseDoc;
		_mainStorage = mainStorage;
		_authenticators = authenticators;
		_fallbackAuthenticator = fallbackAuthenticator;
	}

	public LicensedUserFinderResult Run()
	{
		return MsoSpHttpUtility.ExecuteWithSoftAuthDisabled(_context, () => MsoSpHttpUtility.ExecuteWithoutWritingRpsHeaders(_context, TryGetUserWithValidLicense));
	}

	public static IEnumerable<AuthenticatorInfo> GetDefaultAuthenticators()
	{
		List<AuthenticatorInfo> list = new List<AuthenticatorInfo>();
		if (Config.GetValue("LicenseCheckForMsaAccountIsEnabled", defaultValue: true))
		{
			list.Add(AuthenticatorInfo.Msa);
		}
		return list;
	}

	public static AuthenticatorInfo GetDefaultFallbackAuthenticator()
	{
		return AuthenticatorInfo.OrgId;
	}

	private LicensedUserFinderResult TryGetUserWithValidLicense()
	{
		List<Task<LicensedUserFinderResult>> list = new List<Task<LicensedUserFinderResult>>();
		foreach (AuthenticatorInfo authenticator in _authenticators)
		{
			list.Add(Task<LicensedUserFinderResult>.Factory.StartNew(() => ExecuteLicenseValidationForAuthenticator(authenticator)));
		}
		LicensedUserFinderResult fallBackResult = new LicensedUserFinderResult();
		Task<LicensedUserFinderResult> task = null;
		if (_fallbackAuthenticator != null)
		{
			task = Task<LicensedUserFinderResult>.Factory.StartNew(() => ExecuteLicenseValidationForAuthenticator(_fallbackAuthenticator)).ContinueWith((Task<LicensedUserFinderResult> previousTask) => fallBackResult = previousTask.Result);
			list.Add(task);
		}
		while (list.Count > 0)
		{
			Task<LicensedUserFinderResult> result = Task.WhenAny(list).Result;
			LicensedUserFinderResult licensedUserFinderResult = null;
			try
			{
				licensedUserFinderResult = result.Result;
			}
			catch (AggregateException ex)
			{
				Log.TraceTag(7745925u, (LogCategory)660, Log.Level.Error, "An exception was thrown while verifying user license [{0}]", ex.Flatten());
			}
			if (licensedUserFinderResult != null && licensedUserFinderResult.IsUserLicensed)
			{
				if (result == task)
				{
					Log.TraceTag(7745926u, (LogCategory)660, Log.Level.Info, "Fallback authenticator {0} was used to return the user representation.", _fallbackAuthenticator.LoggingName);
				}
				return licensedUserFinderResult;
			}
			list.Remove(result);
		}
		return fallBackResult;
	}

	private LicensedUserFinderResult ExecuteLicenseValidationForAuthenticator(AuthenticatorInfo authenticatorInfo)
	{
		if (authenticatorInfo == null)
		{
			throw new ArgumentNullException("authenticatorInfo");
		}
		Log.TraceTag(7745927u, (LogCategory)660, Log.Level.Info, "Will try to validate user license using authenticator [{0}]", authenticatorInfo.LoggingName);
		LicensedUserFinderResult licensedUserFinderResult = new LicensedUserFinderResult
		{
			BaseUser = authenticatorInfo.Authenticator.GetBaseUserFromContext(_context.ApplicationInstance.Context)
		};
		if (licensedUserFinderResult.BaseUser != null && licensedUserFinderResult.BaseUser.IsAuthenticated)
		{
			licensedUserFinderResult.IsUserAuthenticated = true;
			if (_mainStorage.IsDocumentUserLicensed(_baseDoc, licensedUserFinderResult.BaseUser, out var licenseExpirationDateTime))
			{
				licensedUserFinderResult.IsUserLicensed = true;
				licensedUserFinderResult.LicenseExpirationDateTime = licenseExpirationDateTime;
			}
		}
		Log.TraceTag(7745928u, (LogCategory)660, Log.Level.Info, "User license validation has completed for authenticator [{0}]. Results are: IsUserAuthenticated: [{1}], IsUserLicensed: [{2}]", authenticatorInfo.LoggingName, licensedUserFinderResult.IsUserAuthenticated, licensedUserFinderResult.IsUserLicensed);
		return licensedUserFinderResult;
	}
}
