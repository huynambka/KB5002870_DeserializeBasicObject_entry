namespace Microsoft.SharePoint.ClientSideComponent.Capability;

public interface ICapability
{
	ICapability DeepCopy();

	bool CheckRequirements(SPWeb web);
}
