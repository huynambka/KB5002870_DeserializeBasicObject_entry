using System;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPIdleSessionSignOutSettings
{
	private const long warnAfterMinimum = 1L;

	private const long signOutAfterMinimum = 2L;

	private string _serialized;

	private string _delimiter = ",";

	internal bool Enabled { get; private set; }

	internal long WarnAfter { get; private set; }

	internal long SignOutAfter { get; private set; }

	internal SPIdleSessionSignOutSettings(string serialized)
	{
		bool flag = false;
		try
		{
			string[] array = serialized.Split(new string[1] { _delimiter }, 3, StringSplitOptions.None);
			if (array.Length <= 0)
			{
				ULS.SendTraceTag(21762458u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}'.", serialized);
			}
			else if (!(Enabled = bool.Parse(array[0])))
			{
				ULS.SendTraceTag(21762459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initialize SPBaseIdleSessionSignOutSettings object from serialized string. Enabled:'{0}'.", array[0]);
				flag = true;
			}
			else if (array.Length == 3)
			{
				WarnAfter = long.Parse(array[1]);
				SignOutAfter = long.Parse(array[2]);
				ULS.SendTraceTag(21762460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Initialize SPBaseIdleSessionSignOutSettings object from serialized string. Enabled:'{0}', WarnAfter: '{1}', SignOutAfter: '{2}'.", array[0], array[1], array[2]);
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(21762461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}'.", serialized);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21762462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to initialize SPBaseIdleSessionSignOutSettings object from serialized string. Value: '{0}', Exception: '{1}'.", serialized, ex);
		}
		if (!flag)
		{
			Enabled = false;
			WarnAfter = 0L;
			SignOutAfter = 0L;
		}
	}

	internal SPIdleSessionSignOutSettings(bool enabled, long warnAfter, long signOutAfter)
	{
		Enabled = enabled;
		if (Enabled)
		{
			WarnAfter = warnAfter;
			SignOutAfter = signOutAfter;
		}
	}

	internal virtual void Set(bool enabled, long warnAfter = 0L, long signOutAfter = 0L)
	{
		Enabled = enabled;
		if (Enabled)
		{
			WarnAfter = warnAfter;
			SignOutAfter = signOutAfter;
		}
		_serialized = null;
	}

	internal string Serialize()
	{
		if (string.IsNullOrEmpty(_serialized))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Enabled.ToString());
			if (Enabled)
			{
				stringBuilder.Append(_delimiter).Append(WarnAfter).Append(_delimiter);
				stringBuilder.Append(SignOutAfter);
			}
			_serialized = stringBuilder.ToString();
			ULS.SendTraceTag(21762463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Idle session settings serialized. Value: {0}.", _serialized);
		}
		return _serialized;
	}

	internal bool Validate()
	{
		bool result = true;
		if (Enabled)
		{
			if (WarnAfter >= SignOutAfter)
			{
				ULS.SendTraceTag(21762464u, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Warn after value must be less than the sign out after value. WarnAfter: '{0}', SignOutAfter: '{1}'.", WarnAfter, SignOutAfter);
				result = false;
			}
			else if (WarnAfter < 1)
			{
				ULS.SendTraceTag(21762465u, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Warn after value must be greater than or equal to 4 minutes. WarnAfter: '{0}', SignOutAfter: '{1}'.", WarnAfter, SignOutAfter);
				result = false;
			}
			else if (SignOutAfter < 2)
			{
				ULS.SendTraceTag(21762466u, ULSCat.msoulscat_WSS_PolicyEnforcement, ULSTraceLevel.Medium, "Sign out after value must be greater than or equal to 5 minutes. WarnAfter: '{0}', SignOutAfter: '{1}'.", WarnAfter, SignOutAfter);
				result = false;
			}
		}
		return result;
	}
}
