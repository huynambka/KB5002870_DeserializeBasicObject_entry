using System.Reflection;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

public abstract class AbstractFunctionPlugInSource : AbstractContainerManaged
{
	private readonly object builderLock = new object();

	private readonly Assembly referringAssembly;

	private FunctionPlugInBinder plugInBuilder;

	[Exposed]
	public IFunctionPlugInBinder FunctionPlugInBuilder
	{
		get
		{
			lock (builderLock)
			{
				if (plugInBuilder == null)
				{
					plugInBuilder = new FunctionPlugInBinder();
					plugInBuilder.ExtractAttributes(referringAssembly);
				}
				return plugInBuilder;
			}
		}
	}

	protected AbstractFunctionPlugInSource(Assembly referringAssembly)
	{
		this.referringAssembly = referringAssembly;
	}
}
