using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Location")]
public interface ILocation : IUrlUtilities
{
	[DomName("assign")]
	void Assign(string url);

	[DomName("replace")]
	void Replace(string url);

	[DomName("reload")]
	void Reload();
}
