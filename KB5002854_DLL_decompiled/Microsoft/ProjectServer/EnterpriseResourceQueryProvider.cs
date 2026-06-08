using System;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public sealed class EnterpriseResourceQueryProvider : QueryProvider
{
	private ResourceDataSet _dataset;

	public override object Execute(Expression expression)
	{
		_dataset = GetDataSetForExpression(expression);
		return from row in _dataset.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>()
			select new EnterpriseResource
			{
				ClientId = row.RES_UID,
				ResourcesData = _dataset,
				ResourceRow = row
			};
	}

	private static Filter CreateFilter(Expression expression)
	{
		Filter filter = FilterTemplateForResourceSummaryFields.CreateFilter(EnterpriseResource.DataSetColumnMap.Keys.ToList());
		ResourceDataSet template = new ResourceDataSet();
		filter.Fields.Add(new Filter.Field(template.Resources.TableName, "RES_TIMESHEET_MGR_UID", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(template.Resources.TableName, "RES_DEF_ASSN_OWNER", Filter.SortOrderTypeEnum.None));
		filter.Fields.Add(new Filter.Field(template.Resources.TableName, template.Resources.BaseCalendarUniqueIdColumn.ColumnName, Filter.SortOrderTypeEnum.None));
		(from column in template.ResourceCustomFields.Columns.OfType<DataColumn>()
			select new Filter.Field(template.ResourceCustomFields.TableName, column.ColumnName, Filter.SortOrderTypeEnum.None)).Apply(delegate(Filter.Field f)
		{
			filter.Fields.Add(f);
		});
		CalendarException.DataSetColumnMap.Keys.Select((string column) => new Filter.Field(template.CalendarExceptions.TableName, column, Filter.SortOrderTypeEnum.None)).Apply(delegate(Filter.Field f)
		{
			filter.Fields.Add(f);
		});
		CostRate.DataSetColumnMap.Keys.Select((string column) => new Filter.Field(template.ResourceRates.TableName, column, Filter.SortOrderTypeEnum.None)).Apply(delegate(Filter.Field f)
		{
			filter.Fields.Add(f);
		});
		return new QueryTranslator(filter).Translate(expression);
	}

	internal ResourceDataSet GetDataSetForExpression(Expression expression)
	{
		try
		{
			Filter filter = CreateFilter(expression);
			_dataset = DataSetProvider.ReadResources(PJClientCallableContext.PJContext.PSI, filter.GetXml());
			return _dataset;
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(19170129u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.Message);
			throw;
		}
	}

	internal bool GetDataSetByLoginName(string loginName, Guid projectId, out ResourceDataSet result)
	{
		bool flag = false;
		try
		{
			return DataSetProvider.ReadResourceByLoginName(PJClientCallableContext.PJContext.PSI, loginName, projectId, out result);
		}
		catch (NotSupportedException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.Message);
			throw;
		}
	}
}
