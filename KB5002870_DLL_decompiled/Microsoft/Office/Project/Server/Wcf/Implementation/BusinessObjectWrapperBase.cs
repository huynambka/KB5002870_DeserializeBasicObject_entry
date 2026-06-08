using System;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

internal abstract class BusinessObjectWrapperBase
{
	private Lazy<IPlatformContext> _lazyContext;

	private Lazy<BusinessObjectMethodInvocation> _lazyInvoker;

	public IPlatformContext Context => _lazyContext.Value;

	protected BusinessObjectMethodInvocation Invoker => _lazyInvoker.Value;

	protected BusinessObjectWrapperBase(IPlatformContext context, string businessObjectName, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
	{
		BusinessObjectWrapperBase businessObjectWrapperBase = this;
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_lazyContext = new Lazy<IPlatformContext>(() => context);
		_lazyInvoker = new Lazy<BusinessObjectMethodInvocation>(() => new BusinessObjectMethodInvocation(businessObjectWrapperBase.Context, businessObjectName, errorConversionDelegate));
	}

	protected BusinessObjectWrapperBase(Func<IPlatformContext> contextFactory, string businessObjectName, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
	{
		BusinessObjectWrapperBase businessObjectWrapperBase = this;
		if (contextFactory == null)
		{
			throw new ArgumentNullException("contextFactory");
		}
		_lazyContext = new Lazy<IPlatformContext>(contextFactory);
		_lazyInvoker = new Lazy<BusinessObjectMethodInvocation>(() => new BusinessObjectMethodInvocation(businessObjectWrapperBase.Context, businessObjectName, errorConversionDelegate));
	}
}
