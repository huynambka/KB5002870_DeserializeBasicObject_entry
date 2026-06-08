using System;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public sealed class WorkflowInstanceQueryProvider : QueryProvider
{
	private WorkflowDataSet _dataset;

	private ProjectWorkflowInstanceCollection _associatedCollection;

	internal WorkflowInstanceQueryProvider(ProjectWorkflowInstanceCollection collection)
	{
		_associatedCollection = collection;
	}

	public override object Execute(Expression expression)
	{
		_associatedCollection.Expression = expression;
		return _associatedCollection.AsQueryable();
	}

	private static Filter CreateFilter(Expression expression)
	{
		new WorkflowDataSet();
		string[] statusFields = new string[5] { "WORKFLOW_INSTANCE_UID", "PROJ_UID", "STAGE_UID", "STAGE_STATUS", "SUBMITTED_DATE" };
		Filter referenceFilter = FilterTemplateForWorkflowInstances.CreateFilter(ProjectWorkflowInstance.DataSetColumnMap.Keys, statusFields);
		return new QueryTranslator(referenceFilter).Translate(expression);
	}

	internal WorkflowDataSet GetDataSetForExpression(Expression expression)
	{
		try
		{
			Filter filter = CreateFilter(expression);
			_dataset = DataSetProvider.ReadWorkflowInstancesForFilter(PJClientCallableContext.PJContext.PSI, filter);
			return _dataset;
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(25236235u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.Message);
			throw;
		}
	}
}
