using System;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class QueryCollectionResponseBuilder : IQueryResponseBuilder
{
	private IODataContext context;

	private IResultItemBuilder itemBuilder;

	private OdataSqlCommand sqlCommand;

	protected QueryCollectionResponseBuilder(OdataSqlCommand sqlCommand, IODataContext context, IResultItemBuilder itemBuilder)
	{
		this.context = context;
		this.itemBuilder = itemBuilder;
		this.sqlCommand = sqlCommand;
	}

	public static IQueryResponseBuilder GetInstance(IODataContext context, OdataSqlCommand selectCommand, IResultItemBuilder itemBuilder)
	{
		return new QueryCollectionResponseBuilder(selectCommand, context, itemBuilder);
	}

	public object Execute()
	{
		try
		{
			Type type = typeof(OdataResultItemCollection<>).MakeGenericType(itemBuilder.ResultItemType);
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new Type[3]
			{
				typeof(IODataContext),
				typeof(OdataSqlCommand),
				typeof(IResultItemBuilder)
			}, null);
			if (constructor == null)
			{
				throw new MethodAccessException(string.Format(CultureInfo.InvariantCulture, "Could not find the requested constructor method on the '{0}' type", new object[1] { typeof(OdataResultItemCollection<>).FullName }));
			}
			return constructor.Invoke(new object[3] { context, sqlCommand, itemBuilder });
		}
		catch (Exception innerException)
		{
			if (innerException is TargetInvocationException)
			{
				innerException = innerException.InnerException;
			}
			context.Error.SendTraceTag(307785u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Exception encountered when trying to instantiante the OdataResultItemCollection: {0}", innerException);
			throw;
		}
	}
}
