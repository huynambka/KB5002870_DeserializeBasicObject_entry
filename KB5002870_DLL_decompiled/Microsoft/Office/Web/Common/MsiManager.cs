using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using Microsoft.Win32;

namespace Microsoft.Office.Web.Common;

public static class MsiManager
{
	private const int ErrorInstallAlreadyRunning = 1618;

	public static int UninstallByProductCode(string productCode)
	{
		return RunInstallerProcess(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "msiexec.exe"), "/qn /uninstall " + productCode));
	}

	public static int UninstallByProductCode(string productCode, string logFilePath)
	{
		string empty = string.Empty;
		return RunInstallerProcess(new ProcessStartInfo(arguments: (!string.IsNullOrEmpty(logFilePath)) ? string.Format(CultureInfo.InvariantCulture, "/qn /uninstall {0} /L*v \"{1}\"", new object[2] { productCode, logFilePath }) : string.Format(CultureInfo.InvariantCulture, "/qn /uninstall {0}", new object[1] { productCode }), fileName: Path.Combine(Environment.SystemDirectory, "msiexec.exe")));
	}

	public static int UninstallByProductCode(Guid productCode)
	{
		return UninstallByProductCode(productCode.ToString());
	}

	public static int InstallMsi(string msiPath)
	{
		return RunInstallerProcess(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "msiexec.exe"), "/qn /i " + msiPath));
	}

	public static int InstallMsi(string msiPath, string logFilePath, string installOptions)
	{
		string empty = string.Empty;
		return RunInstallerProcess(new ProcessStartInfo(arguments: (!string.IsNullOrEmpty(logFilePath)) ? string.Format(CultureInfo.InvariantCulture, "/qn /i \"{0}\" /L*v \"{1}\" {2} ", new object[3] { msiPath, logFilePath, installOptions }) : string.Format(CultureInfo.InvariantCulture, "/qn /i \"{0}\" {1}", new object[2] { msiPath, installOptions }), fileName: Path.Combine(Environment.SystemDirectory, "msiexec.exe")));
	}

	public static int ExecuteWrappedInstaller(string pathToInstaller)
	{
		return RunInstallerProcess(new ProcessStartInfo(pathToInstaller));
	}

	public static int ExecuteWrappedInstaller(string pathToInstaller, string args)
	{
		return RunInstallerProcess(new ProcessStartInfo(pathToInstaller, args));
	}

	public static void SetRebootRequired()
	{
		RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Updates\\UpdateExeVolatile", RegistryKeyPermissionCheck.ReadWriteSubTree, RegistryOptions.Volatile);
		if (registryKey == null)
		{
			throw new InvalidOperationException("Could not open or create UpdateExeVolatile key");
		}
		using (registryKey)
		{
			int num = Convert.ToInt32(registryKey.GetValue("Flags", 0), CultureInfo.InvariantCulture);
			registryKey.SetValue("Flags", num | 2, RegistryValueKind.DWord);
		}
	}

	private static int RunInstallerProcess(ProcessStartInfo processStartInfo)
	{
		bool flag = true;
		int num = -1;
		using Mutex mutex = new Mutex(initiallyOwned: false, "OsiMsiExec");
		bool flag2;
		do
		{
			mutex.WaitOne(-1, exitContext: true);
			if (!flag)
			{
				Thread.Sleep(TimeSpan.FromSeconds(10.0));
			}
			flag = false;
			try
			{
				using Process process = Process.Start(processStartInfo);
				flag2 = true;
				process.WaitForExit();
				num = process.ExitCode;
				if (num == 1618)
				{
					flag2 = false;
				}
			}
			finally
			{
				mutex.ReleaseMutex();
			}
		}
		while (!flag2);
		return num;
	}
}
