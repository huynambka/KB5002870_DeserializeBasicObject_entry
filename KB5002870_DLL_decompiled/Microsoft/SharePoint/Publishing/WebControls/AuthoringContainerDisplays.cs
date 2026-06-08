using System;

namespace Microsoft.SharePoint.Publishing.WebControls;

[Flags]
public enum AuthoringContainerDisplays : long
{
	AuthorsOnly = 0L,
	ReadersOnly = 1L
}
