using AngleSharp.Dom;

namespace AngleSharp.Network;

public class ResourceRequest
{
	public IElement Source { get; private set; }

	public Url Target { get; private set; }

	public string Origin { get; set; }

	public bool IsManualRedirectDesired { get; set; }

	public bool IsSameOriginForced { get; set; }

	public bool IsCredentialOmitted { get; set; }

	public bool IsCookieBlocked { get; set; }

	public ResourceRequest(IElement source, Url target)
	{
		Source = source;
		Target = target;
		Origin = source.Owner.Origin;
		IsManualRedirectDesired = false;
		IsSameOriginForced = false;
		IsCookieBlocked = false;
		IsCredentialOmitted = false;
	}
}
