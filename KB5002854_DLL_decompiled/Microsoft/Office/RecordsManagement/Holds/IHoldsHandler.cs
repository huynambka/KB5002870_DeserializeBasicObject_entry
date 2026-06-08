using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Holds;

public interface IHoldsHandler
{
	HoldHandlerResult OnSetHold(SPListItem item, SPListItem hold);

	HoldHandlerResult OnRemoveHold(SPListItem item, List<SPListItem> holds);
}
