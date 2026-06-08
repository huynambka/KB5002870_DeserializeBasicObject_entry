using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008AC RID: 2220
	public class SPFarmInitializationSettings : Dictionary<string, string>
	{
		// Token: 0x170019A6 RID: 6566
		// (get) Token: 0x06005BA6 RID: 23462 RVA: 0x002BBA47 File Offset: 0x002B9C47
		// (set) Token: 0x06005BA7 RID: 23463 RVA: 0x002BBA4F File Offset: 0x002B9C4F
		internal Hashtable Secrets { get; private set; }

		// Token: 0x170019A7 RID: 6567
		// (get) Token: 0x06005BA8 RID: 23464 RVA: 0x002BBA58 File Offset: 0x002B9C58
		public bool IsEnabled
		{
			get
			{
				return base.Count > 0;
			}
		}

		// Token: 0x06005BA9 RID: 23465 RVA: 0x002BBA64 File Offset: 0x002B9C64
		public T GetValue<T>(string key) where T : IConvertible
		{
			return this.GetValueOrDefault<T>(key, default(T));
		}

		// Token: 0x06005BAA RID: 23466 RVA: 0x002BBA84 File Offset: 0x002B9C84
		public T GetValueOrDefault<T>(string key, T defaultValue) where T : IConvertible
		{
			string text;
			if (!base.TryGetValue(key, out text))
			{
				return defaultValue;
			}
			T t;
			try
			{
				if (typeof(T).IsEnum)
				{
					t = (T)((object)Enum.Parse(typeof(T), text));
				}
				else
				{
					t = (T)((object)Convert.ChangeType(text, typeof(T), CultureInfo.InvariantCulture));
				}
			}
			catch
			{
				t = defaultValue;
			}
			return t;
		}

		// Token: 0x06005BAB RID: 23467 RVA: 0x002BBAFC File Offset: 0x002B9CFC
		public bool TryGetSecret<T>(string name, out T secret)
		{
			secret = default(T);
			if (this.Secrets == null)
			{
				LocalDataStoreSlot namedDataSlot = Thread.GetNamedDataSlot("SPConfig_Secrets");
				this.Secrets = Thread.GetData(namedDataSlot) as Hashtable;
				if (this.Secrets == null)
				{
					this.Secrets = new Hashtable();
				}
			}
			if (this.Secrets.ContainsKey(name))
			{
				object obj = this.Secrets[name];
				if (obj is PSObject)
				{
					obj = (obj as PSObject).BaseObject;
				}
				secret = (T)((object)obj);
				if (secret is PSCredential)
				{
					ULS.SendTraceTag(4825486U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Get secret {0} as {1}", new object[]
					{
						name,
						(secret as PSCredential).UserName
					});
				}
				return true;
			}
			return false;
		}

		// Token: 0x06005BAC RID: 23468 RVA: 0x002BBBD4 File Offset: 0x002B9DD4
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
			ULS.SendTraceTag(4469761U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Loading farm initialization settings from {0}", new object[] { farmDefinitionFilePath });
			FileInfo fileInfo = new FileInfo(farmDefinitionFilePath);
			if (!fileInfo.Exists)
			{
				throw new FileNotFoundException(fileInfo.FullName);
			}
			using (StreamReader streamReader = new StreamReader(fileInfo.OpenRead()))
			{
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					text = text.Trim();
					if (!text.StartsWith("#", StringComparison.Ordinal) && !string.IsNullOrEmpty(text))
					{
						int num = text.IndexOf('=');
						if (num < 0)
						{
							ULS.SendTraceTag(4469762U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Monitorable, "{0} contains an invalid entry.  This setting will not be imported. {1}", new object[] { fileInfo.FullName, text });
						}
						else
						{
							string text2 = text.Substring(0, num).Trim();
							string text3 = text.Substring(num + 1, text.Length - num - 1).Trim();
							base[text2] = text3;
						}
					}
				}
			}
		}

		// Token: 0x0400370A RID: 14090
		internal static string RecoveryFarmPropertyName = "Farm_IsRecoveryFarm";

		// Token: 0x0400370B RID: 14091
		internal static string Network_LegacyWorkflowNotEnabled = "Network_LegacyWorkflowNotEnabled";

		// Token: 0x0400370C RID: 14092
		internal static string MachineValidationKey = "MachineValidationKey";

		// Token: 0x0400370D RID: 14093
		internal static string MachineDecryptionKey = "MachineDecryptionKey";
	}
}
