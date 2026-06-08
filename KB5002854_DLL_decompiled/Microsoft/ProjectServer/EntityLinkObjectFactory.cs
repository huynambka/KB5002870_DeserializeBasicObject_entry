using System;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableObjectFactory(ServerTypeId = "a19f86cc-a11f-45cf-9166-6e24398d15ed")]
public class EntityLinkObjectFactory : ClientCallableObjectFactory
{
	public override object GetObjectById(string objectId)
	{
		EntityLink result = null;
		object[] array = PJClientCallable<UpdateTracker>.SplitIds(objectId);
		if (array.Length >= 3)
		{
			Type type = (Type)array[0];
			ClientCallableObjectFactory objectFactoryForType = PJClientCallable<UpdateTracker>.GetObjectFactoryForType(type);
			Guid id = (Guid)array[array.Length - 1];
			string objectId2 = PJClientCallable<UpdateTracker>.MergeIds(array.Skip(1).Take(array.Length - 2).ToArray());
			IEntityLinkable entityLinkable = objectFactoryForType.GetObjectById(objectId2) as IEntityLinkable;
			result = entityLinkable.EntityLinks.GetByGuid(id);
		}
		return result;
	}
}
