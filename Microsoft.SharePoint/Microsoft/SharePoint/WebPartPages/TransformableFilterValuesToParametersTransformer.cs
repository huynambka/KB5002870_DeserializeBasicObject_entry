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
	// Token: 0x02002FFB RID: 12283
	[WebPartTransformer(typeof(ITransformableFilterValues), typeof(IWebPartParameters))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TransformableFilterValuesToParametersTransformer : WebPartTransformer, IWebPartParameters
	{
		// Token: 0x0601DBFB RID: 121851 RVA: 0x00A477E3 File Offset: 0x00A459E3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override Control CreateConfigurationControl()
		{
			return new TransformableFilterValuesToParametersTransformer.TransformableFilterValuesToParametersConfigurationWizard(this);
		}

		// Token: 0x170098FD RID: 39165
		// (get) Token: 0x0601DBFC RID: 121852 RVA: 0x00A477EB File Offset: 0x00A459EB
		// (set) Token: 0x0601DBFD RID: 121853 RVA: 0x00A4780C File Offset: 0x00A45A0C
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

		// Token: 0x170098FE RID: 39166
		// (get) Token: 0x0601DBFE RID: 121854 RVA: 0x00A47825 File Offset: 0x00A45A25
		private PropertyDescriptorCollection ConsumerSchema
		{
			get
			{
				return this._consumerSchema;
			}
		}

		// Token: 0x170098FF RID: 39167
		// (get) Token: 0x0601DBFF RID: 121855 RVA: 0x00A4782D File Offset: 0x00A45A2D
		// (set) Token: 0x0601DC00 RID: 121856 RVA: 0x00A4784E File Offset: 0x00A45A4E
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

		// Token: 0x17009900 RID: 39168
		// (get) Token: 0x0601DC01 RID: 121857 RVA: 0x00A47867 File Offset: 0x00A45A67
		private PropertyDescriptorCollection ProviderSchema
		{
			get
			{
				if (this._providerSchema == null && this._provider != null)
				{
					this._providerSchema = new PropertyDescriptorCollection(null);
					this._providerSchema.Add(new FilterValuesStringPropertyDescriptor(this._provider));
				}
				return this._providerSchema;
			}
		}

		// Token: 0x17009901 RID: 39169
		// (get) Token: 0x0601DC02 RID: 121858 RVA: 0x00A478A4 File Offset: 0x00A45AA4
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
							propertyDescriptorCollection.Clear();
							break;
						}
						propertyDescriptorCollection.Add(propertyDescriptor);
					}
				}
				return propertyDescriptorCollection;
			}
		}

		// Token: 0x0601DC03 RID: 121859 RVA: 0x00A47914 File Offset: 0x00A45B14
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
				this._consumerFieldNames = new string[num2];
				this._providerFieldNames = new string[num2];
				for (int i = 0; i < num2; i++)
				{
					this._consumerFieldNames[i] = array[2 * i];
					this._providerFieldNames[i] = array[2 * i + 1];
				}
			}
		}

		// Token: 0x0601DC04 RID: 121860 RVA: 0x00A47988 File Offset: 0x00A45B88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveConfigurationState()
		{
			int num = ((this._consumerFieldNames != null) ? this._consumerFieldNames.Length : 0);
			int num2 = ((this._providerFieldNames != null) ? this._providerFieldNames.Length : 0);
			if (num != num2)
			{
				throw new InvalidOperationException(WebPartPageResource.GetString("DifferentFieldNamesLength"));
			}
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

		// Token: 0x0601DC05 RID: 121861 RVA: 0x00A47A09 File Offset: 0x00A45C09
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override object Transform(object providerData)
		{
			this._provider = (ITransformableFilterValues)providerData;
			return this;
		}

		// Token: 0x0601DC06 RID: 121862 RVA: 0x00A47A18 File Offset: 0x00A45C18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartParameters.GetParametersData(ParametersCallback callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (this._provider != null)
			{
				PropertyDescriptorCollection schema = ((IWebPartParameters)this).Schema;
				PropertyDescriptorCollection selectedProviderSchema = this.SelectedProviderSchema;
				if (schema.Count != 0 && selectedProviderSchema.Count == schema.Count)
				{
					ListDictionary listDictionary = new ListDictionary();
					for (int i = 0; i < selectedProviderSchema.Count; i++)
					{
						FilterValuesStringPropertyDescriptor filterValuesStringPropertyDescriptor = (FilterValuesStringPropertyDescriptor)selectedProviderSchema[i];
						if (!filterValuesStringPropertyDescriptor.IsAllValue)
						{
							PropertyDescriptor propertyDescriptor = schema[i];
							listDictionary[propertyDescriptor.Name] = filterValuesStringPropertyDescriptor.GetValue(this._provider);
						}
					}
					callback(listDictionary);
				}
			}
		}

		// Token: 0x17009902 RID: 39170
		// (get) Token: 0x0601DC07 RID: 121863 RVA: 0x00A47AB8 File Offset: 0x00A45CB8
		PropertyDescriptorCollection IWebPartParameters.Schema
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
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

		// Token: 0x0601DC08 RID: 121864 RVA: 0x00A47B2D File Offset: 0x00A45D2D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			this._consumerSchema = schema;
		}

		// Token: 0x04018ECE RID: 102094
		private ITransformableFilterValues _provider;

		// Token: 0x04018ECF RID: 102095
		private string[] _consumerFieldNames;

		// Token: 0x04018ED0 RID: 102096
		private string[] _providerFieldNames;

		// Token: 0x04018ED1 RID: 102097
		private PropertyDescriptorCollection _consumerSchema;

		// Token: 0x04018ED2 RID: 102098
		private PropertyDescriptorCollection _providerSchema;

		// Token: 0x02002FFC RID: 12284
		private sealed class TransformableFilterValuesToParametersConfigurationWizard : TransformerConfigurationWizardBase
		{
			// Token: 0x0601DC0A RID: 121866 RVA: 0x00A47B3E File Offset: 0x00A45D3E
			public TransformableFilterValuesToParametersConfigurationWizard(TransformableFilterValuesToParametersTransformer owner)
			{
				this._owner = owner;
			}

			// Token: 0x17009903 RID: 39171
			// (get) Token: 0x0601DC0B RID: 121867 RVA: 0x00A47B58 File Offset: 0x00A45D58
			protected override PropertyDescriptorCollection ConsumerSchema
			{
				get
				{
					return this._owner.ConsumerSchema;
				}
			}

			// Token: 0x17009904 RID: 39172
			// (get) Token: 0x0601DC0C RID: 121868 RVA: 0x00A47B65 File Offset: 0x00A45D65
			protected override PropertyDescriptorCollection ProviderSchema
			{
				get
				{
					return this._owner.ProviderSchema;
				}
			}

			// Token: 0x0601DC0D RID: 121869 RVA: 0x00A47B74 File Offset: 0x00A45D74
			protected override void CreateWizardSteps()
			{
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				if (num <= 0)
				{
					WizardStep wizardStep = new WizardStep();
					wizardStep.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoProviderSchema"))));
					base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
					this.WizardSteps.Add(wizardStep);
					return;
				}
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num2 > 0)
				{
					this._consumerFieldNames = new DropDownList[num / 2];
					ListItem[] array = new ListItem[num2 / 2];
					for (int i = 0; i < num2 / 2; i++)
					{
						array[i] = new ListItem(base.OldConsumerNames[2 * i], base.OldConsumerNames[2 * i + 1]);
					}
					for (int j = 0; j < num / 2; j++)
					{
						WizardStep wizardStep2 = new WizardStep();
						wizardStep2.Controls.Add(new LiteralControl(WebPartPageResource.GetString("ProviderFieldName")));
						Label label = new Label();
						label.Text = SPHttpUtility.HtmlEncode(base.OldProviderNames[2 * j]);
						label.Font.Bold = true;
						wizardStep2.Controls.Add(label);
						wizardStep2.Controls.Add(new LiteralControl(this.constBr));
						wizardStep2.Controls.Add(new LiteralControl(WebPartPageResource.GetString("ConsumerFieldName")));
						DropDownList dropDownList = new DropDownList();
						dropDownList.ID = "ConsumerFieldName" + j;
						foreach (ListItem listItem in array)
						{
							dropDownList.Items.Add(new ListItem(listItem.Text, listItem.Value));
						}
						PropertyDescriptorCollection schema = ((IWebPartParameters)this._owner).Schema;
						if (schema.Count > j)
						{
							string name = schema[j].Name;
							if (!string.IsNullOrEmpty(name) && dropDownList.Items.FindByValue(name) != null)
							{
								dropDownList.SelectedValue = name;
							}
						}
						this._consumerFieldNames[j] = dropDownList;
						wizardStep2.Controls.Add(dropDownList);
						this.WizardSteps.Add(wizardStep2);
					}
					return;
				}
				WizardStep wizardStep3 = new WizardStep();
				wizardStep3.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NoConsumerSchema"))));
				base.FinishCompleteButtonStyle.CssClass = "ms-hideFinishButton";
				this.WizardSteps.Add(wizardStep3);
			}

			// Token: 0x0601DC0E RID: 121870 RVA: 0x00A47DF4 File Offset: 0x00A45FF4
			protected override void OnFinishButtonClick(WizardNavigationEventArgs e)
			{
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = ((base.OldProviderNames != null) ? base.OldProviderNames.Length : 0);
				int num2 = ((base.OldConsumerNames != null) ? base.OldConsumerNames.Length : 0);
				if (num > 0 && num2 > 0)
				{
					for (int i = 0; i < this._consumerFieldNames.Length; i++)
					{
						DropDownList dropDownList = this._consumerFieldNames[i];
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
				this._owner.ConsumerFieldNames = (string[])arrayList2.ToArray(typeof(string));
				this._owner.ProviderFieldNames = (string[])arrayList.ToArray(typeof(string));
				base.OnFinishButtonClick(e);
			}

			// Token: 0x04018ED3 RID: 102099
			private const string consumerFieldNameID = "ConsumerFieldName";

			// Token: 0x04018ED4 RID: 102100
			private DropDownList[] _consumerFieldNames;

			// Token: 0x04018ED5 RID: 102101
			private TransformableFilterValuesToParametersTransformer _owner;

			// Token: 0x04018ED6 RID: 102102
			private readonly string constBr = "<br />";
		}
	}
}
