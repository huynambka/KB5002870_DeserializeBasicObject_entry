using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SPScriptSafeDomainsCollection", ServerTypeId = "{c971bedb-702e-47ae-9a24-41137291a744}")]
public sealed class SPScriptSafeDomainsCollection : ClientObjectCollection<ScriptSafeDomain>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPScriptSafeDomainsCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ScriptSafeDomain Create(ScriptSafeDomainEntityData parameters)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && parameters == null)
		{
			throw ClientUtility.CreateArgumentNullException("parameters");
		}
		return new ScriptSafeDomain(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Create", new object[1] { parameters }));
	}

	[Remote]
	public ScriptSafeDomain GetByDomainName(string domainName)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && domainName != null && domainName.Length == 0)
		{
			throw ClientUtility.CreateArgumentException("domainName");
		}
		return new ScriptSafeDomain(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByDomainName", new object[1] { domainName }));
	}
}
