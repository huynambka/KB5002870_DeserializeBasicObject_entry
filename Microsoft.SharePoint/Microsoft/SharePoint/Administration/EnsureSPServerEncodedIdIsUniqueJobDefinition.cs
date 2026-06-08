using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB6 RID: 2742
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("F66FE3A3-CC43-43BD-B713-73B58AD50219")]
	internal sealed class EnsureSPServerEncodedIdIsUniqueJobDefinition : SPJobDefinition
	{
		// Token: 0x170021AE RID: 8622
		// (get) Token: 0x0600745F RID: 29791 RVA: 0x00358BF4 File Offset: 0x00356DF4
		public override string DisplayName
		{
			get
			{
				return "Ensure unique correlation id per server";
			}
		}

		// Token: 0x06007460 RID: 29792 RVA: 0x00358BFB File Offset: 0x00356DFB
		public EnsureSPServerEncodedIdIsUniqueJobDefinition()
		{
		}

		// Token: 0x06007461 RID: 29793 RVA: 0x00358C03 File Offset: 0x00356E03
		public EnsureSPServerEncodedIdIsUniqueJobDefinition(string name)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			base.Schedule = new SPOneTimeSchedule(DateTime.Now);
		}

		// Token: 0x06007462 RID: 29794 RVA: 0x00358C28 File Offset: 0x00356E28
		public override void Execute(Guid targetInstanceId)
		{
			base.Execute(targetInstanceId);
			SPFarm local = SPFarm.Local;
			if (local.InitializationSettings.IsEnabled && local.InitializationSettings.GetValueOrDefault<int>("GridVMachineId", -1) != -1)
			{
				return;
			}
			Dictionary<int, Guid> dictionary = new Dictionary<int, Guid>();
			List<int> list = new List<int>();
			SPServerCollection servers = SPFarm.Local.Servers;
			foreach (SPServer spserver in servers)
			{
				int num = spserver.EncodedServerId;
				bool flag = false;
				if (num == 2147483647)
				{
					num = SPServer.GetIdFromGuid(spserver.Id);
					flag = true;
				}
				while (dictionary.ContainsKey(num))
				{
					flag = true;
					num = (num + 1) % 1048576;
				}
				if (flag)
				{
					list.Add(num);
				}
				dictionary.Add(num, spserver.Id);
			}
			foreach (int num2 in list)
			{
				Guid guid = dictionary[num2];
				SPServer spserver2 = servers[guid];
				spserver2.EncodedServerId = num2;
				spserver2.Update();
			}
		}
	}
}
