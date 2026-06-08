using System;
using Microsoft.Office.Web.Common.WebService;

namespace Microsoft.Office.Web.Common.IoC;

public static class ContainerInitializer
{
	private static readonly Lazy<IContainer> container = new Lazy<IContainer>(() => new Container());

	internal static IContainer Container
	{
		get
		{
			if (!container.IsValueCreated)
			{
				throw new InvalidOperationException("ContainerInitializer.RegisterContainerTypes must be called before ContainerInitializer.Container.");
			}
			return container.Value;
		}
	}

	public static void RegisterContainerTypes(Action<IContainer> typeInitializer)
	{
		IContainer theContainer = container.Value;
		theContainer.Register<TemplateServiceUtils>().As<ITemplateServiceUtils>();
		theContainer.Register<TemplateServiceProxy>().UsingFactory(() => new TemplateServiceProxy(theContainer.Resolve<ITemplateServiceUtils>()));
		typeInitializer(theContainer);
	}
}
