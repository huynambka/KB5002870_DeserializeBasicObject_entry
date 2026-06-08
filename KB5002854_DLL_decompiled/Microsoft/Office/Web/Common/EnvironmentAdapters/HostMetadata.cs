using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class HostMetadata
{
	public ICollection<string> DocumentAuthors { get; set; }

	public HostMetadata()
	{
		DocumentAuthors = null;
	}
}
