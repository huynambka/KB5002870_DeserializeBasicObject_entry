using System;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

public class ASSPClientProxyFactory
{
	private const string ConcreteProxyTypeName13 = "Microsoft.AnalysisServices.SPClient.ASSPClientProxy, Microsoft.AnalysisServices.SPClient, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0";

	private const string ConcreteProxyTypeName16 = "Microsoft.AnalysisServices.SPClient16.ASSPClient16Proxy, Microsoft.AnalysisServices.SPClient16, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0";

	public static string WssRegistryPath = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions";

	public static RegistryKey RkBase = null;

	public static IASSPClientProxy CreateProxy()
	{
		RegistryKey registryKey = ((RkBase == null) ? Registry.LocalMachine.OpenSubKey(WssRegistryPath, writable: false) : RkBase.OpenSubKey(WssRegistryPath, writable: false));
		double num = 0.0;
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string value in subKeyNames)
		{
			try
			{
				double num2 = Convert.ToDouble(value);
				num = ((num2 > num) ? num2 : num);
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		if (num == 0.0)
		{
			throw new InvalidOperationException("No valid SharePoint farm is installed on this machine.");
		}
		string typeName = ((num >= 16.0) ? "Microsoft.AnalysisServices.SPClient16.ASSPClient16Proxy, Microsoft.AnalysisServices.SPClient16, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0" : "Microsoft.AnalysisServices.SPClient.ASSPClientProxy, Microsoft.AnalysisServices.SPClient, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0");
		Type type = Type.GetType(typeName, throwOnError: true, ignoreCase: false);
		object obj = Activator.CreateInstance(type);
		return (IASSPClientProxy)obj;
	}
}
