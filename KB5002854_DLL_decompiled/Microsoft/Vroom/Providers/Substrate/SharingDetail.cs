using System;

namespace Microsoft.Vroom.Providers.Substrate;

public class SharingDetail
{
	public SharedBy SharedBy { get; set; }

	public DateTime SharedDateTime { get; set; }

	public SharingType SharingType { get; set; }

	public string SharingSubject { get; set; }

	public ResourceReference SharingReference { get; set; }
}
