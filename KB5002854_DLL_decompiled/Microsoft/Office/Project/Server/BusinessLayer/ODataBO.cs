using System.Collections.Generic;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ODataBO : BusinessObject
{
	public ODataBO(IPlatformContext context)
		: base(context)
	{
	}

	public List<CustomField> GetAllCustomFieldsInfo()
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)224, (ProjectEntity)16);
		return _context.Dal.Reporting.ReportingMetadata.GetAllCustomFieldsData();
	}

	public IProjectServerDataReader GetODataCollectionData(OdataSqlCommand commandInfo)
	{
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)224, (ProjectEntity)16);
		_context.Error.SendTraceTag(4847250u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Executing SQL statement: {0}", commandInfo.CommandTextString);
		return _context.Dal.OData.GetEntityData(commandInfo);
	}
}
