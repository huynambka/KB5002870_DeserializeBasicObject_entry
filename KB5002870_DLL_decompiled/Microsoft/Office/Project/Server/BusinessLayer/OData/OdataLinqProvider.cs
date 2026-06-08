using System;
using System.Collections.Generic;
using System.Data.Services.Providers;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class OdataLinqProvider : IQueryProvider
{
	private readonly IODataContext context;

	protected OdataLinqProvider(IODataContext context)
	{
		this.context = context;
	}

	public static IQueryable CreateOdataQuery(IODataContext context, ResourceType entityType)
	{
		context.Error.SendTraceTag(82647u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Building root query for '{0}'", entityType.Name);
		OdataLinqProvider provider = new OdataLinqProvider(context);
		IQueryable instance = OdataQuery<OdataResultItem>.GetInstance(provider, entityType);
		string name = ((object)entityType).GetType().Name;
		SPUserEngagement.WriteLog("PJO_ODATA_" + name.Substring(name.LastIndexOf('_') + 1).Replace("EntityType", ""), (Dictionary<string, object>)null);
		context.Error.SendTraceTag(82648u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully built root query for '{0}'", entityType.Name);
		return instance;
	}

	public object Execute(Expression expression)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Parsing and Generating the results for the user entered OData query. Context ID: " + context.TrackingId.ToString(string.Empty, CultureInfo.InvariantCulture));
		try
		{
			IQueryResponseBuilder queryResponseBuilder = ProjectServerExpressionVisitor.VisitExpression(context, expression);
			return queryResponseBuilder.Execute();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	object IQueryProvider.Execute(Expression expression)
	{
		return Execute(expression);
	}

	S IQueryProvider.Execute<S>(Expression expression)
	{
		Type typeFromHandle = typeof(S);
		object obj = Execute(expression);
		if (typeFromHandle != obj.GetType())
		{
			obj = System.Convert.ChangeType(obj, typeof(S));
		}
		return (S)obj;
	}

	IQueryable IQueryProvider.CreateQuery(Expression expression)
	{
		Type elementType = QueryProviderTypeSystem.GetElementType(expression.Type);
		try
		{
			return (IQueryable)Activator.CreateInstance(typeof(OdataQuery<>).MakeGenericType(elementType), this, expression);
		}
		catch (TargetInvocationException ex)
		{
			throw ex.InnerException;
		}
	}

	IQueryable<S> IQueryProvider.CreateQuery<S>(Expression expression)
	{
		return (IQueryable<S>)((IQueryProvider)this).CreateQuery(expression);
	}
}
