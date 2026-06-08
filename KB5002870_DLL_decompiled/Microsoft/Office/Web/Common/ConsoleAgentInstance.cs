using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class ConsoleAgentInstance : ServiceInstance
{
	public Dictionary<uint, List<uint>> AssignedPorts { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(base.ToString());
		if (AssignedPorts != null)
		{
			foreach (KeyValuePair<uint, List<uint>> assignedPort in AssignedPorts)
			{
				stringBuilder.AppendFormat("\t{0}: ", assignedPort.Key);
				foreach (uint item in assignedPort.Value)
				{
					stringBuilder.AppendFormat(" {0}", item);
				}
				stringBuilder.AppendFormat("\n");
			}
		}
		return stringBuilder.ToString();
	}
}
