using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Query.Validators;

public class OrderByQueryValidator
{
	private readonly DefaultQuerySettings _defaultQuerySettings;

	public OrderByQueryValidator(DefaultQuerySettings defaultQuerySettings)
	{
		_defaultQuerySettings = defaultQuerySettings;
	}

	public virtual void Validate(OrderByQueryOption orderByOption, ODataValidationSettings validationSettings)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (orderByOption == null)
		{
			throw Error.ArgumentNull("orderByOption");
		}
		if (validationSettings == null)
		{
			throw Error.ArgumentNull("validationSettings");
		}
		int num = 0;
		for (OrderByClause val = orderByOption.OrderByClause; val != null; val = val.ThenBy)
		{
			num++;
			if (num > validationSettings.MaxOrderByNodeCount)
			{
				throw new ODataException(Error.Format(SRResources.OrderByNodeCountExceeded, validationSettings.MaxOrderByNodeCount));
			}
		}
		OrderByModelLimitationsValidator orderByModelLimitationsValidator = new OrderByModelLimitationsValidator(orderByOption.Context, _defaultQuerySettings.EnableOrderBy);
		bool flag = validationSettings.AllowedOrderByProperties.Count > 0;
		foreach (OrderByNode orderByNode in orderByOption.OrderByNodes)
		{
			string text = null;
			if (orderByNode is OrderByPropertyNode orderByPropertyNode)
			{
				text = ((IEdmNamedElement)orderByPropertyNode.Property).Name;
				bool flag2 = !orderByModelLimitationsValidator.TryValidate(orderByPropertyNode.OrderByClause, flag);
				if (text != null && flag2 && flag)
				{
					if (!IsAllowed(validationSettings, text))
					{
						throw new ODataException(Error.Format(SRResources.NotAllowedOrderByProperty, text, "AllowedOrderByProperties"));
					}
				}
				else if (text != null && !IsAllowed(validationSettings, text))
				{
					throw new ODataException(Error.Format(SRResources.NotAllowedOrderByProperty, text, "AllowedOrderByProperties"));
				}
			}
			else
			{
				text = "$it";
				if (!IsAllowed(validationSettings, text))
				{
					throw new ODataException(Error.Format(SRResources.NotAllowedOrderByProperty, text, "AllowedOrderByProperties"));
				}
			}
		}
	}

	internal static OrderByQueryValidator GetOrderByQueryValidator(ODataQueryContext context)
	{
		if (context == null)
		{
			return new OrderByQueryValidator(new DefaultQuerySettings());
		}
		if (context.RequestContainer != null)
		{
			return ServiceProviderServiceExtensions.GetRequiredService<OrderByQueryValidator>(context.RequestContainer);
		}
		return new OrderByQueryValidator(context.DefaultQuerySettings);
	}

	private static bool IsAllowed(ODataValidationSettings validationSettings, string propertyName)
	{
		if (validationSettings.AllowedOrderByProperties.Count != 0)
		{
			return validationSettings.AllowedOrderByProperties.Contains(propertyName);
		}
		return true;
	}
}
