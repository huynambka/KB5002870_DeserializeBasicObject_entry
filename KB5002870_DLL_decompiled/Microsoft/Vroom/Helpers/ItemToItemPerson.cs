using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Microsoft.Vroom.Helpers;

internal class ItemToItemPerson
{
	internal RankedPerson RankedPerson { get; private set; }

	internal IList<JObject> RelevantItemsJObjectList { get; set; }

	internal ItemToItemPerson(RankedPerson rankedPerson)
	{
		if (rankedPerson == null)
		{
			throw new ArgumentNullException("RankedPerson");
		}
		if (rankedPerson.UserAADId == null)
		{
			throw new ArgumentNullException("UserAADID");
		}
		RankedPerson = rankedPerson;
	}
}
