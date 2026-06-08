using System;

namespace Microsoft.AnalysisServices.Common;

internal static class LoginUtility
{
	public static bool ValidateLoginCredentials(string userName, string password, out string errorReason)
	{
		errorReason = string.Empty;
		if (string.IsNullOrEmpty(userName))
		{
			errorReason = SRCommon.Error_UserNameIsBlank;
			return false;
		}
		IntPtr tokenHandle = IntPtr.Zero;
		bool flag = false;
		try
		{
			string domainName;
			string userName2;
			if (userName.IndexOf("\\", StringComparison.OrdinalIgnoreCase) > 0)
			{
				string[] array = userName.Split('\\');
				domainName = ((!(array[0] == ".")) ? array[0] : Environment.MachineName);
				userName2 = array[1];
			}
			else
			{
				userName2 = userName;
				domainName = Environment.MachineName;
			}
			flag = NativeMethods.LogonUser(userName2, domainName, password, 3u, 0u, ref tokenHandle);
			if (!flag)
			{
				flag = NativeMethods.LogonUser(userName2, domainName, password, 2u, 0u, ref tokenHandle);
			}
		}
		catch (Exception ex)
		{
			errorReason = ex.Message;
		}
		finally
		{
			if (tokenHandle != IntPtr.Zero)
			{
				NativeMethods.CloseHandle(tokenHandle);
			}
		}
		return flag;
	}
}
