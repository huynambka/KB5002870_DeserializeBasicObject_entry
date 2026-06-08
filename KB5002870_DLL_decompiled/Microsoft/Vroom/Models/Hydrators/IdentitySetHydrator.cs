using System.Web.OData.Query;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Models.Edm;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Models.Hydrators;

[ServiceImplementation(typeof(IModelHydrator<ISPUser, IdentitySet>))]
[SingletonLifetime]
internal class IdentitySetHydrator : ModelHydratorBase<IdentitySet>, IModelHydrator<ISPUser, IdentitySet>
{
	public IdentitySetHydrator(ISelma selma, IEdmModelFactory edmModelFactory)
		: base(selma, edmModelFactory)
	{
	}

	public bool CanHydrateFrom(ISPUser data)
	{
		return data != null;
	}

	public void Hydrate(IdentitySet model, ISPUser data, ODataQueryOptions queryOptions)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		ObjectExtensions.ThrowIfArgumentNull((object)model, "model");
		ObjectExtensions.ThrowIfArgumentNull((object)data, "data");
		Identity val = new Identity();
		val.Id = data.DirectoryObjectId;
		val.DisplayName = data.Name;
		Identity val2 = val;
		if (!string.IsNullOrEmpty(data.Email))
		{
			val2.Email = data.Email;
		}
		if (data.IsDomainGroup)
		{
			model.Group = val2;
		}
		else
		{
			model.User = val2;
		}
	}
}
