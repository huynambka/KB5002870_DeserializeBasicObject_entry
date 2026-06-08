using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Office.ServiceInfrastructure.Runtime;

namespace Microsoft.Office.Web.Common;

public static class CrlHelper
{
	private const LogCategory LogCategory = (LogCategory)410;

	private static readonly HashSet<Uri> _pendingBackgroundUpdates = new HashSet<Uri>();

	public static bool EnsureFreshCrl(X509Certificate2 cert)
	{
		if (cert == null)
		{
			throw new ArgumentNullException("cert");
		}
		Uri crlLocation = NativeCrlHelper.GetCrlLocation(cert);
		if (crlLocation == null)
		{
			Log.TraceTag(17385037u, (LogCategory)410, Log.Level.Info, "Certificate issued to '{0}' by '{1}' has no CRL", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: false), cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true));
			return true;
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime lastCrlUpdateTime = NativeCrlHelper.GetLastCrlUpdateTime(cert);
		TimeSpan currentValue = RuntimeSettings.Instance.CrlHelperSoftExpiry.CurrentValue;
		TimeSpan currentValue2 = RuntimeSettings.Instance.CrlHelperHardExpiry.CurrentValue;
		if (lastCrlUpdateTime < utcNow - currentValue2)
		{
			Log.TraceTag(17385038u, (LogCategory)410, Log.Level.Warning, "CRL from CA {0} has exceeded hard expiry duration {1}, performing synchronous update", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true), currentValue2);
			return NativeCrlHelper.RefreshCrl(cert, utcNow - currentValue2);
		}
		if (lastCrlUpdateTime < utcNow - currentValue)
		{
			lock (_pendingBackgroundUpdates)
			{
				if (_pendingBackgroundUpdates.Contains(crlLocation))
				{
					Log.TraceTag(17385039u, (LogCategory)410, Log.Level.Verbose, "Background update for CA {0} already in progress, taking no action", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true));
				}
				else
				{
					Log.TraceTag(17385040u, (LogCategory)410, Log.Level.Info, "CRL from CA {0} has exceeded soft expiry duration {1}, updating in the background", cert.GetNameInfo(X509NameType.SimpleName, forIssuer: true), currentValue);
					_pendingBackgroundUpdates.Add(crlLocation);
					ThreadPool.QueueUserWorkItem(RefreshCrlCallback, cert);
				}
			}
		}
		return true;
	}

	private static void RefreshCrlCallback(object state)
	{
		if (!(state is X509Certificate2 cert))
		{
			return;
		}
		NativeCrlHelper.RefreshCrl(cert);
		Uri crlLocation = NativeCrlHelper.GetCrlLocation(cert);
		lock (_pendingBackgroundUpdates)
		{
			_pendingBackgroundUpdates.Remove(crlLocation);
		}
	}
}
