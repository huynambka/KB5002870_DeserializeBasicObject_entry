using System;
using System.Globalization;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ReportRdbBulkSyncMessage : ReportingBaseMessage
{
	private ExistingActions[] Actions;

	public ExistingActions[] ActionsList => Actions;

	internal ReportRdbBulkSyncMessage(ExistingActions[] actions, bool isPartOfRefresh)
		: base(MessageAreaType.Epm, Guid.Empty, isPartOfRefresh)
	{
		Actions = actions;
	}

	public override string ToString()
	{
		string format = "Rdb Bulk Sync Message. Command List: '{0}{1}'";
		for (int i = 0; i < Actions.Length; i++)
		{
			format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				(i > 0) ? ", " : "",
				$"{Actions[i]}{{0}}{{1}}"
			});
		}
		return string.Format(format, "", "");
	}
}
