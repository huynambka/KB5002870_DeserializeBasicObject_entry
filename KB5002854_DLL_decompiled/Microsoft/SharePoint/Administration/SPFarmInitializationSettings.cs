using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public class SPFarmInitializationSettings : Dictionary<string, string>
{
	internal static string RecoveryFarmPropertyName = "Farm_IsRecoveryFarm";

	internal static string Network_LegacyWorkflowNotEnabled = "Network_LegacyWorkflowNotEnabled";

	internal static string MachineValidationKey = "MachineValidationKey";

	internal static string MachineDecryptionKey = "MachineDecryptionKey";

	internal Hashtable Secrets { get; private set; }

	public bool IsEnabled => base.Count > 0;

	public T GetValue<T>(string key) where T : IConvertible
	{
		return GetValueOrDefault(key, default(T));
	}

	public T GetValueOrDefault<T>(string key, T defaultValue) where T : IConvertible
	{
		if (!TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		try
		{
			if (typeof(T).IsEnum)
			{
				return (T)Enum.Parse(typeof(T), value);
			}
			return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
		}
		catch
		{
			return defaultValue;
		}
	}

	public bool TryGetSecret<T>(string name, out T secret)
	{
		secret = default(T);
		if (Secrets == null)
		{
			LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot("SPConfig_Secrets");
			Secrets = Thread.GetData(namedDataSlot) as Hashtable;
			if (Secrets == null)
			{
				Secrets = new Hashtable();
			}
		}
		if (Secrets.ContainsKey(name))
		{
			object obj = Secrets[name];
			if (obj is PSObject)
			{
				obj = ((PSObject)((obj is PSObject) ? obj : null)).BaseObject;
			}
			secret = (T)obj;
			if (secret is PSCredential)
			{
				ULS.SendTraceTag(4825486u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Get secret {0} as {1}", name, ((PSCredential)/*isinst with value type is only supported in some contexts*/).UserName);
			}
			return true;
		}
		return false;
	}

	internal void Initialize(string farmDefinitionFilePath)
	{
		if (string.IsNullOrWhiteSpace(farmDefinitionFilePath))
		{
			farmDefinitionFilePath = Path.Combine(SPUtility.GetGenericSetupPath("config"), "unattend.txt");
			if (!File.Exists(farmDefinitionFilePath))
			{
				return;
			}
		}
		ULS.SendTraceTag(4469761u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Loading farm initialization settings from {0}", farmDefinitionFilePath);
		FileInfo fileInfo = new FileInfo(farmDefinitionFilePath);
		if (!fileInfo.Exists)
		{
			throw new FileNotFoundException(fileInfo.FullName);
		}
		using StreamReader streamReader = new StreamReader(fileInfo.OpenRead());
		string text;
		while ((text = streamReader.ReadLine()) != null)
		{
			text = text.Trim();
			if (!text.StartsWith("#", StringComparison.Ordinal) && !string.IsNullOrEmpty(text))
			{
				int num = text.IndexOf('=');
				if (num < 0)
				{
					ULS.SendTraceTag(4469762u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0} contains an invalid entry.  This setting will not be imported. {1}", fileInfo.FullName, text);
				}
				else
				{
					string key = text.Substring(0, num).Trim();
					string value = text.Substring(num + 1, text.Length - num - 1).Trim();
					base[key] = value;
				}
			}
		}
	}
}
