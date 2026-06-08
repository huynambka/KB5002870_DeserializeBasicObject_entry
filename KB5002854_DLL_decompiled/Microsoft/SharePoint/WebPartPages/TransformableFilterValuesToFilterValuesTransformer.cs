using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IFilterValues))]
public sealed class TransformableFilterValuesToFilterValuesTransformer : WebPartTransformer, IFilterValues
{
	private sealed class FilterToFilterConfigurationWizard : TransformerConfigurationWizardBase
	{
		private const string consumerFieldNameID = "MappedConsumerParameterName";

		private DropDownList parameterNames;

		private TransformableFilterValuesToFilterValuesTransformer _owner;

		private readonly string constBr = "<br />";

		protected override PropertyDescriptorCollection ConsumerSchema
		{
			get
			{
				List<ConsumerParameter> list = new List<ConsumerParameter>();
				foreach (ConsumerParameter consumerParameter in _owner.ConsumerParameters)
				{
					ConsumerParameterCapabilities capabilities = consumerParameter.Capabilities;
					bool flag = (capabilities & ConsumerParameterCapabilities.SupportsAllValue) == ConsumerParameterCapabilities.SupportsAllValue;
					bool flag2 = (capabilities & ConsumerParameterCapabilities.SupportsEmptyValue) == ConsumerParameterCapabilities.SupportsEmptyValue;
					bool flag3 = (capabilities & ConsumerParameterCapabilities.SupportsMultipleValues) == ConsumerParameterCapabilities.SupportsMultipleValues;
					ITransformableFilterValues providerFilter = _owner.providerFilter;
					bool flag4 = true;
					if ((providerFilter.AllowAllValue && !flag) || (providerFilter.AllowEmptyValue && !flag2) || (providerFilter.AllowMultipleValues && !flag3))
					{
						flag4 = false;
					}
					if (flag4)
					{
						list.Add(consumerParameter);
					}
				}
				return ConsumerParametersToPropDescCollection(list);
			}
		}

		protected override PropertyDescriptorCollection ProviderSchema => new PropertyDescriptorCollection(new PropertyDescriptor[1] { TypeDescriptor.CreateProperty(GetType(), _owner.ProviderParameterName, typeof(string), (Attribute[])null) });

		public FilterToFilterConfigurationWizard(TransformableFilterValuesToFilterValuesTransformer owner)
		{
			_owner = owner;
		}

		protected override void CreateWizardSteps()
		{
			int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
			if (num > 0)
			{
				ListItem[] array = null;
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num2 > 0)
				{
					array = new ListItem[num2 / 2];
					for (int i = 0; i < num2 / 2; i++)
					{
						array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
					}
				}
				int num3 = 0;
				WizardStep wizardStep = new WizardStep();
				wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SourceParamNameLiteral"))));
				Label label = new Label();
				label.Text = SPHttpUtility.HtmlEncode(base.OldProviderNames[2 * num3]);
				label.Font.Bold = true;
				wizardStep.Controls.Add(label);
				wizardStep.Controls.Add(new LiteralControl(constBr));
				wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("TargetParamNameLiteral"))));
				parameterNames = new DropDownList();
				parameterNames.ID = "MappedConsumerParameterName" + num3;
				if (array != null)
				{
					ListItem[] array2 = array;
					foreach (ListItem listItem in array2)
					{
						parameterNames.Items.Add(new ListItem(listItem.Text, listItem.Value));
					}
					string mappedConsumerParameterName = _owner.MappedConsumerParameterName;
					if (!string.IsNullOrEmpty(mappedConsumerParameterName))
					{
						parameterNames.SelectedValue = mappedConsumerParameterName;
					}
				}
				else
				{
					parameterNames.Items.Add(new ListItem(WebPartPageResource.GetString("NoParameters")));
					parameterNames.Enabled = false;
				}
				wizardStep.Controls.Add(parameterNames);
				WizardSteps.Add(wizardStep);
			}
			else
			{
				WizardStep wizardStep2 = new WizardStep();
				wizardStep2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoParameters"))));
				WizardSteps.Add(wizardStep2);
			}
		}

		protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			if (parameterNames.Enabled)
			{
				_owner.MappedConsumerParameterName = parameterNames.SelectedValue;
				base.OnFinishButtonClick(e);
			}
			else
			{
				OnCancelButtonClick(e);
			}
		}
	}

	private ReadOnlyCollection<ConsumerParameter> consumerParameters;

	private string mappedParameterName;

	private ConsumerParameter mappedParameter;

	private ITransformableFilterValues providerFilter;

	public string MappedConsumerParameterName
	{
		get
		{
			return mappedParameterName;
		}
		set
		{
			mappedParameterName = value;
		}
	}

	private ConsumerParameter MappedParameter
	{
		get
		{
			if (mappedParameter == null && !string.IsNullOrEmpty(mappedParameterName) && consumerParameters != null)
			{
				foreach (ConsumerParameter consumerParameter in consumerParameters)
				{
					if (string.Compare(consumerParameter.Name, mappedParameterName, StringComparison.InvariantCulture) == 0)
					{
						mappedParameter = consumerParameter;
						break;
					}
				}
			}
			return mappedParameter;
		}
	}

	string IFilterValues.ParameterName
	{
		get
		{
			string text = null;
			ConsumerParameter consumerParameter = MappedParameter;
			if (consumerParameter != null)
			{
				return consumerParameter.Name;
			}
			return providerFilter.ParameterName;
		}
	}

	ReadOnlyCollection<string> IFilterValues.ParameterValues
	{
		get
		{
			ReadOnlyCollection<string> result = null;
			if (providerFilter != null)
			{
				result = providerFilter.ParameterValues;
			}
			return result;
		}
	}

	private ReadOnlyCollection<ConsumerParameter> ConsumerParameters
	{
		get
		{
			if (consumerParameters != null)
			{
				return consumerParameters;
			}
			return new ReadOnlyCollection<ConsumerParameter>(new ConsumerParameter[0]);
		}
	}

	private string ProviderParameterName => providerFilter.ParameterName;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Control CreateConfigurationControl()
	{
		return new FilterToFilterConfigurationWizard(this);
	}

	void IFilterValues.SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
	{
		consumerParameters = parameters;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object Transform(object providerData)
	{
		providerFilter = (ITransformableFilterValues)providerData;
		return this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadConfigurationState(object savedState)
	{
		mappedParameterName = (string)savedState;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveConfigurationState()
	{
		return mappedParameterName;
	}

	internal static PropertyDescriptorCollection ConsumerParametersToPropDescCollection(ICollection<ConsumerParameter> parameters)
	{
		int num = parameters?.Count ?? 0;
		PropertyDescriptor[] array = new PropertyDescriptor[num];
		int num2 = 0;
		foreach (ConsumerParameter parameter in parameters)
		{
			array[num2++] = TypeDescriptor.CreateProperty(typeof(TransformableFilterValuesToFilterValuesTransformer), parameter.Name, typeof(string), (Attribute[])null);
		}
		return new PropertyDescriptorCollection(array);
	}
}
