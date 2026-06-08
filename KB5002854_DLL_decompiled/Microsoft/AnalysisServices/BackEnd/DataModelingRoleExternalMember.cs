using System;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DataModelingRoleExternalMember : ICloneable
{
	public string IdentityProvider { get; private set; }

	public string ID { get; private set; }

	public string Name { get; private set; }

	protected DataModelingRoleExternalMember(string identityProvider, string id, string name)
	{
		IdentityProvider = identityProvider;
		ID = id;
		Name = name;
	}

	public abstract object Clone();
}
