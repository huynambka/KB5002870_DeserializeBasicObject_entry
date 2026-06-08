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
[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartParameters))]
public sealed class SPRowToParametersTransformer : WebPartTransformer, IWebPartParameters
{
	private sealed class SPRowToParametersConfigurationWizard : TransformerConfigurationWizardBase
	{
		private const string providerFieldNameID = "ProviderFieldNames";

		private const string consumerFieldNameID = "ConsumerFieldNames";

		private DropDownList _providerFieldNames;

		private DropDownList _consumerFieldNames;

		private SPRowToParametersTransformer _owner;

		protected override PropertyDescriptorCollection ConsumerSchema => _owner.ConsumerSchema;

		protected override PropertyDescriptorCollection ProviderSchema => _owner.ProviderSchema;

		public SPRowToParametersConfigurationWizard(SPRowToParametersTransformer owner)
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
					WizardStep wizardStep = new WizardStep();
					_providerFieldNames = new DropDownList();
					_providerFieldNames.ID = "ProviderFieldNames";
					_consumerFieldNames = new DropDownList();
					_consumerFieldNames.ID = "ConsumerFieldNames";
					ListItem[] array = null;
					if (num2 > 0)
					{
						array = new ListItem[num2 / 2];
						for (int i = 0; i < num2 / 2; i++)
						{
							array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
						}
					}
					ListItem[] array2 = null;
					if (num > 0)
					{
						array2 = new ListItem[num / 2];
						for (int j = 0; j < num / 2; j++)
						{
							array2[j] = new ListItem(base.OldProviderNames[2 * j], base.OldProviderNames[2 * j + 1]);
						}
					}
					string[] providerFieldNames = _owner._providerFieldNames;
					string[] consumerFieldNames = _owner._consumerFieldNames;
					string b = null;
					string b2 = null;
					if (providerFieldNames != null)
					{
						for (int k = 0; k < providerFieldNames.Length; k++)
						{
							if (consumerFieldNames != null && consumerFieldNames.Length > k)
							{
								b = providerFieldNames[k];
								b2 = consumerFieldNames[k];
								break;
							}
						}
					}
					Label label = new Label();
					label.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_ProviderFieldName"));
					label.AssociatedControlID = _providerFieldNames.ID;
					ListItem[] array3 = array2;
					foreach (ListItem listItem in array3)
					{
						ListItem listItem2 = new ListItem(listItem.Text, listItem.Value);
						if (string.Equals(listItem2.Value, b, StringComparison.OrdinalIgnoreCase))
						{
							listItem2.Selected = true;
						}
						_providerFieldNames.Items.Add(listItem2);
					}
					wizardStep.Controls.Add(label);
					wizardStep.Controls.Add(new LiteralControl(" "));
					wizardStep.Controls.Add(_providerFieldNames);
					wizardStep.Controls.Add(new LiteralControl("<br />"));
					_consumerFieldNames.Items.Add(new ListItem());
					ListItem[] array4 = array;
					foreach (ListItem listItem3 in array4)
					{
						ListItem listItem4 = new ListItem(listItem3.Text, listItem3.Value);
						if (string.Equals(listItem4.Value, b2, StringComparison.OrdinalIgnoreCase))
						{
							listItem4.Selected = true;
						}
						_consumerFieldNames.Items.Add(listItem4);
					}
					Label label2 = new Label();
					label2.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_ConsumerFieldName"));
					label2.AssociatedControlID = _consumerFieldNames.ID;
					wizardStep.Controls.Add(label2);
					wizardStep.Controls.Add(new LiteralControl(" "));
					wizardStep.Controls.Add(_consumerFieldNames);
					WizardSteps.Add(wizardStep);
				}
				else
				{
					WizardStep wizardStep2 = new WizardStep();
					wizardStep2.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_NoConsumerSchema"))));
					base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
					WizardSteps.Add(wizardStep2);
				}
			}
			else
			{
				WizardStep wizardStep3 = new WizardStep();
				wizardStep3.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_NoProviderSchema"))));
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
				string selectedValue = _providerFieldNames.SelectedValue;
				string selectedValue2 = _consumerFieldNames.SelectedValue;
				if (!string.IsNullOrEmpty(selectedValue2) && !string.IsNullOrEmpty(selectedValue))
				{
					arrayList.Add(selectedValue);
					arrayList2.Add(selectedValue2);
				}
			}
			_owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
			_owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
			base.OnFinishButtonClick(e);
		}
	}

	private IWebPartRow _provider;

	private string[] _consumerFieldNames;

	private string[] _providerFieldNames;

	private PropertyDescriptorCollection _consumerSchema;

	private ParametersCallback _callback;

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
			if (_provider == null)
			{
				return null;
			}
			return _provider.Schema;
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
						return new PropertyDescriptorCollection(null);
					}
					propertyDescriptorCollection.Add(propertyDescriptor);
				}
			}
			return propertyDescriptorCollection;
		}
	}

	PropertyDescriptorCollection IWebPartParameters.Schema
	{
		get
		{
			CheckFieldNamesLength();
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
		return new SPRowToParametersConfigurationWizard(this);
	}

	private void CheckFieldNamesLength()
	{
		int num = ((_consumerFieldNames != null) ? _consumerFieldNames.Length : 0);
		int num2 = ((_providerFieldNames != null) ? _providerFieldNames.Length : 0);
		if (num != num2)
		{
			throw new InvalidOperationException(WebPartPageResource.GetString("SPRowToParametersTransformer_DifferentFieldNamesLength"));
		}
	}

	private void GetRowData(object rowData)
	{
		IDictionary dictionary = null;
		SPConnectionParametersDictionary sPConnectionParametersDictionary = null;
		if (rowData != null)
		{
			PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
			if (schema.Count > 0)
			{
				PropertyDescriptorCollection selectedProviderSchema = SelectedProviderSchema;
				if (selectedProviderSchema != null && selectedProviderSchema.Count > 0 && selectedProviderSchema.Count == schema.Count)
				{
					dictionary = new HybridDictionary(schema.Count);
					for (int i = 0; i < selectedProviderSchema.Count; i++)
					{
						PropertyDescriptor propertyDescriptor = selectedProviderSchema[i];
						PropertyDescriptor propertyDescriptor2 = schema[i];
						SPPropertyDescriptor sPPropertyDescriptor = propertyDescriptor2 as SPPropertyDescriptor;
						dictionary[propertyDescriptor2.Name] = propertyDescriptor.GetValue(rowData);
						if (propertyDescriptor.Name == "ID" && sPPropertyDescriptor != null && sPPropertyDescriptor.IsLookupField == true)
						{
							if (sPConnectionParametersDictionary == null)
							{
								sPConnectionParametersDictionary = new SPConnectionParametersDictionary(dictionary);
								dictionary = sPConnectionParametersDictionary;
							}
							SPConnectionValueInformation sPConnectionValueInformation = new SPConnectionValueInformation();
							sPConnectionValueInformation.IsValueLookupId = true;
							sPConnectionParametersDictionary.ValueAttributes.Add(propertyDescriptor2.Name, sPConnectionValueInformation);
						}
					}
				}
			}
		}
		_callback(dictionary);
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
				throw new InvalidOperationException(WebPartPageResource.GetString("SPRowToParametersTransformer_DifferentFieldNamesLength"));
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
		CheckFieldNamesLength();
		int num = ((_consumerFieldNames != null) ? _consumerFieldNames.Length : 0);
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
		_provider = (IWebPartRow)providerData;
		return this;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartParameters.GetParametersData(ParametersCallback callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		CheckFieldNamesLength();
		if (_provider != null)
		{
			_callback = callback;
			_provider.GetRowData(GetRowData);
		}
		else
		{
			callback(null);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
	{
		_consumerSchema = schema;
	}
}
