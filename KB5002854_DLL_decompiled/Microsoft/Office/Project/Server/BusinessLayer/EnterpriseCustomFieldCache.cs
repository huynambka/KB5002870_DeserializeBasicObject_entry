using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EnterpriseCustomFieldCache : PSCacheManager<IViewFieldCache<EnterpriseCustomViewField>>
{
	private IPlatformContext context;

	public override string Name => "EnterpriseCustomFieldCache";

	protected override string Key => context.SiteId.ToString();

	protected virtual ViewFieldsDataSet GetCustomViewFields()
	{
		return context.Dal.Operational.View.GetAllCFViewFields();
	}

	protected override IViewFieldCache<EnterpriseCustomViewField> PopulateValue()
	{
		ViewFieldsDataSet customViewFields = GetCustomViewFields();
		EnterpriseCustomViewField[] array = (from row in customViewFields.ViewFields.OfType<ViewFieldsDataSet.ViewFieldsRow>()
			select new EnterpriseCustomViewField(row)).ToArray();
		if (array.Any((EnterpriseCustomViewField field) => field.SecondaryUid.HasValue))
		{
			IEnumerable<EnterpriseCustomViewField> second = from field in array
				where field.SecondaryUid.HasValue
				select field.CreateSecondaryRow();
			return new ViewFieldIndexManager<EnterpriseCustomViewField>(array.Union(second));
		}
		return new ViewFieldIndexManager<EnterpriseCustomViewField>(array);
	}

	public EnterpriseCustomFieldCache(IPlatformContext context)
	{
		this.context = context;
		base.Container = new PSMemoryCacheContainer();
	}
}
