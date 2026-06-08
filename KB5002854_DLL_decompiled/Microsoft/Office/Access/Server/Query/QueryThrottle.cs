using System;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal class QueryThrottle
{
	private AccessServerWebServiceApplication m_application;

	internal int MaxSources => m_application.SourcesMax;

	internal int MaxOutputs => m_application.ColumnsMax;

	internal int MaxRows => m_application.RowsMax;

	internal int MaxOrderByColumns => m_application.OrderByMax;

	internal int MaxOutputCalculatedColumns => m_application.OutputCalculatedColumnsMax;

	internal bool AllowOuterJoins => m_application.OuterJoinsAllowed;

	internal bool AllowNonRemotableQueries => m_application.NonRemotableQueriesAllowed;

	internal QueryThrottle(SPSite site)
	{
		try
		{
			m_application = AccessServerWebServiceApplication.Local;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22290903u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Exception thrown: {0}. Unable to set the application using AccessServerWebServiceApplication.Local. Falling back to using the SPSite instead.", ex);
			m_application = AccessServerWebServiceApplication.GetLocal(site);
		}
	}
}
