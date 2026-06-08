using System;
using System.Collections;
using System.Collections.Specialized;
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
[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IWebPartParameters))]
public sealed class TransformableFilterValuesToParametersTransformer : WebPartTransformer, IWebPartParameters
{
	private sealed class TransformableFilterValuesToParametersConfigurationWizard : TransformerConfigurationWizardBase
	{
		private const string consumerFieldNameID = "ConsumerFieldName";

		private DropDownList[] _consumerFieldNames;

		private TransformableFilterValuesToParametersTransformer _owner;

		private readonly string constBr = "<br />";

		protected override PropertyDescriptorCollection ConsumerSchema => _owner.ConsumerSchema;

		protected override PropertyDescriptorCollection ProviderSchema => _owner.ProviderSchema;

		public TransformableFilterValuesToParametersConfigurationWizard(TransformableFilterValuesToParametersTransformer owner)
		{
			_owner = owner;
		}

		protected override void CreateWizardSteps()
		{
			int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
			if (num > 0)
			{
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num2 > 0)
				{
					_consumerFieldNames = new DropDownList[num / 2];
					ListItem[] array = new ListItem[num2 / 2];
					for (int i = 0; i < num2 / 2; i++)
					{
						array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
					}
					for (int j = 0; j < num / 2; j++)
					{
						WizardStep wizardStep = new WizardStep();
						wizardStep.Controls.Add(new LiteralControl(WebPartPageResource.GetString("ProviderFieldName")));
						Label label = new Label();
						label.Text = SPHttpUtility.HtmlEncode(base.OldProviderNames[2 * j]);
						label.Font.Bold = true;
						wizardStep.Controls.Add(label);
						wizardStep.Controls.Add(new LiteralControl(constBr));
						wizardStep.Controls.Add(new LiteralControl(WebPartPageResource.GetString("ConsumerFieldName")));
						DropDownList dropDownList = new DropDownList();
						dropDownList.ID = "ConsumerFieldName" + j;
						ListItem[] array2 = array;
						foreach (ListItem listItem in array2)
						{
							dropDownList.Items.Add(new ListItem(listItem.Text, listItem.Value));
						}
						PropertyDescriptorCollection schema = ((IWebPartParameters)_owner).Schema;
						if (schema.Count > j)
						{
							string name = schema[j].Name;
							if (!string.IsNullOrEmpty(name) && dropDownList.Items.FindByValue(name) != null)
							{
								dropDownList.SelectedValue = name;
							}
						}
						_consumerFieldNames[j] = dropDownList;
						wizardStep.Controls.Add(dropDownList);
						WizardSteps.Add(wizardStep);
					}
				}
				else
				{
					WizardStep wizardStep2 = new WizardStep();
					wizardStep2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoConsumerSchema"))));
					base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
					WizardSteps.Add(wizardStep2);
				}
			}
			else
			{
				WizardStep wizardStep3 = new WizardStep();
				wizardStep3.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoProviderSchema"))));
				base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
				WizardSteps.Add(wizardStep3);
			}
		}

		protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
			int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
			if (num > 0 && num2 > 0)
			{
				for (int i = 0; i < _consumerFieldNames.Length; i++)
				{
					DropDownList dropDownList = _consumerFieldNames[i];
					if (dropDownList.Enabled)
					{
						string selectedValue = dropDownList.SelectedValue;
						if (selectedValue != null && selectedValue.Length > 0)
						{
							arrayList.Add(base.OldProviderNames[2 * i + 1]);
							arrayList2.Add(selectedValue);
						}
					}
				}
			}
			_owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
			_owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
			base.OnFinishButtonClick(e);
		}
	}

	private ITransformableFilterValues _provider;

	private string[] _consumerFieldNames;

	private string[] _providerFieldNames;

	private PropertyDescriptorCollection _consumerSchema;

	private PropertyDescriptorCollection _providerSchema;

	[TypeConverter(typeof(StringArrayConverter))]
	public string[] ConsumerFieldNames
	{
		get
		{
			if (_consumerFieldNames == null)
			{
				return new string[0];
			}
			return (string[])_consumerFieldNames.Clone();
		}
		set
		{
			_consumerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
		}
	}

	private PropertyDescriptorCollection ConsumerSchema => _consumerSchema;

	[TypeConverter(typeof(StringArrayConverter))]
	public string[] ProviderFieldNames
	{
		get
		{
			if (_providerFieldNames == null)
			{
				return new string[0];
			}
			return (string[])_providerFieldNames.Clone();
		}
		set
		{
			_providerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
		}
	}

	private PropertyDescriptorCollection ProviderSchema
	{
		get
		{
			if (_providerSchema == null && _provider != null)
			{
				_providerSchema = new PropertyDescriptorCollection(null);
				_providerSchema.Add(new FilterValuesStringPropertyDescriptor(_provider));
			}
			return _providerSchema;
		}
	}

	private PropertyDescriptorCollection SelectedProviderSchema
	{
		get
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			PropertyDescriptorCollection providerSchema = ProviderSchema;
			if (providerSchema != null && _providerFieldNames != null && _providerFieldNames.Length > 0)
			{
				string[] providerFieldNames = _providerFieldNames;
				foreach (string name in providerFieldNames)
				{
					PropertyDescriptor propertyDescriptor = providerSchema.Find(name, ignoreCase: true);
					if (propertyDescriptor == null)
					{
						propertyDescriptorCollection.Clear();
						break;
					}
					propertyDescriptorCollection.Add(propertyDescriptor);
				}
			}
			return propertyDescriptorCollection;
		}
	}

	PropertyDescriptorCollection IWebPartParameters.Schema
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
			if (_consumerSchema != null && _consumerFieldNames != null && _consumerFieldNames.Length > 0)
			{
				string[] consumerFieldNames = _consumerFieldNames;
				foreach (string name in consumerFieldNames)
				{
					PropertyDescriptor propertyDescriptor = _consumerSchema.Find(name, ignoreCase: true);
					if (propertyDescriptor == null)
					{
						return new PropertyDescriptorCollection(null);
					}
					propertyDescriptorCollection.Add(propertyDescriptor);
				}
			}
			return propertyDescriptorCollection;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override Control CreateConfigurationControl()
	{
		return new TransformableFilterValuesToParametersConfigurationWizard(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadConfigurationState(object savedState)
	{
		if (savedState != null)
		{
			string[] array = (string[])savedState;
			int num = array.Length;
			if (num % 2 != 0)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("DifferentFieldNamesLength"));
			}
			int num2 = num / 2;
			_consumerFieldNames = new string[num2];
			_providerFieldNames = new string[num2];
			for (int i = 0; i < num2; i++)
			{
				_consumerFieldNames[i] = array[2 * i];
				_providerFieldNames[i] = array[2 * i + 1];
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SaveConfigurationState()
	{
		int num = ((_consumerFieldNames != null) ? _consumerFieldNames.Length : 0);
		int num2 = ((_providerFieldNames != null) ? _providerFieldNames.Length : 0);
		if (num != num2)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("DifferentFieldNamesLength"));
		}
		if (num > 0)
		{
			string[] array = new string[num * 2];
			for (int i = 0; i < num; i++)
			{
				array[2 * i] = _consumerFieldNames[i];
				array[2 * i + 1] = _providerFieldNames[i];
			}
			return array;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override object Transform(object providerData)
	{
		_provider = (ITransformableFilterValues)providerData;
		return this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (_provider == null)
		{
			return;
		}
		PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
		PropertyDescriptorCollection selectedProviderSchema = SelectedProviderSchema;
		if (schema.Count == 0 || selectedProviderSchema.Count != schema.Count)
		{
			return;
		}
		ListDictionary listDictionary = new ListDictionary();
		for (int i = 0; i < selectedProviderSchema.Count; i++)
		{
			FilterValuesStringPropertyDescriptor filterValuesStringPropertyDescriptor = (FilterValuesStringPropertyDescriptor)selectedProviderSchema[i];
			if (!filterValuesStringPropertyDescriptor.IsAllValue)
			{
				PropertyDescriptor propertyDescriptor = schema[i];
				listDictionary[propertyDescriptor.Name] = filterValuesStringPropertyDescriptor.GetValue(_provider);
			}
		}
		callback(listDictionary);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
	{
		_consumerSchema = schema;
	}
}
