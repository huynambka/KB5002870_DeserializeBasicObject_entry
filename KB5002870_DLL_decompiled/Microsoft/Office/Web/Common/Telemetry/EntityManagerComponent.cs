using System;
using Microsoft.Office.Web.Common.IoC;

namespace Microsoft.Office.Web.Common.Telemetry;

public class EntityManagerComponent : IVerifiableContainerConfiguration, IContainerConfiguration
{
	public Type[] RequiredTypes => new Type[0];

	public void Configure(IContainer container)
	{
		container.Register<EntityDataRecorder>().SingleInstance().As<IEntityDataRecorder>();
		container.Register<IEntityDataFactory>().SingleInstance().UsingResolveCallback(EntityManagerResolvers.ResolveEntityDataFactory);
	}
}
