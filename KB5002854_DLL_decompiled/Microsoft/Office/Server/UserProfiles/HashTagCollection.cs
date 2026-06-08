using System.Collections.ObjectModel;
using Microsoft.SharePoint.Taxonomy.Generic;

namespace Microsoft.Office.Server.UserProfiles;

public class HashTagCollection : GenericCollection<HashTag>
{
	internal HashTagCollection(Collection<HashTag> collection)
	{
	}
}
