using System.Collections.Generic;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.OM;

internal interface INotifier
{
	IEnumerable<Notification> GetNotifications(HashSet<MessageSeverity> severities);
}
