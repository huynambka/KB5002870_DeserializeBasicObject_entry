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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F1D RID: 12061
	[WebPartTransformer(typeof(IWebPartRow), typeof(IWebPartParameters))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRowToParametersTransformer : WebPartTransformer, IWebPartParameters
	{
		// Token: 0x0601D299 RID: 119449 RVA: 0x009F9FE3 File Offset: 0x009F81E3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Control CreateConfigurationControl()
		{
			return new SPRowToParametersTransformer.SPRowToParametersConfigurationWizard(this);
		}

		// Token: 0x170096B1 RID: 38577
		// (get) Token: 0x0601D29A RID: 119450 RVA: 0x009F9FEB File Offset: 0x009F81EB
		// (set) Token: 0x0601D29B RID: 119451 RVA: 0x009FA00C File Offset: 0x009F820C
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ConsumerFieldNames
		{
			get
			{
				if (this._consumerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._consumerFieldNames.Clone();
			}
			set
			{
				this._consumerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170096B2 RID: 38578
		// (get) Token: 0x0601D29C RID: 119452 RVA: 0x009FA025 File Offset: 0x009F8225
		private PropertyDescriptorCollection ConsumerSchema
		{
			get
			{
				return this._consumerSchema;
			}
		}

		// Token: 0x170096B3 RID: 38579
		// (get) Token: 0x0601D29D RID: 119453 RVA: 0x009FA02D File Offset: 0x009F822D
		// (set) Token: 0x0601D29E RID: 119454 RVA: 0x009FA04E File Offset: 0x009F824E
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] ProviderFieldNames
		{
			get
			{
				if (this._providerFieldNames == null)
				{
					return new string[0];
				}
				return (string[])this._providerFieldNames.Clone();
			}
			set
			{
				this._providerFieldNames = ((value != null) ? ((string[])value.Clone()) : null);
			}
		}

		// Token: 0x170096B4 RID: 38580
		// (get) Token: 0x0601D29F RID: 119455 RVA: 0x009FA067 File Offset: 0x009F8267
		private PropertyDescriptorCollection ProviderSchema
		{
			get
			{
				if (this._provider == null)
				{
					return null;
				}
				return this._provider.Schema;
			}
		}

		// Token: 0x170096B5 RID: 38581
		// (get) Token: 0x0601D2A0 RID: 119456 RVA: 0x009FA080 File Offset: 0x009F8280
		private PropertyDescriptorCollection SelectedProviderSchema
		{
			get
			{
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				PropertyDescriptorCollection providerSchema = this.ProviderSchema;
				if (providerSchema != null && this._providerFieldNames != null && this._providerFieldNames.Length > 0)
				{
					foreach (string text in this._providerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = providerSchema.Find(text, true);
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

		// Token: 0x0601D2A1 RID: 119457 RVA: 0x009FA0F4 File Offset: 0x009F82F4
		private void CheckFieldNamesLength()
		{
			int num = ((this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0);
			int num2 = ((this._providerFieldNames != null) ? this._providerFieldNames.Length : 0);
			if (num != num2)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("SPRowToParametersTransformer_DifferentFieldNamesLength"));
			}
		}

		// Token: 0x0601D2A2 RID: 119458 RVA: 0x009FA140 File Offset: 0x009F8340
		private void GetRowData(object rowData)
		{
			IDictionary dictionary = null;
			SPConnectionParametersDictionary spconnectionParametersDictionary = null;
			if (rowData != null)
			{
				PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
				if (schema.Count > 0)
				{
					PropertyDescriptorCollection selectedProviderSchema = this.SelectedProviderSchema;
					if (selectedProviderSchema != null && selectedProviderSchema.Count > 0 && selectedProviderSchema.Count == schema.Count)
					{
						dictionary = new HybridDictionary(schema.Count);
						for (int i = 0; i < selectedProviderSchema.Count; i++)
						{
							PropertyDescriptor propertyDescriptor = selectedProviderSchema[i];
							PropertyDescriptor propertyDescriptor2 = schema[i];
							SPPropertyDescriptor sppropertyDescriptor = propertyDescriptor2 as SPPropertyDescriptor;
							dictionary[propertyDescriptor2.Name] = propertyDescriptor.GetValue(rowData);
							if (propertyDescriptor.Name == "ID" && sppropertyDescriptor != null && sppropertyDescriptor.IsLookupField == true)
							{
								if (spconnectionParametersDictionary == null)
								{
									spconnectionParametersDictionary = new SPConnectionParametersDictionary(dictionary);
									dictionary = spconnectionParametersDictionary;
								}
								SPConnectionValueInformation spconnectionValueInformation = new SPConnectionValueInformation();
								spconnectionValueInformation.IsValueLookupId = true;
								spconnectionParametersDictionary.ValueAttributes.Add(propertyDescriptor2.Name, spconnectionValueInformation);
							}
						}
					}
				}
			}
			this._callback(dictionary);
		}

		// Token: 0x0601D2A3 RID: 119459 RVA: 0x009FA260 File Offset: 0x009F8460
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
				this._consumerFieldNames = new string[num2];
				this._providerFieldNames = new string[num2];
				for (int i = 0; i < num2; i++)
				{
					this._consumerFieldNames[i] = array[2 * i];
					this._providerFieldNames[i] = array[2 * i + 1];
				}
			}
		}

		// Token: 0x0601D2A4 RID: 119460 RVA: 0x009FA2D4 File Offset: 0x009F84D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveConfigurationState()
		{
			this.CheckFieldNamesLength();
			int num = ((this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0);
			if (num > 0)
			{
				string[] array = new string[num * 2];
				for (int i = 0; i < num; i++)
				{
					array[2 * i] = this._consumerFieldNames[i];
					array[2 * i + 1] = this._providerFieldNames[i];
				}
				return array;
			}
			return null;
		}

		// Token: 0x0601D2A5 RID: 119461 RVA: 0x009FA333 File Offset: 0x009F8533
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object Transform(object providerData)
		{
			this._provider = (IWebPartRow)providerData;
			return this;
		}

		// Token: 0x0601D2A6 RID: 119462 RVA: 0x009FA344 File Offset: 0x009F8544
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			this.CheckFieldNamesLength();
			if (this._provider != null)
			{
				this._callback = callback;
				this._provider.GetRowData(new RowCallback(this.GetRowData));
				return;
			}
			callback(null);
		}

		// Token: 0x170096B6 RID: 38582
		// (get) Token: 0x0601D2A7 RID: 119463 RVA: 0x009FA394 File Offset: 0x009F8594
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			get
			{
				this.CheckFieldNamesLength();
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
				if (this._consumerSchema != null && this._consumerFieldNames != null && this._consumerFieldNames.Length > 0)
				{
					foreach (string text in this._consumerFieldNames)
					{
						PropertyDescriptor propertyDescriptor = this._consumerSchema.Find(text, true);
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

		// Token: 0x0601D2A8 RID: 119464 RVA: 0x009FA40F File Offset: 0x009F860F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this._consumerSchema = schema;
		}

		// Token: 0x040187D2 RID: 100306
		private IWebPartRow _provider;

		// Token: 0x040187D3 RID: 100307
		private string[] _consumerFieldNames;

		// Token: 0x040187D4 RID: 100308
		private string[] _providerFieldNames;

		// Token: 0x040187D5 RID: 100309
		private PropertyDescriptorCollection _consumerSchema;

		// Token: 0x040187D6 RID: 100310
		private ParametersCallback _callback;

		// Token: 0x02002F1F RID: 12063
		private sealed class SPRowToParametersConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x0601D2C1 RID: 119489 RVA: 0x009FA785 File Offset: 0x009F8985
			public SPRowToParametersConfigurationWizard(SPRowToParametersTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x170096BB RID: 38587
			// (get) Token: 0x0601D2C2 RID: 119490 RVA: 0x009FA794 File Offset: 0x009F8994
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return this._owner.ConsumerSchema;
				}
			}

			// Token: 0x170096BC RID: 38588
			// (get) Token: 0x0601D2C3 RID: 119491 RVA: 0x009FA7A1 File Offset: 0x009F89A1
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x0601D2C4 RID: 119492 RVA: 0x009FA7B0 File Offset: 0x009F89B0
			protected override void CreateWizardSteps()
			{
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				if (num <= 0)
				{
					WizardStep wizardStep = new WizardStep();
					wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_NoProviderSchema"))));
					base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
					this.WizardSteps.Add(wizardStep);
					return;
				}
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num2 > 0)
				{
					WizardStep wizardStep2 = new WizardStep();
					this._providerFieldNames = new DropDownList();
					this._providerFieldNames.ID = "ProviderFieldNames";
					this._consumerFieldNames = new DropDownList();
					this._consumerFieldNames.ID = "ConsumerFieldNames";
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
					string[] providerFieldNames = this._owner._providerFieldNames;
					string[] consumerFieldNames = this._owner._consumerFieldNames;
					string text = null;
					string text2 = null;
					if (providerFieldNames != null)
					{
						for (int k = 0; k < providerFieldNames.Length; k++)
						{
							if (consumerFieldNames != null && consumerFieldNames.Length > k)
							{
								text = providerFieldNames[k];
								text2 = consumerFieldNames[k];
								break;
							}
						}
					}
					Label label = new Label();
					label.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_ProviderFieldName"));
					label.AssociatedControlID = this._providerFieldNames.ID;
					foreach (ListItem listItem in array2)
					{
						ListItem listItem2 = new ListItem(listItem.Text, listItem.Value);
						if (string.Equals(listItem2.Value, text, StringComparison.OrdinalIgnoreCase))
						{
							listItem2.Selected = true;
						}
						this._providerFieldNames.Items.Add(listItem2);
					}
					wizardStep2.Controls.Add(label);
					wizardStep2.Controls.Add(new LiteralControl(" "));
					wizardStep2.Controls.Add(this._providerFieldNames);
					wizardStep2.Controls.Add(new LiteralControl("<br />"));
					this._consumerFieldNames.Items.Add(new ListItem());
					foreach (ListItem listItem3 in array)
					{
						ListItem listItem4 = new ListItem(listItem3.Text, listItem3.Value);
						if (string.Equals(listItem4.Value, text2, StringComparison.OrdinalIgnoreCase))
						{
							listItem4.Selected = true;
						}
						this._consumerFieldNames.Items.Add(listItem4);
					}
					Label label2 = new Label();
					label2.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_ConsumerFieldName"));
					label2.AssociatedControlID = this._consumerFieldNames.ID;
					wizardStep2.Controls.Add(label2);
					wizardStep2.Controls.Add(new LiteralControl(" "));
					wizardStep2.Controls.Add(this._consumerFieldNames);
					this.WizardSteps.Add(wizardStep2);
					return;
				}
				WizardStep wizardStep3 = new WizardStep();
				wizardStep3.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("SPRowToParametersTransformer_NoConsumerSchema"))));
				base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
				this.WizardSteps.Add(wizardStep3);
			}

			// Token: 0x0601D2C5 RID: 119493 RVA: 0x009FAB48 File Offset: 0x009F8D48
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num > 0 && num2 > 0)
				{
					string selectedValue = this._providerFieldNames.SelectedValue;
					string selectedValue2 = this._consumerFieldNames.SelectedValue;
					if (!string.IsNullOrEmpty(selectedValue2) && !string.IsNullOrEmpty(selectedValue))
					{
						arrayList.Add(selectedValue);
						arrayList2.Add(selectedValue2);
					}
				}
				this._owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
				this._owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
				base.OnFinishButtonClick(e);
			}

			// Token: 0x040187DF RID: 100319
			private const string providerFieldNameID = "ProviderFieldNames";

			// Token: 0x040187E0 RID: 100320
			private const string consumerFieldNameID = "ConsumerFieldNames";

			// Token: 0x040187E1 RID: 100321
			private DropDownList _providerFieldNames;

			// Token: 0x040187E2 RID: 100322
			private DropDownList _consumerFieldNames;

			// Token: 0x040187E3 RID: 100323
			private SPRowToParametersTransformer _owner;
		}
	}
}
