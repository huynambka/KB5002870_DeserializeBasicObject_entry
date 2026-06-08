using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("F66FE3A3-CC43-43BD-B713-73B58AD50219")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class EnsureSPServerEncodedIdIsUniqueJobDefinition : SPJobDefinition
{
	public override string DisplayName => "Ensure unique correlation id per server";

	public EnsureSPServerEncodedIdIsUniqueJobDefinition()
	{
	}

	public EnsureSPServerEncodedIdIsUniqueJobDefinition(string name)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		base.Schedule = new SPOneTimeSchedule(DateTime.Now);
	}

	public override void Execute(Guid targetInstanceId)
	{
		base.Execute(targetInstanceId);
		SPFarm local = SPFarm.Local;
		if (local.InitializationSettings.IsEnabled && local.InitializationSettings.GetValueOrDefault("GridVMachineId", -1) != -1)
		{
			return;
		}
		Dictionary<int, Guid> dictionary = new Dictionary<int, Guid>();
		List<int> list = new List<int>();
		SPServerCollection servers = SPFarm.Local.Servers;
		foreach (SPServer item in servers)
		{
			int num = item.EncodedServerId;
			bool flag = false;
			if (num == int.MaxValue)
			{
				num = SPServer.GetIdFromGuid(item.Id);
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
			dictionary.Add(num, item.Id);
		}
		foreach (int item2 in list)
		{
			Guid objId = dictionary[item2];
			SPServer sPServer = servers[objId];
			sPServer.EncodedServerId = item2;
			sPServer.Update();
		}
	}
}
