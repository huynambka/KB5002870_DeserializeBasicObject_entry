using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class OfficeApplicationCollection : CollectionBase
{
	public OfficeApplicationManifest this[int index] => (OfficeApplicationManifest)base.List[index];

	public int Add(OfficeApplicationManifest customization)
	{
		return base.List.Add(customization);
	}

	public int IndexOf(OfficeApplicationManifest customization)
	{
		return base.List.IndexOf(customization);
	}

	public void Remove(OfficeApplicationManifest customization)
	{
		base.List.Remove(customization);
	}

	public void CopyTo(OfficeApplicationManifest[] customization, int index)
	{
		base.List.CopyTo(customization, index);
	}

	public void Insert(int index, OfficeApplicationManifest value)
	{
		base.List.Insert(index, value);
	}

	public bool Contains(OfficeApplicationManifest value)
	{
		return base.List.Contains(value);
	}

	public new OfficeApplicationManifestEnumerator GetEnumerator()
	{
		return new OfficeApplicationManifestEnumerator(this);
	}
}
