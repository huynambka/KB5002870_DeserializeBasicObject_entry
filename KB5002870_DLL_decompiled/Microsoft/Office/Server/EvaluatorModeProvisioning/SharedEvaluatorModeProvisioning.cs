using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.EvaluatorModeProvisioning;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SharedEvaluatorModeProvisioning : SPEvaluatorModeProvisioning
{
	internal const string HklmRegistryHiveWithBackSlash = "HKEY_LOCAL_MACHINE\\";

	internal const string OServerVersion = "16.0";

	internal const string OServerRegistryKeyRoot = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	internal const string OServerEvalProvisionRegistryKey = "SOFTWARE\\Microsoft\\Office Server\\16.0\\EvaluatorProvisioning";

	internal const string ProvisioningInstalledDateTime = "DateTimeInstalled";

	public SharedEvaluatorModeProvisioning(TraceListener listener)
		: base(listener)
	{
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		Tracer.Listener = listener;
		Tracer.Enter("SharedEvaluatorModeProvisioning.SharedEvaluatorModeProvisioning");
		GetProvisioner();
		Tracer.Leave("SharedEvaluatorModeProvisioning.SharedEvaluatorModeProvisioning");
	}

	private void GetProvisioner()
	{
		Tracer.Enter("SharedEvaluatorModeProvisioning.GetProvisioner");
		if (OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.WSSServer))
		{
			OfficeServerProductToProvision.WSSServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
		}
		else
		{
			string provisioningProductId = GetProvisioningProductId();
			if (string.Compare(provisioningProductId, OfficeServerProductToProvision.OfficeServer.ProductId, StringComparison.CurrentCultureIgnoreCase) == 0)
			{
				Tracer.TraceLogInfo("Productid {0} matches office server sku", provisioningProductId);
				if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.OfficeServer))
				{
					Tracer.TraceLogError("Productid {0} matches the office server sku but office server is not installed.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				OfficeServerProductToProvision.OfficeServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
			}
			else if (string.Compare(provisioningProductId, OfficeServerProductToProvision.ProjectServer.ProductId, StringComparison.CurrentCultureIgnoreCase) == 0)
			{
				Tracer.TraceLogInfo("Productid {0} matches a project server sku", provisioningProductId);
				if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.ProjectServer))
				{
					Tracer.TraceLogError("Productid {0} matches the project server sku but project server is not installed.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				OfficeServerProductToProvision.ProjectServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
			}
			else if (string.Compare(provisioningProductId, OfficeServerProductToProvision.InfoPathFormsServer.ProductId, StringComparison.CurrentCultureIgnoreCase) == 0)
			{
				Tracer.TraceLogInfo("Productid {0} matches the infopath forms server sku", provisioningProductId);
				if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.InfoPathFormsServer))
				{
					Tracer.TraceLogError("Productid {0} matches the infopath forms server sku but infopath forms server is not installed.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				OfficeServerProductToProvision.InfoPathFormsServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
			}
			else if (string.Compare(provisioningProductId, OfficeServerProductToProvision.SearchServer.ProductId, StringComparison.CurrentCultureIgnoreCase) == 0)
			{
				Tracer.TraceLogInfo("Productid {0} matches the search server sku", provisioningProductId);
				if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.SearchServer))
				{
					Tracer.TraceLogError("Productid {0} matches the search server sku but search server is not installed.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				OfficeServerProductToProvision.SearchServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
			}
			else
			{
				if (string.Compare(provisioningProductId, OfficeServerProductToProvision.WacServer.ProductId, StringComparison.CurrentCultureIgnoreCase) != 0)
				{
					Tracer.TraceLogError("Productid {0} did not match any known office server skus.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				Tracer.TraceLogInfo("Productid {0} matches a wac server sku", provisioningProductId);
				if (!OfficeServerProducts.IsInstalled(OfficeServerProductToProvision.WacServer))
				{
					Tracer.TraceLogError("Productid {0} matches the wac server sku but wac server is not installed.", provisioningProductId);
					throw new InvalidOperationException(StringResourceManager.GetString("EvalProvisioningFailedToDetectWhatProvisioningAssemblyToCall"));
				}
				OfficeServerProductToProvision.WacServer.LoadProvisioner(Tracer.Listener, this, siteProvisioner: true);
			}
		}
		Tracer.Leave("SharedEvaluatorModeProvisioning.GetProvisioner");
	}

	private string GetProvisioningProductId()
	{
		Tracer.Enter("SharedEvaluatorModeProvisioning.GetProvisioningProductId");
		string result = null;
		string text = "HKEY_LOCAL_MACHINE\\" + "SOFTWARE\\Microsoft\\Office Server\\16.0\\EvaluatorProvisioning";
		Tracer.TraceLogInfo("Looking for registry key {0}", text);
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\EvaluatorProvisioning"))
		{
			if (registryKey == null)
			{
				string message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyFailedToAccess"), new object[1] { text });
				Tracer.TraceLogError("Registry key {0} could not be found.", text);
				throw new InvalidOperationException(message);
			}
			Tracer.TraceLogInfo("Accessed registry key {0} successfully", text);
			if (registryKey.SubKeyCount == 0)
			{
				string message2 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningNoEvalProvisionersInRegistry"), new object[1] { text });
				Tracer.TraceLogError("Registry key {0} was found but there are not subkeys and thus no provisioners registerd.", text);
				throw new InvalidOperationException(message2);
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			if (subKeyNames == null || subKeyNames.Length == 0)
			{
				string message3 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningNoEvalProvisionersInRegistry"), new object[1] { text });
				Tracer.TraceLogError("Registry key {0} was found but there are not subkey names and thus no provisioners registerd.", text);
				throw new InvalidOperationException(message3);
			}
			Tracer.TraceLogInfo("Number of subkeys under {0} is {1}", text, registryKey.SubKeyCount);
			result = GetMostRecentProvisioningProductId(subKeyNames);
		}
		Tracer.Leave("SharedEvaluatorModeProvisioning.GetProvisioningProductId");
		return result;
	}

	private string GetMostRecentProvisioningProductId(string[] productIds)
	{
		Tracer.Enter("SharedEvaluatorModeProvisioning.GetMostRecentProvisioningProductId");
		if (productIds == null || productIds.Length == 0)
		{
			throw new ArgumentNullException("productIds");
		}
		long num = 0L;
		string text = null;
		Tracer.TraceLogInfo("Iterating thru {0} of product ids to find out which one was most recently installed to find the appropriate provisioner", productIds.Length);
		foreach (string text2 in productIds)
		{
			string text3 = "SOFTWARE\\Microsoft\\Office Server\\16.0\\EvaluatorProvisioning" + "\\" + text2;
			StringBuilder stringBuilder = new StringBuilder("HKEY_LOCAL_MACHINE\\" + text3);
			Tracer.TraceLogInfo("Looking for registry key {0}", stringBuilder);
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text3);
			if (registryKey == null)
			{
				string message = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyFailedToAccess"), new object[1] { stringBuilder });
				Tracer.TraceLogError("Registry key {0} could not be found.", stringBuilder);
				throw new InvalidOperationException(message);
			}
			long num2 = 0L;
			stringBuilder.Append("\\" + "DateTimeInstalled");
			Tracer.TraceLogInfo("Looking for registry key {0}", stringBuilder);
			object value = registryKey.GetValue("DateTimeInstalled");
			if (value == null)
			{
				string message2 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyFailedToAccess"), new object[1] { stringBuilder });
				Tracer.TraceLogError("Registry key {0} could not be found.", stringBuilder);
				throw new InvalidOperationException(message2);
			}
			RegistryValueKind valueKind = registryKey.GetValueKind("DateTimeInstalled");
			if (valueKind != RegistryValueKind.String)
			{
				string message3 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyWrongFormat"), new object[1] { stringBuilder });
				Tracer.TraceLogError("Registry key name {0} value is not type {1}.", stringBuilder, RegistryValueKind.String);
				throw new FormatException(message3);
			}
			string text4 = (string)value;
			if (text4.Length == 0)
			{
				string message4 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyWrongFormat"), new object[1] { stringBuilder });
				Tracer.TraceLogError("Registry key name {0} value is of type {1} but is 0 length.", stringBuilder, RegistryValueKind.String);
				throw new FormatException(message4);
			}
			Tracer.TraceLogInfo("Value of registry key {0} is {1}", stringBuilder, text4);
			DateTime dateTime;
			try
			{
				dateTime = DateTime.ParseExact(text4, "yyyy/M/d H:m:s:FFF", CultureInfo.InvariantCulture);
				num2 = dateTime.Ticks;
			}
			catch (FormatException ex)
			{
				Tracer.TraceLogError("A FormatException was thrown when converting {0} to DateTime.", text4);
				Tracer.TraceLogError("Exception message:{0} source: {1}", ex.Message, ex.Source);
				string message5 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("RegistryKeyWrongFormat"), new object[1] { stringBuilder });
				throw new FormatException(message5);
			}
			Tracer.TraceLogInfo("Comparing recent time ticks {0} with time {1} represented in ticks {2}", num, dateTime, num2);
			if (num2 > num)
			{
				Tracer.TraceLogInfo("Most recent provisioner {0} installed on {1} represented as ticks {2} will become the provisioner", text2, dateTime, num2);
				num = num2;
				text = text2;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			string text5 = "HKEY_LOCAL_MACHINE\\" + "SOFTWARE\\Microsoft\\Office Server\\16.0\\EvaluatorProvisioning";
			string message6 = string.Format(Thread.CurrentThread.CurrentUICulture, StringResourceManager.GetString("EvalProvisioningNoEvalProvisionersInRegistry"), new object[1] { text5 });
			Tracer.TraceLogError("Unable to find a provisioner at {0}", text5);
			throw new InvalidOperationException(message6);
		}
		Tracer.Leave("SharedEvaluatorModeProvisioning.GetMostRecentProvisioningProductId");
		return text;
	}
}
